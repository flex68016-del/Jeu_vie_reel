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
            Cancelled,
            Disputed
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
            if (result.Data != null)
            {
                _requests.AddRange(result.Data);
            }
            RequestsChanged?.Invoke();
            return true;
        }

        /// <summary>Publie une nouvelle demande de prestation (intention envoyee au serveur).
        /// description est requise par le backend (1-1000 caracteres).</summary>
        public async Task<bool> PublishAsync(string type, string description, string origin, string destination, long amountFcfa)
        {
            var result = await _apiClient.CreateRequestAsync(new ApiClient.CreateRequestPayload
            {
                serviceType = type,
                description = description,
                proposedAmount = amountFcfa,
                pickupLabel = origin,
                destinationLabel = destination
            });

            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Publish echec : {result.Error}");
                return false;
            }

            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Accepte une demande recue. Le backend exige un montant : on propose
        /// la contre-offre en cours si elle existe, sinon le montant propose initial.</summary>
        public async Task<bool> AcceptAsync(string requestId)
        {
            long amount = 0;
            foreach (var r in _requests)
            {
                if (r.id == requestId)
                {
                    amount = r.counterAmount > 0 ? r.counterAmount : r.proposedAmount;
                    break;
                }
            }
            if (amount <= 0)
            {
                Debug.LogWarning($"[RequestManager] Accept impossible : montant inconnu pour {requestId}.");
                return false;
            }

            var result = await _apiClient.AcceptRequestAsync(requestId, amount);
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

        /// <summary>Le client confirme le montant convenu : le serveur bloque l'escrow.</summary>
        public async Task<bool> ConfirmAsync(string requestId)
        {
            var result = await _apiClient.ConfirmRequestAsync(requestId);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Confirm echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Le prestataire demarre la prestation en cours.</summary>
        public async Task<bool> StartAsync(string requestId)
        {
            var result = await _apiClient.StartRequestAsync(requestId);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Start echec : {result.Error}");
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

        /// <summary>Regle la demande : le serveur sort l'escrow vers le prestataire.</summary>
        public async Task<bool> PayAsync(string requestId)
        {
            var result = await _apiClient.PayRequestAsync(requestId);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Pay echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Note la prestation apres paiement (score 1-5).</summary>
        public async Task<bool> RateAsync(string requestId, int score)
        {
            var result = await _apiClient.RateRequestAsync(requestId, score);
            if (!result.Success)
            {
                Debug.LogWarning($"[RequestManager] Rate echec : {result.Error}");
                return false;
            }
            await RefreshRequestsAsync();
            return true;
        }

        /// <summary>Traduit le statut serveur (enum RequestState backend) en RequestStatus local pour l'UI.</summary>
        public static RequestStatus ParseStatus(string serverStatus)
        {
            switch ((serverStatus ?? string.Empty).ToLowerInvariant())
            {
                case "negotiating":
                case "reserved": return RequestStatus.Accepted;
                case "in_progress": return RequestStatus.InProgress;
                case "completed":
                case "paid":
                case "rated": return RequestStatus.Completed;
                case "cancelled": return RequestStatus.Cancelled;
                case "disputed": return RequestStatus.Disputed;
                default: return RequestStatus.Published; // PUBLISHED, DIFFUSED
            }
        }
    }
}
