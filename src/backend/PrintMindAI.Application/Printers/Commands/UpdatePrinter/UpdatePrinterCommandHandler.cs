using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Printers.Exceptions;

namespace PrintMindAI.Application.Printers.Commands.UpdatePrinter;

public sealed class UpdatePrinterCommandHandler(
    ICurrentUser user,
    IPrinterRepository repository,
    ILogger<UpdatePrinterCommandHandler> logger) : ICommandHandler<UpdatePrinterCommand, PrinterView?>
{
    public async Task<PrinterView?> HandleAsync(UpdatePrinterCommand command, CancellationToken token)
    {
        var printer = await repository.FindAsync(user.UserId, command.Id, token);
        if (printer is null)
        {
            logger.LogWarning("Printer {PrinterId} was not found", command.Id);
            return null;
        }

        if (printer.ArchivedAtUtc.HasValue)
        {
            logger.LogWarning("Cannot edit archived printer {PrinterId}", command.Id);
            throw new PrinterArchivedException();
        }

        var changes = command.Changes;
        printer.Update(changes.Name ?? printer.Name, changes.Manufacturer ?? printer.Manufacturer,
            changes.Model ?? printer.Model, changes.Volume ?? printer.BuildVolume,
            changes.ChangePower ? changes.Power : printer.DefaultPowerWatts);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated printer {PrinterId}", printer.Id);
        return PrinterView.From(printer);
    }
}
