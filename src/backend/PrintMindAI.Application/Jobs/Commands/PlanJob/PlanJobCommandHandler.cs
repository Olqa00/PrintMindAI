using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.PlanJob;

public sealed class PlanJobCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<PlanJobCommandHandler> logger) : ICommandHandler<PlanJobCommand, PrintJob>
{
    public async Task<PrintJob> HandleAsync(PlanJobCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var job = await repository.LockJobAsync(user.UserId, command.Id, token);
            job.Advance(JobStatus.Planned);
            await repository.CheckLinksAsync(user.UserId, job.Plan, token);
            return job;
        }, token);
        logger.LogInformation("PlanJob processed {RecordId}", result.Id);
        return result;
    }
}
