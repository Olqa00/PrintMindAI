using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects;

public sealed record ProjectView(
    Guid Id,
    string Title,
    ProjectStatus Status,
    DesignKind Design,
    ModelSource? Source,
    string? Description,
    string? Author,
    string? License,
    string? ModelUrl,
    string? OriginalUrl,
    IReadOnlyList<string> AttachmentNames,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static ProjectView From(Project project)
    {
        return new ProjectView(project.Id, project.Title, project.Status, project.Design, project.Source,
            project.Description, project.Author, project.License, project.ModelUrl, project.OriginalUrl,
            Array.AsReadOnly(project.AttachmentNames.ToArray()), project.CreatedAtUtc, project.UpdatedAtUtc,
            project.ArchivedAtUtc);
    }
}
