using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Media;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Media.Commands.ComposeBackground;
using PrintMindAI.Application.Media.Queries.GetImageVersion;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[MediaGuard]
[Route("api/v1/images/{id:guid}")]
public sealed class BackgroundsController : ControllerBase
{
    [HttpPost("backgrounds")]
    public async Task<IActionResult> Compose(Guid id, CompositionRequest request,
        [FromServices] ICommandHandler<ComposeBackgroundCommand, Guid> handler, CancellationToken token)
    {
        var command = new ComposeBackgroundCommand(id, request.Mask, request.Width, request.Height,
            request.Style, request.Variant, request.SourceId, request.Approved);
        return Ok(new { VersionId = await handler.HandleAsync(command, token) });
    }

    [HttpGet("versions/{versionId:guid}/mask")]
    public async Task<IActionResult> Mask(Guid id, Guid versionId,
        [FromServices] IQueryHandler<GetImageVersionQuery, ImageContent> handler, CancellationToken token)
    {
        var result = await handler.HandleAsync(new GetImageVersionQuery(id, versionId, Mask: true), token);
        return File(result.Stream, result.MediaType);
    }
}
