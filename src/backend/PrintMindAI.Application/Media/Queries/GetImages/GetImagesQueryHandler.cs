using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Queries.GetImages;

public sealed class GetImagesQueryHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<GetImagesQueryHandler> logger) : IQueryHandler<GetImagesQuery, ImageView[]>
{
    public async Task<ImageView[]> HandleAsync(GetImagesQuery query, CancellationToken token)
    {
        var assets = await repository.ListAsync(user.UserId, query.Trash, token);
        var covers = assets.Where(a => a.ProjectId.HasValue && !a.TrashedAtUtc.HasValue)
            .GroupBy(a => a.ProjectId)
            .Select(g => g.OrderByDescending(a => a.CoverSelectedAtUtc).ThenBy(a => a.CreatedAtUtc).ThenBy(a => a.Id).First().Id)
            .ToHashSet();
        logger.LogDebug("Listed {Count} images", assets.Length);
        return assets.Select(a => new ImageView(a.Id, a.Name, a.ProjectId, a.JobId, a.CreatedAtUtc, a.TrashedAtUtc,
            covers.Contains(a.Id), a.Purging, a.Versions.OrderBy(v => v.Kind).ThenByDescending(v => v.CreatedAtUtc).ToArray(), a.CoverVersionId)).ToArray();
    }
}
