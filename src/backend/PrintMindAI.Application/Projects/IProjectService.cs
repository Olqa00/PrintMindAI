using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public interface IProjectService
{
    Task<bool> ArchiveAsync(Guid id, CancellationToken token);

    Task<Project> CreateAsync(
        ProjectDetails details, CancellationToken token);

    Task<Project?> GetAsync(Guid id, CancellationToken token);

    Task<IReadOnlyList<Project>> ListAsync(bool archived, CancellationToken token);

    Task<Project?> UpdateAsync(Guid id, ProjectDetails details, CancellationToken token);
}
