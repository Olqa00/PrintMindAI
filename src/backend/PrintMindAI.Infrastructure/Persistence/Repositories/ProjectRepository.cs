using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Projects;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class ProjectRepository(PrintMindDbContext db, ILogger<ProjectRepository> logger)
    : IProjectRepository
{
    public void Add(Project project)
    {
        db.Projects.Add(project);
    }

    public Task<Project?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId).SingleOrDefaultAsync(p => p.Id == id, token);
    }

    public async Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId).AsNoTracking()
            .Where(p => p.ArchivedAtUtc.HasValue == archived)
            .OrderByDescending(p => p.UpdatedAtUtc).ThenBy(p => p.Id).ToListAsync(token);
    }

    public async Task SaveAsync(CancellationToken token)
    {
        try
        {
            var count = await db.SaveChangesAsync(token);
            logger.LogDebug("Saved {EntryCount} entries for project operation", count);
        }
        catch (DbUpdateConcurrencyException)
        {
            logger.LogWarning("Concurrency conflict while saving project changes");
            throw new ProjectArchivedException();
        }
    }

    private IQueryable<Project> Owned(Guid ownerId)
    {
        return db.Projects.Where(p => p.OwnerId == ownerId);
    }
}
