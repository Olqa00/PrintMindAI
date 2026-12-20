namespace PrintMindAI.Domain.Jobs;

public sealed record JobPlan(Guid ProjectId, Guid PrinterId, int Copies, int EstimatedMinutes,
    MaterialEstimate[] Materials, string? Notes);
