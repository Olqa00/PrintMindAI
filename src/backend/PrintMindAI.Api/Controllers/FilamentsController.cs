using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Filaments;
using PrintMindAI.Application.Filaments;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/filaments")]
public sealed class FilamentsController(IFilamentService service) : ControllerBase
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
            return CreatedAtAction(nameof(Get), new { spool.Id }, SpoolResponse.From(spool));
        }
        catch (ArgumentException error)
        {
            return InvalidSpool(error);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpoolResponse>> Get(Guid id, CancellationToken token)
    {
        var spool = await service.GetAsync(id, token);
        return spool is null ? NotFound() : SpoolResponse.From(spool);
    }

    [HttpGet]
    public async Task<SpoolList> List([FromQuery] bool archived, CancellationToken token)
    {
        var items = (await service.ListAsync(archived, token)).Select(SpoolResponse.From).ToArray();
        return new SpoolList(items, items.Sum(s => s.RemainingWeightGrams),
            items.Count(s => s.Stock == "low"), items.Count(s => s.Stock == "empty"));
    }

    [HttpPut("{id:guid}/details")]
    public async Task<ActionResult<SpoolResponse>> Update(Guid id, SpoolMetadata request, CancellationToken token)
    {
        try
        {
            var spool = await service.UpdateAsync(id, request.ToDomain(), token);
            return spool is null ? NotFound() : SpoolResponse.From(spool);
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
