using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public sealed class ProjectService(IProjectRepository repository, ICurrentUser user)
{
    public Task<IReadOnlyList<Project>> ListAsync(bool archived, CancellationToken token)
    {
        return repository.ListAsync(user.UserId, archived, token);
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken token)
    {
        return repository.FindAsync(user.UserId, id, token);
    }

    public async Task<Project> CreateAsync(
        ProjectDetails details, CancellationToken token)
    {
        var project = new Project(user.UserId, details);
        repository.Add(project);
        await repository.SaveAsync(token);
        return project;
    }

    public async Task<Project?> UpdateAsync(Guid id, ProjectDetails details, CancellationToken token)
    {
        var project = await GetAsync(id, token);
        if (project is null) return null;
        if (project.ArchivedAtUtc.HasValue) throw new ProjectArchivedException();
        project.Update(details);
        await repository.SaveAsync(token);
        return project;
    }

    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var project = await GetAsync(id, token);
        if (project is null) return false;
        project.Archive();
        await repository.SaveAsync(token);
        return true;
    }
}

public sealed class ProjectArchivedException : Exception
{
}
