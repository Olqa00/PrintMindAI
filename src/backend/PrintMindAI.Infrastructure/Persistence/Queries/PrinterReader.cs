using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Printers.Queries;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed class PrinterReader(PrintMindDbContext db) : IPrinterReader
{
    public Task<PrinterView?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId)
            .Where(printer => printer.Id == id)
            .Select(printer => PrinterView.From(printer))
            .SingleOrDefaultAsync(token);
    }

    public async Task<IReadOnlyList<PrinterView>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId)
            .Where(printer => printer.ArchivedAtUtc.HasValue == archived)
            .OrderBy(printer => printer.Name)
            .ThenBy(printer => printer.Id)
            .Select(printer => PrinterView.From(printer))
            .ToListAsync(token);
    }

    private IQueryable<Printer> Owned(Guid ownerId)
    {
        return db.Printers.AsNoTracking().Where(printer => printer.OwnerId == ownerId);
    }
}
