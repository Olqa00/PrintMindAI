namespace PrintMindAI.Application.AI;

public interface IAiHistory
{
    Task AddAsync(AiOperation operation, CancellationToken token);
    Task<IReadOnlyList<AiOperation>> RecentAsync(Guid ownerId, CancellationToken token);
}
