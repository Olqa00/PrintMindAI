using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media;

public interface IImageRepository
{
    Task AddAsync(ImageAsset asset, CancellationToken token);
    Task CheckLinksAsync(Guid owner, Guid? projectId, Guid? jobId, CancellationToken token);
    Task<ImageAsset> GetAsync(Guid owner, Guid id, CancellationToken token);
    Task<ImageAsset[]> ListAsync(Guid owner, bool trash, CancellationToken token);
    Task RemoveAsync(ImageAsset asset, CancellationToken token);
    Task SaveAsync(ImageAsset asset, CancellationToken token);
}
