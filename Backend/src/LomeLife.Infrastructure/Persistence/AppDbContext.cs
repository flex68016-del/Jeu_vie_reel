using LomeLife.Application.Abstractions;
using LomeLife.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Infrastructure.Persistence;

/// <summary>Contexte EF Core — implémente l'abstraction Application.</summary>
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<CharacterJob> CharacterJobs => Set<CharacterJob>();
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Pseudo).IsUnique();
            e.Property(u => u.Email).HasMaxLength(254);
            e.Property(u => u.Pseudo).HasMaxLength(20);
            e.Property(u => u.Role).HasMaxLength(32);
        });

        mb.Entity<Character>(e =>
        {
            e.HasIndex(c => c.UserId).IsUnique();
            e.HasIndex(c => c.DisplayName);
            e.Property(c => c.DisplayName).HasMaxLength(24);
            e.Property(c => c.ActiveJobKey).HasMaxLength(64);
            e.Property(c => c.Outfit).HasMaxLength(64);
        });

        mb.Entity<CharacterJob>(e =>
        {
            e.HasIndex(cj => new { cj.CharacterId, cj.JobKey }).IsUnique();
            e.Property(cj => cj.JobKey).HasMaxLength(64);
        });

        mb.Entity<Request>(e =>
        {
            e.Property(r => r.State).HasConversion<string>().HasMaxLength(16);
            e.Property(r => r.ServiceType).HasMaxLength(32);
            e.Property(r => r.PickupLabel).HasMaxLength(120);
            e.Property(r => r.DestinationLabel).HasMaxLength(120);
            e.Property(r => r.Description).HasMaxLength(1000);
            e.Property(r => r.CounterMessage).HasMaxLength(280);
            e.HasIndex(r => r.ClientCharacterId);
            e.HasIndex(r => r.ProviderCharacterId);
            e.HasIndex(r => new { r.State, r.IsPnjEligible });
        });

        mb.Entity<Wallet>(e =>
        {
            e.HasIndex(w => w.UserId).IsUnique();
            e.Property(w => w.Version).IsConcurrencyToken();
        });

        mb.Entity<Transaction>(e =>
        {
            e.Property(t => t.Kind).HasMaxLength(32);
            e.Property(t => t.Status).HasMaxLength(16);
            e.Property(t => t.Reason).HasMaxLength(140);
            e.Property(t => t.IdempotencyKey).HasMaxLength(128);
            e.HasIndex(t => t.IdempotencyKey);
            e.HasIndex(t => new { t.FromUserId, t.CreatedAtUtc });
            e.HasIndex(t => new { t.ToUserId, t.CreatedAtUtc });
        });

        mb.Entity<LedgerEntry>(e =>
        {
            e.Property(l => l.Account).HasMaxLength(80);
            e.Property(l => l.Direction).HasMaxLength(8);
            e.HasIndex(l => l.TransactionId);
        });

        mb.Entity<IdempotencyRecord>(e =>
        {
            e.HasIndex(r => new { r.UserId, r.Endpoint, r.Key }).IsUnique();
            e.Property(r => r.Key).HasMaxLength(128);
            e.Property(r => r.Endpoint).HasMaxLength(80);
        });

        mb.Entity<Report>(e =>
        {
            e.Property(r => r.TargetType).HasMaxLength(16);
            e.Property(r => r.Reason).HasMaxLength(64);
            e.Property(r => r.Details).HasMaxLength(2000);
            e.Property(r => r.Status).HasMaxLength(16);
            e.HasIndex(r => r.ReporterUserId);
        });
    }
}
