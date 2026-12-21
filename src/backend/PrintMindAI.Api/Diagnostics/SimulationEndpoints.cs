using PrintMindAI.Api.Contracts.AI;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.AI;

namespace PrintMindAI.Api.Diagnostics;

internal static class SimulationEndpoints
{
    internal static void MapSimulations(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/ai/diagnostics");
        group.MapGet("", async (IQueryHandler<RecentOperations, IReadOnlyList<AiOperation>> handler,
            CancellationToken token) =>
            (await handler.HandleAsync(new RecentOperations(), token)).Select(OperationResponse.From));

        group.MapPost("", async (SimulationRequest body, HttpRequest request,
            ICommandHandler<RunSimulation, AiOperation> handler, CancellationToken token) =>
        {
            if (request.Headers["X-PrintMind"] != "simulation"
                || !Enum.TryParse<AiCapability>(body.Capability, out var capability)
                || !Enum.IsDefined(capability) || capability.ToString() != body.Capability
                || !Enum.TryParse<AiScenario>(body.Scenario, out var scenario)
                || !Enum.IsDefined(scenario) || scenario.ToString() != body.Scenario)
            {
                return Results.BadRequest();
            }

            var operation = await handler.HandleAsync(new RunSimulation(capability, scenario), token);
            return Results.Ok(OperationResponse.From(operation));
        });
    }
}
