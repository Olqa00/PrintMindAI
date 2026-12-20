using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Jobs.Queries.GetMovements;

public sealed class GetMovementsQueryHandler(
    ICurrentUser user,
    IJobReader reader,
    ILogger<GetMovementsQueryHandler> logger) : IQueryHandler<GetMovementsQuery, StockMovement[]>
{
    public async Task<StockMovement[]> HandleAsync(GetMovementsQuery query, CancellationToken token)
    {
        var result = await reader.MovementsAsync(user.UserId, query.SpoolId, token);
        logger.LogDebug("Read {Count} records for GetMovements", result.Length);
        return result;
    }
}
