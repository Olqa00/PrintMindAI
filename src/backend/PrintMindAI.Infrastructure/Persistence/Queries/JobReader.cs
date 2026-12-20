using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Jobs;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed class JobReader(PrintMindDbContext db) : IJobReader
{
    public Task<PrintJob[]> JobsAsync(Guid owner, Guid? projectId, Guid? jobId, CancellationToken token) =>
        db.PrintJobs.AsNoTracking()
            .Where(j => j.OwnerId == owner && (projectId == null || j.ProjectId == projectId) && (jobId == null || j.Id == jobId))
            .OrderByDescending(j => j.CreatedAtUtc).ToArrayAsync(token);

    public async Task<StockMovement[]> MovementsAsync(Guid owner, Guid spoolId, CancellationToken token)
    {
        if (!await db.FilamentSpools.AnyAsync(s => s.OwnerId == owner && s.Id == spoolId, token))
        {
            throw new KeyNotFoundException();
        }

        return await db.StockMovements.AsNoTracking().Where(m => m.OwnerId == owner && m.SpoolId == spoolId)
            .OrderByDescending(m => m.CreatedAtUtc).ToArrayAsync(token);
    }
}
