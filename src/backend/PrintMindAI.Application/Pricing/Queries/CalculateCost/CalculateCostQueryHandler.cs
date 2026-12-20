using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.CalculateCost;

public sealed class CalculateCostQueryHandler(
    ICurrentUser user,
    IPricingRepository repository,
    ILogger<CalculateCostQueryHandler> logger) : IQueryHandler<CalculateCostQuery, CostResult>
{
    public async Task<CostResult> HandleAsync(CalculateCostQuery query, CancellationToken token)
    {
        var result = CostCalculator.Calculate(query.Input);
        await repository.CheckSourceAsync(user.UserId, query.Input, token);
        logger.LogDebug("CalculateCost completed");
        return result;
    }
}
