using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers.Commands.CreatePrinter;

public sealed class CreatePrinterCommandHandler(
    ICurrentUser user,
    IPrinterRepository repository,
    ILogger<CreatePrinterCommandHandler> logger) : ICommandHandler<CreatePrinterCommand, PrinterView>
{
    public async Task<PrinterView> HandleAsync(CreatePrinterCommand command, CancellationToken token)
    {
        var input = command.Input;
        var printer = new Printer(user.UserId, input.Name, input.Manufacturer, input.Model,
            input.Volume, input.Power);
        repository.Add(printer);
        await repository.SaveAsync(token);
        logger.LogInformation("Created printer {PrinterId}", printer.Id);
        return PrinterView.From(printer);
    }
}
