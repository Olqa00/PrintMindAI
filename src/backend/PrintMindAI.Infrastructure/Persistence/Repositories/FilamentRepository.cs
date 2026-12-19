using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class FilamentRepository(PrintMindDbContext db) : IFilamentRepository
{
    private IQueryable<FilamentSpool> Owned(Guid ownerId) =>
        db.FilamentSpools.Where(p => p.OwnerId == ownerId);

    public async Task<IReadOnlyList<FilamentSpool>> ListAsync(Guid ownerId, bool archived, CancellationToken token) =>
        await Owned(ownerId).AsNoTracking()
            .Where(p => p.ArchivedAtUtc.HasValue == archived)
            .OrderBy(p => p.Manufacturer).ThenBy(p => p.Id).ToListAsync(token);

    public Task<FilamentSpool?> FindAsync(Guid ownerId, Guid id, CancellationToken token) =>
        Owned(ownerId).SingleOrDefaultAsync(p => p.Id == id, token);

    public void Add(FilamentSpool spool) => db.FilamentSpools.Add(spool);

    public async Task SaveAsync(CancellationToken token)
    {
        try { await db.SaveChangesAsync(token); }
        catch (DbUpdateConcurrencyException) { throw new SpoolArchivedException(); }
    }
}
