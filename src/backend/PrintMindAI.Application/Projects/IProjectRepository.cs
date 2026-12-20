using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public interface IProjectRepository
{
    void Add(Project project);

    Task<Project?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, bool archived, CancellationToken token);

    Task SaveAsync(CancellationToken token);
}
