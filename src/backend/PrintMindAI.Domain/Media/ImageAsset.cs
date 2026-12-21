namespace PrintMindAI.Domain.Media;

public sealed class ImageAsset
{
    private ImageAsset()
    {
    }

    public ImageAsset(Guid owner, string name, Guid? projectId, Guid? jobId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (owner == Guid.Empty || name.Length > 200 || name.Any(char.IsControl) || name.IndexOfAny(['/', '\\']) >= 0)
        {
            throw new ArgumentException("Invalid owner or filename.");
        }

        Name = name;
        OwnerId = owner;
        Assign(projectId, jobId);
    }

    public DateTimeOffset? CoverSelectedAtUtc { get; private set; }
    public Guid? CoverVersionId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; } = DateTimeOffset.UtcNow;
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid? JobId { get; private set; }
    public string Name { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public Guid? ProjectId { get; private set; }
    public bool Purging { get; private set; }
    public Guid? LastEditId { get; private set; }
    public DateTimeOffset? TrashedAtUtc { get; private set; }
    public List<ImageVersion> Versions { get; private set; } = [];

    public void AddEdit(ImageVersion version)
    {
        RequireActive();
        if (version.AssetId != Id || version.Status != EditStatus.Pending)
        {
            throw new ArgumentException("Expected a new edit of this image.");
        }

        LastEditId = version.Id;
        Versions.Add(version);
    }

    public void Assign(Guid? projectId, Guid? jobId)
    {
        RequireActive();
        if (projectId == Guid.Empty || jobId == Guid.Empty || (jobId != null && projectId == null))
        {
            throw new ArgumentException("Invalid project or job.");
        }

        if (projectId != ProjectId)
        {
            CoverSelectedAtUtc = null;
            CoverVersionId = null;
        }

        ProjectId = projectId;
        JobId = jobId;
    }

    public void BeginPurge()
    {
        if (TrashedAtUtc == null)
        {
            throw new InvalidOperationException("Move to trash before permanent deletion.");
        }

        Purging = true;
    }

    public void Restore()
    {
        if (Purging)
        {
            throw new InvalidOperationException("Deletion is in progress.");
        }

        TrashedAtUtc = null;
    }

    public void SelectCover(Guid? versionId = null)
    {
        RequireActive();
        if (ProjectId == null)
        {
            throw new InvalidOperationException("Select a project first.");
        }

        if (versionId.HasValue && !Versions.Any(v => v.Id == versionId && v.Status == EditStatus.Approved))
        {
            throw new InvalidOperationException("Select an approved edit.");
        }

        CoverVersionId = versionId;
        CoverSelectedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Trash()
    {
        RequireActive();
        CoverVersionId = null;
        TrashedAtUtc = DateTimeOffset.UtcNow;
        CoverSelectedAtUtc = null;
    }

    private void RequireActive()
    {
        if (TrashedAtUtc.HasValue)
        {
            throw new InvalidOperationException("Restore this image first.");
        }
    }
}
