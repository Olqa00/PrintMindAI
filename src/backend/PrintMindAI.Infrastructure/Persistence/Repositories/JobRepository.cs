using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Jobs;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class JobRepository(PrintMindDbContext db, ILogger<JobRepository> logger) : IJobRepository
{
    public void Add(PrintJob job) => db.PrintJobs.Add(job);

    public void Add(StockMovement movement) => db.StockMovements.Add(movement);

    public async Task CheckLinksAsync(Guid owner, JobPlan plan, CancellationToken token)
    {
        var ids = plan.Materials.Select(m => m.SpoolId).ToArray();
        if (!await db.Printers.AnyAsync(p => p.OwnerId == owner && p.Id == plan.PrinterId && p.ArchivedAtUtc == null, token) ||
            !await db.Projects.AnyAsync(p => p.OwnerId == owner && p.Id == plan.ProjectId && p.ArchivedAtUtc == null, token) ||
            await db.FilamentSpools.CountAsync(s => s.OwnerId == owner && ids.Contains(s.Id) && s.ArchivedAtUtc == null, token) != ids.Length)
        {
            throw new KeyNotFoundException();
        }
    }

    public async Task<PrintJob> LockJobAsync(Guid owner, Guid id, CancellationToken token)
    {
        logger.LogDebug("Locking Job {Id}", id);
        return await db.PrintJobs.FromSql($"""
            SELECT * FROM "PrintJobs" WHERE "OwnerId" = {owner} AND "Id" = {id} FOR UPDATE
            """).SingleOrDefaultAsync(token) ?? throw new KeyNotFoundException();
    }

    public async Task<FilamentSpool> LockSpoolAsync(Guid owner, Guid id, CancellationToken token)
    {
        logger.LogDebug("Locking Spool {Id}", id);
        return await db.FilamentSpools.FromSql($"""
            SELECT * FROM "FilamentSpools" WHERE "OwnerId" = {owner} AND "Id" = {id} FOR UPDATE
            """).SingleOrDefaultAsync(token) ?? throw new KeyNotFoundException();
    }

    public Task<StockMovement?> MovementAsync(Guid owner, Guid id, CancellationToken token) =>
        db.StockMovements.AsNoTracking().SingleOrDefaultAsync(m => m.OwnerId == owner && m.Id == id, token);
}
