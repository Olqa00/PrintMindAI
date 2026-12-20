using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Printers;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Printers.Commands.ArchivePrinter;
using PrintMindAI.Application.Printers.Commands.CreatePrinter;
using PrintMindAI.Application.Printers.Commands.UpdatePrinter;
using PrintMindAI.Application.Printers.Exceptions;
using PrintMindAI.Application.Printers.Queries.GetPrinterById;
using PrintMindAI.Application.Printers.Queries.GetPrinters;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/printers")]
public sealed class PrintersController(
    ICommandHandler<ArchivePrinterCommand, bool> archivePrinter,
    ICommandHandler<CreatePrinterCommand, PrinterView> createPrinter,
    ICommandHandler<UpdatePrinterCommand, PrinterView?> updatePrinter,
    IQueryHandler<GetPrinterByIdQuery, PrinterView?> getPrinter,
    IQueryHandler<GetPrintersQuery, IReadOnlyList<PrinterView>> listPrinters) : ControllerBase
{
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken token)
    {
        return await archivePrinter.HandleAsync(new ArchivePrinterCommand(id), token) ? NoContent() : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<PrinterResponse>> Create(CreatePrinterRequest request, CancellationToken token)
    {
        try
        {
            var input = new PrinterInput(request.Name, request.Manufacturer, request.Model,
                request.BuildVolume.ToDomain(), request.DefaultPowerWatts);
            var printer = await createPrinter.HandleAsync(new CreatePrinterCommand(input), token);
            return CreatedAtAction(nameof(Get), new { printer.Id }, PrinterResponse.From(printer));
        }
        catch (ArgumentException ex)
        {
            return InvalidPrinter(ex);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PrinterResponse>> Get(Guid id, CancellationToken token)
    {
        var printer = await getPrinter.HandleAsync(new GetPrinterByIdQuery(id), token);
        return printer is null ? NotFound() : PrinterResponse.From(printer);
    }

    [HttpGet]
    public async Task<IEnumerable<PrinterResponse>> List([FromQuery] bool archived, CancellationToken token)
    {
        var items = await listPrinters.HandleAsync(new GetPrintersQuery(archived), token);
        return items.Select(PrinterResponse.From);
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
            var changes = new PrinterChanges(request.Name, request.Manufacturer, request.Model,
                request.BuildVolume?.ToDomain(), request.ChangePower, request.DefaultPowerWatts);
            var printer = await updatePrinter.HandleAsync(new UpdatePrinterCommand(id, changes), token);
            return printer is null ? NotFound() : PrinterResponse.From(printer);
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
