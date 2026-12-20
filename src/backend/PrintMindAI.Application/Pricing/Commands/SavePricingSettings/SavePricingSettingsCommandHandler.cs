using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Commands.SavePricingSettings;

public sealed class SavePricingSettingsCommandHandler(
    ICurrentUser user,
    IPricingRepository repository,
    ILogger<SavePricingSettingsCommandHandler> logger) : ICommandHandler<SavePricingSettingsCommand, bool>
{
    public async Task<bool> HandleAsync(SavePricingSettingsCommand command, CancellationToken token)
    {
        if (command.Currency is not ("PLN" or "EUR" or "USD") || command.Tariff < 0 ||
            command.LaborRate < 0 || command.WearRate < 0 || command.PrinterId == Guid.Empty ||
            (command.PrinterId == null && command.WearRate != null))
        {
            throw new ArgumentException("Check currency and rates.");
        }

        await repository.SaveRatesAsync(new PricingRate(user.UserId, command.Currency, command.PrinterId ?? Guid.Empty,
            command.Tariff, command.LaborRate, command.WearRate), token);
        const bool result = true;
        logger.LogInformation("SavePricingSettings completed");
        return result;
    }
}
