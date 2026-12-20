using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Commands.SavePricingSettings;

public sealed record SavePricingSettingsCommand(string Currency, Guid? PrinterId, decimal? Tariff,
    decimal? LaborRate, decimal? WearRate) : ICommand<bool>;
