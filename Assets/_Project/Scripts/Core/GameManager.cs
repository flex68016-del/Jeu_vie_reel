using System;
using UnityEngine;

namespace LomeLife.Core
{
    /// <summary>
    /// Cycle de vie du client : Bootstrap -> InWorld (joueur dans la ville) / InMenu (interfaces).
    /// Ne gère aucune logique metier : le backend reste autoritaire (CDC §12.6).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum ClientState
        {
            Bootstrap,
            InWorld,
            InMenu
        }

        public static GameManager Instance { get; private set; }

        [SerializeField] private ClientState _initialState = ClientState.Bootstrap;

        public ClientState State { get; private set; }
        public event Action<ClientState> StateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            State = _initialState;
        }

        public void SetState(ClientState newState)
        {
            if (State == newState)
            {
                return;
            }

            State = newState;
            StateChanged?.Invoke(newState);
        }
    }
}
