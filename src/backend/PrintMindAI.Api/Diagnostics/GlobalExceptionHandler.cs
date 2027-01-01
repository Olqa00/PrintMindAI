using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace PrintMindAI.Api.Diagnostics;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        if (exception is BadHttpRequestException badRequest && badRequest.StatusCode is >= 400 and < 500)
        {
            logger.LogWarning("Rejected request {TraceId} with status {StatusCode}", traceId, badRequest.StatusCode);
            await Results.Problem(statusCode: badRequest.StatusCode, title: "Invalid request.").ExecuteAsync(context);
            return true;
        }

        // Exception messages can contain SQL, credentials or user input.
        logger.LogError("Unhandled {ExceptionType} in request {TraceId}", exception.GetType().Name, traceId);
        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An unexpected error occurred.").ExecuteAsync(context);
        return true;
    }
}
