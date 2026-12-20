using PrintMindAI.Application.Projects;

namespace PrintMindAI.Api.Contracts.Projects;

public sealed record ProjectResponse(
    Guid Id,
    ProjectRequest Details,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static ProjectResponse From(ProjectView p)
    {
        return new ProjectResponse(p.Id,
            new ProjectRequest(p.Title, p.Status.ToString(), p.Design.ToString(), p.Source?.ToString(), p.Description,
                p.Author, p.License, p.ModelUrl, p.OriginalUrl, p.AttachmentNames.ToArray()),
            p.CreatedAtUtc, p.UpdatedAtUtc, p.ArchivedAtUtc);
    }
}
