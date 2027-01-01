using Microsoft.Extensions.Options;

namespace PrintMindAI.Api.Diagnostics;

internal sealed class LocalRequestMiddleware(RequestDelegate next, IOptions<ResourceOptions> options, IHostApplicationLifetime lifetime)
{
    private readonly SemaphoreSlim writes = CreateGate(options.Value, lifetime);

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var origin = request.Headers.Origin.ToString();
        if (request.Host.Host is not ("localhost" or "127.0.0.1" or "[::1]")
            || (origin.Length > 0 && !string.Equals(origin, $"{request.Scheme}://{request.Host}", StringComparison.OrdinalIgnoreCase))
            || request.Headers["Sec-Fetch-Site"] == "cross-site")
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
        {
            await next(context);
            return;
        }

        if (request.HasJsonContentType())
        {
            if (request.ContentLength > options.Value.MaxJsonBytes)
            {
                context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
                return;
            }

            var feature = context.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();
            if (feature is { IsReadOnly: false })
            {
                feature.MaxRequestBodySize = Math.Min(feature.MaxRequestBodySize ?? long.MaxValue, options.Value.MaxJsonBytes);
            }
        }

        if (!writes.Wait(0))
        {
            context.Response.Headers.RetryAfter = "1";
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }

        try
        {
            await next(context);
        }
        finally
        {
            writes.Release();
        }
    }

    private static SemaphoreSlim CreateGate(ResourceOptions limits, IHostApplicationLifetime lifetime)
    {
        var gate = new SemaphoreSlim(limits.MaxConcurrentWrites);
        lifetime.ApplicationStopped.Register(gate.Dispose);
        return gate;
    }
}
