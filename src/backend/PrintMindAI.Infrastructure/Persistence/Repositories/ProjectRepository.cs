using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Projects;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class ProjectRepository(PrintMindDbContext db) : IProjectRepository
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
            await db.SaveChangesAsync(token);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProjectArchivedException();
        }
    }

    private IQueryable<Project> Owned(Guid ownerId)
    {
        return db.Projects.Where(p => p.OwnerId == ownerId);
    }
}
