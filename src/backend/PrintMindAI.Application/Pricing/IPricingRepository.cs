using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing;

public interface IPricingRepository
{
    Task AddAsync(CostSnapshot snapshot, CancellationToken token);
    Task CheckSourceAsync(Guid owner, CostInput input, CancellationToken token);
    Task<CostSnapshot[]> HistoryAsync(Guid owner, CancellationToken token);
    Task<PricingRate[]> RatesAsync(Guid owner, CancellationToken token);
    Task SaveRatesAsync(PricingRate rates, CancellationToken token);
}
