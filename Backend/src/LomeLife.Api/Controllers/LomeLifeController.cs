using System.Security.Claims;
using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

/// <summary>Base : utilisateur courant + exécution idempotente.</summary>
[ApiController]
public abstract class LomeLifeController : ControllerBase
{
    /// <summary>UserId du JWT (claim NameIdentifier).</summary>
    protected Guid CurrentUserId
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
        }
    }

    protected string IdempotencyKey => Request.Headers["Idempotency-Key"].FirstOrDefault() ?? string.Empty;

    /// <summary>
    /// Exécute une action sensible à effet de bord sous clé d'idempotence.
    /// La réponse stockée est rejouée telle quelle (même statut + corps).
    /// </summary>
    protected async Task<IActionResult> Idempotent(
        [FromServices] IIdempotencyService idempotency,
        string endpoint,
        Func<CancellationToken, Task<IdempotentPayload>> action,
        CancellationToken ct)
    {
        var result = await idempotency.ExecuteAsync(endpoint, IdempotencyKey, CurrentUserId, action, ct);
        return new ContentResult
        {
            Content = result.Json,
            ContentType = "application/json; charset=utf-8",
            StatusCode = result.StatusCode
        };
    }

    protected IActionResult Envelope<T>(T data, int statusCode = 200)
        => StatusCode(statusCode, ApiResponse<T>.Ok(data));
}
