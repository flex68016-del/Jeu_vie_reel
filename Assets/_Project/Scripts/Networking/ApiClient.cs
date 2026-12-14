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
    /// Regles :
    /// - Toutes les operations a effet de bord (POST) envoient un header Idempotency-Key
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

        [Serializable]
        public class RegisterRequest
        {
            public string pseudo;
            public string email;
            public string password;
        }

        [Serializable]
        public class LoginRequest
        {
            public string email;
            public string password;
        }

        [Serializable]
        public class AuthResponse
        {
            public string token;
            public string pseudo;
        }

        [Serializable]
        public class WalletResponse
        {
            public long balanceFcfa;
            public string currency;
        }

        [Serializable]
        public class ServiceRequestDto
        {
            public string id;
            public string type;
            public string status;
            public string origin;
            public string destination;
            public long proposedAmountFcfa;
        }

        [Serializable]
        public class ServiceRequestsResponse
        {
            public ServiceRequestDto[] requests;
        }

        [Serializable]
        public class CreateRequestPayload
        {
            public string type;
            public string origin;
            public string destination;
            public long amountFcfa;
        }

        [Serializable]
        public class CounterOfferPayload
        {
            public long amountFcfa;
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
            return await SendAsync<AuthResponse>(UnityWebRequest.kHttpVerbPOST, "/api/auth/register", payload, authenticated: false);
        }

        public async Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest payload)
        {
            var result = await SendAsync<AuthResponse>(UnityWebRequest.kHttpVerbPOST, "/api/auth/login", payload, authenticated: false);
            if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.token))
            {
                AuthToken = result.Data.token;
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
            return await SendAsync<WalletResponse>(UnityWebRequest.kHttpVerbGET, "/api/wallet", null, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestsResponse>> GetRequestsAsync()
        {
            return await SendAsync<ServiceRequestsResponse>(UnityWebRequest.kHttpVerbGET, "/api/requests", null, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CreateRequestAsync(CreateRequestPayload payload)
        {
            return await SendAsync<ServiceRequestDto>(UnityWebRequest.kHttpVerbPOST, "/api/requests", payload, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> AcceptRequestAsync(string requestId)
        {
            return await SendAsync<ServiceRequestDto>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/accept", null, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CounterOfferAsync(string requestId, long amountFcfa)
        {
            return await SendAsync<ServiceRequestDto>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/counter-offer",
                new CounterOfferPayload { amountFcfa = amountFcfa }, authenticated: true);
        }

        public async Task<ApiResult<ServiceRequestDto>> CompleteRequestAsync(string requestId)
        {
            return await SendAsync<ServiceRequestDto>(UnityWebRequest.kHttpVerbPOST, $"/api/requests/{requestId}/complete", null, authenticated: true);
        }

        // ------------------------------------------------------------------ Transport

        public async Task<ApiResult<ServiceRequestDto>> CreateRideAsync(CreateRequestPayload payload)
        {
            return await SendAsync<ServiceRequestDto>(UnityWebRequest.kHttpVerbPOST, "/api/transport/rides", payload, authenticated: true);
        }

        // ------------------------------------------------------------------ Cœur HTTP

        private async Task<ApiResult<T>> SendAsync<T>(string method, string path, object payload, bool authenticated)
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
                        return ApiResult<T>.Fail("Non authentifie : appel LoginAsync d'abord.", 401);
                    }
                    request.SetRequestHeader("Authorization", "Bearer " + AuthToken);
                }

                // Idempotency-Key unique par operation a effet de bord (POST), regeneree a chaque appel.
                if (method == UnityWebRequest.kHttpVerbPOST)
                {
                    request.SetRequestHeader("Idempotency-Key", Guid.NewGuid().ToString("N"));
                }

                var op = request.SendWebRequest();
                while (!op.isDone)
                {
                    await Task.Yield();
                }

                return HandleResponse<T>(request);
            }
        }

        private ApiResult<T> HandleResponse<T>(UnityWebRequest request)
        {
            long status = request.responseCode;

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.DataProcessingError)
            {
                Debug.LogWarning($"[ApiClient] Erreur reseau sur {request.method} {request.url}");
                return ApiResult<T>.Fail("Erreur reseau : impossible de joindre le serveur.", status);
            }

            if (status < 200 || status >= 300)
            {
                // Ne pas logger le corps brut : il peut contenir des details internes.
                Debug.LogWarning($"[ApiClient] HTTP {status} sur {request.method} {request.url}");
                return ApiResult<T>.Fail($"Erreur serveur (HTTP {status}).", status);
            }

            if (typeof(T) == typeof(string) || string.IsNullOrEmpty(request.downloadHandler.text))
            {
                return ApiResult<T>.Ok(default);
            }

            try
            {
                T data = JsonUtility.FromJson<T>(request.downloadHandler.text);
                return ApiResult<T>.Ok(data);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[ApiClient] Reponse JSON invalide : {e.Message}");
                return ApiResult<T>.Fail("Reponse serveur invalide.", status);
            }
        }
    }
}
