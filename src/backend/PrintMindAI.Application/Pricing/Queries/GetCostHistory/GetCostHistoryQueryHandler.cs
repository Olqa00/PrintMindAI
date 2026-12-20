using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.GetCostHistory;

public sealed class GetCostHistoryQueryHandler(
    ICurrentUser user,
    IPricingRepository repository,
    ILogger<GetCostHistoryQueryHandler> logger) : IQueryHandler<GetCostHistoryQuery, CostSnapshot[]>
{
    public async Task<CostSnapshot[]> HandleAsync(GetCostHistoryQuery query, CancellationToken token)
    {
        var result = await repository.HistoryAsync(user.UserId, token);
        logger.LogDebug("GetCostHistory completed");
        return result;
    }
}
