using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

/// <summary>
/// Courses de zémidjan (CDC §9.1). Endpoint dédié pour compatibilité client,
/// implémenté comme alias du flux Requests — voir TransportService.
/// </summary>
[Authorize]
[Route("api/transport")]
public sealed class TransportController : LomeLifeController
{
    private readonly ITransportService _transport;

    public TransportController(ITransportService transport) => _transport = transport;

    [HttpPost("rides")]
    public async Task<IActionResult> CreateRide(
        [FromBody] CreateRideDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
    {
        return await Idempotent(idempotency, "POST /api/transport/rides", async token =>
        {
            var result = await _transport.CreateRideAsync(CurrentUserId, dto, token);
            return new IdempotentPayload(201, result);
        }, ct);
    }
}
