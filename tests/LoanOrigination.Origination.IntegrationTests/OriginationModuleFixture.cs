using LoanOrigination.Origination;
using LoanOrigination.Origination.Data;
using LoanOrigination.Shared.Application;
using LoanOrigination.Shared.Multitenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace LoanOrigination.Origination.IntegrationTests;

/// <summary>
/// The module running against a real database, assembled exactly as the host assembles
/// it: AddCommandPipeline plus a tenant context from outside, AddOriginationModule from
/// within. Anything that only works because a test registered it by hand would not work
/// in the application, so nothing here is registered by hand except the tenant.
/// </summary>
public sealed class OriginationModuleFixture : IAsyncLifetime
{
    /// <summary>
    /// Stands in for the JWT claim that will answer this from 1.9.
    /// </summary>
    public static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    // Same image as compose.yml: tests must not pass against a version production never sees.
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    private ServiceProvider _services = null!;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = _container.GetConnectionString(),
            })
            .Build();

        _services = new ServiceCollection()
            .AddCommandPipeline()
            .AddScoped<ITenantContext, FixedTestTenantContext>()
            .AddOriginationModule(configuration)
            .BuildServiceProvider();

        // The application never migrates itself on startup, so the tests do it here - the
        // same command a deploy runs, against a database that lives for one test run.
        await using AsyncServiceScope scope = _services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<OriginationDbContext>().Database.MigrateAsync();
    }

    /// <summary>
    /// One scope per logical request, as in the application: a scope owns its DbContext,
    /// so reading in a second scope proves the row is in the database rather than still
    /// sitting in the change tracker.
    /// </summary>
    public AsyncServiceScope CreateScope() => _services.CreateAsyncScope();

    public async ValueTask DisposeAsync()
    {
        await _services.DisposeAsync();
        await _container.DisposeAsync();
    }

    private sealed class FixedTestTenantContext : ITenantContext
    {
        public Guid TenantId => OriginationModuleFixture.TenantId;
    }
}
