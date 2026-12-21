namespace PrintMindAI.Application.Evaluations;

public interface IEvaluationHistory
{
    Task<bool> AddAsync(Guid owner, EvaluationResult run, CancellationToken token);
    Task<EvaluationResult[]> ReadAsync(Guid owner, CancellationToken token);
}
