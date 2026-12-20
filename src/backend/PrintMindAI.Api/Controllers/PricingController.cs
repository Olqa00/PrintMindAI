using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Pricing;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Pricing.Queries.CalculateCost;
using PrintMindAI.Application.Pricing.Queries.GetCostHistory;
using PrintMindAI.Application.Pricing.Queries.GetPricingSettings;
using PrintMindAI.Application.Pricing.Commands.SaveCostCalculation;
using PrintMindAI.Application.Pricing.Commands.SavePricingSettings;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[PricingErrors]
[Route("api/v1/cost-estimates")]
public sealed class PricingController(
    IQueryHandler<CalculateCostQuery, CostResult> calculate,
    IQueryHandler<GetCostHistoryQuery, CostSnapshot[]> history,
    IQueryHandler<GetPricingSettingsQuery, PricingRate[]> settings,
    ICommandHandler<SaveCostCalculationCommand, CostSnapshot> save,
    ICommandHandler<SavePricingSettingsCommand, bool> update) : ControllerBase
{
    [HttpPost("preview")]
    public Task<CostResult> Calculate(CalculationRequest request, CancellationToken token) =>
        calculate.HandleAsync(new CalculateCostQuery(request.ToInput()), token);

    [HttpGet]
    public async Task<IEnumerable<SnapshotResponse>> History(CancellationToken token) =>
        (await history.HandleAsync(new GetCostHistoryQuery(), token)).Select(SnapshotResponse.From);

    [HttpPost]
    public async Task<SnapshotResponse> Save(CalculationRequest request, CancellationToken token) =>
        SnapshotResponse.From(await save.HandleAsync(new SaveCostCalculationCommand(request.ToInput()), token));

    [HttpGet("settings")]
    public async Task<IEnumerable<PricingSettingsRequest>> Settings(CancellationToken token) =>
        (await settings.HandleAsync(new GetPricingSettingsQuery(), token)).Select(r =>
            new PricingSettingsRequest(r.Currency, r.PrinterId == Guid.Empty ? null : r.PrinterId,
                r.Tariff, r.LaborRate, r.WearRate));

    [HttpPut("settings")]
    public async Task<IActionResult> Update(PricingSettingsRequest request, CancellationToken token)
    {
        await update.HandleAsync(new SavePricingSettingsCommand(request.Currency, request.PrinterId, request.Tariff,
            request.LaborRate, request.WearRate), token);
        return NoContent();
    }
}
