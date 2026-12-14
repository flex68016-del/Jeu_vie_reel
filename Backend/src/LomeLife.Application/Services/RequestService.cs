using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LomeLife.Application.Services;

public interface IRequestService
{
    Task<RequestResponseDto> CreateAsync(Guid userId, CreateRequestDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<RequestResponseDto>> ListAsync(Guid userId, string? state, string? serviceType, int limit, CancellationToken ct = default);
    Task<RequestResponseDto> GetAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> AcceptAsync(Guid userId, Guid requestId, AcceptRequestDto dto, CancellationToken ct = default);
    Task<RequestResponseDto> CounterOfferAsync(Guid userId, Guid requestId, CounterOfferDto dto, CancellationToken ct = default);
    Task<RequestResponseDto> ConfirmAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> StartAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> CompleteAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> CancelAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> DisputeAsync(Guid userId, Guid requestId, CancellationToken ct = default);
    Task<RequestResponseDto> RateAsync(Guid userId, Guid requestId, RateRequestDto dto, CancellationToken ct = default);
}

/// <summary>
/// Cœur du jeu : machine à états des demandes (CDC §6.1).
/// Les méthodes mutantes à effet financier (Confirm/Cancel) garantissent leur
/// propre atomicité via BeginTransactionIfNeededAsync : la transaction est
/// partagée avec IIdempotencyService quand elle existe déjà, sinon ouverte
/// ici — transition d'état, wallet et ledger commitent toujours ensemble.
/// </summary>
public sealed class RequestService : IRequestService
{
    private const long MaxAmount = 100_000_000; // plafond anti-inflation (CDC §7.3)
    private const long LargeAmountThreshold = 1_000_000; // seuil de log sécurité (montants suspects)

    private readonly IAppDbContext _db;
    private readonly IEconomyService _economy;
    private readonly ILogger<RequestService>? _logger;

    public RequestService(IAppDbContext db, IEconomyService economy, ILogger<RequestService>? logger = null)
    {
        _db = db;
        _economy = economy;
        _logger = logger;
    }

    // ------------------------------------------------------------------
    // Lecture / création
    // ------------------------------------------------------------------
    public async Task<RequestResponseDto> CreateAsync(Guid userId, CreateRequestDto dto, CancellationToken ct = default)
    {
        var character = await GetCharacterAsync(userId, ct);

        var serviceType = (dto.ServiceType ?? string.Empty).Trim().ToLowerInvariant();
        if (!ServiceTypes.All.Contains(serviceType))
        {
            throw LomeLifeException.Validation("Type de service inconnu.",
                new FieldError("serviceType", "must_be_one_of_transport_mission_repair_other"));
        }

        var description = (dto.Description ?? string.Empty).Trim();
        if (description.Length is < 1 or > 1000)
        {
            throw LomeLifeException.Validation("Description requise (1-1000 caractères).",
                new FieldError("description", "length_must_be_1_1000"));
        }

        if (dto.ProposedAmount <= 0 || dto.ProposedAmount > MaxAmount)
        {
            throw LomeLifeException.Validation("Montant proposé invalide (entier FCFA > 0).",
                new FieldError("proposedAmount", "must_be_positive_integer"));
        }

        ValidateLabel(dto.PickupLabel, "pickupLabel");
        ValidateLabel(dto.DestinationLabel, "destinationLabel");

        var request = new Request
        {
            ClientCharacterId = character.Id,
            ServiceType = serviceType,
            Description = description,
            ProposedAmount = dto.ProposedAmount,
            PickupLabel = dto.PickupLabel?.Trim(),
            DestinationLabel = dto.DestinationLabel?.Trim(),
            State = RequestState.PUBLISHED
        };

        _db.Requests.Add(request);
        await _db.SaveChangesAsync(ct);

        return ToDto(request);
    }

    public async Task<IReadOnlyList<RequestResponseDto>> ListAsync(
        Guid userId, string? state, string? serviceType, int limit, CancellationToken ct = default)
    {
        var character = await GetCharacterAsync(userId, ct);
        limit = Math.Clamp(limit, 1, 100);

        var query = _db.Requests.AsNoTracking()
            .Where(r => r.ClientCharacterId == character.Id || r.ProviderCharacterId == character.Id);

        if (!string.IsNullOrWhiteSpace(state)
            && Enum.TryParse<RequestState>(state.Trim().ToUpperInvariant(), out var parsed))
        {
            query = query.Where(r => r.State == parsed);
        }
        if (!string.IsNullOrWhiteSpace(serviceType))
        {
            query = query.Where(r => r.ServiceType == serviceType.Trim().ToLowerInvariant());
        }

        var rows = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Take(limit)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<RequestResponseDto> GetAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        var (character, request) = await LoadParticipantAsync(userId, requestId, ct);
        return ToDto(request);
    }

    // ------------------------------------------------------------------
    // Négociation (prestataire)
    // ------------------------------------------------------------------
    public async Task<RequestResponseDto> AcceptAsync(
        Guid userId, Guid requestId, AcceptRequestDto dto, CancellationToken ct = default)
    {
        var provider = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        EnsureProviderEligible(provider, request);
        EnsureOpenForProvider(request, provider.Id);

        if (dto.Amount <= 0 || dto.Amount > MaxAmount)
        {
            throw LomeLifeException.Validation("Montant accepté invalide.",
                new FieldError("amount", "must_be_positive_integer"));
        }

        request.ProviderCharacterId = provider.Id;
        request.AgreedAmount = dto.Amount;
        request.CounterAmount = null;
        request.CounterMessage = null;

        // NEGOTIATING → NEGOTIATING (ré-acceptation) : pas de transition.
        if (request.State != RequestState.NEGOTIATING)
        {
            RequestStateMachine.Transition(request, RequestState.NEGOTIATING);
        }

        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    public async Task<RequestResponseDto> CounterOfferAsync(
        Guid userId, Guid requestId, CounterOfferDto dto, CancellationToken ct = default)
    {
        var provider = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        EnsureProviderEligible(provider, request);

        if (request.ProviderCharacterId is not null && request.ProviderCharacterId != provider.Id)
        {
            throw LomeLifeException.Conflict("REQUEST_ALREADY_CLAIMED",
                "Cette demande est déjà prise en charge par un autre prestataire.");
        }

        if (dto.Amount <= 0 || dto.Amount > MaxAmount)
        {
            throw LomeLifeException.Validation("Montant de la contre-offre invalide.",
                new FieldError("amount", "must_be_positive_integer"));
        }
        if (dto.Message is { Length: > 280 })
        {
            throw LomeLifeException.Validation("Message trop long (280 max).",
                new FieldError("message", "max_length_280"));
        }

        request.ProviderCharacterId ??= provider.Id;
        request.CounterAmount = dto.Amount;
        request.CounterMessage = dto.Message?.Trim();

        if (request.State != RequestState.NEGOTIATING)
        {
            RequestStateMachine.Transition(request, RequestState.NEGOTIATING);
        }

        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    // ------------------------------------------------------------------
    // Confirmation client → réservation escrow
    // ------------------------------------------------------------------
    public async Task<RequestResponseDto> ConfirmAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        // Atomicité financière : transition d'état + débit wallet + écritures ledger
        // dans UNE transaction. Si appelée via IIdempotencyService, la transaction est
        // déjà ouverte — BeginTransactionIfNeededAsync ne l'imbrique pas.
        await using var tx = await _db.BeginTransactionIfNeededAsync(ct);

        var character = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        if (request.ClientCharacterId != character.Id)
        {
            _logger?.LogWarning(
                "IDOR suspect : utilisateur {UserId} tente de confirmer la demande {RequestId} d'un autre client.",
                userId, requestId);
            throw LomeLifeException.Forbidden("Seul le client peut confirmer cette demande.");
        }

        var finalAmount = request.CounterAmount ?? request.AgreedAmount ?? request.ProposedAmount;
        if (finalAmount <= 0)
        {
            throw LomeLifeException.Unprocessable("NO_AMOUNT", "Aucun montant à réserver.");
        }
        if (finalAmount > LargeAmountThreshold)
        {
            _logger?.LogWarning(
                "Montant élevé réservé : {Amount} FCFA sur la demande {RequestId} (client {UserId}).",
                finalAmount, requestId, userId);
        }

        request.AgreedAmount = finalAmount;
        RequestStateMachine.Transition(request, RequestState.RESERVED);

        // Réservation du montant côté serveur (solde insuffisant → 422, rollback global).
        await _economy.ReserveAsync(request, ct);

        await _db.SaveChangesAsync(ct);
        if (tx is not null)
        {
            await tx.CommitAsync(ct);
        }
        return ToDto(request);
    }

    // ------------------------------------------------------------------
    // Exécution
    // ------------------------------------------------------------------
    public async Task<RequestResponseDto> StartAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        var provider = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");
        EnsureIsProvider(request, provider.Id);

        RequestStateMachine.Transition(request, RequestState.IN_PROGRESS);
        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    public async Task<RequestResponseDto> CompleteAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        var provider = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");
        EnsureIsProvider(request, provider.Id);

        RequestStateMachine.Transition(request, RequestState.COMPLETED);
        request.CompletedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    // ------------------------------------------------------------------
    // Annulation / litige / notation
    // ------------------------------------------------------------------
    public async Task<RequestResponseDto> CancelAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        // Atomicité : transition + remboursement escrow + ledger dans une transaction
        // (partagée avec IIdempotencyService quand l'appel vient du contrôleur).
        await using var tx = await _db.BeginTransactionIfNeededAsync(ct);

        var character = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        var isClient = request.ClientCharacterId == character.Id;
        var isProvider = request.ProviderCharacterId == character.Id;
        if (!isClient && !isProvider)
        {
            throw LomeLifeException.NotFound("Demande introuvable.");
        }

        switch (request.State)
        {
            case RequestState.PUBLISHED:
            case RequestState.DIFFUSED:
            case RequestState.NEGOTIATING:
                if (isClient)
                {
                    RequestStateMachine.Transition(request, RequestState.CANCELLED);
                }
                else
                {
                    // Le prestataire se retire : la demande est rediffusée sans lui.
                    request.ProviderCharacterId = null;
                    request.AgreedAmount = null;
                    request.CounterAmount = null;
                    request.CounterMessage = null;
                    RequestStateMachine.Transition(request, RequestState.DIFFUSED);
                }
                break;

            case RequestState.RESERVED:
                if (!isClient)
                {
                    throw LomeLifeException.Forbidden("Seul le client peut annuler une demande réservée.");
                }
                // Remboursement escrow → client, atomique avec l'annulation.
                await _economy.RefundAsync(request, ct);
                RequestStateMachine.Transition(request, RequestState.CANCELLED);
                break;

            default:
                throw LomeLifeException.Unprocessable("CANNOT_CANCEL",
                    "Cette demande ne peut plus être annulée (utilisez /dispute pour un litige).");
        }

        await _db.SaveChangesAsync(ct);
        if (tx is not null)
        {
            await tx.CommitAsync(ct);
        }
        return ToDto(request);
    }

    public async Task<RequestResponseDto> DisputeAsync(Guid userId, Guid requestId, CancellationToken ct = default)
    {
        var character = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        var isParticipant = request.ClientCharacterId == character.Id
            || request.ProviderCharacterId == character.Id;
        if (!isParticipant)
        {
            throw LomeLifeException.NotFound("Demande introuvable.");
        }

        RequestStateMachine.Transition(request, RequestState.DISPUTED);
        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    public async Task<RequestResponseDto> RateAsync(
        Guid userId, Guid requestId, RateRequestDto dto, CancellationToken ct = default)
    {
        var character = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        if (request.State != RequestState.PAID)
        {
            throw LomeLifeException.Unprocessable("NOT_RATABLE",
                "Seules les demandes payées peuvent être notées.");
        }
        if (dto.Score is < 1 or > 5)
        {
            throw LomeLifeException.Validation("Note invalide (1 à 5).",
                new FieldError("score", "must_be_1_5"));
        }

        var isClient = request.ClientCharacterId == character.Id;
        var isProvider = request.ProviderCharacterId == character.Id;
        if (!isClient && !isProvider)
        {
            throw LomeLifeException.NotFound("Demande introuvable.");
        }

        if (isClient)
        {
            if (request.ClientScore.HasValue)
            {
                throw LomeLifeException.Conflict("ALREADY_RATED", "Vous avez déjà noté cette prestation.");
            }
            request.ClientScore = dto.Score;
            // Le client évalue le prestataire → réputation du métier requis.
            var jobKey = JobCatalog.RequiredJobFor(request.ServiceType);
            var providerJob = await _db.CharacterJobs
                .FirstOrDefaultAsync(cj => cj.CharacterId == request.ProviderCharacterId && cj.JobKey == jobKey, ct);
            if (providerJob is not null)
            {
                providerJob.Reputation = Math.Clamp(
                    providerJob.Reputation + (dto.Score >= 4 ? 10 : dto.Score <= 2 ? -10 : 0), 0, 100);
            }
            RequestStateMachine.Transition(request, RequestState.RATED);
        }
        else
        {
            if (request.ProviderScore.HasValue)
            {
                throw LomeLifeException.Conflict("ALREADY_RATED", "Vous avez déjà noté cette prestation.");
            }
            request.ProviderScore = dto.Score;
        }

        await _db.SaveChangesAsync(ct);
        return ToDto(request);
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------
    private async Task<Character> GetCharacterAsync(Guid userId, CancellationToken ct)
        => await _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct)
           ?? throw LomeLifeException.NotFound("Personnage introuvable.");

    private async Task<(Character Character, Request Request)> LoadParticipantAsync(
        Guid userId, Guid requestId, CancellationToken ct)
    {
        var character = await GetCharacterAsync(userId, ct);
        var request = await _db.Requests.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw LomeLifeException.NotFound("Demande introuvable.");

        if (request.ClientCharacterId != character.Id && request.ProviderCharacterId != character.Id)
        {
            // IDOR : la demande existe mais n'appartient pas à ce joueur.
            _logger?.LogWarning(
                "IDOR suspect : utilisateur {UserId} tente d'accéder à la demande {RequestId} dont il n'est pas partie.",
                userId, requestId);
            throw LomeLifeException.NotFound("Demande introuvable.");
        }
        return (character, request);
    }

    private void EnsureIsProvider(Request request, Guid providerCharacterId)
    {
        if (request.ProviderCharacterId != providerCharacterId)
        {
            throw LomeLifeException.Forbidden("Seul le prestataire assigné peut effectuer cette action.");
        }
    }

    private void EnsureOpenForProvider(Request request, Guid providerCharacterId)
    {
        var open = request.State is RequestState.PUBLISHED or RequestState.DIFFUSED;
        var renegotiating = request.State == RequestState.NEGOTIATING
            && request.ProviderCharacterId == providerCharacterId;
        if (!open && !renegotiating)
        {
            throw LomeLifeException.Unprocessable("REQUEST_NOT_OPEN",
                $"La demande n'est plus ouverte aux prestataires (état : {request.State}).");
        }
    }

    private void EnsureProviderEligible(Character provider, Request request)
    {
        var requiredJob = JobCatalog.RequiredJobFor(request.ServiceType);
        if (!string.Equals(provider.ActiveJobKey, requiredJob, StringComparison.OrdinalIgnoreCase))
        {
            throw LomeLifeException.Unprocessable("JOB_REQUIRED",
                $"Le métier « {requiredJob} » doit être actif pour fournir ce service.");
        }
        if (request.ClientCharacterId == provider.Id)
        {
            throw LomeLifeException.Validation("Impossible de fournir sa propre demande.",
                new FieldError("requestId", "cannot_serve_own_request"));
        }
    }

    private static void ValidateLabel(string? label, string field)
    {
        if (label is { Length: > 120 })
        {
            throw LomeLifeException.Validation($"{field} trop long (120 max).",
                new FieldError(field, "max_length_120"));
        }
    }

    internal static RequestResponseDto ToDto(Request r) => new(
        r.Id, r.State.ToString(), r.ServiceType,
        r.PickupLabel, r.DestinationLabel, r.Description,
        r.ProposedAmount, r.AgreedAmount, r.CounterAmount, r.CounterMessage,
        r.ClientCharacterId, r.ProviderCharacterId, r.IsPnjEligible,
        r.ClientScore, r.ProviderScore,
        r.CreatedAtUtc, r.UpdatedAtUtc, r.DiffusedAtUtc, r.CompletedAtUtc, r.PaidAtUtc);
}
