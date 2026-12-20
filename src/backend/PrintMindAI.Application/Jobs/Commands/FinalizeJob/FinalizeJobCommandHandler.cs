using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.FinalizeJob;

public sealed class FinalizeJobCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<FinalizeJobCommandHandler> logger) : ICommandHandler<FinalizeJobCommand, PrintJob>
{
    public async Task<PrintJob> HandleAsync(FinalizeJobCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var job = await repository.LockJobAsync(user.UserId, command.Id, token);
            if (job.Finish(command.Result) && command.Result.DeductStock)
            {
                foreach (var item in command.Result.Usage.Where(u => u.TotalGrams > 0).OrderBy(u => u.SpoolId))
                {
                    var spool = await repository.LockSpoolAsync(user.UserId, item.SpoolId, token);
                    repository.Add(spool.ApplyMovement(Guid.NewGuid(), -item.TotalGrams, job.Status.ToString(), job.Id));
                }
            }
            return job;
        }, token);
        logger.LogInformation("FinalizeJob processed {RecordId}", result.Id);
        return result;
    }
}
