namespace LomeLife.Domain;

/// <summary>
/// Catalogue statique des métiers du prototype et suivants (CDC §5.2/§5.3).
/// Données de configuration — pas de données de joueur ici (AGENTS.md §3).
/// </summary>
public sealed record JobDefinition(
    string Key,
    string Name,
    string Description,
    /// <summary>Type de service que ce métier permet de fournir (ServiceTypes).</summary>
    string ProvidedServiceType);

public static class JobCatalog
{
    public static readonly IReadOnlyList<JobDefinition> All = new[]
    {
        new JobDefinition(
            Key: "zemidjan",
            Name: "Zémidjan",
            Description: "Courses et livraisons en moto-taxi : accepte des demandes de transport, négocie, conduit, livre.",
            ProvidedServiceType: ServiceTypes.Transport),

        new JobDefinition(
            Key: "directeur",
            Name: "Directeur / client professionnel",
            Description: "Publie des demandes et missions, choisit les prestataires, valide les livraisons.",
            ProvidedServiceType: ServiceTypes.Mission)
    };

    public static JobDefinition? Find(string? key)
        => All.FirstOrDefault(j => string.Equals(j.Key, key, StringComparison.OrdinalIgnoreCase));

    /// <summary>Métier requis pour fournir un type de service donné.</summary>
    public static string RequiredJobFor(string serviceType)
        => All.FirstOrDefault(j =>
               string.Equals(j.ProvidedServiceType, serviceType, StringComparison.OrdinalIgnoreCase))
           ?.Key ?? "directeur";
}
