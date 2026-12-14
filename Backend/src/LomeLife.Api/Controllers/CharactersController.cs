using LomeLife.Application.Contracts;
using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LomeLife.Api.Controllers;

[Authorize]
[Route("api/characters")]
public sealed class CharactersController : LomeLifeController
{
    private readonly ICharacterService _characters;

    public CharactersController(ICharacterService characters) => _characters = characters;

    /// <summary>Personnage du joueur authentifié.</summary>
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
        => Envelope(await _characters.GetMeAsync(CurrentUserId, ct));

    /// <summary>Mise à jour de l'apparence / identité du personnage. Idempotency-Key requis.</summary>
    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMe(
        [FromBody] UpdateCharacterRequestDto dto,
        [FromServices] IIdempotencyService idempotency,
        CancellationToken ct)
        => await Idempotent(idempotency, "PATCH /api/characters/me", async token =>
        {
            var result = await _characters.UpdateMeAsync(CurrentUserId, dto, token);
            return new IdempotentPayload(200, result);
        }, ct);

    /// <summary>Personnage public par id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Envelope(await _characters.GetByIdAsync(id, ct));
}
