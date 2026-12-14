using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Application.Services;

public interface IJobsService
{
    Task<MyJobsResponseDto> GetCatalogAsync(Guid userId, CancellationToken ct = default);
    Task<MyJobsResponseDto> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<ActivateJobResponseDto> ActivateAsync(Guid userId, string jobKey, CancellationToken ct = default);
}

/// <summary>
/// Métiers : catalogue statique (JobCatalog) + progression par personnage.
/// Un seul métier actif à la fois (CDC §5.4).
/// </summary>
public sealed class JobsService : IJobsService
{
    private readonly IAppDbContext _db;

    public JobsService(IAppDbContext db) => _db = db;

    public async Task<MyJobsResponseDto> GetCatalogAsync(Guid userId, CancellationToken ct = default)
    {
        var character = await GetCharacterAsync(userId, ct);

        var progress = await _db.CharacterJobs.AsNoTracking()
            .Where(cj => cj.CharacterId == character.Id)
            .ToDictionaryAsync(cj => cj.JobKey, StringComparer.OrdinalIgnoreCase, ct);

        var jobs = JobCatalog.All.Select(def =>
        {
            progress.TryGetValue(def.Key, out var p);
            return new JobResponseDto(
                def.Key, def.Name, def.Description, def.ProvidedServiceType,
                IsActive: string.Equals(character.ActiveJobKey, def.Key, StringComparison.OrdinalIgnoreCase),
                Reputation: p?.Reputation ?? 0,
                CompletedMissions: p?.CompletedMissions ?? 0);
        }).ToList();

        return new MyJobsResponseDto(character.ActiveJobKey, jobs);
    }

    public Task<MyJobsResponseDto> GetMineAsync(Guid userId, CancellationToken ct = default)
        => GetCatalogAsync(userId, ct);

    public async Task<ActivateJobResponseDto> ActivateAsync(Guid userId, string jobKey, CancellationToken ct = default)
    {
        var definition = JobCatalog.Find(jobKey)
            ?? throw LomeLifeException.Validation("Métier inconnu.",
                new FieldError("jobId", "unknown_job"));

        var character = await _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct)
            ?? throw LomeLifeException.NotFound("Personnage introuvable.");

        // Un seul métier actif à la fois : on remplace simplement le pointeur (CDC §5.4).
        // La progression de l'ancien métier est conservée dans CharacterJobs.
        character.ActiveJobKey = definition.Key;

        var progress = await _db.CharacterJobs
            .FirstOrDefaultAsync(cj => cj.CharacterId == character.Id && cj.JobKey == definition.Key, ct);
        if (progress is null)
        {
            progress = new CharacterJob { CharacterId = character.Id, JobKey = definition.Key };
            _db.CharacterJobs.Add(progress);
        }

        await _db.SaveChangesAsync(ct);
        return new ActivateJobResponseDto(definition.Key, progress.Reputation);
    }

    private async Task<Character> GetCharacterAsync(Guid userId, CancellationToken ct)
        => await _db.Characters.FirstOrDefaultAsync(c => c.UserId == userId, ct)
           ?? throw LomeLifeException.NotFound("Personnage introuvable.");
}
