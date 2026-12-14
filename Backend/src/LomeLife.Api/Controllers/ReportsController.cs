using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

/// <summary>Modération : signalement (CDC §10.4).</summary>
[Authorize]
[Route("api")]
public sealed class ReportsController : LomeLifeController
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports) => _reports = reports;

    [HttpPost("reports")]
    public async Task<IActionResult> Create(
        [FromBody] CreateReportDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
    {
        return await Idempotent(idempotency, "POST /api/reports", async token =>
        {
            var result = await _reports.CreateAsync(CurrentUserId, dto, token);
            return new IdempotentPayload(201, result);
        }, ct);
    }
}

/// <summary>Consultation admin des signalements (RBAC Admin).</summary>
[Authorize(Roles = "Admin")]
[Route("api/admin")]
public sealed class AdminReportsController : LomeLifeController
{
    private readonly IReportService _reports;

    public AdminReportsController(IReportService reports) => _reports = reports;

    [HttpGet("reports")]
    public async Task<IActionResult> List([FromQuery] int limit = 100, CancellationToken ct = default)
        => Envelope(await _reports.ListForAdminAsync(limit, ct));
}
