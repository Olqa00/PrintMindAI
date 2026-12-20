namespace PrintMindAI.Application.Printers.Queries;

public interface IPrinterReader
{
    Task<PrinterView?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task<IReadOnlyList<PrinterView>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
}
