using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public sealed class ProjectService(IProjectRepository repository, ICurrentUser user,
    ILogger<ProjectService> logger) : IProjectService
{
    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var project = await GetAsync(id, token);
        if (project is null)
        {
            logger.LogWarning("Project {ProjectId} was not found", id);
            return false;
        }

        if (project.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        project.Archive();
        await repository.SaveAsync(token);
        logger.LogInformation("Archived project {ProjectId}", project.Id);
        return true;
    }

    public async Task<Project> CreateAsync(
        ProjectDetails details, CancellationToken token)
    {
        var project = new Project(user.UserId, details);
        repository.Add(project);
        await repository.SaveAsync(token);
        logger.LogInformation("Created project {ProjectId}", project.Id);
        return project;
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken token)
    {
        logger.LogDebug("Looking up project {ProjectId}", id);
        return repository.FindAsync(user.UserId, id, token);
    }

    public Task<IReadOnlyList<Project>> ListAsync(bool archived, CancellationToken token)
    {
        logger.LogDebug("Listing projects with archived flag {Archived}", archived);
        return repository.ListAsync(user.UserId, archived, token);
    }

    public async Task<Project?> UpdateAsync(Guid id, ProjectDetails details, CancellationToken token)
    {
        var project = await GetAsync(id, token);
        if (project is null)
        {
            logger.LogWarning("Project {ProjectId} was not found", id);
            return null;
        }

        if (project.ArchivedAtUtc.HasValue)
        {
            logger.LogWarning("Cannot edit archived project {ProjectId}", id);
            throw new ProjectArchivedException();
        }

        project.Update(details);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated project {ProjectId}", project.Id);
        return project;
    }
}
