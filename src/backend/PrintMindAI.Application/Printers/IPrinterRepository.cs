using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public interface IPrinterRepository
{
    Task<IReadOnlyList<Printer>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
    Task<Printer?> FindAsync(Guid ownerId, Guid id, CancellationToken token);
    void Add(Printer printer);
    Task SaveAsync(CancellationToken token);
}
