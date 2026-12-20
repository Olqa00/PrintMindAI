using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs;

public interface IJobRepository
{
    void Add(PrintJob job);
    void Add(StockMovement movement);
    Task CheckLinksAsync(Guid owner, JobPlan plan, CancellationToken token);
    Task<PrintJob> LockJobAsync(Guid owner, Guid id, CancellationToken token);
    Task<FilamentSpool> LockSpoolAsync(Guid owner, Guid id, CancellationToken token);
    Task<StockMovement?> MovementAsync(Guid owner, Guid id, CancellationToken token);
}
