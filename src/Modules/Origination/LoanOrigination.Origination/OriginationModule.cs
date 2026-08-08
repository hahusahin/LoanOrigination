using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
        // Empty on purpose: the module has nothing to register yet. The DbContext
        // arrives in 1.3, the handlers in 1.4.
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
