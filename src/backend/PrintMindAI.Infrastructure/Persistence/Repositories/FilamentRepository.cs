using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class FilamentRepository(PrintMindDbContext db, ILogger<FilamentRepository> logger)
    : IFilamentRepository
{
    public void Add(FilamentSpool spool)
    {
        db.FilamentSpools.Add(spool);
    }

    public Task<FilamentSpool?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId).SingleOrDefaultAsync(p => p.Id == id, token);
    }

    public async Task<IReadOnlyList<FilamentSpool>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId).AsNoTracking()
            .Where(p => p.ArchivedAtUtc.HasValue == archived)
            .OrderBy(p => p.Manufacturer).ThenBy(p => p.Id).ToListAsync(token);
    }

    public async Task SaveAsync(CancellationToken token)
    {
        try
        {
            var count = await db.SaveChangesAsync(token);
            logger.LogDebug("Saved {EntryCount} entries for spool operation", count);
        }
        catch (DbUpdateConcurrencyException)
        {
            logger.LogWarning("Concurrency conflict while saving spool changes");
            throw new SpoolArchivedException();
        }
    }

    private IQueryable<FilamentSpool> Owned(Guid ownerId)
    {
        return db.FilamentSpools.Where(p => p.OwnerId == ownerId);
    }
}
