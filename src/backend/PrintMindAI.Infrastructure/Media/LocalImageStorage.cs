using PrintMindAI.Application.Media;

namespace PrintMindAI.Infrastructure.Media;

internal sealed class LocalImageStorage(string root) : IImageStorage
{
    private readonly string directory = Path.IsPathFullyQualified(root)
        ? Path.GetFullPath(root)
        : throw new ArgumentException("Media root must be absolute.");

    public Task DeleteAsync(Guid owner, Guid assetId)
    {
        var folder = Folder(owner, assetId);
        if (Directory.Exists(folder))
        {
            foreach (var file in Directory.EnumerateFiles(folder))
            {
                if (Guid.TryParseExact(Path.GetFileName(file), "N", out _))
                {
                    File.Delete(file);
                }
            }

            Directory.Delete(folder);
        }

        return Task.CompletedTask;
    }

    public void DeleteVersion(Guid owner, Guid assetId, Guid versionId) =>
        File.Delete(Path.Combine(Folder(owner, assetId), versionId.ToString("N")));

    public Stream Open(Guid owner, Guid assetId, Guid versionId)
    {
        var path = Path.Combine(Folder(owner, assetId), versionId.ToString("N"));
        if (new FileInfo(path).LinkTarget != null)
        {
            throw new IOException("Unexpected link in media file.");
        }

        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, true);
    }

    public async Task WriteAsync(Guid owner, Guid assetId, Guid versionId, ReadOnlyMemory<byte> data, CancellationToken token)
    {
        var folder = Folder(owner, assetId);
        Directory.CreateDirectory(folder);
        await using var output = new FileStream(Path.Combine(folder, versionId.ToString("N")),
            FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, true);
        await output.WriteAsync(data, token);
    }

    private string Folder(Guid owner, Guid assetId)
    {
        var path = directory;
        foreach (var segment in new[] { "owners", owner.ToString("N"), "images", assetId.ToString("N") })
        {
            path = Path.Combine(path, segment);
            if (new DirectoryInfo(path).LinkTarget != null)
            {
                throw new IOException("Unexpected link in media directory.");
            }
        }

        return path;
    }
}
