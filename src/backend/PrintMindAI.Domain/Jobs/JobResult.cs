namespace PrintMindAI.Domain.Jobs;

public sealed record JobResult(JobStatus Outcome, int ActualMinutes, ActualUsage[] Usage,
    DateTimeOffset? PrintedAtUtc, bool DeductStock);
