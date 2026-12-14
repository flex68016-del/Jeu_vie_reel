using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Application.Services;

public interface ICharacterService
{
    Task<CharacterResponseDto> GetMeAsync(Guid userId, CancellationToken ct = default);
    Task<CharacterResponseDto> UpdateMeAsync(Guid userId, UpdateCharacterRequestDto dto, CancellationToken ct = default);
    Task<CharacterResponseDto> GetByIdAsync(Guid characterId, CancellationToken ct = default);
}

public sealed class CharacterService : ICharacterService
{
    private readonly IAppDbContext _db;

    public CharacterService(IAppDbContext db) => _db = db;

    public async Task<CharacterResponseDto> GetMeAsync(Guid userId, CancellationToken ct = default)
    {
        var character = await _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct)
            ?? throw LomeLifeException.NotFound("Personnage introuvable.");
        return ToDto(character);
    }

    public async Task<CharacterResponseDto> UpdateMeAsync(Guid userId, UpdateCharacterRequestDto dto, CancellationToken ct = default)
    {
        var character = await _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct)
            ?? throw LomeLifeException.NotFound("Personnage introuvable.");

        if (dto.DisplayName is not null)
        {
            var name = dto.DisplayName.Trim();
            if (name.Length is < 1 or > 24)
            {
                throw LomeLifeException.Validation("displayName invalide.",
                    new FieldError("displayName", "length_must_be_1_24"));
            }
            character.DisplayName = name;
        }

        if (dto.SkinTone is < 0 or > 15)
        {
            throw LomeLifeException.Validation("skinTone invalide.",
                new FieldError("skinTone", "must_be_0_15"));
        }
        if (dto.SkinTone.HasValue) character.SkinTone = dto.SkinTone;

        if (dto.Outfit is { Length: > 64 })
        {
            throw LomeLifeException.Validation("outfit trop long.",
                new FieldError("outfit", "max_length_64"));
        }
        if (dto.Outfit is not null) character.Outfit = dto.Outfit;

        await _db.SaveChangesAsync(ct);
        return ToDto(character);
    }

    public async Task<CharacterResponseDto> GetByIdAsync(Guid characterId, CancellationToken ct = default)
    {
        var character = await _db.Characters.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == characterId, ct)
            ?? throw LomeLifeException.NotFound("Personnage introuvable.");
        return ToDto(character);
    }

    internal static CharacterResponseDto ToDto(Character c) => new(
        c.Id, c.DisplayName, c.SkinTone, c.Outfit, c.ActiveJobKey, c.Level);
}
