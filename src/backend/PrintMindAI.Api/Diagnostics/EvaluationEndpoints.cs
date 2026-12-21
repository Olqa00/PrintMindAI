using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Evaluations;

namespace PrintMindAI.Api.Diagnostics;

internal static class EvaluationEndpoints
{
    internal static void MapEvaluations(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/evaluations");
        group.MapGet("", async (IQueryHandler<GetEvaluations, EvaluationResult[]> handler, CancellationToken token) =>
            await handler.HandleAsync(new GetEvaluations(), token));
        group.MapPost("", async (HttpRequest request, ICommandHandler<ImportEvaluation, bool> handler, CancellationToken token) =>
        {
            if (request.Headers["X-PrintMind"] != "evaluation" || request.ContentLength is null or <= 0 or > 65536
                || !request.HasJsonContentType())
            {
                return Results.BadRequest();
            }

            try
            {
                var run = await request.ReadFromJsonAsync<EvaluationResult>(token);
                if (run == null)
                {
                    return Results.BadRequest();
                }

                return await handler.HandleAsync(new ImportEvaluation(run), token) ? Results.NoContent() : Results.Conflict();
            }
            catch (Exception error) when (error is ArgumentException or System.Text.Json.JsonException)
            {
                return Results.BadRequest();
            }
        });
    }
}
