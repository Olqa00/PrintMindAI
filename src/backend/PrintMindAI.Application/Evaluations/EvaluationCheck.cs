namespace PrintMindAI.Application.Evaluations;

public sealed record EvaluationCheck(string Id, string Metric, bool Passed, long DurationMs, string? Failure);
