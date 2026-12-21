using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media;

public sealed record ImageView(Guid Id, string Name, Guid? ProjectId, Guid? JobId, DateTimeOffset CreatedAtUtc,
    DateTimeOffset? TrashedAtUtc, bool IsCover, bool Purging, ImageVersion[] Versions, Guid? CoverVersionId);
