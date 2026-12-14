namespace LomeLife.Domain.Entities;

/// <summary>
/// Portefeuille virtuel (FCFA sans valeur réelle — CDC §7.1, §18.3).
/// Le solde est une projection contrôlée par le serveur, mise à jour
/// dans la même transaction atomique que les LedgerEntries.
/// </summary>
public class Wallet
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    /// <summary>Solde courant en FCFA virtuel (entier, jamais de décimales).</summary>
    public long Balance { get; set; }

    /// <summary>Jeton de concurrence optimiste (contrôle de course).</summary>
    public int Version { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
