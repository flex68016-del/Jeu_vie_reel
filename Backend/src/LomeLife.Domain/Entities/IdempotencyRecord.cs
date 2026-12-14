namespace LomeLife.Domain.Entities;

/// <summary>
/// Clé d'idempotence : rejouer la même clé (même utilisateur + endpoint)
/// retourne la réponse stockée sans ré-exécuter l'opération (CDC §12.6, API doc).
/// </summary>
public class IdempotencyRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Valeur du header Idempotency-Key.</summary>
    public string Key { get; set; } = string.Empty;

    public Guid UserId { get; set; }

    /// <summary>Endpoint logique (ex. "POST /api/payments").</summary>
    public string Endpoint { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    /// <summary>Corps de réponse JSON complet (enveloppe) à rejouer.</summary>
    public string ResponseJson { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
