using LoanOrigination.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the default logging providers; application code still uses ILogger<T>.
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

// Fail at startup rather than on the first request.
var postgresConnectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException(
        "Connection string 'Postgres' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:Postgres\" \"<value>\"");

// The "ready" tag keeps this check off the liveness endpoint below.
builder.Services.AddHealthChecks()
    .AddNpgSql(postgresConnectionString, name: "postgres", tags: ["ready"]);

var app = builder.Build();

// Ahead of request logging, so the summary entry below carries the id too.
app.UseCorrelationId();

// One summary entry per request, instead of the framework's several.
app.UseSerilogRequestLogging();

// Liveness: runs no checks on purpose. A failure here restarts the container,
// which cannot fix a dependency that is down.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });

// Readiness: a failure here only removes the instance from the load balancer.
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
});

app.Run();
