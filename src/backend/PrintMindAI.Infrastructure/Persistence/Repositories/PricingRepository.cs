using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Pricing;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class PricingRepository(PrintMindDbContext db, ILogger<PricingRepository> logger) : IPricingRepository
{
    public async Task AddAsync(CostSnapshot snapshot, CancellationToken token)
    {
        db.CostSnapshots.Add(snapshot);
        await db.SaveChangesAsync(token);
        logger.LogInformation("Saved cost snapshot {Id}", snapshot.Id);
    }

    public async Task CheckSourceAsync(Guid owner, CostInput input, CancellationToken token)
    {
        if (input.PrinterId.HasValue)
        {
            await CheckPrinterAsync(owner, input.PrinterId.Value, token);
        }

        if (input.JobId == null)
        {
            if (input.Actual || input.Materials.Any(m => m.SpoolId.HasValue))
            {
                throw new ArgumentException("Job reference required.");
            }

            return;
        }

        var job = await db.PrintJobs.AsNoTracking().SingleOrDefaultAsync(
            j => j.Id == input.JobId && j.OwnerId == owner, token) ?? throw new KeyNotFoundException();
        var weights = input.Actual
            ? job.Result?.Usage.ToDictionary(m => m.SpoolId, m => m.TotalGrams)
            : job.Plan.Materials.ToDictionary(m => m.SpoolId, m => m.EstimatedGrams);
        if (weights == null || job.PrinterId != input.PrinterId || job.Plan.Copies != input.Copies ||
            input.Minutes != (input.Actual ? job.Result?.ActualMinutes : job.Plan.EstimatedMinutes) ||
            weights.Count != input.Materials.Length || input.Materials.DistinctBy(m => m.SpoolId).Count() != weights.Count ||
            input.Materials.Any(m => !weights.TryGetValue(m.SpoolId ?? Guid.Empty, out var grams) || grams != m.Grams))
        {
            throw new ArgumentException("Job quantities have changed.");
        }
    }

    public Task<CostSnapshot[]> HistoryAsync(Guid owner, CancellationToken token) =>
        db.CostSnapshots.AsNoTracking().Where(s => s.OwnerId == owner).OrderByDescending(s => s.CreatedAtUtc).ToArrayAsync(token);

    public Task<PricingRate[]> RatesAsync(Guid owner, CancellationToken token) =>
        db.PricingRates.AsNoTracking().Where(r => r.OwnerId == owner).ToArrayAsync(token);

    public async Task SaveRatesAsync(PricingRate rates, CancellationToken token)
    {
        if (rates.PrinterId != Guid.Empty)
        {
            await CheckPrinterAsync(rates.OwnerId, rates.PrinterId, token);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(token);
        await UpsertAsync(rates with { PrinterId = Guid.Empty, WearRate = null }, token);
        if (rates.PrinterId != Guid.Empty)
        {
            await UpsertAsync(rates with { Tariff = null, LaborRate = null }, token);
        }

        await transaction.CommitAsync(token);
        logger.LogInformation("Updated pricing defaults for {Currency}", rates.Currency);
    }

    private async Task CheckPrinterAsync(Guid owner, Guid id, CancellationToken token)
    {
        if (!await db.Printers.AnyAsync(p => p.OwnerId == owner && p.Id == id, token))
        {
            throw new KeyNotFoundException();
        }
    }

    private Task UpsertAsync(PricingRate rate, CancellationToken token) =>
        db.Database.ExecuteSqlAsync($"""
            INSERT INTO "PricingRates" ("OwnerId", "Currency", "PrinterId", "Tariff", "LaborRate", "WearRate")
            VALUES ({rate.OwnerId}, {rate.Currency}, {rate.PrinterId}, {rate.Tariff}, {rate.LaborRate}, {rate.WearRate})
            ON CONFLICT ("OwnerId", "Currency", "PrinterId") DO UPDATE SET
            "Tariff" = EXCLUDED."Tariff", "LaborRate" = EXCLUDED."LaborRate", "WearRate" = EXCLUDED."WearRate"
            """, token);
}
