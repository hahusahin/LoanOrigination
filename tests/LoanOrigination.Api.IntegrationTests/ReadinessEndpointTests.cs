using System.Net;
using Shouldly;

namespace LoanOrigination.Api.IntegrationTests;

/// <summary>
/// The counterpart to <see cref="HealthEndpointTests" />: same endpoint, but the database
/// really is there. Nothing is faked — the health check opens a genuine connection.
/// </summary>
public sealed class ReadinessEndpointTests(PostgresContainerFixture postgres)
    : IClassFixture<PostgresContainerFixture>, IAsyncDisposable
{
    // The container is already running: xUnit initialises a class fixture before it
    // constructs the test class.
    private readonly LoanOriginationApiFactory _factory = new()
    {
        ConnectionString = postgres.ConnectionString,
    };

    [Fact]
    public async Task Readiness_reports_healthy_against_a_real_database()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.ShouldBe("Healthy");
    }

    public ValueTask DisposeAsync() => _factory.DisposeAsync();
}
