using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Dashboard;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed class DashboardReader(PrintMindDbContext db, ILogger<DashboardReader> logger) : IDashboardReader
{
    public async Task<DashboardView> ReadAsync(Guid owner, DateTimeOffset? start, DateTimeOffset now,
        string currency, CancellationToken token)
    {
        var catalog = await DashboardCatalogReader.ReadAsync(db, owner, token);
        var runs = await DashboardRun.LoadAsync(db, owner, token);
        var period = runs.Where(r => (start == null || r.Timestamp >= start) && r.Timestamp <= now)
            .OrderByDescending(r => r.Timestamp).ThenBy(r => r.Id).ToArray();
        var snapshots = await db.CostSnapshots.AsNoTracking().Where(s => s.OwnerId == owner)
            .OrderByDescending(s => s.CreatedAtUtc).ThenByDescending(s => s.Id)
            .Select(s => new { s.Input, s.Result }).ToArrayAsync(token);
        var costs = snapshots.Where(s => s.Input.Actual && s.Input.JobId.HasValue && s.Input.Currency == currency &&
                s.Result.Missing.Length == 0)
            .DistinctBy(s => s.Input.JobId).ToDictionary(s => s.Input.JobId!.Value, s => s.Result.KnownCost);
        var activity = period.Where(r => r.Result != null).GroupBy(r => DateOnly.FromDateTime(r.Timestamp.UtcDateTime))
            .OrderBy(g => g.Key).Select(g => DashboardRun.Summarize(g.Key, g, costs)).ToArray();
        var summary = new DashboardSummary(activity.Sum(a => a.Completed), activity.Sum(a => a.Failed),
            activity.Sum(a => a.Cancelled), activity.Sum(a => a.Minutes), activity.Sum(a => a.Grams),
            activity.Any(a => a.Cost.HasValue) ? activity.Sum(a => a.Cost) : null, activity.Sum(a => a.Unpriced));
        var printing = runs.Where(r => r.Status == JobStatus.Printing).OrderByDescending(r => r.Updated)
            .Select(r => r.ToItem()).ToArray();
        logger.LogDebug("Aggregated {Days} days of print activity", activity.Length);
        return new DashboardView(catalog, summary, activity, printing, period.Take(5).Select(r => r.ToItem()).ToArray());
    }
}
