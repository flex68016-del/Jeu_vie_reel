namespace LomeLife.Domain.Entities;

/// <summary>Personnage de jeu rattaché à un compte (prototype : 1 user = 1 personnage).</summary>
public class Character
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Métier actif (clé du catalogue). Un seul à la fois (CDC §5.4).</summary>
    public string? ActiveJobKey { get; set; }

    /// <summary>Niveau ludique global (débutant → entrepreneur). Non contractuel.</summary>
    public int Level { get; set; } = 1;

    // Apparence (cache non autoritaire côté client ; ici version serveur minimale).
    public int? SkinTone { get; set; }
    public string? Outfit { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
