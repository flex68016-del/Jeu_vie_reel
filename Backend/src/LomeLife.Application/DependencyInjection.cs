using LomeLife.Application.Idempotency;
using LomeLife.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LomeLife.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICharacterService, CharacterService>();
        services.AddScoped<IJobsService, JobsService>();
        services.AddScoped<IRequestService, RequestService>();
        services.AddScoped<IEconomyService, EconomyService>();
        services.AddScoped<ITransportService, TransportService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IIdempotencyService, IdempotencyService>();
        return services;
    }
}
