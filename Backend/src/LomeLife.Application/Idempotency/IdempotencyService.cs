using System.Text.Json;
using System.Text.Json.Serialization;
using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Application.Idempotency;

/// <summary>Résultat idempotent prêt à être renvoyé au client.</summary>
public sealed record IdempotentResult(int StatusCode, string Json);

/// <summary>Payload produit par l'action métier à mémoriser.</summary>
public sealed record IdempotentPayload(int StatusCode, object? Data, ApiError? Error = null);

public interface IIdempotencyService
{
    /// <summary>
    /// Exécute <paramref name="action"/> de façon atomique et mémorise la réponse
    /// sous (userId, endpoint, key). Un rejeu de la même clé retourne la réponse
    /// stockée sans ré-exécuter l'opération.
    /// </summary>
    Task<IdempotentResult> ExecuteAsync(
        string endpoint,
        string key,
        Guid userId,
        Func<CancellationToken, Task<IdempotentPayload>> action,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Idempotence des opérations à effet de bord (CDC §12.6).
///
/// Sémantique de stockage : toute réponse <em>produite</em> par l'action (succès
/// ou erreur métier retournée en payload, ex. 4xx) est mémorisée et rejouée à
/// l'identique. En revanche, une exception levée par l'action (erreur serveur,
/// validation bloquante) provoque le rollback complet — y compris l'éventuel
/// enregistrement — et n'est PAS stockée : un rejeu ré-exécute l'opération et
/// reproduit la même erreur de façon déterministe. C'est volontairement simple :
/// pas de distinction 4xx/5xx à stocker, les erreurs fatales ne doivent jamais
/// être rejouées comme si elles avaient réussi.
///
/// Concurrence : le check d'existence et l'insert du record se font DANS la
/// transaction SQL. Deux requêtes simultanées avec la même clé peuvent toutes
/// deux passer le check ; la seconde échoue alors sur l'index unique
/// (UserId, Endpoint, Key) au SaveChanges et son rollback annule aussi son
/// opération métier — elle rejoue ensuite la réponse stockée par la première.
/// </summary>
public sealed class IdempotencyService : IIdempotencyService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly IAppDbContext _db;

    public IdempotencyService(IAppDbContext db) => _db = db;

    public async Task<IdempotentResult> ExecuteAsync(
        string endpoint,
        string key,
        Guid userId,
        Func<CancellationToken, Task<IdempotentPayload>> action,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 128)
        {
            throw LomeLifeException.Validation("Header Idempotency-Key requis (1-128 caractères).",
                new FieldError("Idempotency-Key", "required"));
        }

        // Transaction AVANT le check : le record et l'opération métier commitent
        // ensemble, et le check voit les enregistrements déjà commités.
        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var existing = await FindRecordAsync(endpoint, key, userId, cancellationToken);
        if (existing is not null)
        {
            await tx.CommitAsync(cancellationToken);
            return new IdempotentResult(existing.StatusCode, existing.ResponseJson);
        }

        IdempotentPayload payload;
        try
        {
            payload = await action(cancellationToken);
        }
        catch
        {
            // Exception métier/serveur : rollback total, rien n'est mémorisé.
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }

        var success = payload.StatusCode < 400;
        var envelope = new ApiResponse<object?>(success, payload.Data, payload.Error);
        var json = JsonSerializer.Serialize(envelope, JsonOptions);

        _db.IdempotencyRecords.Add(new IdempotencyRecord
        {
            Key = key,
            UserId = userId,
            Endpoint = endpoint,
            StatusCode = payload.StatusCode,
            ResponseJson = json
        });

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Course perdue sur l'index unique (UserId, Endpoint, Key) : une requête
            // concurrente a commité la même clé. Son rollback emporte NOTRE opération
            // métier ; on rejoue sa réponse au lieu d'échouer.
            await tx.RollbackAsync(CancellationToken.None);

            var stored = await FindRecordAsync(endpoint, key, userId, CancellationToken.None);
            if (stored is not null)
            {
                return new IdempotentResult(stored.StatusCode, stored.ResponseJson);
            }
            throw; // contrainte violée sans rapport avec l'idempotence → erreur réelle
        }

        return new IdempotentResult(payload.StatusCode, json);
    }

    private Task<IdempotencyRecord?> FindRecordAsync(
        string endpoint, string key, Guid userId, CancellationToken ct)
        => _db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Endpoint == endpoint && r.Key == key, ct);
}
