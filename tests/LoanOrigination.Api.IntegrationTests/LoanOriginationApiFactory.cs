using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LoanOrigination.Api.IntegrationTests;

/// <summary>
/// Boots the real application in memory: same startup path, same DI container,
/// same middleware pipeline, no socket. Only the configuration differs.
/// </summary>
public sealed class LoanOriginationApiFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// Overrides <c>ConnectionStrings:Postgres</c>. The default is well-formed but points
    /// nowhere, which is enough for tests that never reach the database.
    /// </summary>
    public string ConnectionString { get; init; } = "Host=localhost;Port=1;Database=unreachable";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Neither Development nor Production: the developer's user secrets stay out of the
        // test host, so a test can never silently run against the local database.
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:Postgres", ConnectionString);
    }
}
