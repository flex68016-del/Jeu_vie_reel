using UnityEngine;

namespace LomeLife.Core
{
    /// <summary>
    /// Point d'entree de la scene Bootstrap : instancie et cable les managers du jeu.
    /// KISS : aucune logique ici, seulement de l'injection de dependances (champs serialises).
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Managers a cabler (glisser-deposer dans l'inspecteur)")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private LomeLife.Networking.NetworkManager _networkManager;
        [SerializeField] private LomeLife.Networking.ApiClient _apiClient;
        [SerializeField] private LomeLife.Player.PlayerController _playerController;
        [SerializeField] private LomeLife.Camera.CameraController _cameraController;
        [SerializeField] private LomeLife.Jobs.JobManager _jobManager;
        [SerializeField] private LomeLife.Jobs.RequestManager _requestManager;
        [SerializeField] private LomeLife.Economy.MoneyManager _moneyManager;
        [SerializeField] private LomeLife.Transport.TransportManager _transportManager;
        [SerializeField] private LomeLife.World.TimeManager _timeManager;
        [SerializeField] private LomeLife.World.WeatherManager _weatherManager;
        [SerializeField] private LomeLife.UI.VirtualPhone _virtualPhone;

        private void Awake()
        {
            ValidateWiring();
            EnterWorld();
        }

        private void ValidateWiring()
        {
            // Vérifie au premier lancement que la scène Bootstrap est correctement câblée.
            if (_gameManager == null)
            {
                Debug.LogError("[GameBootstrap] GameManager non assigné dans la scène Bootstrap.");
            }
        }

        private void EnterWorld()
        {
            // Vertical slice : après le bootstrap, le joueur entre directement dans le monde.
            // TODO(cdc): ajouter le flux compte/personnage (CDC §2.1) avant InWorld.
            if (_gameManager != null)
            {
                _gameManager.SetState(GameManager.ClientState.InWorld);
            }
        }
    }
}
