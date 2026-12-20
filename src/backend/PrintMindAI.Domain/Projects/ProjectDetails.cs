namespace PrintMindAI.Domain.Projects;

public sealed record ProjectDetails(
    string Title,
    ProjectStatus Status,
    DesignKind Design,
    ModelSource? Source = null,
    string? Description = null,
    string? Author = null,
    string? License = null,
    string? ModelUrl = null,
    string? OriginalUrl = null,
    string[]? AttachmentNames = null);
