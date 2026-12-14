using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

/// <summary>
/// Demandes universelles de prestation (CDC §6) — cœur du jeu.
/// Machine à états : PUBLISHED → DIFFUSED → NEGOTIATING → RESERVED
/// → IN_PROGRESS → COMPLETED → PAID → RATED (+ CANCELLED / DISPUTED).
/// </summary>
[Authorize]
[Route("api/requests")]
public sealed class RequestsController : LomeLifeController
{
    private readonly IRequestService _requests;

    public RequestsController(IRequestService requests) => _requests = requests;

    /// <summary>Publie une demande de prestation. Idempotency-Key requis.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRequestDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
    {
        return await Idempotent(idempotency, "POST /api/requests", async token =>
        {
            var result = await _requests.CreateAsync(CurrentUserId, dto, token);
            return new IdempotentPayload(201, result);
        }, ct);
    }

    /// <summary>Liste les demandes du joueur (filtres state, serviceType, limit).</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? state,
        [FromQuery] string? serviceType,
        [FromQuery] int limit = 20,
        CancellationToken ct = default)
        => Envelope(await _requests.ListAsync(CurrentUserId, state, serviceType, limit, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        => Envelope(await _requests.GetAsync(CurrentUserId, id, ct));

    /// <summary>Le prestataire accepte la demande au montant indiqué.</summary>
    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(
        Guid id, [FromBody] AcceptRequestDto dto,
        [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "accept", idempotency,
            token => _requests.AcceptAsync(CurrentUserId, id, dto, token), ct);

    /// <summary>Contre-offre du prestataire.</summary>
    [HttpPost("{id:guid}/counter-offer")]
    public async Task<IActionResult> CounterOffer(
        Guid id, [FromBody] CounterOfferDto dto,
        [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "counter-offer", idempotency,
            token => _requests.CounterOfferAsync(CurrentUserId, id, dto, token), ct);

    /// <summary>Le client confirme → montant réservé (escrow).</summary>
    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(
        Guid id,
        [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "confirm", idempotency,
            token => _requests.ConfirmAsync(CurrentUserId, id, token), ct);

    /// <summary>Le prestataire démarre la prestation (RESERVED → IN_PROGRESS).</summary>
    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(
        Guid id, [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "start", idempotency,
            token => _requests.StartAsync(CurrentUserId, id, token), ct);

    /// <summary>Le prestataire déclare la prestation achevée.</summary>
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "complete", idempotency,
            token => _requests.CompleteAsync(CurrentUserId, id, token), ct);

    /// <summary>Annulation (client) ou retrait du prestataire (rediffusion).</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id, [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "cancel", idempotency,
            token => _requests.CancelAsync(CurrentUserId, id, token), ct);

    /// <summary>Ouverture d'un litige.</summary>
    [HttpPost("{id:guid}/dispute")]
    public async Task<IActionResult> Dispute(
        Guid id, [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "dispute", idempotency,
            token => _requests.DisputeAsync(CurrentUserId, id, token), ct);

    /// <summary>Notation (1-5) après paiement.</summary>
    [HttpPost("{id:guid}/rate")]
    public async Task<IActionResult> Rate(
        Guid id, [FromBody] RateRequestDto dto,
        [FromServices] IIdempotencyService idempotency, CancellationToken ct)
        => await Run(id, "rate", idempotency,
            token => _requests.RateAsync(CurrentUserId, id, dto, token), ct);

    private Task<IActionResult> Run(
        Guid id, string action, IIdempotencyService idempotency,
        Func<CancellationToken, Task<RequestResponseDto>> handler, CancellationToken ct)
        => Idempotent(idempotency, $"POST /api/requests/{id}/{action}", async token =>
        {
            var result = await handler(token);
            return new IdempotentPayload(200, result);
        }, ct);
}
