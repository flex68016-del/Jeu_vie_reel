namespace LomeLife.Domain;

/// <summary>États d'une demande de prestation (CDC §6.1).</summary>
public enum RequestState
{
    /// <summary>PUBLIÉE — le client décrit le service.</summary>
    PUBLISHED,

    /// <summary>DIFFUSÉE — alertée aux prestataires éligibles.</summary>
    DIFFUSED,

    /// <summary>NÉGOCIÉE — acceptation ou contre-offre en cours de confirmation client.</summary>
    NEGOTIATING,

    /// <summary>RÉSERVÉE — le client a confirmé, montant bloqué (escrow).</summary>
    RESERVED,

    /// <summary>EN COURS — la prestation a démarré.</summary>
    IN_PROGRESS,

    /// <summary>TERMINÉE — prestation achevée, en attente de règlement.</summary>
    COMPLETED,

    /// <summary>PAYÉE — règlement exécuté par le serveur.</summary>
    PAID,

    /// <summary>NOTÉE — évaluation enregistrée.</summary>
    RATED,

    /// <summary>ANNULÉE — sortie de cycle avec remboursement éventuel.</summary>
    CANCELLED,

    /// <summary>LITIGE — contestation en cours d'arbitrage.</summary>
    DISPUTED
}

/// <summary>Types de service reconnus par le système universel de demandes (CDC §6).</summary>
public static class ServiceTypes
{
    /// <summary>Course / livraison en moto-taxi (zémidjan).</summary>
    public const string Transport = "transport";

    /// <summary>Mission ou prestation intellectuelle (développement, etc.).</summary>
    public const string Mission = "mission";

    /// <summary>Réparation / intervention technique.</summary>
    public const string Repair = "repair";

    /// <summary>Prestation divers.</summary>
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        Transport, Mission, Repair, Other
    };
}
