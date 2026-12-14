using System.Text.RegularExpressions;
using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Application.Security;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LomeLife.Application.Services;

/// <summary>Options d'authentification injectées depuis la configuration (pas de secret ici).</summary>
public sealed record AuthOptions(IReadOnlySet<string> AdminEmails);

public interface IAuthService
{
    Task<(User User, Character Character)> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default);
    Task<User> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
    Task<Character?> GetCharacterAsync(Guid userId, CancellationToken ct = default);
}

public sealed partial class AuthService : IAuthService
{
    private static readonly Regex PseudoRegex = PseudoPattern();
    private static readonly Regex EmailRegex = EmailPattern();

    private readonly IAppDbContext _db;
    private readonly AuthOptions _options;
    private readonly ILogger<AuthService>? _logger;

    public AuthService(IAppDbContext db, AuthOptions options, ILogger<AuthService>? logger = null)
    {
        _db = db;
        _options = options;
        _logger = logger;
    }

    public async Task<(User User, Character Character)> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default)
    {
        var errors = new List<FieldError>();

        if (string.IsNullOrWhiteSpace(dto.Pseudo) || !PseudoRegex.IsMatch(dto.Pseudo))
        {
            errors.Add(new FieldError("pseudo", "must_match_[A-Za-z0-9_]{3,20}"));
        }

        if (string.IsNullOrWhiteSpace(dto.Email) || dto.Email.Length > 254 || !EmailRegex.IsMatch(dto.Email))
        {
            errors.Add(new FieldError("email", "invalid_email"));
        }

        if (string.IsNullOrEmpty(dto.Password) || dto.Password.Length < 8 || dto.Password.Length > 128)
        {
            errors.Add(new FieldError("password", "length_must_be_8_128"));
        }

        if (!dto.AcceptedRules)
        {
            errors.Add(new FieldError("acceptedRules", "must_be_true"));
        }

        if (errors.Count > 0)
        {
            throw LomeLifeException.Validation("Données d'inscription invalides.", errors.ToArray());
        }

        var email = dto.Email.Trim().ToLowerInvariant();
        var pseudo = dto.Pseudo.Trim();

        var emailTaken = await _db.Users.AnyAsync(u => u.Email == email, ct);
        if (emailTaken)
        {
            throw LomeLifeException.Conflict("EMAIL_TAKEN", "Cet email est déjà utilisé.");
        }

        var pseudoTaken = await _db.Users.AnyAsync(u => u.Pseudo == pseudo, ct);
        if (pseudoTaken)
        {
            throw LomeLifeException.Conflict("PSEUDO_TAKEN", "Ce pseudonyme est déjà utilisé.");
        }

        var isAdmin = _options.AdminEmails.Contains(email);
        var user = new User
        {
            Email = email,
            Pseudo = pseudo,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Role = isAdmin ? "Admin" : "Player"
        };

        var character = new Character
        {
            UserId = user.Id,
            DisplayName = pseudo
        };

        _db.Users.Add(user);
        _db.Characters.Add(character);
        await _db.SaveChangesAsync(ct);

        return (user, character);
    }

    public async Task<User> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
    {
        var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        // Message identique pour email inconnu et mauvais mot de passe (pas d'énumération).
        if (user is null || !PasswordHasher.Verify(dto.Password ?? string.Empty, user.PasswordHash))
        {
            // Jamais le mot de passe dans les logs — email seul (détection brute-force).
            _logger?.LogWarning("Connexion échouée pour l'email {Email}.", email);
            throw LomeLifeException.Unauthorized("Identifiants invalides.");
        }

        return user;
    }

    public Task<Character?> GetCharacterAsync(Guid userId, CancellationToken ct = default)
        => _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct);

    [GeneratedRegex(@"^[A-Za-z0-9_]{3,20}$")]
    private static partial Regex PseudoPattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();
}
