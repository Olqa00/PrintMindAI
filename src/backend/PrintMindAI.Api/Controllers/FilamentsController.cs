using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Filaments;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/filaments")]
public sealed class FilamentsController(
    IFilamentService service,
    IQueryHandler<GetSpoolByIdQuery, SpoolView?> getSpool,
    IQueryHandler<GetSpoolsQuery, SpoolInventory> getSpools) : ControllerBase
{
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken token)
    {
        try
        {
            return await service.ArchiveAsync(id, token) ? NoContent() : NotFound();
        }
        catch (SpoolArchivedException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult<SpoolResponse>> Create(CreateSpoolRequest request, CancellationToken token)
    {
        try
        {
            var spool = await service.CreateAsync(request.InitialWeightGrams,
                request.RemainingWeightGrams!.Value, request.Details.ToDomain(), token);
            return CreatedAtAction(nameof(Get), new { spool.Id }, SpoolResponse.From(SpoolView.From(spool)));
        }
        catch (ArgumentException error)
        {
            return InvalidSpool(error);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpoolResponse>> Get(Guid id, CancellationToken token)
    {
        var spool = await getSpool.HandleAsync(new GetSpoolByIdQuery(id), token);
        return spool is null ? NotFound() : SpoolResponse.From(spool);
    }

    [HttpGet]
    public async Task<SpoolList> List([FromQuery] bool archived, CancellationToken token)
    {
        var inventory = await getSpools.HandleAsync(new GetSpoolsQuery(archived), token);
        return new SpoolList(inventory.Items.Select(SpoolResponse.From).ToArray(),
            inventory.RemainingGrams, inventory.LowCount, inventory.EmptyCount);
    }

    [HttpPut("{id:guid}/details")]
    public async Task<ActionResult<SpoolResponse>> Update(Guid id, SpoolMetadata request, CancellationToken token)
    {
        try
        {
            var spool = await service.UpdateAsync(id, request.ToDomain(), token);
            return spool is null ? NotFound() : SpoolResponse.From(SpoolView.From(spool));
        }
        catch (ArgumentException error)
        {
            return InvalidSpool(error);
        }
        catch (SpoolArchivedException)
        {
            return Problem(statusCode: 409, title: "Spool is archived.");
        }
    }

    private ActionResult InvalidSpool(ArgumentException error)
    {
        ModelState.AddModelError(error.ParamName ?? "spool", "Invalid spool value.");
        return ValidationProblem(ModelState);
    }
}
