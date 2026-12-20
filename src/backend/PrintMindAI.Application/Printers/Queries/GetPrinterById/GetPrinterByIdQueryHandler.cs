using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Queries.GetPrinterById;

public sealed class GetPrinterByIdQueryHandler(
    ICurrentUser user,
    ILogger<GetPrinterByIdQueryHandler> logger,
    IPrinterReader reader) : IQueryHandler<GetPrinterByIdQuery, PrinterView?>
{
    public Task<PrinterView?> HandleAsync(GetPrinterByIdQuery query, CancellationToken token)
    {
        logger.LogDebug("Looking up printer {PrinterId}", query.Id);
        return reader.FindAsync(user.UserId, query.Id, token);
    }
}
