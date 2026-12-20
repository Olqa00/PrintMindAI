using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Printers;
using PrintMindAI.Application.Printers;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/printers")]
public sealed class PrintersController(IPrinterService service) : ControllerBase
{
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken token)
    {
        try
        {
            return await service.ArchiveAsync(id, token) ? NoContent() : NotFound();
        }
        catch (PrinterArchivedException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult<PrinterResponse>> Create(CreatePrinterRequest request, CancellationToken token)
    {
        try
        {
            var p = await service.CreateAsync(new PrinterInput(request.Name, request.Manufacturer, request.Model,
                request.BuildVolume.ToDomain(), request.DefaultPowerWatts), token);
            return CreatedAtAction(nameof(Get), new { p.Id }, PrinterResponse.From(p));
        }
        catch (ArgumentException ex)
        {
            return InvalidPrinter(ex);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PrinterResponse>> Get(Guid id, CancellationToken token)
    {
        var p = await service.GetAsync(id, token);
        return p is null ? NotFound() : PrinterResponse.From(p);
    }

    [HttpGet]
    public async Task<IEnumerable<PrinterResponse>> List([FromQuery] bool archived, CancellationToken token)
    {
        return (await service.ListAsync(archived, token)).Select(PrinterResponse.From);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<PrinterResponse>> Update(Guid id, UpdatePrinterRequest request,
        CancellationToken token)
    {
        if (request.Name is null && request.Manufacturer is null && request.Model is null &&
            request.BuildVolume is null && !request.ChangePower)
        {
            return Problem(statusCode: 400, title: "Supply at least one field.");
        }

        try
        {
            var p = await service.UpdateAsync(id, new PrinterChanges(request.Name, request.Manufacturer, request.Model,
                request.BuildVolume?.ToDomain(), request.ChangePower, request.DefaultPowerWatts), token);
            return p is null ? NotFound() : PrinterResponse.From(p);
        }
        catch (ArgumentException ex)
        {
            return InvalidPrinter(ex);
        }
        catch (PrinterArchivedException)
        {
            return Problem(statusCode: 409, title: "Printer is archived.");
        }
    }

    private ActionResult InvalidPrinter(ArgumentException error)
    {
        ModelState.AddModelError(error.ParamName ?? "printer", error is ArgumentOutOfRangeException
            ? "Enter a positive value."
            : "Enter a non-empty value.");
        return ValidationProblem(ModelState);
    }
}
