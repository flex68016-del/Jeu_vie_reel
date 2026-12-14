using LomeLife.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LomeLife.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Enregistre le DbContext. Provider sélectionné par Database:Provider :
    /// "Postgres" (défaut, Npgsql) ou "Sqlite" (tests / dev local).
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "Postgres";

        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                var conn = config.GetConnectionString("Sqlite")
                    ?? throw new InvalidOperationException("ConnectionStrings:Sqlite manquant.");
                options.UseSqlite(conn);
            }
            else
            {
                var conn = config.GetConnectionString("Postgres")
                    ?? Environment.GetEnvironmentVariable("ConnectionStrings__Postgres")
                    ?? throw new InvalidOperationException(
                        "ConnectionStrings:Postgres manquant (variable d'env ConnectionStrings__Postgres attendue).");
                options.UseNpgsql(conn);
            }
        });

        services.AddScoped<LomeLife.Application.Abstractions.IAppDbContext>(
            sp => sp.GetRequiredService<AppDbContext>());

        services.AddHostedService<HostedServices.RequestLifecycleService>();
        return services;
    }
}
