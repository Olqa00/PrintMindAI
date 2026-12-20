namespace PrintMindAI.Application.Projects.Queries;

public interface IProjectReader
{
    Task<ProjectView?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task<IReadOnlyList<ProjectView>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
}
