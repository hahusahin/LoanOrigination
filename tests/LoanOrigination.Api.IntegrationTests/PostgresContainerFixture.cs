using Testcontainers.PostgreSql;

namespace LoanOrigination.Api.IntegrationTests;

/// <summary>
/// Owns a throwaway PostgreSQL container for tests that need a real database.
/// The container is started once and torn down when the tests sharing it finish.
/// </summary>
public sealed class PostgresContainerFixture : IAsyncLifetime
{
    // Same image as compose.yml: tests must not pass against a version production never sees.
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    /// <summary>
    /// Points at a random free port, so a running compose stack never collides with a test run.
    /// Only valid after <see cref="InitializeAsync" /> has completed.
    /// </summary>
    public string ConnectionString => _container.GetConnectionString();

    public ValueTask InitializeAsync() => new(_container.StartAsync());

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}
