using Serilog.Context;

namespace LoanOrigination.Api.Middleware;

/// <summary>
/// Gives each request an id, and puts that id on every log entry the request
/// writes.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";
    private const int MaxLength = 64;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context);

        // Add the correlation id to the response headers when the response is about to start.
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // Anything logged before this scope is disposed carries the property,
        // including the summary written by UseSerilogRequestLogging.
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        var supplied = context.Request.Headers[HeaderName].ToString();

        return !string.IsNullOrWhiteSpace(supplied) && supplied.Length <= MaxLength
            ? supplied
            : Guid.NewGuid().ToString("N");
    }
}

public static class CorrelationIdMiddlewareExtensions
{
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app) =>
        app.UseMiddleware<CorrelationIdMiddleware>();
}
