using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.EditJob;

public sealed class EditJobCommandHandler(
    ICurrentUser user,
    IJobRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<EditJobCommandHandler> logger) : ICommandHandler<EditJobCommand, PrintJob>
{
    public async Task<PrintJob> HandleAsync(EditJobCommand command, CancellationToken token)
    {
        var result = await unitOfWork.ExecuteAsync(async () =>
        {
            var job = await repository.LockJobAsync(user.UserId, command.Id, token);
            job.Edit(command.Plan);
            await repository.CheckLinksAsync(user.UserId, job.Plan, token);
            return job;
        }, token);
        logger.LogInformation("EditJob processed {RecordId}", result.Id);
        return result;
    }
}
