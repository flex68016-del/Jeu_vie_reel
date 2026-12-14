using LomeLife.Api.Security;
using LomeLife.Application.Contracts;
using LomeLife.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LomeLife.Api.Controllers;

[Route("api/auth")]
public sealed class AuthController : LomeLifeController
{
    private readonly IAuthService _auth;
    private readonly TokenService _tokens;

    public AuthController(IAuthService auth, TokenService tokens)
    {
        _auth = auth;
        _tokens = tokens;
    }

    /// <summary>Inscription : compte + personnage initial. Retourne un JWT.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 201)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto, CancellationToken ct)
    {
        var (user, character) = await _auth.RegisterAsync(dto, ct);
        var token = _tokens.Issue(user, character);
        return Envelope(new AuthResponseDto(user.Id, token, character.Id), 201);
    }

    /// <summary>Connexion : retourne un JWT (sessionToken).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var user = await _auth.LoginAsync(dto, ct);
        var character = await _auth.GetCharacterAsync(user.Id, ct);
        var token = _tokens.Issue(user, character);
        return Envelope(new AuthResponseDto(user.Id, token, character?.Id));
    }
}
