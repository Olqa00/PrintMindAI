using OpenTelemetry.Logs;
using OpenTelemetry.Resources;

namespace PrintMindAI.Api.Diagnostics;

internal static class DashboardLogging
{
    public static void AddDashboardLogging(this ILoggingBuilder logging, IConfiguration configuration)
    {
        var endpoint = configuration["PrintMind:Dashboard"] switch
        {
            null or "" => null,
            "Local" => "http://127.0.0.1:4317",
            "Container" => "http://dashboard:18889",
            _ => throw new InvalidOperationException("Unsupported dashboard mode.")
        };
        if (endpoint is null)
        {
            return;
        }

        var key = configuration["PRINTMIND_OTLP_KEY"];
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("Start the local dashboard before enabling log export.");
        }

        logging.AddFilter<OpenTelemetryLoggerProvider>((category, _) =>
            category == typeof(RequestLogMiddleware).FullName);
        logging.AddOpenTelemetry(options =>
        {
            options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("PrintMindAI.Api"));
            options.IncludeFormattedMessage = true;
            options.AddOtlpExporter(exporter =>
            {
                exporter.Endpoint = new Uri(endpoint);
                exporter.Headers = $"x-otlp-api-key={key}";
            });
        });
    }
}
