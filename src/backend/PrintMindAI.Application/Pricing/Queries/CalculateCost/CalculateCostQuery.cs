using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.CalculateCost;

public sealed record CalculateCostQuery(CostInput Input) : IQuery<CostResult>;
