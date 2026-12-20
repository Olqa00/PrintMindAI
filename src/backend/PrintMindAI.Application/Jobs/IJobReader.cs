using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs;

public interface IJobReader
{
    Task<PrintJob[]> JobsAsync(Guid owner, Guid? projectId, Guid? jobId, CancellationToken token);
    Task<StockMovement[]> MovementsAsync(Guid owner, Guid spoolId, CancellationToken token);
}
