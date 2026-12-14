using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LomeLife.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LomeLife.Api.Security;

/// <summary>
/// Émission des jetons JWT. La clé vient de la configuration
/// (Jwt:Key ou variable d'environnement JWT_KEY) — jamais en dur.
/// </summary>
public sealed class TokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public string Issue(User user, Character? character)
    {
        var key = ResolveKey();
        var issuer = _config["Jwt:Issuer"] ?? "lome-life";
        var audience = _config["Jwt:Audience"] ?? "lome-life-client";
        var minutes = _config.GetValue("Jwt:ExpirationMinutes", 60);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Pseudo),
            new(ClaimTypes.Role, user.Role)
        };
        if (character is not null)
        {
            claims.Add(new Claim("character_id", character.Id.ToString()));
        }

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>Lit la clé JWT (config ou env JWT_KEY). Échoue explicitement si absente.</summary>
    public static string ResolveKey(IConfiguration config)
    {
        var key = config["Jwt:Key"]
            ?? Environment.GetEnvironmentVariable("JWT_KEY");

        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
        {
            throw new InvalidOperationException(
                "Clé JWT manquante ou trop courte (>= 32 caractères). " +
                "Définir Jwt:Key ou la variable d'environnement JWT_KEY.");
        }
        return key;
    }

    private string ResolveKey() => ResolveKey(_config);
}
