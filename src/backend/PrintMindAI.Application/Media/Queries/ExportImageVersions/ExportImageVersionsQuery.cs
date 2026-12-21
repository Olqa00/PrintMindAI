using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Queries.ExportImageVersions;

public sealed record ExportImageVersionsQuery(ExportSelection[] Items, ImageExportOptions Options, bool Zip) : IQuery<ImageContent>;
