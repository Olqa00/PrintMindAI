using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public interface IPrinterService
{
    Task<bool> ArchiveAsync(Guid id, CancellationToken token);

    Task<Printer> CreateAsync(PrinterInput input, CancellationToken token);

    Task<Printer?> GetAsync(Guid id, CancellationToken token);

    Task<IReadOnlyList<Printer>> ListAsync(bool archived, CancellationToken token);

    Task<Printer?> UpdateAsync(Guid id, PrinterChanges changes, CancellationToken token);
}
