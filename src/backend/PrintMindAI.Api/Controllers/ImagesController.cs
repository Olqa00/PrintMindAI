using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Media;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Media.Commands.AssignImage;
using PrintMindAI.Application.Media.Commands.DeleteImage;
using PrintMindAI.Application.Media.Commands.RestoreImage;
using PrintMindAI.Application.Media.Commands.SetCoverImage;
using PrintMindAI.Application.Media.Commands.TrashImage;
using PrintMindAI.Application.Media.Commands.UploadImage;
using PrintMindAI.Application.Media.Queries.GetImages;
using PrintMindAI.Application.Media.Queries.GetImageVersion;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[MediaGuard]
[Route("api/v1/images")]
public sealed class ImagesController(ImageLimits limits) : ControllerBase
{
    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, AssignmentRequest request,
        [FromServices] ICommandHandler<AssignImageCommand, bool> handler, CancellationToken token)
    {
        await handler.HandleAsync(new AssignImageCommand(id, request.ProjectId, request.JobId), token);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] bool confirmed,
        [FromServices] ICommandHandler<DeleteImageCommand, bool> handler, CancellationToken token)
    {
        await handler.HandleAsync(new DeleteImageCommand(id, confirmed), token);
        return NoContent();
    }

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, [FromServices] ICommandHandler<RestoreImageCommand, bool> handler, CancellationToken token)
    {
        await handler.HandleAsync(new RestoreImageCommand(id), token);
        return NoContent();
    }

    [HttpGet("limits")]
    public ImageLimits Limits() => limits;

    [HttpGet]
    public async Task<IEnumerable<ImageResponse>> List([FromQuery] bool trash,
        [FromServices] IQueryHandler<GetImagesQuery, ImageView[]> handler, CancellationToken token) =>
        (await handler.HandleAsync(new GetImagesQuery(trash), token)).Select(ImageResponse.From);

    [HttpPost("{id:guid}/cover")]
    public async Task<IActionResult> Cover(Guid id, [FromQuery] Guid? versionId, [FromServices] ICommandHandler<SetCoverImageCommand, bool> handler, CancellationToken token)
    {
        await handler.HandleAsync(new SetCoverImageCommand(id, versionId), token);
        return NoContent();
    }

    [HttpPost("{id:guid}/trash")]
    public async Task<IActionResult> Trash(Guid id, [FromServices] ICommandHandler<TrashImageCommand, bool> handler, CancellationToken token)
    {
        await handler.HandleAsync(new TrashImageCommand(id), token);
        return NoContent();
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26 * 1024 * 1024)]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] Guid? projectId,
        [FromForm] Guid? jobId, [FromServices] ICommandHandler<UploadImageCommand, Guid> handler, CancellationToken token)
    {
        if (file.Length > limits.MaxBytes)
        {
            return StatusCode(413);
        }

        if (Request.Form.Files.Count != 1 || file.Length == 0)
        {
            return BadRequest();
        }

        var bytes = new byte[checked((int)file.Length)];
        await using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(bytes, token);
        var command = new UploadImageCommand(file.FileName, file.ContentType, bytes, projectId, jobId);
        return Ok(new { Id = await handler.HandleAsync(command, token) });
    }

    [HttpGet("{id:guid}/versions/{versionId:guid}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Version(Guid id, Guid versionId, [FromQuery] bool download,
        [FromServices] IQueryHandler<GetImageVersionQuery, ImageContent> handler, CancellationToken token)
    {
        var content = await handler.HandleAsync(new GetImageVersionQuery(id, versionId, download), token);
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
        return File(content.Stream, content.MediaType, download ? content.Name : null);
    }
}
