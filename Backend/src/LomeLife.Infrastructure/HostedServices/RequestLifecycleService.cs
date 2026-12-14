using LomeLife.Application.Abstractions;
using LomeLife.Domain;
using LomeLife.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LomeLife.Infrastructure.HostedServices;

/// <summary>
/// Cycle de vie des demandes (Workers — ARCHITECTURE.md §5) :
/// 1. Diffusion : PUBLISHED → DIFFUSED après Requests:DiffusionDelaySeconds.
/// 2. PNJ de secours (CDC §6.2) : les demandes sans réponse humaine après
///    Requests:PnjDelaySeconds sont marquées IsPnjEligible.
/// Règle absolue : une demande déjà assignée à un joueur (ProviderCharacterId
/// non null, état ≥ NEGOTIATING) n'est JAMAIS marquée — le PNJ ne détourne
/// pas une demande acceptée par un joueur qualifié.
/// </summary>
public sealed class RequestLifecycleService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<RequestLifecycleService> _logger;

    public RequestLifecycleService(
        IServiceScopeFactory scopeFactory,
        IConfiguration config,
        ILogger<RequestLifecycleService> logger)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
    }

    private int ReadInt(string key, int fallback)
        => int.TryParse(_config[key], out var v) ? v : fallback;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var pollSeconds = Math.Max(1, ReadInt("Requests:PollSeconds", 5));
        var diffusionDelay = TimeSpan.FromSeconds(Math.Max(0, ReadInt("Requests:DiffusionDelaySeconds", 5)));
        var pnjDelay = TimeSpan.FromSeconds(Math.Max(1, ReadInt("Requests:PnjDelaySeconds", 30)));

        _logger.LogInformation(
            "RequestLifecycleService démarré (poll={Poll}s, diffusion={Diff}s, pnj={Pnj}s).",
            pollSeconds, diffusionDelay.TotalSeconds, pnjDelay.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
                var now = DateTime.UtcNow;

                // 1) Diffusion des demandes publiées
                var toDiffuse = await db.Requests
                    .Where(r => r.State == RequestState.PUBLISHED
                                && r.CreatedAtUtc <= now - diffusionDelay)
                    .Take(200)
                    .ToListAsync(stoppingToken);

                foreach (var r in toDiffuse)
                {
                    RequestStateMachine.Transition(r, RequestState.DIFFUSED);
                    r.DiffusedAtUtc = now;
                }

                // 2) Éligibilité PNJ : uniquement les demandes SANS prestataire humain.
                var pnjEligible = await db.Requests
                    .Where(r => (r.State == RequestState.PUBLISHED || r.State == RequestState.DIFFUSED)
                                && r.ProviderCharacterId == null
                                && !r.IsPnjEligible
                                && r.CreatedAtUtc <= now - pnjDelay)
                    .Take(200)
                    .ToListAsync(stoppingToken);

                foreach (var r in pnjEligible)
                {
                    r.IsPnjEligible = true;
                    r.UpdatedAtUtc = now;
                }

                var changed = toDiffuse.Count + pnjEligible.Count;
                if (changed > 0)
                {
                    await db.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation(
                        "Cycle lifecycle : {Diffused} diffusées, {Pnj} éligibles PNJ.",
                        toDiffuse.Count, pnjEligible.Count);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur dans RequestLifecycleService.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(pollSeconds), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
