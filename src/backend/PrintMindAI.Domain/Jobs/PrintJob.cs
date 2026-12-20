namespace PrintMindAI.Domain.Jobs;

public sealed class PrintJob
{
    private PrintJob()
    {
    }

    public PrintJob(Guid ownerId, JobPlan plan)
    {
        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("Owner required.");
        }

        OwnerId = ownerId;
        Edit(plan);
    }

    public DateTimeOffset CreatedAtUtc { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? FinalizedAtUtc { get; private set; }
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OwnerId { get; private set; }
    public JobPlan Plan { get; private set; } = null!;
    public Guid PrinterId { get; private set; }
    public Guid ProjectId { get; private set; }
    public JobResult? Result { get; private set; }
    public JobStatus Status { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Advance(JobStatus target)
    {
        if ((Status, target) is not ((JobStatus.Draft, JobStatus.Planned) or (JobStatus.Planned, JobStatus.Printing)))
        {
            throw new InvalidOperationException("Invalid job transition.");
        }

        Status = target;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Edit(JobPlan plan)
    {
        if (Status is not (JobStatus.Draft or JobStatus.Planned))
        {
            throw new InvalidOperationException("This job cannot be edited.");
        }

        ArgumentNullException.ThrowIfNull(plan);
        if (plan.ProjectId == Guid.Empty || plan.PrinterId == Guid.Empty || plan.Copies <= 0 ||
            plan.EstimatedMinutes <= 0 || plan.Notes?.Length > 2000 ||
            plan.Materials is not { Length: > 0 and <= 100 } ||
            plan.Materials.Any(m => m == null || m.SpoolId == Guid.Empty || m.EstimatedGrams is <= 0 or > 1000000000) ||
            plan.Materials.DistinctBy(m => m.SpoolId).Count() != plan.Materials.Length)
        {
            throw new ArgumentException("Check project, printer, copies, minutes and distinct spool estimates.");
        }

        Plan = plan;
        PrinterId = plan.PrinterId;
        ProjectId = plan.ProjectId;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public bool Finish(JobResult result)
    {
        if (result.Outcome is not (JobStatus.Completed or JobStatus.Failed or JobStatus.Cancelled) ||
            result.ActualMinutes < 0 || result.PrintedAtUtc > DateTimeOffset.UtcNow ||
            result.Usage == null || result.Usage.Any(u => u == null) ||
            !result.Usage.Select(u => u.SpoolId).Order().SequenceEqual(Plan.Materials.Select(m => m.SpoolId).Order()))
        {
            throw new ArgumentException("Provide a valid outcome, time and actual usage for every spool.");
        }

        foreach (var usage in result.Usage)
        {
            usage.Validate();
        }

        result = result with { PrintedAtUtc = result.PrintedAtUtc?.ToUniversalTime(), Usage = result.Usage.OrderBy(u => u.SpoolId).ToArray() };
        if (Result != null)
        {
            if ((Result with { Usage = result.Usage }) == result && Result.Usage.SequenceEqual(result.Usage))
            {
                return false;
            }

            throw new InvalidOperationException("Job already finalized with different actuals.");
        }

        var live = Status == JobStatus.Printing || (Status == JobStatus.Planned && result.Outcome == JobStatus.Cancelled);
        if (result.PrintedAtUtc.HasValue ? Status != JobStatus.Draft : !live || !result.DeductStock)
        {
            throw new InvalidOperationException("Check job status and stock choice.");
        }

        Result = result;
        Status = result.Outcome;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        FinalizedAtUtc = UpdatedAtUtc;
        return true;
    }
}
