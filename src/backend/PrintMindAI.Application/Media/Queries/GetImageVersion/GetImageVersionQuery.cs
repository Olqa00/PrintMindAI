using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Queries.GetImageVersion;

public sealed record GetImageVersionQuery(Guid Id, Guid VersionId, bool Download = false, bool Mask = false)
    : IQuery<ImageContent>;
