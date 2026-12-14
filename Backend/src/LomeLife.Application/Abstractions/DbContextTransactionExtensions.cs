using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LomeLife.Application.Abstractions;

/// <summary>Helpers de transaction SQL pour la couche Application.</summary>
public static class DbContextTransactionExtensions
{
    /// <summary>
    /// Démarre une transaction SQL uniquement si aucune n'est déjà active sur ce
    /// contexte. Quand l'appel arrive via IIdempotencyService, la transaction est
    /// déjà ouverte par l'orchestrateur : on ne l'imbrique pas (EF Core ne supporte
    /// pas BeginTransaction imbriqué). L'appelant doit CommitAsync() le résultat
    /// non nul et le dispose (await using) — un résultat null signifie « déjà dans
    /// une transaction gérée ailleurs ».
    /// </summary>
    public static async Task<IDbContextTransaction?> BeginTransactionIfNeededAsync(
        this IAppDbContext db, CancellationToken cancellationToken = default)
        => db.Database.CurrentTransaction is null
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;
}
