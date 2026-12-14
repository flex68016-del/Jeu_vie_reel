using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using LomeLife.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Tests;

/// <summary>
/// Tests d'intégration des services métier sur SQLite en mémoire
/// (IAppDbContext — même code que PostgreSQL via EF Core).
/// </summary>
public class EconomyAndRequestServiceTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private AppDbContext _db = null!;
    private AuthService _auth = null!;
    private EconomyService _economy = null!;
    private RequestService _requests = null!;
    private IdempotencyService _idempotency = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();

        _auth = new AuthService(_db, new AuthOptions(new HashSet<string>()));
        _economy = new EconomyService(_db, new EconomyOptions(1000, "XOF_VIRTUEL"));
        _requests = new RequestService(_db, _economy);
        _idempotency = new IdempotencyService(_db);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private async Task<(Guid UserId, Guid CharacterId)> RegisterAsync(string pseudo, string email)
    {
        var (user, character) = await _auth.RegisterAsync(new RegisterRequestDto(
            pseudo, email, "MotDePasse!123", true));
        return (user.Id, character.Id);
    }

    // ------------------------------------------------------------------
    // Idempotence wallet : double appel même clé = une seule écriture
    // ------------------------------------------------------------------
    [Fact]
    public async Task Payment_SameIdempotencyKey_ExecutesOnce()
    {
        var (payerId, _) = await RegisterAsync("payer1", "payer1@test.dev");
        var (payeeId, _) = await RegisterAsync("payee1", "payee1@test.dev");

        var dto = new PaymentRequestDto(null, payeeId, 300, "test");
        const string endpoint = "POST /api/payments";
        const string key = "idem-key-123";

        var first = await _idempotency.ExecuteAsync(endpoint, key, payerId,
            async ct => new IdempotentPayload(200, await _economy.PayAsync(payerId, dto, key, ct)));
        var second = await _idempotency.ExecuteAsync(endpoint, key, payerId,
            async ct => new IdempotentPayload(200, await _economy.PayAsync(payerId, dto, key, ct)));

        Assert.Equal(first.StatusCode, second.StatusCode);
        Assert.Equal(first.Json, second.Json);

        // Une seule transaction, une seule paire d'écritures.
        Assert.Equal(1, await _db.Transactions.CountAsync());
        Assert.Equal(2, await _db.LedgerEntries.CountAsync());

        var payerWallet = await _db.Wallets.SingleAsync(w => w.UserId == payerId);
        var payeeWallet = await _db.Wallets.SingleAsync(w => w.UserId == payeeId);
        Assert.Equal(700, payerWallet.Balance); // 1000 - 300
        Assert.Equal(1300, payeeWallet.Balance); // 1000 + 300
    }

    [Fact]
    public async Task Payment_InsufficientFunds_Throws()
    {
        var (payerId, _) = await RegisterAsync("broke2", "broke2@test.dev");
        var (payeeId, _) = await RegisterAsync("rich2", "rich2@test.dev");

        // Crée le wallet (capital de départ) puis le réduit à 10.
        await _economy.GetWalletAsync(payerId);
        var wallet = await _db.Wallets.SingleAsync(w => w.UserId == payerId);
        wallet.Balance = 10;
        await _db.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<LomeLifeException>(() =>
            _economy.PayAsync(payerId, new PaymentRequestDto(null, payeeId, 500, "test"), "k2"));
        Assert.Equal(422, ex.StatusCode);
        Assert.Equal("INSUFFICIENT_FUNDS", ex.Code);
    }

    // ------------------------------------------------------------------
    // Flux complet d'une demande : réservation → exécution → paiement
    // ------------------------------------------------------------------
    [Fact]
    public async Task Request_FullFlow_ReservesThenSettles()
    {
        var (clientId, clientCharId) = await RegisterAsync("client", "client@test.dev");
        var (providerId, providerCharId) = await RegisterAsync("driver", "driver@test.dev");

        // Le prestataire active le métier zémidjan.
        var providerCharacter = await _db.Characters.SingleAsync(c => c.Id == providerCharId);
        providerCharacter.ActiveJobKey = "zemidjan";
        await _db.SaveChangesAsync();

        // Client publie une course.
        var created = await _requests.CreateAsync(clientId, new CreateRequestDto(
            ServiceTypes.Transport, "Course Assigamé → H2F", 500, "Assigamé", "Hôtel 2 Février", null, null, null));
        Assert.Equal("PUBLISHED", created.State);

        // Le prestataire accepte à 600.
        var accepted = await _requests.AcceptAsync(providerId, created.Id, new AcceptRequestDto(600));
        Assert.Equal("NEGOTIATING", accepted.State);
        Assert.Equal(providerCharId, accepted.ProviderCharacterId);

        // Le client confirme → réservation escrow de 600.
        var confirmed = await _requests.ConfirmAsync(clientId, created.Id, default);
        Assert.Equal("RESERVED", confirmed.State);

        var clientWallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        Assert.Equal(400, clientWallet.Balance); // 1000 - 600

        // Exécution.
        await _requests.StartAsync(providerId, created.Id, default);
        var completed = await _requests.CompleteAsync(providerId, created.Id, default);
        Assert.Equal("COMPLETED", completed.State);

        // Règlement : escrow → prestataire.
        var payment = await _economy.PayAsync(clientId,
            new PaymentRequestDto(created.Id, null, null, null), "settle-1");
        Assert.Equal(2, payment.LedgerEntries);

        var providerWallet = await _db.Wallets.SingleAsync(w => w.UserId == providerId);
        Assert.Equal(1600, providerWallet.Balance); // 1000 + 600

        var final = await _db.Requests.SingleAsync(r => r.Id == created.Id);
        Assert.Equal(RequestState.PAID, final.State);

        // Le client note → RATED.
        var rated = await _requests.RateAsync(clientId, created.Id, new RateRequestDto(5));
        Assert.Equal("RATED", rated.State);
    }

    [Fact]
    public async Task Request_CancelReserved_RefundsEscrow()
    {
        var (clientId, _) = await RegisterAsync("client2", "client2@test.dev");
        var (providerId, providerCharId) = await RegisterAsync("driver2", "driver2@test.dev");
        var providerCharacter = await _db.Characters.SingleAsync(c => c.Id == providerCharId);
        providerCharacter.ActiveJobKey = "directeur";
        await _db.SaveChangesAsync();

        var created = await _requests.CreateAsync(clientId, new CreateRequestDto(
            ServiceTypes.Mission, "Bugfix urgent", 800, null, null, null, null, null));
        await _requests.CounterOfferAsync(providerId, created.Id, new CounterOfferDto(700, " standard "));
        await _requests.ConfirmAsync(clientId, created.Id, default);

        var clientWallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        Assert.Equal(300, clientWallet.Balance); // 1000 - 700

        await _requests.CancelAsync(clientId, created.Id, default);

        clientWallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        Assert.Equal(1000, clientWallet.Balance); // remboursé

        var final = await _db.Requests.SingleAsync(r => r.Id == created.Id);
        Assert.Equal(RequestState.CANCELLED, final.State);
    }

    // ------------------------------------------------------------------
    // Atomicité escrow : un échec en cours de ConfirmAsync ne laisse
    // AUCUN effet de bord (état, wallet, transactions, ledger).
    // ------------------------------------------------------------------
    [Fact]
    public async Task Confirm_InsufficientFunds_RollsBackCompletely()
    {
        var (clientId, _) = await RegisterAsync("pauvre", "pauvre@test.dev");
        var (providerId, providerCharId) = await RegisterAsync("prestat", "prestat@test.dev");
        var providerCharacter = await _db.Characters.SingleAsync(c => c.Id == providerCharId);
        providerCharacter.ActiveJobKey = "zemidjan";
        await _db.SaveChangesAsync();

        // Wallet client créé puis vidé (capital de départ 1000 → 10).
        await _economy.GetWalletAsync(clientId);
        var wallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        wallet.Balance = 10;
        await _db.SaveChangesAsync();

        var created = await _requests.CreateAsync(clientId, new CreateRequestDto(
            ServiceTypes.Transport, "Course", 500, "A", "B", null, null, null));
        await _requests.AcceptAsync(providerId, created.Id, new AcceptRequestDto(500));

        var ex = await Assert.ThrowsAsync<LomeLifeException>(() =>
            _requests.ConfirmAsync(clientId, created.Id, default));
        Assert.Equal("INSUFFICIENT_FUNDS", ex.Code);

        // Le contexte track encore l'entité mutée en mémoire : on repart de l'état persisté.
        _db.ChangeTracker.Clear();

        var persisted = await _db.Requests.SingleAsync(r => r.Id == created.Id);
        Assert.Equal(RequestState.NEGOTIATING, persisted.State); // pas RESERVED

        var persistedWallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        Assert.Equal(10, persistedWallet.Balance); // pas débité

        // Aucune écriture financière liée à cette demande.
        Assert.Equal(0, await _db.Transactions.CountAsync(t => t.RequestId == created.Id));
        Assert.Equal(0, await _db.LedgerEntries.CountAsync());
    }

    [Fact]
    public async Task Cancel_Reserved_CommitsReservationAndRefundTogether()
    {
        // Annulation d'une demande RESERVED : la transition + le remboursement
        // escrow + les écritures ledger commitent dans la même transaction
        // (CancelAsync gère sa propre transaction quand aucun wrapper idempotent
        // n'est présent).
        var (clientId, _) = await RegisterAsync("clientok", "clientok@test.dev");
        var (providerId, providerCharId) = await RegisterAsync("driverok", "driverok@test.dev");
        var providerCharacter = await _db.Characters.SingleAsync(c => c.Id == providerCharId);
        providerCharacter.ActiveJobKey = "directeur";
        await _db.SaveChangesAsync();

        var created = await _requests.CreateAsync(clientId, new CreateRequestDto(
            ServiceTypes.Mission, "Audit", 300, null, null, null, null, null));
        await _requests.CounterOfferAsync(providerId, created.Id, new CounterOfferDto(300, null));
        await _requests.ConfirmAsync(clientId, created.Id, default);

        await _requests.CancelAsync(clientId, created.Id, default);

        _db.ChangeTracker.Clear();
        var final = await _db.Requests.SingleAsync(r => r.Id == created.Id);
        Assert.Equal(RequestState.CANCELLED, final.State);
        var wallet = await _db.Wallets.SingleAsync(w => w.UserId == clientId);
        Assert.Equal(1000, wallet.Balance);
        // RESERVATION + REFUND = 2 transactions, 4 écritures ledger.
        Assert.Equal(2, await _db.Transactions.CountAsync(t => t.RequestId == created.Id));
        Assert.Equal(4, await _db.LedgerEntries.CountAsync());
    }

    // ------------------------------------------------------------------
    // Idempotence : une exception de l'action n'est PAS stockée et le
    // rejeu ré-exécute l'opération (sémantique documentée).
    // ------------------------------------------------------------------
    [Fact]
    public async Task Idempotency_ActionThrows_NothingStored_ReplayReexecutes()
    {
        var (userId, _) = await RegisterAsync("thrower", "thrower@test.dev");
        var endpoint = "POST /api/test-throw";
        const string key = "throw-key";
        var executions = 0;

        await Assert.ThrowsAsync<LomeLifeException>(() =>
            _idempotency.ExecuteAsync(endpoint, key, userId, _ =>
            {
                executions++;
                throw LomeLifeException.Unprocessable("BOOM", "échec volontaire");
            }));

        // Rien de mémorisé : le rejeu ré-exécute l'action.
        Assert.Empty(_db.IdempotencyRecords);

        await Assert.ThrowsAsync<LomeLifeException>(() =>
            _idempotency.ExecuteAsync(endpoint, key, userId, _ =>
            {
                executions++;
                throw LomeLifeException.Unprocessable("BOOM", "échec volontaire");
            }));
        Assert.Equal(2, executions);
        Assert.Empty(_db.IdempotencyRecords);
    }

    [Fact]
    public async Task Request_Accept_RequiresMatchingJob()
    {
        var (clientId, _) = await RegisterAsync("client3", "client3@test.dev");
        var (providerId, providerCharId) = await RegisterAsync("wrongjob", "wrongjob@test.dev");
        // Pas de métier actif → refus.

        var created = await _requests.CreateAsync(clientId, new CreateRequestDto(
            ServiceTypes.Transport, "Course", 400, "A", "B", null, null, null));

        var ex = await Assert.ThrowsAsync<LomeLifeException>(() =>
            _requests.AcceptAsync(providerId, created.Id, new AcceptRequestDto(400)));
        Assert.Equal("JOB_REQUIRED", ex.Code);
        Assert.Equal(422, ex.StatusCode);
    }

    [Fact]
    public async Task Request_CannotServeOwnRequest()
    {
        var (userId, charId) = await RegisterAsync("selfish", "selfish@test.dev");
        var character = await _db.Characters.SingleAsync(c => c.Id == charId);
        character.ActiveJobKey = "zemidjan";
        await _db.SaveChangesAsync();

        var created = await _requests.CreateAsync(userId, new CreateRequestDto(
            ServiceTypes.Transport, "Course pour moi", 400, "A", "B", null, null, null));

        var ex = await Assert.ThrowsAsync<LomeLifeException>(() =>
            _requests.AcceptAsync(userId, created.Id, new AcceptRequestDto(400)));
        Assert.Equal(400, ex.StatusCode);
    }
}
