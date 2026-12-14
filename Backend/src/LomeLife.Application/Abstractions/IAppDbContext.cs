using LomeLife.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace LomeLife.Application.Abstractions;

/// <summary>
/// Abstraction de la base de données pour la couche Application.
/// Implémentée par AppDbContext (Infrastructure) — permet les tests
/// avec un provider en mémoire sans dépendre de PostgreSQL.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Character> Characters { get; }
    DbSet<CharacterJob> CharacterJobs { get; }
    DbSet<Request> Requests { get; }
    DbSet<Wallet> Wallets { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<LedgerEntry> LedgerEntries { get; }
    DbSet<IdempotencyRecord> IdempotencyRecords { get; }
    DbSet<Report> Reports { get; }

    /// <summary>Facade EF pour les transactions SQL explicites (atomicité financière).</summary>
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
