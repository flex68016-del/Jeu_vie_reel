using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace LomeLife.Networking
{
    /// <summary>
    /// Client HTTP vers le backend metier (ASP.NET Core). Couvre les endpoints du CDC §12.11 :
    /// auth, characters, jobs, requests, wallet, transport/rides.
    ///
    /// Contrat backend (aligné sur Backend/src/LomeLife.Application/Contracts/Dtos.cs) :
    /// - Toutes les reponses sont enveloppees : { "success": bool, "data": {...}, "error": {...} }.
    /// - Les champs JSON sont en camelCase (System.Text.Json Web defaults).
    /// - JsonUtility ne supporte ni les types generiques ni Nullable&lt;T&gt; : les ids
    ///   (Guid) et dates (DateTime) sont donc des string, et les champs nullable backend
    ///   utilisent des sentinelles (0 pour les montants/notes, "" pour les references).
    ///
    /// Regles :
    /// - Toutes les operations a effet de bord (POST/PATCH) envoient un header Idempotency-Key
    ///   unique par operation (CDC §12.6, AGENTS §2).
    /// - Le client n'envoie que des intentions ; soldes et contrats restent autoritaires cote serveur.
    /// - Les erreurs HTTP sont converties en ApiResult<T> sans fuite de donnees sensibles.
    /// </summary>
    public class ApiClient : MonoBehaviour
    {
        [Header("Backend")]
        [SerializeField] private string _baseUrl = "http://localhost:5000";
        [SerializeField] private float _requestTimeoutSeconds = 10f;

        /// <summary>Token de session recu au login ; joint en Authorization: Bearer.</summary>
        public string AuthToken { get; private set; }

        // ------------------------------------------------------------------ DTOs (frontiere API)
        // Noms de champs = cles JSON exactes du backend (camelCase).

        [Serializable]
        public class RegisterRequest
        {
            public string pseudo;
            public string email;
            public string password;
            public bool acceptedRules; // backend exige acceptedRules=true
        }

        [Serializable]
        public class LoginRequest
        {
            public string email;
            public string password;
        }

        /// <summary>AuthResponseDto backend : userId/sessionToken/characterId (Guid -> string).</summary>
        [Serializable]
        public class AuthResponse
        {
            public string userId;
            public string sessionToken;
            public string characterId; // "" si null cote backend
        }

        /// <summary>WalletResponseDto backend.</summary>
        [Serializable]
        public class WalletResponse
        {
            public long balance;
            public string currency;
            public string updatedAtUtc;
        }

        /// <summary>
        /// RequestResponseDto backend. Sentinelles : agreedAmount/counterAmount = 0 si absents
        /// (montants &gt; 0 par metier), clientScore/providerScore = 0 si absents (notes 1-5),
        /// providerCharacterId = "" si absent, dates ISO-8601 en string ("" si absentes).
        /// </summary>
        [Serializable]
        public class ServiceRequestDto
        {
            public string id;
            public string state;          // PUBLISHED, DIFFUSED, NEGOTIATING, RESERVED, IN_PROGRESS, COMPLETED, PAID, RATED, CANCELLED, DISPUTED
            public string serviceType;    // transport, mission, repair, other
            public string pickupLabel;
            public string destinationLabel;
            public string description;
            public long proposedAmount;
            public long agreedAmount;     // 0 = pas encore convenu
            public long counterAmount;    // 0 = pas de contre-offre
            public string counterMessage;
            public string clientCharacterId;
            public string providerCharacterId; // "" = non assigne
            public bool isPnjEligible;
            public int clientScore;       // 0 = pas note
            public int providerScore;     // 0 = pas note
            public string createdAtUtc;
            public string updatedAtUtc;
            public string diffusedAtUtc;
            public string completedAtUtc;
            public string paidAtUtc;
        }

        /// <summary>CreateRequestDto backend (champs optionnels zoneId/deadline omis).</summary>
        [Serializable]
        public class CreateRequestPayload
        {
            public string serviceType;
            public string description;
            public long proposedAmount;
            public string pickupLabel;
            public string destinationLabel;
        }

        /// <summary>AcceptRequestDto backend.</summary>
        [Serializable]
        public class AcceptRequestPayload
        {
            public long amount;
        }

        /// <summary>CounterOfferDto backend.</summary>
        [Serializable]
        public class CounterOfferPayload
        {
            public long amount;
            public string message;
        }

        /// <summary>RideLocationDto backend.</summary>
        [Serializable]
        public class RideLocationPayload
        {
            public string zoneId;
            public string label;
        }

        /// <summary>CreateRideDto backend (POST /api/transport/rides).</summary>
        [Serializable]
        public class CreateRidePayload
        {
            public RideLocationPayload pickup;
            public RideLocationPayload destination;
            public string serviceType;
            public int passengers;
            public long proposedAmount;
        }

        /// <summary>RideResponseDto backend.</summary>
        [Serializable]
        public class RideResponse
        {
            public string rideId;
            public string state;
        }

        /// <summary>PaymentResponseDto backend.</summary>
        [Serializable]
        public class PaymentResponse
        {
            public string transactionId;
            public int ledgerEntries;
            public long newBalance;
        }

        /// <summary>PaymentRequestDto backend : reglement d'une demande via requestId.</summary>
        [Serializable]
        public class PaymentRequestPayload
        {
            public string requestId;
        }

        /// <summary>RateRequestDto backend (score 1-5).</summary>
        [Serializable]
        public class RateRequestPayload
        {
            public int score;
        }

        /// <summary>ApiError backend : { code, message, details? }.</summary>
        [Serializable]
        public class ApiErrorBody
        {
            public string code;
            public string message;
        }

        // ------------------------------------------------------------------ Enveloppe {success,data,error}
        // JsonUtility ne supporte pas les types generiques : une enveloppe concrete
        // par forme de `data` (obligatoire — pas de JsonUtility.FromJson<ApiEnvelope<T>>).

        public interface IApiEnvelope<TData>
        {
            bool Success { get; }
            TData Data { get; }
            string ErrorMessage { get; }
        }

        [Serializable]
        public class AuthEnvelope : IApiEnvelope<AuthResponse>
        {
            public bool success;
            public AuthResponse data;
            public ApiErrorBody error;
            public bool Success => success;
            public AuthResponse Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        [Serializable]
        public class WalletEnvelope : IApiEnvelope<WalletResponse>
        {
            public bool success;
            public WalletResponse data;
            public ApiErrorBody error;
            public bool Success => success;
            public WalletResponse Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        [Serializable]
        public class RequestEnvelope : IApiEnvelope<ServiceRequestDto>
        {
            public bool success;
            public ServiceRequestDto data;
            public ApiErrorBody error;
            public bool Success => success;
            public ServiceRequestDto Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        /// <summary>GET /api/requests : data est un tableau JSON a plat.</summary>
        [Serializable]
        public class RequestListEnvelope : IApiEnvelope<ServiceRequestDto[]>
        {
            public bool success;
            public ServiceRequestDto[] data;
            public ApiErrorBody error;
            public bool Success => success;
            public ServiceRequestDto[] Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        [Serializable]
        public class RideEnvelope : IApiEnvelope<RideResponse>
        {
            public bool success;
            public RideResponse data;
            public ApiErrorBody error;
            public bool Success => success;
            public RideResponse Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        [Serializable]
        public class PaymentEnvelope : IApiEnvelope<PaymentResponse>
        {
            public bool success;
            public PaymentResponse data;
            public ApiErrorBody error;
            public bool Success => success;
            public PaymentResponse Data => data;
            public string ErrorMessage => error != null ? error.message : null;
        }

        // ------------------------------------------------------------------ Resultat

        public class ApiResult<T>
        {
            public bool Success;
            public T Data;
            public string Error;
            public long StatusCode;

            public static ApiResult<T> Ok(T data) => new ApiResult<T> { Success = true, Data = data };
            public static ApiResult<T> Fail(string error, long statusCode = 0) =>
                new ApiResult<T> { Success = false, Error = error, StatusCode = statusCode };
        }

        // ------------------------------------------------------------------ Auth (CDC §12.11)

        public async Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest payload)
        {
            return await SendAsync<AuthResponse, AuthEnvelope>(UnityWebRequest.kHttpVerbPOST, "/api/auth/register", payload, authenticated: false);
        }

        public async Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest payload)
        {
            var result = await SendAsync<AuthResponse, AuthEnvelope>(UnityWebRequest.kHttpVerbPOST, "/api/auth/login", payload, authenticated: false);
            if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.sessionToken))
            {
                AuthToken = result.Data.sessionToken;
            }
            return result;
        }

        public void Logout()
        {
            AuthToken = null;
        }

        // ------------------------------------------------------------------ Wallet / Jobs / Requests

        public async Task<ApiResult<WalletResponse>> GetWalletAsync()
        {
            return await SendAsync<WalletResponse, WalletEnvelope>(UnityWebRequest.kHttpVerbGET, "/api/wallet", null, authenticated: true);
        }

        /// <summary>GET /api/requests → data = tableau de RequestResponseDto.</summary>
        public async Task<ApiResult<ServiceRequestDto[]>> GetRequestsAsync()
        {
            return await SendAsync<ServiceRequestDto[], RequestListEnvelope>(UnityWebRequest.kHttpVerbGET, "/api/requests", null, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CreateRequestAsync(CreateRequestPayload payload)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, "/api/requests", payload, authenticated: true);
        }

        /// <summary>Le prestataire accepte la demande au montant convenu (obligatoire cote backend).</summary>
        public async Task<ApiResult<ServiceRequestDto>> AcceptRequestAsync(string requestId, long amount)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/accept",
                new AcceptRequestPayload { amount = amount }, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CounterOfferAsync(string requestId, long amountFcfa)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/counter-offer",
                new CounterOfferPayload { amount = amountFcfa, message = string.Empty }, authenticated: true);
        }

        /// <summary>Le client confirme le montant → escrow serveur (NEGOTIATING → RESERVED).</summary>
        public async Task<ApiResult<ServiceRequestDto>> ConfirmRequestAsync(string requestId)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/confirm", null, authenticated: true);
        }

        /// <summary>Le prestataire demarre la prestation (RESERVED → IN_PROGRESS).</summary>
        public async Task<ApiResult<ServiceRequestDto>> StartRequestAsync(string requestId)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/start", null, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CompleteRequestAsync(string requestId)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/complete", null, authenticated: true);
        }

        /// <summary>Reglement de la demande : sortie de l'escrow vers le prestataire (COMPLETED → PAID).</summary>
        public async Task<ApiResult<PaymentResponse>> PayRequestAsync(string requestId)
        {
            return await SendAsync<PaymentResponse, PaymentEnvelope>(UnityWebRequest.kHttpVerbPOST, "/api/payments",
                new PaymentRequestPayload { requestId = requestId }, authenticated: true);
        }

        /// <summary>Notation 1-5 apres paiement (PAID → RATED).</summary>
        public async Task<ApiResult<ServiceRequestDto>> RateRequestAsync(string requestId, int score)
        {
            return await SendAsync<ServiceRequestDto, RequestEnvelope>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/rate",
                new RateRequestPayload { score = score }, authenticated: true);
        }

        // ------------------------------------------------------------------ Transport

        /// <summary>POST /api/transport/rides → CreateRideDto / RideResponseDto.</summary>
        public async Task<ApiResult<RideResponse>> CreateRideAsync(CreateRidePayload payload)
        {
            return await SendAsync<RideResponse, RideEnvelope>(UnityWebRequest.kHttpVerbPOST, "/api/transport/rides", payload, authenticated: true);
        }

        // ------------------------------------------------------------------ Cœur HTTP

        private async Task<ApiResult<TData>> SendAsync<TData, TEnvelope>(string method, string path, object payload, bool authenticated)
            where TEnvelope : class, IApiEnvelope<TData>
        {
            string url = _baseUrl.TrimEnd('/') + path;
            string body = payload != null ? JsonUtility.ToJson(payload) : null;

            using (var request = new UnityWebRequest(url, method))
            {
                request.timeout = (int)_requestTimeoutSeconds;
                request.downloadHandler = new DownloadHandlerBuffer();

                if (body != null)
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                    request.SetRequestHeader("Content-Type", "application/json");
                }

                if (authenticated)
                {
                    if (string.IsNullOrEmpty(AuthToken))
                    {
                        return ApiResult<TData>.Fail("Non authentifie : appel LoginAsync d'abord.", 401);
                    }
                    request.SetRequestHeader("Authorization", "Bearer " + AuthToken);
                }

                // Idempotency-Key unique par operation a effet de bord (POST/PATCH), regeneree a chaque appel.
                // NB : UnityWebRequest n'a pas de constante kHttpVerbPATCH — "PATCH" est passe tel quel
                // au constructeur UnityWebRequest(url, method) qui accepte tout verbe alphabetique.
                if (method == UnityWebRequest.kHttpVerbPOST || method == "PATCH")
                {
                    request.SetRequestHeader("Idempotency-Key", Guid.NewGuid().ToString("N"));
                }

                var op = request.SendWebRequest();
                while (!op.isDone)
                {
                    await Task.Yield();
                }

                return HandleResponse<TData, TEnvelope>(request);
            }
        }

        private ApiResult<TData> HandleResponse<TData, TEnvelope>(UnityWebRequest request)
            where TEnvelope : class, IApiEnvelope<TData>
        {
            long status = request.responseCode;

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.DataProcessingError)
            {
                Debug.LogWarning($"[ApiClient] Erreur reseau sur {request.method} {request.url}");
                return ApiResult<TData>.Fail("Erreur reseau : impossible de joindre le serveur.", status);
            }

            string text = request.downloadHandler != null ? request.downloadHandler.text : null;
            if (string.IsNullOrEmpty(text))
            {
                return status >= 200 && status < 300
                    ? ApiResult<TData>.Ok(default)
                    : ApiResult<TData>.Fail($"Erreur serveur (HTTP {status}).", status);
            }

            TEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<TEnvelope>(text);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[ApiClient] Reponse JSON invalide : {e.Message}");
                return ApiResult<TData>.Fail("Reponse serveur invalide.", status);
            }

            if (envelope == null)
            {
                return ApiResult<TData>.Fail("Reponse serveur invalide.", status);
            }

            if (!envelope.Success)
            {
                // Le message d'erreur backend est cense etre safe (pas de fuite interne).
                string message = envelope.ErrorMessage;
                Debug.LogWarning($"[ApiClient] HTTP {status} sur {request.method} {request.url} : {message}");
                return ApiResult<TData>.Fail(
                    string.IsNullOrEmpty(message) ? $"Erreur serveur (HTTP {status})." : message, status);
            }

            return ApiResult<TData>.Ok(envelope.Data);
        }
    }
}
