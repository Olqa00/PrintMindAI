using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Publications;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Publications;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/listings/{id:guid}/exports")]
public sealed class PublicationsController(
    ICommandHandler<ExportPublicationCommand, ImageContent> export,
    IQueryHandler<GetPublicationHistoryQuery, PublicationExport[]> history) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Export(Guid id, PublicationRequest request, CancellationToken token)
    {
        if (Request.Headers["X-PrintMind"] != "publication" || request.Photos.Length > 10
            || request.Photos.Any(p => p == null))
        {
            return BadRequest();
        }

        try
        {
            var photos = request.Photos.Select(p => new PublicationPhoto(p.Id, p.VersionId)).ToArray();
            var settings = new PublicationSettings(request.Draft, photos,
                new(request.Format, request.Quality, request.MaxEdge), request.Output);
            var file = await export.HandleAsync(new(id, request.Version, settings), token);
            Response.Headers.CacheControl = "no-store";
            return File(file.Stream, file.MediaType, file.Name);
        }
        catch (ArgumentException)
        {
            return BadRequest();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException
            or InvalidOperationException or InvalidDataException)
        {
            return Conflict();
        }
    }

    [HttpGet]
    public async Task<IActionResult> History(Guid id, CancellationToken token)
    {
        var rows = await history.HandleAsync(new(id), token);
        return Ok(rows.Select(PublicationResponse.From));
    }
}
