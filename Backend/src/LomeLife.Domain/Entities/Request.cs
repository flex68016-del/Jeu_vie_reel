namespace LomeLife.Domain.Entities;

/// <summary>
/// Demande universelle de prestation (CDC §6) — cœur du jeu.
/// Sert à la fois aux courses de zémidjan et aux missions.
/// </summary>
public class Request
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Personnage client à l'origine de la demande.</summary>
    public Guid ClientCharacterId { get; set; }

    /// <summary>Personnage prestataire ayant accepté / contre-offert (null tant que personne).</summary>
    public Guid? ProviderCharacterId { get; set; }

    /// <summary>Type de service (ServiceTypes).</summary>
    public string ServiceType { get; set; } = ServiceTypes.Other;

    public string? PickupLabel { get; set; }
    public string? DestinationLabel { get; set; }
    public string? Description { get; set; }

    /// <summary>Montant proposé par le client, en FCFA virtuel entier.</summary>
    public long ProposedAmount { get; set; }

    /// <summary>Montant convenu figé à la confirmation (réservation escrow).</summary>
    public long? AgreedAmount { get; set; }

    /// <summary>Contre-offre éventuelle du prestataire (montant).</summary>
    public long? CounterAmount { get; set; }
    public string? CounterMessage { get; set; }

    public RequestState State { get; set; } = RequestState.PUBLISHED;

    /// <summary>Marqué par le service PNJ de secours (CDC §6.2) — jamais si un joueur a accepté.</summary>
    public bool IsPnjEligible { get; set; }

    public int? ClientScore { get; set; }
    public int? ProviderScore { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DiffusedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
}
