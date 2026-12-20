using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.CreateJob;

public sealed class CreateJobCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<CreateJobCommandHandler> logger) : ICommandHandler<CreateJobCommand, PrintJob>
{
    public async Task<PrintJob> HandleAsync(CreateJobCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var job = new PrintJob(user.UserId, command.Plan);
            await repository.CheckLinksAsync(user.UserId, job.Plan, token);
            repository.Add(job);
            return job;
        }, token);
        logger.LogInformation("CreateJob processed {RecordId}", result.Id);
        return result;
    }
}
