using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Filaments.Queries.GetSpools;

public sealed class GetSpoolsQueryHandler(
    ICurrentUser user,
    ILogger<GetSpoolsQueryHandler> logger,
    ISpoolReader reader) : IQueryHandler<GetSpoolsQuery, SpoolInventory>
{
    public async Task<SpoolInventory> HandleAsync(GetSpoolsQuery query, CancellationToken token)
    {
        logger.LogDebug("Listing spools with archived flag {Archived}", query.Archived);
        var items = await reader.ListAsync(user.UserId, query.Archived, token);
        return new SpoolInventory(items);
    }
}
