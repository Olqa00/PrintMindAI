using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed class SpoolReader(PrintMindDbContext db) : ISpoolReader
{
    public Task<SpoolView?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId)
            .Where(spool => spool.Id == id)
            .Select(spool => SpoolView.From(spool))
            .SingleOrDefaultAsync(token);
    }

    public async Task<IReadOnlyList<SpoolView>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId)
            .Where(spool => spool.ArchivedAtUtc.HasValue == archived)
            .OrderBy(spool => spool.Manufacturer)
            .ThenBy(spool => spool.Id)
            .Select(spool => SpoolView.From(spool))
            .ToListAsync(token);
    }

    private IQueryable<FilamentSpool> Owned(Guid ownerId)
    {
        return db.FilamentSpools.AsNoTracking().Where(spool => spool.OwnerId == ownerId);
    }
}
