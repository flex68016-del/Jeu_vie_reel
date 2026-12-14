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

        var existing = await _db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Endpoint == endpoint && r.Key == key, cancellationToken);

        if (existing is not null)
        {
            return new IdempotentResult(existing.StatusCode, existing.ResponseJson);
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var payload = await action(cancellationToken);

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

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return new IdempotentResult(payload.StatusCode, json);
    }
}
