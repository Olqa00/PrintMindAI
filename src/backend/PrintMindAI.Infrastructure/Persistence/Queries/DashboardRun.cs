using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Dashboard;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed record DashboardRun(Guid Id, string Project, string Printer, JobStatus Status,
    DateTimeOffset Updated, DateTimeOffset? Finalized, JobResult? Result)
{
    internal DateTimeOffset Timestamp => Result?.PrintedAtUtc ?? Finalized ?? Updated;

    internal static async Task<DashboardRun[]> LoadAsync(PrintMindDbContext db, Guid owner, CancellationToken token) =>
        await (from job in db.PrintJobs.AsNoTracking()
               join project in db.Projects on job.ProjectId equals project.Id
               join printer in db.Printers on job.PrinterId equals printer.Id
               where job.OwnerId == owner && project.OwnerId == owner && printer.OwnerId == owner
               select new DashboardRun(job.Id, project.Title, printer.Name, job.Status,
                   job.UpdatedAtUtc, job.FinalizedAtUtc, job.Result)).ToArrayAsync(token);

    internal static PrintActivity Summarize(DateOnly date, IEnumerable<DashboardRun> runs,
        IReadOnlyDictionary<Guid, decimal> costs)
    {
        var cancelled = 0;
        var completed = 0;
        var failed = 0;
        long minutes = 0;
        decimal grams = 0;
        decimal? cost = null;
        var missing = 0;
        foreach (var run in runs)
        {
            if (run.Result == null)
            {
                continue;
            }

            switch (run.Status)
            {
                case JobStatus.Completed:
                    completed++;
                    break;
                case JobStatus.Failed:
                    failed++;
                    break;
                case JobStatus.Cancelled:
                    cancelled++;
                    break;
            }

            minutes += run.Result.ActualMinutes;
            grams += run.Result.Usage.Sum(u => u.TotalGrams);
            if (costs.TryGetValue(run.Id, out var amount))
            {
                cost = (cost ?? 0) + amount;
            }
            else
            {
                missing++;
            }
        }

        return new PrintActivity(date, completed, failed, cancelled, minutes, grams, cost, missing);
    }

    internal DashboardItem ToItem() => new(Id, Project, $"{Printer} · {Status}", Timestamp);
}
