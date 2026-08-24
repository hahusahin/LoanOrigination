using LoanOrigination.Origination.Data;
using LoanOrigination.Shared.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LoanOrigination.Origination;

/// <summary>
/// The entire public surface of the Origination module: how the host switches it
/// on, and nothing else. Every other type in this assembly stays internal, so the
/// compiler - not a review comment - is what keeps the module closed.
/// </summary>
public static class OriginationModule
{
    /// <summary>
    /// Registers everything the module needs in the host's container. The module
    /// owns these registrations; the composition root only calls this method.
    /// </summary>
    public static IServiceCollection AddOriginationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // TryAdd, because the host or another module may have registered it already.
        services.TryAddSingleton(TimeProvider.System);

        // The module registers its own handlers; the dispatcher that finds them belongs
        // to the host. Adding a slice means adding a file, never editing this method.
        services.AddCommandHandlersFrom(typeof(OriginationModule).Assembly);
        services.AddSingleton<AuditableEntityInterceptor>();

        services.AddDbContext<OriginationDbContext>((serviceProvider, options) => options
            .UseNpgsql(
                configuration.GetConnectionString("Postgres"),
                npgsql => npgsql.MigrationsHistoryTable(
                    // Each module keeps its migration history inside its own schema, so
                    // the modules can be migrated independently and never read each
                    // other's record of what has already run.
                    HistoryRepository.DefaultTableName,
                    OriginationDbContext.Schema))
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>()));

        return services;
    }

    /// <summary>
    /// Wires the module into the request pipeline. This is where the module's
    /// endpoints will be mapped from 1.6 onwards.
    /// </summary>
    public static WebApplication UseOriginationModule(this WebApplication app)
    {
        return app;
    }
}
