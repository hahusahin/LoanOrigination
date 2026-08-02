using Shouldly;

namespace LoanOrigination.Api.IntegrationTests;

public sealed class StartupTests
{
    /// <summary>
    /// appsettings.json ships the key with a blank value, so "missing" reaches the
    /// application as an empty string rather than as null.
    /// </summary>
    [Fact]
    public async Task Startup_refuses_a_blank_connection_string_and_says_how_to_set_one()
    {
        await using var factory = new LoanOriginationApiFactory { ConnectionString = string.Empty };

        var exception = Should.Throw<InvalidOperationException>(() => { factory.CreateClient(); });

        exception.Message.ShouldContain("user-secrets");
    }
}
