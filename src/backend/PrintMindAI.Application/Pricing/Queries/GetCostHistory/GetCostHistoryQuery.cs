using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.GetCostHistory;

public sealed record GetCostHistoryQuery() : IQuery<CostSnapshot[]>;
