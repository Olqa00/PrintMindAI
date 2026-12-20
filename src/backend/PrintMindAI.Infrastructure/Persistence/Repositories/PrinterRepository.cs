using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Printers;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class PrinterRepository(PrintMindDbContext db) : IPrinterRepository
{
    public void Add(Printer printer)
    {
        db.Printers.Add(printer);
    }

    public Task<Printer?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId).SingleOrDefaultAsync(p => p.Id == id, token);
    }

    public async Task<IReadOnlyList<Printer>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId).AsNoTracking()
            .Where(p => p.ArchivedAtUtc.HasValue == archived)
            .OrderBy(p => p.Name).ThenBy(p => p.Id).ToListAsync(token);
    }

    public async Task SaveAsync(CancellationToken token)
    {
        try
        {
            await db.SaveChangesAsync(token);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new PrinterArchivedException();
        }
    }

    private IQueryable<Printer> Owned(Guid ownerId)
    {
        return db.Printers.Where(p => p.OwnerId == ownerId);
    }
}
