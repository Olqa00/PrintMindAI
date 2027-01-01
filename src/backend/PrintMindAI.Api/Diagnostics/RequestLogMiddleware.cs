using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace PrintMindAI.Api.Diagnostics;

internal sealed class RequestLogMiddleware(RequestDelegate next, ILogger<RequestLogMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();
        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Trace-Id"] = traceId;
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Task.CompletedTask;
        });
        await next(context);

        if (context.Features.Get<IExceptionHandlerFeature>() is not null)
        {
            return;
        }

        var status = context.Response.StatusCode;
        var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Information;
        // Route templates exclude user input, raw paths and query strings.
        var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "unmatched";
        logger.Log(level, "HTTP {Method} {Route} returned {StatusCode} in {ElapsedMs} ms",
            context.Request.Method, route, status, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
}
