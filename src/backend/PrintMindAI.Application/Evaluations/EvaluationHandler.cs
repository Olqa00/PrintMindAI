using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Evaluations;

internal sealed class EvaluationHandler(ICurrentUser user, IEvaluationHistory history, ILogger<EvaluationHandler> logger)
    : ICommandHandler<ImportEvaluation, bool>, IQueryHandler<GetEvaluations, EvaluationResult[]>
{
    public Task<EvaluationResult[]> HandleAsync(GetEvaluations query, CancellationToken token) =>
        history.ReadAsync(user.UserId, token);

    public async Task<bool> HandleAsync(ImportEvaluation command, CancellationToken token)
    {
        command.Run.ValidateSynthetic();
        var saved = await history.AddAsync(user.UserId, command.Run, token);
        logger.LogInformation("Synthetic report {Id} imported {Saved}", command.Run.Id, saved);
        return saved;
    }
}
