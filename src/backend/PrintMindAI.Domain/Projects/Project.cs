namespace PrintMindAI.Domain.Projects;

public enum ProjectStatus
{
    Idea,
    InProgress,
    ReadyToPrint,
    Completed,
    Archived
}

public enum DesignKind
{
    MyDesign,
    ThirdParty,
    Remix
}

public enum ModelSource
{
    Own,
    MakerWorld,
    Printables,
    Thingiverse,
    Cults3D,
    Other
}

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

public sealed class Project
{
    private Project()
    {
    }

    public Project(Guid ownerId, ProjectDetails details)
    {
        if (ownerId == Guid.Empty) throw new ArgumentException("Owner required.", nameof(ownerId));
        OwnerId = ownerId;
        Update(details);
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = "";
    public string? Description { get; private set; }
    public ProjectStatus Status { get; private set; }
    public DesignKind Design { get; private set; }
    public ModelSource? Source { get; private set; }
    public string? Author { get; private set; }
    public string? License { get; private set; }
    public string? ModelUrl { get; private set; }
    public string? OriginalUrl { get; private set; }
    public string[] AttachmentNames { get; private set; } = [];
    public DateTimeOffset CreatedAtUtc { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public DateTimeOffset? ArchivedAtUtc { get; private set; }

    public void Update(ProjectDetails details)
    {
        if (!Enum.IsDefined(details.Status) || !Enum.IsDefined(details.Design) ||
            (details.Source is { } source && !Enum.IsDefined(source)))
            throw new ArgumentException("Invalid project category.");
        var title = Clean(details.Title, 160, nameof(Title)) ??
                    throw new ArgumentException("Enter a title.", nameof(Title));
        var description = Clean(details.Description, 4000, nameof(Description));
        var author = Clean(details.Author, 160, nameof(Author));
        var license = Clean(details.License, 200, nameof(License));
        var model = Link(details.ModelUrl, nameof(ModelUrl));
        var original = Link(details.OriginalUrl, nameof(OriginalUrl));
        if (original != null && details.Design != DesignKind.Remix)
            throw new ArgumentException("Only remixes can reference an original.", nameof(OriginalUrl));
        var platform = model == null ? details.Source : Platform(model.Host);
        if (details.Source != null && platform != details.Source)
            throw new ArgumentException("Select the matching platform or use automatic detection.", nameof(Source));

        var names = details.AttachmentNames ?? [];
        if (names.Length > 20 || names.Any(n => string.IsNullOrWhiteSpace(n) || n.Length > 200 ||
                                                n.Trim() is "." or ".." || n.Any(char.IsControl) ||
                                                n.IndexOfAny(['/', '\\', ':']) >= 0))
            throw new ArgumentException("Enter up to 20 filenames without paths.", nameof(AttachmentNames));

        Title = title;
        Description = description;
        Author = author;
        License = license;
        Design = details.Design;
        Source = platform;
        ModelUrl = model?.AbsoluteUri;
        OriginalUrl = original?.AbsoluteUri;
        AttachmentNames = names.Select(n => n.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        Status = details.Status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        ArchivedAtUtc = Status == ProjectStatus.Archived ? UpdatedAtUtc : null;
    }

    public void Archive()
    {
        if (ArchivedAtUtc.HasValue) return;
        Status = ProjectStatus.Archived;
        ArchivedAtUtc = UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string? Clean(string? value, int limit, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (value.Length > limit || value.Contains('\0'))
            throw new ArgumentException($"Enter up to {limit} characters.", field);
        return value.Trim();
    }

    private static Uri? Link(string? input, string field)
    {
        var value = Clean(input, 2048, field);
        if (value == null) return null;
        if (!value.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            value.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c == '\\') ||
            value[8..].Split('/', '?', '#')[0].Contains('@') ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri) || !uri.IsDefaultPort ||
            uri.HostNameType != UriHostNameType.Dns || !uri.Host.Contains('.') ||
            uri.Host.EndsWith('.') || !uri.Host.All(char.IsAscii) || uri.AbsoluteUri.Length > 2048)
            throw new ArgumentException("Use an HTTPS domain link without credentials or custom ports.", field);
        return uri;
    }

    private static ModelSource Platform(string host)
    {
        return host switch
        {
            "makerworld.com" or "www.makerworld.com" => ModelSource.MakerWorld,
            "printables.com" or "www.printables.com" => ModelSource.Printables,
            "thingiverse.com" or "www.thingiverse.com" => ModelSource.Thingiverse,
            "cults3d.com" or "www.cults3d.com" => ModelSource.Cults3D,
            _ => ModelSource.Other
        };
    }
}
