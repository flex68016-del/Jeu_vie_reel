using System.Threading.Tasks;
using UnityEngine;
using LomeLife.Networking;

namespace LomeLife.Economy
{
    /// <summary>
    /// Affichage du solde FCFA et ecoute du wallet. AUCUNE logique financiere ici :
    /// le serveur est autoritaire sur soldes, paiements et transactions (CDC §7, §12.6).
    /// Ce manager ne fait que lire /api/wallet et formater la projection serveur.
    /// </summary>
    public class MoneyManager : MonoBehaviour
    {
        [SerializeField] private ApiClient _apiClient;

        /// <summary>Solde affiche en FCFA (projection serveur, jamais modifie localement).</summary>
        public long BalanceFcfa { get; private set; }
        public string Currency { get; private set; } = "FCFA";

        public event System.Action<long> BalanceChanged;

        /// <summary>Recharge le solde depuis le backend. A appeler apres login et sur evenement wallet.</summary>
        public async Task<bool> RefreshBalanceAsync()
        {
            if (_apiClient == null)
            {
                Debug.LogWarning("[MoneyManager] ApiClient non assigne.");
                return false;
            }

            var result = await _apiClient.GetWalletAsync();
            if (!result.Success || result.Data == null)
            {
                Debug.LogWarning($"[MoneyManager] GetWallet echec : {result.Error}");
                return false;
            }

            ApplyServerBalance(result.Data.balanceFcfa, result.Data.currency);
            return true;
        }

        /// <summary>Applique la projection serveur — seule voie de modification du solde affiche.</summary>
        public void ApplyServerBalance(long balanceFcfa, string currency)
        {
            BalanceFcfa = balanceFcfa;
            if (!string.IsNullOrEmpty(currency))
            {
                Currency = currency;
            }
            BalanceChanged?.Invoke(BalanceFcfa);
        }

        /// <summary>Formatage FCFA pour l'affichage : "1 250 000 FCFA" (separateur = espace simple,
        /// independant de la culture de la machine pour un affichage stable).</summary>
        public static string FormatFCFA(long amountFcfa)
        {
            string digits = System.Math.Abs(amountFcfa).ToString("D0");
            var sb = new System.Text.StringBuilder(digits.Length + 16);
            if (amountFcfa < 0)
            {
                sb.Append('-');
            }
            for (int i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (digits.Length - i) % 3 == 0)
                {
                    sb.Append(' ');
                }
                sb.Append(digits[i]);
            }
            sb.Append(" FCFA");
            return sb.ToString();
        }
    }
}
