using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Printers;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class PrinterRepository(PrintMindDbContext db, ILogger<PrinterRepository> logger)
    : IPrinterRepository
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
            var count = await db.SaveChangesAsync(token);
            logger.LogDebug("Saved {EntryCount} entries for printer operation", count);
        }
        catch (DbUpdateConcurrencyException)
        {
            logger.LogWarning("Concurrency conflict while saving printer changes");
            throw new PrinterArchivedException();
        }
    }

    private IQueryable<Printer> Owned(Guid ownerId)
    {
        return db.Printers.Where(p => p.OwnerId == ownerId);
    }
}
