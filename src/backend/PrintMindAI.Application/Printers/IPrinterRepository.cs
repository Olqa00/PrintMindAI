using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public interface IPrinterRepository
{
    void Add(Printer printer);

    Task<Printer?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task<IReadOnlyList<Printer>> ListAsync(Guid ownerId, bool archived, CancellationToken token);

    Task SaveAsync(CancellationToken token);
}
