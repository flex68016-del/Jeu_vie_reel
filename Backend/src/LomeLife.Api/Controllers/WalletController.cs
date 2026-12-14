using LomeLife.Application.Contracts;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

[Authorize]
[Route("api")]
public sealed class WalletController : LomeLifeController
{
    private readonly IEconomyService _economy;

    public WalletController(IEconomyService economy) => _economy = economy;

    /// <summary>Solde courant, devise (FCFA virtuel) — projection serveur.</summary>
    [HttpGet("wallet")]
    public async Task<IActionResult> Wallet(CancellationToken ct)
        => Envelope(await _economy.GetWalletAsync(CurrentUserId, ct));

    /// <summary>Historique paginé des transactions (?cursor=ISO8601&limit=20).</summary>
    [HttpGet("transactions")]
    public async Task<IActionResult> Transactions(
        [FromQuery] string? cursor,
        [FromQuery] int limit = 20,
        CancellationToken ct = default)
    {
        DateTime? parsed = null;
        if (!string.IsNullOrWhiteSpace(cursor)
            && DateTime.TryParse(cursor, out var c))
        {
            parsed = c;
        }
        var data = await _economy.ListTransactionsAsync(CurrentUserId, parsed, limit, ct);
        return Envelope(data);
    }
}
