using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.AI;
using PrintMindAI.Infrastructure.Persistence;

namespace PrintMindAI.Infrastructure.AI;

internal sealed class AiHistory(PrintMindDbContext db) : IAiHistory
{
    public async Task AddAsync(AiOperation operation, CancellationToken token)
    {
        db.AiOperations.Add(operation);
        await db.SaveChangesAsync(token);
    }

    public async Task<IReadOnlyList<AiOperation>> RecentAsync(Guid ownerId, CancellationToken token) =>
        await db.AiOperations.AsNoTracking().Where(row => row.OwnerId == ownerId)
            .OrderByDescending(row => row.CreatedAtUtc).ThenByDescending(row => row.Id).Take(20).ToListAsync(token);
}
