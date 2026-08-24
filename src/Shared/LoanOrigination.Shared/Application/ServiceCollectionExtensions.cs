using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace LoanOrigination.Shared.Application;

/// <summary>
/// How the command pipeline gets switched on. The split is deliberate: the host owns the
/// single dispatcher, each module owns its own handlers, and neither has to know the
/// other's registrations.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Called once by the composition root. Scoped rather than singleton: from 1.5 the
    /// decorators around it hold a transaction, and a transaction belongs to one request.
    /// </summary>
    public static IServiceCollection AddCommandPipeline(this IServiceCollection services)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();

        return services;
    }

    /// <summary>
    /// Called by a module for its own assembly. publicOnly: false is what makes this work
    /// at all - every type in a module is internal, which is the whole point of the module
    /// being one assembly, and a scan that only saw public types would find nothing.
    /// </summary>
    public static IServiceCollection AddCommandHandlersFrom(this IServiceCollection services, Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
            .AsImplementedInterfaces(serviceType =>
                serviceType.IsGenericType
                && serviceType.GetGenericTypeDefinition() == typeof(ICommandHandler<,>))
            .WithScopedLifetime());

        return services;
    }
}
