using System.Security.Cryptography;

namespace LomeLife.Application.Security;

/// <summary>
/// Hachage de mot de passe PBKDF2-SHA256 (itérations, sel aléatoire, comparaison à temps constant).
/// Zéro dépendance externe — primitives .NET.
/// Format stocké : "pbkdf2-sha256${iterations}${saltB64}${hashB64}"
/// </summary>
public static class PasswordHasher
{
    // 120 000 itérations PBKDF2-SHA256 (recommandation OWASP minimale).
    // Les itérations sont stockées DANS chaque hash (format pbkdf2-sha256$iter$...),
    // donc Verify() relit les anciens hash à 100 000 sans migration : les nouveaux
    // comptes sont plus forts, les anciens restent vérifiables.
    private const int Iterations = 120_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const string Prefix = "pbkdf2-sha256";

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != Prefix
            || !int.TryParse(parts[1], out var iterations))
        {
            return false;
        }

        byte[] salt, expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
