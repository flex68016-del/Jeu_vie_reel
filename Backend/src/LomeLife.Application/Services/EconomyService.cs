using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LomeLife.Application.Services;

/// <summary>Options d'économie injectées depuis la configuration.</summary>
public sealed record EconomyOptions(long StartingBalance, string Currency);

public interface IEconomyService
{
    Task<WalletResponseDto> GetWalletAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<TransactionResponseDto>> ListTransactionsAsync(
        Guid userId, DateTime? cursor, int limit, CancellationToken ct = default);
    Task<PaymentResponseDto> PayAsync(Guid payerUserId, PaymentRequestDto dto, string idempotencyKey, CancellationToken ct = default);

    // ---- Primitives escrow utilisées par RequestService (ne sauvegardent pas : staging only) ----
    /// <summary>Réserve le montant convenu : débit wallet client → crédit escrow:requestId.</summary>
    Task ReserveAsync(Request request, CancellationToken ct = default);
    /// <summary>Remboursement : débit escrow → crédit wallet client.</summary>
    Task RefundAsync(Request request, CancellationToken ct = default);
}

/// <summary>
/// Portefeuille et registre. Toute opération financière est atomique
/// (transaction SQL gérée par l'appelant/idempotence), journalisée
/// dans LedgerEntries en partie double, et idempotente via Idempotency-Key.
/// </summary>
public sealed class EconomyService : IEconomyService
{
    internal const string Debit = "DEBIT";
    internal const string Credit = "CREDIT";
    private const long LargeAmountThreshold = 1_000_000; // seuil de log sécurité (montants suspects)

    private readonly IAppDbContext _db;
    private readonly EconomyOptions _options;
    private readonly ILogger<EconomyService>? _logger;

    public EconomyService(IAppDbContext db, EconomyOptions options, ILogger<EconomyService>? logger = null)
    {
        _db = db;
        _options = options;
        _logger = logger;
    }

    public async Task<WalletResponseDto> GetWalletAsync(Guid userId, CancellationToken ct = default)
    {
        var wallet = await EnsureWalletAsync(userId, ct);
        return new WalletResponseDto(wallet.Balance, _options.Currency, wallet.UpdatedAtUtc);
    }

    public async Task<IReadOnlyList<TransactionResponseDto>> ListTransactionsAsync(
        Guid userId, DateTime? cursor, int limit, CancellationToken ct = default)
    {
        limit = Math.Clamp(limit, 1, 100);

        var query = _db.Transactions.AsNoTracking()
            .Where(t => t.FromUserId == userId || t.ToUserId == userId);

        if (cursor.HasValue)
        {
            query = query.Where(t => t.CreatedAtUtc < cursor.Value);
        }

        var rows = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.Id)
            .Take(limit)
            .ToListAsync(ct);

        return rows.Select(t => new TransactionResponseDto(
            t.Id, t.Kind, t.Amount, _options.Currency, t.Reason,
            t.FromUserId, t.ToUserId, t.RequestId, t.CreatedAtUtc)).ToList();
    }

    public async Task<PaymentResponseDto> PayAsync(
        Guid payerUserId, PaymentRequestDto dto, string idempotencyKey, CancellationToken ct = default)
    {
        // Atomicité : débit/crédit + transactions + ledger dans UNE transaction SQL.
        // Déjà ouverte par IIdempotencyService dans le flux API → non imbriquée.
        await using var tx = await _db.BeginTransactionIfNeededAsync(ct);

        var result = dto.RequestId.HasValue
            ? await SettleRequestAsync(payerUserId, dto, idempotencyKey, ct)
            : await DirectPaymentAsync(payerUserId, dto, idempotencyKey, ct);

        if (tx is not null)
        {
            await tx.CommitAsync(ct);
        }
        return result;
    }

    // ------------------------------------------------------------------
    // Paiement direct entre joueurs (hors contrat)
    // ------------------------------------------------------------------
    private async Task<PaymentResponseDto> DirectPaymentAsync(
        Guid payerUserId, PaymentRequestDto dto, string idempotencyKey, CancellationToken ct)
    {
        if (dto.ToUserId is null || dto.ToUserId == Guid.Empty)
        {
            throw LomeLifeException.Validation("toUserId requis pour un paiement direct.",
                new FieldError("toUserId", "required"));
        }
        if (dto.ToUserId == payerUserId)
        {
            throw LomeLifeException.Validation("Impossible de se payer soi-même.",
                new FieldError("toUserId", "cannot_be_self"));
        }
        if (dto.Amount is null or <= 0)
        {
            throw LomeLifeException.Validation("Montant invalide (entier FCFA > 0 requis).",
                new FieldError("amount", "must_be_positive_integer"));
        }
        LogIfLargeAmount(dto.Amount.Value, $"direct payment {payerUserId} -> {dto.ToUserId}");
        var reason = (dto.Reason ?? string.Empty).Trim();
        if (reason.Length is 0 or > 140)
        {
            throw LomeLifeException.Validation("Motif requis (1-140 caractères).",
                new FieldError("reason", "length_must_be_1_140"));
        }

        var payeeExists = await _db.Users.AnyAsync(u => u.Id == dto.ToUserId.Value, ct);
        if (!payeeExists)
        {
            throw LomeLifeException.NotFound("Bénéficiaire introuvable.");
        }

        var payerWallet = await EnsureWalletAsync(payerUserId, ct);
        var payeeWallet = await EnsureWalletAsync(dto.ToUserId.Value, ct);

        var tx = NewTransaction("PAYMENT", dto.Amount.Value, payerUserId, dto.ToUserId, null, reason, idempotencyKey);

        ApplyDebit(payerWallet, dto.Amount.Value);
        ApplyCredit(payeeWallet, dto.Amount.Value);

        AddLedger(tx.Id, UserAccount(payerUserId), dto.Amount.Value, Debit);
        AddLedger(tx.Id, UserAccount(dto.ToUserId.Value), dto.Amount.Value, Credit);

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync(ct);

        return new PaymentResponseDto(tx.Id, 2, payerWallet.Balance);
    }

    // ------------------------------------------------------------------
    // Règlement d'une demande : escrow → prestataire (après COMPLETED)
    // ------------------------------------------------------------------
    private async Task<PaymentResponseDto> SettleRequestAsync(
        Guid payerUserId, PaymentRequestDto dto, string idempotencyKey, CancellationToken ct)
    {
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == dto.RequestId!.Value, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        if (request.State != RequestState.COMPLETED)
        {
            throw LomeLifeException.Unprocessable("REQUEST_NOT_COMPLETED",
                $"La demande doit être TERMINÉE pour être réglée (état actuel : {request.State}).");
        }

        var clientCharacter = await _db.Characters.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ClientCharacterId, ct)
            ?? throw LomeLifeException.NotFound("Client introuvable.");
        var providerCharacter = await _db.Characters.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ProviderCharacterId, ct)
            ?? throw LomeLifeException.Unprocessable("NO_PROVIDER", "Aucun prestataire assigné.");

        if (clientCharacter.UserId != payerUserId)
        {
            throw LomeLifeException.Forbidden("Seul le client peut régler cette demande.");
        }

        var amount = request.AgreedAmount
            ?? throw LomeLifeException.Unprocessable("NO_AGREED_AMOUNT", "Montant convenu absent.");

        if (dto.Amount.HasValue && dto.Amount.Value != amount)
        {
            throw LomeLifeException.Validation("Le montant doit correspondre au montant convenu.",
                new FieldError("amount", "must_match_agreed_amount"));
        }
        LogIfLargeAmount(amount, $"settlement request {request.Id}");

        var providerWallet = await EnsureWalletAsync(providerCharacter.UserId, ct);
        ApplyCredit(providerWallet, amount);

        var tx = NewTransaction("SETTLEMENT", amount, clientCharacter.UserId, providerCharacter.UserId,
            request.Id, dto.Reason ?? "request_settlement", idempotencyKey);

        AddLedger(tx.Id, EscrowAccount(request.Id), amount, Debit);
        AddLedger(tx.Id, UserAccount(providerCharacter.UserId), amount, Credit);

        _db.Transactions.Add(tx);

        RequestStateMachine.Transition(request, RequestState.PAID);
        request.PaidAtUtc = DateTime.UtcNow;

        // Progression du prestataire sur le métier requis (réputation/mission).
        var jobKey = JobCatalog.RequiredJobFor(request.ServiceType);
        var job = await _db.CharacterJobs
            .FirstOrDefaultAsync(cj => cj.CharacterId == providerCharacter.Id && cj.JobKey == jobKey, ct);
        if (job is not null)
        {
            job.CompletedMissions += 1;
        }

        await _db.SaveChangesAsync(ct);

        return new PaymentResponseDto(tx.Id, 2, providerWallet.Balance);
    }

    // ------------------------------------------------------------------
    // Primitives escrow (staging — sauvegarde par l'appelant)
    // ------------------------------------------------------------------
    public async Task ReserveAsync(Request request, CancellationToken ct = default)
    {
        var amount = request.AgreedAmount
            ?? throw LomeLifeException.Unprocessable("NO_AGREED_AMOUNT", "Montant convenu absent.");
        LogIfLargeAmount(amount, $"reservation request {request.Id}");

        var clientCharacter = await _db.Characters.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ClientCharacterId, ct)
            ?? throw LomeLifeException.NotFound("Client introuvable.");

        var wallet = await EnsureWalletAsync(clientCharacter.UserId, ct);
        ApplyDebit(wallet, amount);

        var tx = NewTransaction("RESERVATION", amount, clientCharacter.UserId, null,
            request.Id, "request_reservation", null);
        AddLedger(tx.Id, UserAccount(clientCharacter.UserId), amount, Debit);
        AddLedger(tx.Id, EscrowAccount(request.Id), amount, Credit);
        _db.Transactions.Add(tx);
    }

    public async Task RefundAsync(Request request, CancellationToken ct = default)
    {
        var amount = request.AgreedAmount;
        if (amount is null or <= 0)
        {
            return; // rien à rembourser
        }
        LogIfLargeAmount(amount.Value, $"refund request {request.Id}");

        var clientCharacter = await _db.Characters.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ClientCharacterId, ct)
            ?? throw LomeLifeException.NotFound("Client introuvable.");

        var wallet = await EnsureWalletAsync(clientCharacter.UserId, ct);
        ApplyCredit(wallet, amount.Value);

        var tx = NewTransaction("REFUND", amount.Value, null, clientCharacter.UserId,
            request.Id, "request_refund", null);
        AddLedger(tx.Id, EscrowAccount(request.Id), amount.Value, Debit);
        AddLedger(tx.Id, UserAccount(clientCharacter.UserId), amount.Value, Credit);
        _db.Transactions.Add(tx);
    }

    // ------------------------------------------------------------------
    // Helpers internes
    // ------------------------------------------------------------------
    private Transaction NewTransaction(string kind, long amount, Guid? from, Guid? to,
        Guid? requestId, string? reason, string? idempotencyKey) => new()
    {
        Kind = kind,
        Amount = amount,
        FromUserId = from,
        ToUserId = to,
        RequestId = requestId,
        Reason = reason,
        IdempotencyKey = idempotencyKey,
        Status = "COMPLETED"
    };

    private void AddLedger(Guid transactionId, string account, long amount, string direction)
        => _db.LedgerEntries.Add(new LedgerEntry
        {
            TransactionId = transactionId,
            Account = account,
            Amount = amount,
            Direction = direction
        });

    private void LogIfLargeAmount(long amount, string context)
    {
        if (amount > LargeAmountThreshold)
        {
            _logger?.LogWarning(
                "Montant élevé ({Amount} FCFA) : opération {Context}.", amount, context);
        }
    }

    private static string UserAccount(Guid userId) => $"user:{userId}";
    private static string EscrowAccount(Guid requestId) => $"escrow:{requestId}";

    private static void ApplyDebit(Wallet wallet, long amount)
    {
        if (wallet.Balance < amount)
        {
            throw LomeLifeException.Unprocessable("INSUFFICIENT_FUNDS",
                "Solde insuffisant pour cette opération.");
        }
        wallet.Balance -= amount;
        wallet.Version += 1;
        wallet.UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ApplyCredit(Wallet wallet, long amount)
    {
        wallet.Balance += amount;
        wallet.Version += 1;
        wallet.UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>Charge le wallet (création paresseuse avec capital de départ configuré).</summary>
    internal async Task<Wallet> EnsureWalletAsync(Guid userId, CancellationToken ct = default)
    {
        var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId, ct);
        if (wallet is null)
        {
            wallet = new Wallet { UserId = userId, Balance = _options.StartingBalance };
            _db.Wallets.Add(wallet);
            await _db.SaveChangesAsync(ct); // matérialise l'unicité avant les écritures liées
        }
        return wallet;
    }
}
