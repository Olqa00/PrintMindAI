using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Jobs.Commands.AdjustStock;

public sealed class AdjustStockCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<AdjustStockCommandHandler> logger) : ICommandHandler<AdjustStockCommand, StockMovement>
{
    public async Task<StockMovement> HandleAsync(AdjustStockCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var spool = await repository.LockSpoolAsync(user.UserId, command.SpoolId, token);
            var prior = await repository.MovementAsync(user.UserId, command.OperationId, token);
            if (prior != null)
            {
                if (prior.JobId != null || prior.SpoolId != spool.Id || prior.DeltaGrams != command.DeltaGrams ||
                    prior.Reason != command.Reason?.Trim())
                {
                    throw new InvalidOperationException("Adjustment ID already used.");
                }

                return prior;
            }

            var movement = spool.ApplyMovement(command.OperationId, command.DeltaGrams, command.Reason);
            repository.Add(movement);
            return movement;
        }, token);
        logger.LogInformation("AdjustStock processed {RecordId}", result.Id);
        return result;
    }
}
