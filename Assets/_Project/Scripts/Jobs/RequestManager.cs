using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using LomeLife.Networking;

namespace LomeLife.Jobs
{
    /// <summary>
    /// Requests cote client (vertical slice) : affiche les demandes recues et soumet
    /// les intentions publish / accept / counter-offer / complete via ApiClient (CDC §12.11).
    /// L'etat affiche est une projection du serveur — le client ne decide jamais seul.
    /// </summary>
    public class RequestManager : MonoBehaviour
    {
        /// <summary>Etat d'une demande tel que le serveur le renvoie (miroir local pour l'UI).</summary>
        public enum RequestStatus
        {
            Published,
            Accepted,
            InProgress,
            Completed,
            Cancelled
        }

        [SerializeField] private ApiClient _apiClient;

        private readonly List<ApiClient.ServiceRequestDto> _requests = new List<ApiClient.ServiceRequestDto>();

        public IReadOnlyList<ApiClient.ServiceRequestDto> Requests => _requests;
        public event Action RequestsChanged;

        /// <summary>Charge la liste des demandes depuis le backend.</summary>
        public async Task<bool> RefreshRequestsAsync()
        {
            if (_apiClient == null)
            {
                Debug.LogWarning("[RequestManager] ApiClient non assigne.");
                return false;
            }

            var result = await _apiClient.GetRequestsAsync();
            if (!result.Success || result.Data == null)
            {
                Debug.LogWarning($"[RequestManager] GetRequests echec : {result.Error}");
                return false;
            }

            _requests.Clear();
            if (result.Data.requests != null)
            {
                _requests.AddRange(result.Data.requests);
            }
            RequestsChanged?.Invoke();
            return true;
        }

        /// <summary>Publie une nouvelle demande de prestation (intention envoyee au serveur).</summary>
        public async Task<bool> PublishAsync(string type, string origin, string destination, long amountFcfa)
        {
            var result = await _apiClient.CreateRequestAsync(new ApiClient.CreateRequestPayload
            {
                type = type,
                origin = origin,
                destination = destination,
                amountFcfa = amountFcfa
            });

            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Publish echec : {result.Error}");
                return false;
            }

            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Accepte une demande recue (role client de la course).</summary>
        public async Task<bool> AcceptAsync(string requestId)
        {
            var result = await _apiClient.AcceptRequestAsync(requestId);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Accept echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Contre-offre sur une demande (negociation tarifaire).</summary>
        public async Task<bool> CounterOfferAsync(string requestId, long amountFcfa)
        {
            var result = await _apiClient.CounterOfferAsync(requestId, amountFcfa);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] CounterOffer echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Marque une prestation comme terminee — le paiement reste execute par le serveur.</summary>
        public async Task<bool> CompleteAsync(string requestId)
        {
            var result = await _apiClient.CompleteRequestAsync(requestId);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Complete echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Traduit le statut serveur en RequestStatus local pour l'UI.</summary>
        public static RequestStatus ParseStatus(string serverStatus)
        {
            switch ((serverStatus ?? string.Empty).ToLowerInvariant())
            {
                case "accepted": return RequestStatus.Accepted;
                case "in_progress": return RequestStatus.InProgress;
                case "completed": return RequestStatus.Completed;
                case "cancelled": return RequestStatus.Cancelled;
                default: return RequestStatus.Published;
            }
        }
    }
}
