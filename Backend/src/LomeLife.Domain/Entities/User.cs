namespace LomeLife.Domain.Entities;

/// <summary>Compte utilisateur (identité de connexion).</summary>
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Email de connexion, unique (insensible à la casse).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Pseudonyme public unique (charset [A-Za-z0-9_], 3-20 caractères).</summary>
    public string Pseudo { get; set; } = string.Empty;

    /// <summary>Hash PBKDF2 du mot de passe — jamais le mot de passe en clair.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Rôle RBAC : "Player" ou "Admin".</summary>
    public string Role { get; set; } = "Player";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
