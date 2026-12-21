namespace PrintMindAI.Application.Media;

public interface IImageStorage
{
    Task DeleteAsync(Guid owner, Guid assetId);
    void DeleteVersion(Guid owner, Guid assetId, Guid versionId);
    Stream Open(Guid owner, Guid assetId, Guid versionId);
    Task WriteAsync(Guid owner, Guid assetId, Guid versionId, ReadOnlyMemory<byte> data, CancellationToken token);
}
