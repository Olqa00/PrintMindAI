using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace PrintMindAI.Api.Diagnostics;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        // Exception messages can contain SQL, credentials or user input.
        logger.LogError("Unhandled {ExceptionType} in request {TraceId}", exception.GetType().Name, traceId);
        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An unexpected error occurred.").ExecuteAsync(context);
        return true;
    }
}
