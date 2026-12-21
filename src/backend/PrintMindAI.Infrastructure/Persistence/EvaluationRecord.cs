namespace PrintMindAI.Infrastructure.Persistence;

internal sealed record EvaluationRecord(Guid OwnerId, Guid Id, DateTime CreatedAtUtc, string Json);
