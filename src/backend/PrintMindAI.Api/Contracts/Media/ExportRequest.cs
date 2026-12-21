using System.Text.Json.Serialization;
using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Api.Contracts.Media;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ExportRequest(ExportSelection[] Items, ImageExportOptions Options, bool Zip);
