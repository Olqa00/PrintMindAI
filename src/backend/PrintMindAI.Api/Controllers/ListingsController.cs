using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Listings;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Listings;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/listings")]
public sealed class ListingsController(
    ICommandHandler<ListingCommand, ListingRevision?> write,
    IQueryHandler<GetListingsQuery, IReadOnlyList<ListingRevision>> read) : ControllerBase
{
    [HttpPost("{id:guid}/{actionName}")]
    public Task<IActionResult> Advance(Guid id, string actionName, RevisionRequest request, CancellationToken token)
    {
        if (actionName is not ("Approve" or "Restore" or "Review"))
        {
            return Task.FromResult<IActionResult>(BadRequest());
        }

        return Save(new(id, actionName, request.ExpectedVersion, RestoreVersion: request.RestoreVersion), token);
    }

    [HttpPut("{id:guid}")]
    public Task<IActionResult> Edit(Guid id, UpdateListingRequest request, CancellationToken token) =>
        Save(new(id, "Edit", request.ExpectedVersion, request.Content.ToContent()), token);

    [HttpPost]
    [HttpPost("{id:guid}/regenerate")]
    public Task<IActionResult> Generate([FromRoute] Guid? id, GenerateListingRequest request, CancellationToken token)
    {
        var facts = new ListingContent("", "", "", request.Features, request.Tags, request.Printing,
            request.Materials, request.Assembly, request.Notes);
        var source = new ListingSource(request.ProjectId, request.JobId, request.PhotoIds, request.Language,
            null, null, null, null, facts);
        return Save(new(id, id.HasValue ? "Regenerate" : "Generate", request.ExpectedVersion, Input: source), token);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> History(Guid id, CancellationToken token)
    {
        var rows = await read.HandleAsync(new(id), token);
        return rows.Count == 0 ? NotFound() : Ok(rows.Select(ListingResponse.From));
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken token) =>
        Ok((await read.HandleAsync(new GetListingsQuery(DraftId: null), token)).Select(ListingResponse.From));

    private async Task<IActionResult> Save(ListingCommand command, CancellationToken token)
    {
        try
        {
            var revision = await write.HandleAsync(command, token);
            return revision == null ? NotFound() : Ok(ListingResponse.From(revision));
        }
        catch (ArgumentException)
        {
            return BadRequest();
        }
        catch (InvalidOperationException)
        {
            return Conflict();
        }
    }
}
