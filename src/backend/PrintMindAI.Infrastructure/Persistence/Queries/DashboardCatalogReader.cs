using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Dashboard;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal static class DashboardCatalogReader
{
    internal static async Task<DashboardCatalog> ReadAsync(PrintMindDbContext db, Guid owner, CancellationToken token)
    {
        var stock = db.FilamentSpools.AsNoTracking().Where(s => s.OwnerId == owner && s.ArchivedAtUtc == null);
        var remaining = await stock.SumAsync(s => s.RemainingWeightGrams, token);
        var low = await stock.Where(s => s.RemainingWeightGrams <= s.LowStockThresholdGrams)
            .OrderBy(s => s.RemainingWeightGrams).ThenBy(s => s.Id)
            .Select(s => new { s.Id, s.Manufacturer, s.ColorName, s.MaterialType, s.RemainingWeightGrams, s.UpdatedAtUtc })
            .ToArrayAsync(token);
        var alerts = low.Select(s => new DashboardItem(s.Id, $"{s.Manufacturer} · {s.MaterialType} {s.ColorName}",
            FormattableString.Invariant($"{s.RemainingWeightGrams:0.###} g"), s.UpdatedAtUtc)).ToArray();
        var printers = await db.Printers.AsNoTracking().Where(p => p.OwnerId == owner && p.ArchivedAtUtc == null)
            .OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new DashboardItem(p.Id, p.Name, p.Manufacturer + " " + p.Model, p.UpdatedAtUtc)).ToArrayAsync(token);
        var projects = db.Projects.AsNoTracking().Where(p => p.OwnerId == owner && p.ArchivedAtUtc == null);
        var count = await projects.CountAsync(token);
        var recent = await projects.OrderByDescending(p => p.UpdatedAtUtc).ThenBy(p => p.Id).Take(5)
            .Select(p => new DashboardItem(p.Id, p.Title, p.Status.ToString(), p.UpdatedAtUtc)).ToArrayAsync(token);
        return new DashboardCatalog(count, remaining, alerts, printers, recent);
    }
}
