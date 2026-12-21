using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Media;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Media.Commands.CreateEditedVersion;
using PrintMindAI.Application.Media.Commands.ReviewImageVersion;
using PrintMindAI.Application.Media.Queries.ExportImageVersions;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[MediaGuard]
[Route("api/v1/images")]
public sealed class ImageEditsController : ControllerBase
{
    [HttpPost("{id:guid}/edits")]
    public async Task<IActionResult> Create(Guid id, EditRequest request,
        [FromServices] ICommandHandler<CreateEditedVersionCommand, Guid> handler, CancellationToken token)
    {
        var versionId = await handler.HandleAsync(new CreateEditedVersionCommand(id, request.Recipe), token);
        return Ok(new { versionId });
    }

    [HttpPost("export")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Export(ExportRequest request,
        [FromServices] IQueryHandler<ExportImageVersionsQuery, ImageContent> handler, CancellationToken token)
    {
        var result = await handler.HandleAsync(
            new ExportImageVersionsQuery(request.Items, request.Options, request.Zip), token);
        return File(result.Stream, result.MediaType, result.Name);
    }

    [HttpPost("{id:guid}/versions/{versionId:guid}/{decision}")]
    public async Task<IActionResult> Review(Guid id, Guid versionId, string decision,
        [FromServices] ICommandHandler<ReviewImageVersionCommand, bool> handler, CancellationToken token)
    {
        if (decision is not ("approve" or "reject"))
        {
            return BadRequest();
        }

        await handler.HandleAsync(new ReviewImageVersionCommand(id, versionId, decision == "approve"), token);
        return NoContent();
    }
}
