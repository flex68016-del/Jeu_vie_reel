using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

[Authorize]
[Route("api/jobs")]
public sealed class JobsController : LomeLifeController
{
    private readonly IJobsService _jobs;

    public JobsController(IJobsService jobs) => _jobs = jobs;

    /// <summary>Catalogue des métiers + état de déblocage du joueur.</summary>
    [HttpGet]
    public async Task<IActionResult> Catalog(CancellationToken ct)
        => Envelope(await _jobs.GetCatalogAsync(CurrentUserId, ct));

    /// <summary>Un seul métier actif à la fois (CDC §5.4).</summary>
    [HttpPost("activate")]
    public async Task<IActionResult> Activate(
        [FromBody] ActivateJobRequestDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
    {
        return await Idempotent(idempotency, "POST /api/jobs/activate", async token =>
        {
            var result = await _jobs.ActivateAsync(CurrentUserId, dto.JobId, token);
            return new IdempotentPayload(200, result);
        }, ct);
    }

    /// <summary>Mes métiers, compétences et réputation par métier.</summary>
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
        => Envelope(await _jobs.GetMineAsync(CurrentUserId, ct));
}
