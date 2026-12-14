using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LomeLife.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LomeLife.Tests.Integration;

/// <summary>
/// Factory d'intégration : SQLite fichier temporaire (pas de Testcontainers),
/// JWT de test, PNJ/diffusion neutralisés par de gros délais.
/// </summary>
public sealed class LomeLifeApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"lome-test-{Guid.NewGuid():N}.db");

    public LomeLifeApiFactory()
    {
        // Variables d'environnement : fiables avec WebApplicationFactory + minimal hosting.
        Environment.SetEnvironmentVariable("Database__Provider", "Sqlite");
        Environment.SetEnvironmentVariable("ConnectionStrings__Sqlite", $"Data Source={_dbPath}");
        Environment.SetEnvironmentVariable("Jwt__Key", "integration-test-key-0123456789abcdef0123456789");
        Environment.SetEnvironmentVariable("Auth__AdminEmails__0", "admin@test.dev");
        Environment.SetEnvironmentVariable("Requests__PollSeconds", "60");
        Environment.SetEnvironmentVariable("Requests__DiffusionDelaySeconds", "3600");
        Environment.SetEnvironmentVariable("Requests__PnjDelaySeconds", "3600");
        Environment.SetEnvironmentVariable("RateLimiting__PermitLimit", "10000");
        // La policy "auth" (register/login) est volontairement permissive en test :
        // les tests enchaînent >5 inscriptions depuis la même IP de test.
        Environment.SetEnvironmentVariable("RateLimiting__AuthPermitLimit", "10000");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Provider"] = "Sqlite",
                ["ConnectionStrings:Sqlite"] = $"Data Source={_dbPath}",
                ["Jwt:Key"] = "integration-test-key-0123456789abcdef0123456789",
                ["Auth:AdminEmails:0"] = "admin@test.dev",
                ["Requests:PollSeconds"] = "60",
                ["Requests:DiffusionDelaySeconds"] = "3600",
                ["Requests:PnjDelaySeconds"] = "3600",
                ["RateLimiting:PermitLimit"] = "10000",
                ["RateLimiting:AuthPermitLimit"] = "10000"
            });
        });
    }

    public async Task EnsureDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            Environment.SetEnvironmentVariable("Database__Provider", null);
            Environment.SetEnvironmentVariable("ConnectionStrings__Sqlite", null);
            Environment.SetEnvironmentVariable("Jwt__Key", null);
            Environment.SetEnvironmentVariable("Auth__AdminEmails__0", null);
            Environment.SetEnvironmentVariable("Requests__PollSeconds", null);
            Environment.SetEnvironmentVariable("Requests__DiffusionDelaySeconds", null);
            Environment.SetEnvironmentVariable("Requests__PnjDelaySeconds", null);
            Environment.SetEnvironmentVariable("RateLimiting__PermitLimit", null);
            Environment.SetEnvironmentVariable("RateLimiting__AuthPermitLimit", null);
            if (File.Exists(_dbPath))
            {
                try { File.Delete(_dbPath); } catch { /* best effort */ }
            }
        }
    }
}

public class ApiIntegrationTests : IClassFixture<LomeLifeApiFactory>
{
    private readonly LomeLifeApiFactory _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(LomeLifeApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> RegisterAndLoginAsync(string pseudo, string email, string password = "MotDePasse!123")
    {
        var register = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            pseudo, email, password, acceptedRules = true
        });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var body = await register.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("success").GetBoolean());
        return body.GetProperty("data").GetProperty("sessionToken").GetString()!;
    }

    private HttpRequestMessage Authed(HttpMethod method, string url, string token, object? body = null,
        string? idempotencyKey = null)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }
        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }
        return request;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("success").GetBoolean(),
            $"Expected success envelope, got: {body}");
        return body.GetProperty("data");
    }

    // ------------------------------------------------------------------
    [Fact]
    public async Task Register_Then_Login_ReturnsToken()
    {
        await _factory.EnsureDatabaseAsync();
        var token = await RegisterAndLoginAsync("joueur1", "joueur1@test.dev");
        Assert.False(string.IsNullOrWhiteSpace(token));

        // Mauvais mot de passe → 401 enveloppe d'erreur.
        var bad = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "joueur1@test.dev", password = "mauvais"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
        var err = await bad.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(err.GetProperty("success").GetBoolean());
        Assert.Equal("UNAUTHORIZED", err.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Register_DuplicatePseudo_Returns409()
    {
        await _factory.EnsureDatabaseAsync();
        await RegisterAndLoginAsync("doublon", "doublon1@test.dev");
        var dup = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            pseudo = "doublon", email = "doublon2@test.dev", password = "MotDePasse!123", acceptedRules = true
        });
        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);
    }

    [Fact]
    public async Task RequestFlow_And_IdempotentPayment_EndToEnd()
    {
        await _factory.EnsureDatabaseAsync();
        var clientToken = await RegisterAndLoginAsync("client_e2e", "client_e2e@test.dev");
        var driverToken = await RegisterAndLoginAsync("driver_e2e", "driver_e2e@test.dev");

        // Le chauffeur active son métier.
        var activate = await _client.SendAsync(Authed(HttpMethod.Post, "/api/jobs/activate", driverToken,
            new { jobId = "zemidjan" }, "act-key-1"));
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);

        // Le client publie une course.
        var create = await _client.SendAsync(Authed(HttpMethod.Post, "/api/requests", clientToken, new
        {
            serviceType = "transport",
            description = "Assigamé → H2F",
            proposedAmount = 500,
            pickupLabel = "Assigamé",
            destinationLabel = "Hôtel 2 Février"
        }, "req-key-1"));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var requestId = (await DataAsync(create)).GetProperty("id").GetGuid();

        // Rejeu même clé → même réponse, une seule demande.
        var createReplay = await _client.SendAsync(Authed(HttpMethod.Post, "/api/requests", clientToken, new
        {
            serviceType = "transport",
            description = "Autre course",
            proposedAmount = 999
        }, "req-key-1"));
        Assert.Equal(HttpStatusCode.Created, createReplay.StatusCode);
        var replayData = await DataAsync(createReplay);
        Assert.Equal(requestId, replayData.GetProperty("id").GetGuid());
        Assert.Equal("Assigamé → H2F", replayData.GetProperty("description").GetString());

        var list = await _client.SendAsync(Authed(HttpMethod.Get, "/api/requests", clientToken));
        var listData = await DataAsync(list);
        Assert.Equal(1, listData.GetArrayLength());

        // Le chauffeur accepte à 600.
        var accept = await _client.SendAsync(Authed(HttpMethod.Post,
            $"/api/requests/{requestId}/accept", driverToken,
            new { amount = 600 }, "acc-key-1"));
        Assert.Equal(HttpStatusCode.OK, accept.StatusCode);
        Assert.Equal("NEGOTIATING",
            (await DataAsync(accept)).GetProperty("state").GetString());

        // Sans clé d'idempotence → 400.
        var noKey = await _client.SendAsync(Authed(HttpMethod.Post,
            $"/api/requests/{requestId}/confirm", clientToken, new { }));
        Assert.Equal(HttpStatusCode.BadRequest, noKey.StatusCode);

        // Le client confirme → réservation.
        var confirm = await _client.SendAsync(Authed(HttpMethod.Post,
            $"/api/requests/{requestId}/confirm", clientToken, new { }, "cfm-key-1"));
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal("RESERVED", (await DataAsync(confirm)).GetProperty("state").GetString());

        // Exécution.
        await _client.SendAsync(Authed(HttpMethod.Post, $"/api/requests/{requestId}/start", driverToken, null, "st-key-1"));
        var complete = await _client.SendAsync(Authed(HttpMethod.Post, $"/api/requests/{requestId}/complete", driverToken, null, "done-key-1"));
        Assert.Equal("COMPLETED", (await DataAsync(complete)).GetProperty("state").GetString());

        // Règlement — idempotent : deux appels, une seule écriture.
        object payBody = new { requestId };
        var pay1 = await _client.SendAsync(Authed(HttpMethod.Post, "/api/payments", clientToken, payBody, "pay-key-1"));
        Assert.Equal(HttpStatusCode.OK, pay1.StatusCode);
        var pay1Data = await DataAsync(pay1);
        var txId = pay1Data.GetProperty("transactionId").GetGuid();

        var pay2 = await _client.SendAsync(Authed(HttpMethod.Post, "/api/payments", clientToken, payBody, "pay-key-1"));
        var pay2Data = await DataAsync(pay2);
        Assert.Equal(txId, pay2Data.GetProperty("transactionId").GetGuid());

        // Soldes : client 1000-600=400, chauffeur 1000+600=1600.
        var clientWallet = await DataAsync(
            await _client.SendAsync(Authed(HttpMethod.Get, "/api/wallet", clientToken)));
        Assert.Equal(400, clientWallet.GetProperty("balance").GetInt64());
        var driverWallet = await DataAsync(
            await _client.SendAsync(Authed(HttpMethod.Get, "/api/wallet", driverToken)));
        Assert.Equal(1600, driverWallet.GetProperty("balance").GetInt64());

        // État final + notation.
        var rate = await _client.SendAsync(Authed(HttpMethod.Post,
            $"/api/requests/{requestId}/rate", clientToken, new { score = 5 }, "rate-key-1"));
        Assert.Equal("RATED", (await DataAsync(rate)).GetProperty("state").GetString());
    }

    [Fact]
    public async Task Transport_Ride_IsAliasOfRequests()
    {
        await _factory.EnsureDatabaseAsync();
        var token = await RegisterAndLoginAsync("passager", "passager@test.dev");

        var ride = await _client.SendAsync(Authed(HttpMethod.Post, "/api/transport/rides", token, new
        {
            pickup = new { label = "Assigamé" },
            destination = new { label = "Hôtel 2 Février" },
            serviceType = "zemidjan",
            passengers = 1,
            proposedAmount = 700
        }, "ride-key-1"));
        Assert.Equal(HttpStatusCode.Created, ride.StatusCode);
        var data = await DataAsync(ride);
        Assert.Equal("PUBLISHED", data.GetProperty("state").GetString());
        Assert.NotEqual(Guid.Empty, data.GetProperty("rideId").GetGuid());
    }

    [Fact]
    public async Task Reports_AdminOnly()
    {
        await _factory.EnsureDatabaseAsync();
        var playerToken = await RegisterAndLoginAsync("reporter", "reporter@test.dev");
        var adminToken = await RegisterAndLoginAsync("boss", "admin@test.dev");

        var report = await _client.SendAsync(Authed(HttpMethod.Post, "/api/reports", playerToken, new
        {
            targetType = "user", targetId = Guid.NewGuid(), reason = "harassment", details = "test"
        }, "rep-key-1"));
        Assert.Equal(HttpStatusCode.Created, report.StatusCode);

        // Admin (email dans Auth:AdminEmails) → 200.
        var adminList = await _client.SendAsync(Authed(HttpMethod.Get, "/api/admin/reports", adminToken));
        Assert.True(adminList.StatusCode == HttpStatusCode.OK,
            await adminList.Content.ReadAsStringAsync());

        // Joueur normal → 403.
        var denied = await _client.SendAsync(Authed(HttpMethod.Get, "/api/admin/reports", playerToken));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task PatchMe_RequiresIdempotencyKey_AndReplays()
    {
        await _factory.EnsureDatabaseAsync();
        var token = await RegisterAndLoginAsync("modif", "modif@test.dev");

        // Sans Idempotency-Key → 400 (comme les autres endpoints à effet de bord).
        var noKey = await _client.SendAsync(Authed(HttpMethod.Patch, "/api/characters/me", token,
            new { displayName = "NouveauNom" }));
        Assert.Equal(HttpStatusCode.BadRequest, noKey.StatusCode);

        // Avec clé → 200, et le rejeu retourne la réponse stockée (pas de ré-exécution).
        var patch = await _client.SendAsync(Authed(HttpMethod.Patch, "/api/characters/me", token,
            new { displayName = "NouveauNom" }, "patch-key-1"));
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        var data = await DataAsync(patch);
        Assert.Equal("NouveauNom", data.GetProperty("displayName").GetString());

        var replay = await _client.SendAsync(Authed(HttpMethod.Patch, "/api/characters/me", token,
            new { displayName = "AutreNom" }, "patch-key-1"));
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        var replayData = await DataAsync(replay);
        Assert.Equal("NouveauNom", replayData.GetProperty("displayName").GetString());

        // Headers de sécurité présents sur les réponses API.
        Assert.Equal("nosniff", patch.Headers.GetValues("X-Content-Type-Options").First());
        Assert.Equal("DENY", patch.Headers.GetValues("X-Frame-Options").First());
    }

    [Fact]
    public async Task Jobs_Activate_SingleActiveJob()
    {
        await _factory.EnsureDatabaseAsync();
        var token = await RegisterAndLoginAsync("worker", "worker@test.dev");

        var catalog = await DataAsync(await _client.SendAsync(Authed(HttpMethod.Get, "/api/jobs", token)));
        Assert.Equal(2, catalog.GetProperty("jobs").GetArrayLength());

        await _client.SendAsync(Authed(HttpMethod.Post, "/api/jobs/activate", token,
            new { jobId = "zemidjan" }, "j1"));
        var activate2 = await _client.SendAsync(Authed(HttpMethod.Post, "/api/jobs/activate", token,
            new { jobId = "directeur" }, "j2"));
        var data = await DataAsync(activate2);
        Assert.Equal("directeur", data.GetProperty("activeJobId").GetString());
    }
}
