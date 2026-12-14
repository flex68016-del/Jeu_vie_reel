namespace LomeLife.Domain.Entities;

/// <summary>
/// Transaction financière : intention d'opération journalisée.
/// Kinds : PAYMENT (virement direct), RESERVATION (blocage escrow),
/// SETTLEMENT (libération escrow → prestataire), REFUND (remboursement client).
/// </summary>
public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Clé d'idempotence client (unique par utilisateur + endpoint).</summary>
    public string? IdempotencyKey { get; set; }

    /// <summary>DEBIT / CREDIT logical — ici on journalise le mouvement principal.</summary>
    public string Kind { get; set; } = "PAYMENT";

    public long Amount { get; set; }

    public Guid? FromUserId { get; set; }
    public Guid? ToUserId { get; set; }

    public Guid? RequestId { get; set; }
    public string? Reason { get; set; }

    /// <summary>PENDING / COMPLETED / FAILED.</summary>
    public string Status { get; set; } = "COMPLETED";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
