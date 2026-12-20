using System.Text.Json.Serialization;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Api.Contracts.Projects;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProjectRequest(
    string Title,
    string Status,
    string Design,
    string? Source = null,
    string? Description = null,
    string? Author = null,
    string? License = null,
    string? ModelUrl = null,
    string? OriginalUrl = null,
    string[]? AttachmentNames = null)
{
    public ProjectDetails ToDomain()
    {
        return new ProjectDetails(Title, Parse<ProjectStatus>(Status), Parse<DesignKind>(Design),
            Source == null ? null : Parse<ModelSource>(Source), Description, Author, License, ModelUrl,
            OriginalUrl, AttachmentNames);
    }

    private static T Parse<T>(string value) where T : struct, Enum
    {
        return value != null && Enum.IsDefined(typeof(T), value)
            ? Enum.Parse<T>(value)
            : throw new ArgumentException($"Invalid {typeof(T).Name}.");
    }
}

public sealed record ProjectResponse(
    Guid Id,
    ProjectRequest Details,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static ProjectResponse From(Project p)
    {
        return new ProjectResponse(p.Id,
            new ProjectRequest(p.Title, p.Status.ToString(), p.Design.ToString(), p.Source?.ToString(), p.Description,
                p.Author, p.License, p.ModelUrl, p.OriginalUrl, p.AttachmentNames),
            p.CreatedAtUtc, p.UpdatedAtUtc, p.ArchivedAtUtc);
    }
}
