using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.StartJob;

public sealed class StartJobCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<StartJobCommandHandler> logger) : ICommandHandler<StartJobCommand, PrintJob>
{
    public async Task<PrintJob> HandleAsync(StartJobCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var job = await repository.LockJobAsync(user.UserId, command.Id, token);
            job.Advance(JobStatus.Printing);
            await repository.CheckLinksAsync(user.UserId, job.Plan, token);
            return job;
        }, token);
        logger.LogInformation("StartJob processed {RecordId}", result.Id);
        return result;
    }
}
