using LoanOrigination.Api.Configuration;
using LoanOrigination.Api.Middleware;
using LoanOrigination.Api.Multitenancy;
using LoanOrigination.Identity;
using LoanOrigination.Origination;
using LoanOrigination.Shared.Application;
using LoanOrigination.Shared.Multitenancy;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the default logging providers; application code still uses ILogger<T>.
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

// Fail at startup rather than on the first request.
string postgresConnectionString = builder.Configuration.GetRequiredConnectionString("Postgres");

// The "ready" tag keeps this check off the liveness endpoint below.
builder.Services.AddHealthChecks()
    .AddNpgSql(postgresConnectionString, name: "postgres", tags: ["ready"]);

// This file is the composition root: the one place the object graph is assembled.
// Each module owns its own registrations and exposes a single entry point, so this
// file stays a table of contents instead of growing into a list of every service.

// Scoped, although today's answer is a constant: from 1.9 it is read per request out of
// the caller's token
builder.Services.AddScoped<ITenantContext, FixedTenantContext>();

// One dispatcher for the whole application: every module's handlers are found through
// it, and from 1.5 the decorators around it apply to all of them at once.
builder.Services.AddCommandPipeline();

builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddOriginationModule(builder.Configuration);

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

// The other half of the module contract: each module wires itself into the
// request pipeline. Empty today, this is where module endpoints get mapped.
app.UseIdentityModule();
app.UseOriginationModule();

app.Run();
