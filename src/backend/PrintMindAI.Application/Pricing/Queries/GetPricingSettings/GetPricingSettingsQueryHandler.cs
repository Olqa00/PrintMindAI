using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.GetPricingSettings;

public sealed class GetPricingSettingsQueryHandler(
    ICurrentUser user,
    IPricingRepository repository,
    ILogger<GetPricingSettingsQueryHandler> logger) : IQueryHandler<GetPricingSettingsQuery, PricingRate[]>
{
    public async Task<PricingRate[]> HandleAsync(GetPricingSettingsQuery query, CancellationToken token)
    {
        var result = await repository.RatesAsync(user.UserId, token);
        logger.LogDebug("GetPricingSettings completed");
        return result;
    }
}
