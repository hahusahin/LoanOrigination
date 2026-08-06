using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LoanOrigination.Identity;

/// <summary>
/// The entire public surface of the Identity module: how the host switches it on,
/// and nothing else. Every other type in this assembly stays internal, so the
/// compiler - not a review comment - is what keeps the module closed.
/// </summary>
public static class IdentityModule
{
    /// <summary>
    /// Registers everything the module needs in the host's container. The module
    /// owns these registrations; the composition root only calls this method.
    /// </summary>
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Empty on purpose: ASP.NET Core Identity and the user store arrive in 1.7.
        return services;
    }

    /// <summary>
    /// Wires the module into the request pipeline. This is where authentication
    /// and the module's endpoints will be mapped from 1.8 onwards.
    /// </summary>
    public static WebApplication UseIdentityModule(this WebApplication app)
    {
        return app;
    }
}
