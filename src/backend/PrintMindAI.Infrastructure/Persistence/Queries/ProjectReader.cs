using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Queries;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Queries;

internal sealed class ProjectReader(PrintMindDbContext db) : IProjectReader
{
    public Task<ProjectView?> FindAsync(Guid ownerId, Guid id, CancellationToken token)
    {
        return Owned(ownerId)
            .Where(project => project.Id == id)
            .Select(project => ProjectView.From(project))
            .SingleOrDefaultAsync(token);
    }

    public async Task<IReadOnlyList<ProjectView>> ListAsync(Guid ownerId, bool archived, CancellationToken token)
    {
        return await Owned(ownerId)
            .Where(project => project.ArchivedAtUtc.HasValue == archived)
            .OrderByDescending(project => project.UpdatedAtUtc)
            .ThenBy(project => project.Id)
            .Select(project => ProjectView.From(project))
            .ToListAsync(token);
    }

    private IQueryable<Project> Owned(Guid ownerId)
    {
        return db.Projects.AsNoTracking().Where(project => project.OwnerId == ownerId);
    }
}
