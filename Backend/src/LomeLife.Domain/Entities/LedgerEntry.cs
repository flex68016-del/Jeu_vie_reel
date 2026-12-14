namespace LomeLife.Domain.Entities;

/// <summary>
/// Écriture comptable en partie double — append-only, jamais modifiée (CDC §7.4).
/// Comptes : "user:{userId}" pour les portefeuilles, "escrow:{requestId}" pour les fonds bloqués.
/// </summary>
public class LedgerEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TransactionId { get; set; }

    /// <summary>Compte débité ou crédité.</summary>
    public string Account { get; set; } = string.Empty;

    public long Amount { get; set; }

    /// <summary>DEBIT ou CREDIT.</summary>
    public string Direction { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
