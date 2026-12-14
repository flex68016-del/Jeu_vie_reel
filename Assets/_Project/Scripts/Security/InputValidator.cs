using System.Text;
using System.Text.RegularExpressions;

namespace LomeLife.Security
{
    /// <summary>
    /// Validation cote client des saisies utilisateur (pseudonyme, longueurs).
    /// Le serveur revalide systematiquement — ce code ne fait que fail-fast cote client.
    /// Volontairement sans dependance UnityEngine pour rester testable en EditMode.
    /// </summary>
    public static class InputValidator
    {
        public const int PseudoMinLength = 3;
        public const int PseudoMaxLength = 16;
        public const int PasswordMinLength = 8;
        public const int PasswordMaxLength = 72;

        /// <summary>Caracteres autorises dans un pseudonyme : lettres (accents inclus), chiffres, _ et -.</summary>
        private static readonly Regex PseudoPattern = new Regex(
            @"^[\p{L}\p{Nd}_\-]+$", RegexOptions.Compiled);

        /// <summary>Valide un pseudonyme selon les regles du CDC (choix du pseudonyme, §2.1).</summary>
        public static bool IsValidPseudonym(string pseudo)
        {
            if (string.IsNullOrWhiteSpace(pseudo))
            {
                return false;
            }
            if (pseudo.Length < PseudoMinLength || pseudo.Length > PseudoMaxLength)
            {
                return false;
            }
            if (pseudo != pseudo.Trim())
            {
                return false; // pas d'espaces en debut/fin
            }
            return PseudoPattern.IsMatch(pseudo);
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 254)
            {
                return false;
            }
            // Validation volontairement simple : le serveur reste l'autorite.
            int at = email.IndexOf('@');
            return at > 0 && at < email.Length - 1 && email.IndexOf('.', at) > at + 1;
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password)
                && password.Length >= PasswordMinLength
                && password.Length <= PasswordMaxLength;
        }

        /// <summary>Message d'erreur utilisateur pour un pseudonyme invalide, sinon null.</summary>
        public static string GetPseudonymError(string pseudo)
        {
            if (string.IsNullOrWhiteSpace(pseudo))
            {
                return "Le pseudonyme est requis.";
            }
            if (pseudo.Length < PseudoMinLength || pseudo.Length > PseudoMaxLength)
            {
                return $"Le pseudonyme doit faire entre {PseudoMinLength} et {PseudoMaxLength} caracteres.";
            }
            if (pseudo != pseudo.Trim() || !PseudoPattern.IsMatch(pseudo))
            {
                return "Le pseudonyme ne peut contenir que des lettres, chiffres, '_' et '-'.";
            }
            return null;
        }

        /// <summary>Tronque une saisie libre a une longueur max (usage futur, ex. signalement).</summary>
        public static string Truncate(string input, int maxLength)
        {
            if (string.IsNullOrEmpty(input) || input.Length <= maxLength)
            {
                return input;
            }
            var sb = new StringBuilder(maxLength);
            sb.Append(input, 0, maxLength);
            return sb.ToString();
        }
    }
}
