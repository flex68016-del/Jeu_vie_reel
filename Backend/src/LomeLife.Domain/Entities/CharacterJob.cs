namespace LomeLife.Domain.Entities;

/// <summary>Progression d'un personnage sur un métier donné (réputation, missions).</summary>
public class CharacterJob
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CharacterId { get; set; }

    /// <summary>Clé du métier dans le catalogue (ex. "zemidjan", "directeur").</summary>
    public string JobKey { get; set; } = string.Empty;

    /// <summary>Réputation 0-100 sur ce métier.</summary>
    public int Reputation { get; set; }

    public int CompletedMissions { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
