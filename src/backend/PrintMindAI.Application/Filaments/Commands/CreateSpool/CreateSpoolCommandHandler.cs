using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments.Commands.CreateSpool;

public sealed class CreateSpoolCommandHandler(
    ICurrentUser user,
    IFilamentRepository repository,
    ILogger<CreateSpoolCommandHandler> logger) : ICommandHandler<CreateSpoolCommand, SpoolView>
{
    public async Task<SpoolView> HandleAsync(CreateSpoolCommand command, CancellationToken token)
    {
        var spool = new FilamentSpool(user.UserId, command.InitialWeightGrams,
            command.RemainingWeightGrams, command.Details);
        repository.Add(spool);
        await repository.SaveAsync(token);
        logger.LogInformation("Created spool {SpoolId}", spool.Id);
        return SpoolView.From(spool);
    }
}
