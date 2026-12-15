using System;
using Unity.Netcode;
using UnityEngine;

namespace LomeLife.Networking
{
    /// <summary>
    /// Wrapper fin autour de Unity.Netcode (NGO). Gère connexion, session et evenements reseau.
    /// Regle CDC §12.6 : ce composant ne manipule JAMAIS soldes, contrats ou inventaires —
    /// il transporte uniquement des intentions d'action validees par le serveur.
    ///
    /// NOTE DECISION RESEAU : Photon Fusion vs NGO est a trancher par essai comparatif (CDC §12.3).
    /// Ce wrapper isole l'API reseau pour faciliter une eventuelle migration.
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        [SerializeField] private Unity.Netcode.NetworkManager _netcode;

        public bool IsHost => _netcode != null && _netcode.IsHost;
        public bool IsServer => _netcode != null && _netcode.IsServer;
        public bool IsClient => _netcode != null && _netcode.IsClient;
        public bool IsListening => _netcode != null && _netcode.IsListening;
        public ulong LocalClientId => _netcode != null ? _netcode.LocalClientId : 0UL;

        public event Action<ulong> ClientConnectedEvent;
        public event Action<ulong> ClientDisconnectedEvent;
        public event Action SessionStartedEvent;
        public event Action SessionStoppedEvent;

        private void OnEnable()
        {
            if (_netcode == null)
            {
                _netcode = GetComponent<Unity.Netcode.NetworkManager>();
            }

            if (_netcode == null)
            {
                Debug.LogError("[NetworkManager] Aucun Unity.Netcode.NetworkManager reference ou present.");
                return;
            }

            _netcode.OnClientConnectedCallback += OnClientConnected;
            _netcode.OnClientDisconnectCallback += OnClientDisconnected;
            _netcode.OnServerStarted += OnServerStarted;
            _netcode.OnServerStopped += OnServerStopped;
        }

        private void OnDisable()
        {
            if (_netcode == null)
            {
                return;
            }

            _netcode.OnClientConnectedCallback -= OnClientConnected;
            _netcode.OnClientDisconnectCallback -= OnClientDisconnected;
            _netcode.OnServerStarted -= OnServerStarted;
            _netcode.OnServerStopped -= OnServerStopped;
        }

        /// <summary>Demarre une session hebergee (serveur + client local). Prototype vertical slice.</summary>
        public void StartHostSession()
        {
            if (_netcode != null && !_netcode.IsListening)
            {
                _netcode.StartHost();
            }
        }

        /// <summary>Rejoint une session existante via l'adresse configuree sur le NetworkManager NGO.</summary>
        public void JoinAsClient()
        {
            if (_netcode != null && !_netcode.IsListening)
            {
                _netcode.StartClient();
            }
        }

        public void Shutdown()
        {
            if (_netcode != null && _netcode.IsListening)
            {
                _netcode.Shutdown();
            }
        }

        private void OnClientConnected(ulong clientId)
        {
            ClientConnectedEvent?.Invoke(clientId);
        }

        private void OnClientDisconnected(ulong clientId)
        {
            ClientDisconnectedEvent?.Invoke(clientId);
        }

        private void OnServerStarted()
        {
            SessionStartedEvent?.Invoke();
        }

        private void OnServerStopped(bool serverInitiatedShutdown)
        {
            SessionStoppedEvent?.Invoke();
        }
    }
}
