using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.AI;
using PrintMindAI.Application.Jobs;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

internal sealed class DiagnosisCommandHandler(ICurrentUser user, IDiagnosisRepository repository,
    IDiagnosisAnalysis analysis, IUnitOfWork work, IAiHistory history, ILogger<DiagnosisCommandHandler> logger)
    : ICommandHandler<DiagnosisCommand, DiagnosisRevision>
{
    public async Task<DiagnosisRevision> HandleAsync(DiagnosisCommand command, CancellationToken token)
    {
        var owner = user.UserId;
        var saved = await work.ExecuteAsync(async () =>
        {
            DiagnosisRevision? previous = null;
            if (command.Id is { } id)
            {
                previous = (await repository.ReadAsync(owner, id, token)).FirstOrDefault()
                    ?? throw new KeyNotFoundException();
            }

            if (command.ExpectedVersion != (previous?.Version ?? 0))
            {
                throw new InvalidOperationException("Stale case.");
            }

            DiagnosisRevision next;
            if (command.Input is { } input)
            {
                input.Validate();
                await repository.CheckLinksAsync(owner, input, token);
                var start = Stopwatch.GetTimestamp();
                var result = await analysis.AnalyzeAsync(input, token);
                next = new(owner, command.Id ?? Guid.NewGuid(), command.ExpectedVersion + 1, DateTime.UtcNow,
                    "Analysis", previous == null ? "Open" : "Investigating", input, result, null, null, null);
                if (input.Mode == "Simulation")
                {
                    await history.AddAsync(new AiOperation(Guid.NewGuid(), owner, "Diagnosis", DateTime.UtcNow,
                        (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds, "Simulated", "Succeeded"), token);
                }
            }
            else
            {
                ArgumentNullException.ThrowIfNull(previous);
                ArgumentNullException.ThrowIfNull(command.Status);
                next = previous.Record(command.Status, command.Changes, command.Outcome, command.Feedback);
            }

            repository.Add(next);
            return next;
        }, token);
        logger.LogInformation("Saved diagnosis {CaseId} revision {Version} action {Action}",
            saved.CaseId, saved.Version, saved.Action);
        return saved;
    }
}
