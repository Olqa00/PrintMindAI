using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Commands.SaveCostCalculation;

public sealed record SaveCostCalculationCommand(CostInput Input) : ICommand<CostSnapshot>;
