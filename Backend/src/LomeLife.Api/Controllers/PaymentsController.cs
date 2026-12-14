using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

/// <summary>
/// Paiements : règlement d'une demande (requestId, escrow → prestataire)
/// ou virement direct entre joueurs. Idempotency-Key obligatoire (CDC §7.4).
/// </summary>
[Authorize]
[Route("api/payments")]
public sealed class PaymentsController : LomeLifeController
{
    private readonly IEconomyService _economy;

    public PaymentsController(IEconomyService economy) => _economy = economy;

    [HttpPost]
    public async Task<IActionResult> Pay(
        [FromBody] PaymentRequestDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
    {
        return await Idempotent(idempotency, "POST /api/payments", async token =>
        {
            var result = await _economy.PayAsync(CurrentUserId, dto, IdempotencyKey, token);
            return new IdempotentPayload(200, result);
        }, ct);
    }
}
