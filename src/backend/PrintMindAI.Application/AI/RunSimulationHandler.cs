using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.AI;

internal sealed class RunSimulationHandler(ICurrentUser user, IAiHistory history, SimulationRunner runner,
    ILogger<RunSimulationHandler> logger) : ICommandHandler<RunSimulation, AiOperation>
{
    public async Task<AiOperation> HandleAsync(RunSimulation command, CancellationToken token)
    {
        var start = Stopwatch.GetTimestamp();
        var status = await runner.RunAsync(command.Capability, command.Scenario, token);
        var operation = new AiOperation(Guid.NewGuid(), user.UserId, command.Capability.ToString(),
            DateTime.UtcNow, (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds, "Simulated", status.ToString());
        await history.AddAsync(operation, token);
        logger.LogInformation("Simulated AI {Capability} operation {OperationId} finished with {Status} in {DurationMs} ms",
            operation.Capability, operation.Id, operation.Status, operation.DurationMs);
        return operation;
    }
}
