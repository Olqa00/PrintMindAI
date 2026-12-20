using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Api.Contracts.Jobs;

public sealed record JobResponse(Guid Id, JobPlan Plan, string Status, JobResult? Result,
    DateTimeOffset CreatedAtUtc, DateTimeOffset? FinalizedAtUtc)
{
    public static JobResponse From(PrintJob job) =>
        new(job.Id, job.Plan, job.Status.ToString(), job.Result, job.CreatedAtUtc, job.FinalizedAtUtc);
}
