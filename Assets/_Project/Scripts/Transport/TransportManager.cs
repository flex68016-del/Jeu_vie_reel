using System;
using System.Collections.Generic;
using UnityEngine;

namespace LomeLife.Transport
{
    /// <summary>
    /// Course de zemidjan (vertical slice, CDC §9.1) : machine a etats locale pilotee par
    /// les intentions serveur (acceptation de la Request via RequestManager).
    /// Les positions et la validation finale restent autoritaires cote serveur —
    /// ce composant deplace le vehicule en local pour la presentation.
    /// </summary>
    public class TransportManager : MonoBehaviour
    {
        public enum RideState
        {
            Idle,
            WaitingForClient,      // conducteur en route vers le point de prise en charge
            PassengerAboard,       // client pris en charge, trajet vers destination
            Arrived,               // arrivee confirmee — complete via RequestManager.CompleteAsync
            Cancelled
        }

        [Header("Deplacement local (presentation)")]
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _waypointReachDistance = 1.5f;

        public RideState State { get; private set; } = RideState.Idle;
        public string CurrentRequestId { get; private set; }
        public string DestinationLabel { get; private set; }

        /// <summary>Points de passage du trajet courant (positions monde, rempli par la scene/PnJ).</summary>
        private readonly List<Vector3> _waypoints = new List<Vector3>();
        private int _waypointIndex;

        public event Action<RideState> StateChanged;

        /// <summary>Demarre une course : etat WaitingForClient avec les points de passage fournis.</summary>
        public void StartRide(string requestId, string destinationLabel, IReadOnlyList<Vector3> waypoints)
        {
            if (string.IsNullOrEmpty(requestId))
            {
                Debug.LogWarning("[TransportManager] StartRide sans requestId.");
                return;
            }

            CurrentRequestId = requestId;
            DestinationLabel = destinationLabel;
            _waypoints.Clear();
            if (waypoints != null)
            {
                _waypoints.AddRange(waypoints);
            }
            _waypointIndex = 0;
            SetState(RideState.WaitingForClient);
        }

        /// <summary>Le client est monte : passage en trajet vers la destination.</summary>
        public void BoardPassenger()
        {
            if (State == RideState.WaitingForClient)
            {
                // La suite du trajet = waypoints restants (ou liste vide = arrive immediatement).
                SetState(RideState.PassengerAboard);
            }
        }

        /// <summary>Confirme l'arrivee — la completion financière reste une intention serveur.</summary>
        public void ConfirmArrival()
        {
            if (State == RideState.PassengerAboard)
            {
                SetState(RideState.Arrived);
            }
        }

        public void CancelRide()
        {
            SetState(RideState.Cancelled);
        }

        public void Reset()
        {
            CurrentRequestId = null;
            DestinationLabel = null;
            _waypoints.Clear();
            _waypointIndex = 0;
            SetState(RideState.Idle);
        }

        private void Update()
        {
            if ((State != RideState.WaitingForClient && State != RideState.PassengerAboard) ||
                _waypoints.Count == 0)
            {
                return;
            }

            Vector3 target = _waypoints[_waypointIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude <= _waypointReachDistance)
            {
                _waypointIndex++;
                if (_waypointIndex >= _waypoints.Count)
                {
                    // Fin des points de passage : en attente d'une action (montée client / arrivée).
                    return;
                }
                target = _waypoints[_waypointIndex];
                toTarget = target - transform.position;
                toTarget.y = 0f;
            }

            Vector3 direction = toTarget.normalized;
            transform.position += direction * _moveSpeed * Time.deltaTime;
            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction), 8f * Time.deltaTime);
            }
        }

        private void SetState(RideState newState)
        {
            State = newState;
            StateChanged?.Invoke(newState);
        }
    }
}
