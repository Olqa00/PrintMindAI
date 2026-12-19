using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
    Task<Project?> FindAsync(Guid ownerId, Guid id, CancellationToken token);
    void Add(Project project);
    Task SaveAsync(CancellationToken token);
}
