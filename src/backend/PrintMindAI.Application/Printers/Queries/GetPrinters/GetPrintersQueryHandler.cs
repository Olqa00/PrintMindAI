using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Queries.GetPrinters;

public sealed class GetPrintersQueryHandler(
    ICurrentUser user,
    ILogger<GetPrintersQueryHandler> logger,
    IPrinterReader reader) : IQueryHandler<GetPrintersQuery, IReadOnlyList<PrinterView>>
{
    public Task<IReadOnlyList<PrinterView>> HandleAsync(GetPrintersQuery query, CancellationToken token)
    {
        logger.LogDebug("Listing printers with archived flag {Archived}", query.Archived);
        return reader.ListAsync(user.UserId, query.Archived, token);
    }
}
