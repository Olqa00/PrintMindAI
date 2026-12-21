using System.Text.Json.Serialization;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Api.Contracts.Media;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EditRequest(ImageEditRecipe Recipe);
