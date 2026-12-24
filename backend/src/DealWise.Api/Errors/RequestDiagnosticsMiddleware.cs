using System.Diagnostics;

namespace DealWise.Api.Errors;

internal sealed class RequestDiagnosticsMiddleware(
    RequestDelegate next, ILogger<RequestDiagnosticsMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var traceId = context.TraceIdentifier;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Correlation-ID"] = traceId;
            return Task.CompletedTask;
        });

        await next(context);

        // Use route templates so query strings and actual resource identifiers stay private.
        var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "unmatched";
        logger.LogInformation(
            "Request {TraceId} {Method} {Route} returned {StatusCode} in {ElapsedMs} ms",
            traceId, context.Request.Method, route, context.Response.StatusCode,
            Stopwatch.GetElapsedTime(started).TotalMilliseconds);
    }
}
