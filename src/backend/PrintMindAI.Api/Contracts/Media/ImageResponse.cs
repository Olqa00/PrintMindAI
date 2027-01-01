using PrintMindAI.Application.Media;

namespace PrintMindAI.Api.Contracts.Media;

public sealed record ImageResponse(Guid Id, string Name, Guid? ProjectId, Guid? JobId,
    DateTimeOffset CreatedAtUtc, DateTimeOffset? TrashedAtUtc, bool IsCover, bool Purging,
    ImageVersionResponse[] Versions, Guid? CoverVersionId)
{
    public static ImageResponse From(ImageView item) =>
        new(item.Id, item.Name, item.ProjectId, item.JobId, item.CreatedAtUtc, item.TrashedAtUtc,
            item.IsCover, item.Purging, item.Versions.Select(v => new ImageVersionResponse(v.Id,
                v.Kind.ToString(), v.MediaType, v.Width, v.Height, v.Bytes, v.CreatedAtUtc, v.Recipe,
                v.Status?.ToString(), v.Background)).ToArray(), item.CoverVersionId);
}
