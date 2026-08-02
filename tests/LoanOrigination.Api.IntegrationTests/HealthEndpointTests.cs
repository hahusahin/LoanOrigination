using System.Net;
using Shouldly;

namespace LoanOrigination.Api.IntegrationTests;

/// <summary>
/// Both tests run against the same unreachable database on purpose: the pair is what
/// pins down the split between liveness and readiness.
/// </summary>
public sealed class HealthEndpointTests(LoanOriginationApiFactory factory)
    : IClassFixture<LoanOriginationApiFactory>
{
    [Fact]
    public async Task Liveness_stays_healthy_while_the_database_is_unreachable()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        // A failure here restarts the container, which cannot bring a database back.
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.ShouldBe("Healthy");
    }

    [Fact]
    public async Task Readiness_reports_unhealthy_while_the_database_is_unreachable()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        // A failure here only takes the instance out of the load balancer.
        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.ShouldBe("Unhealthy");
    }
}
