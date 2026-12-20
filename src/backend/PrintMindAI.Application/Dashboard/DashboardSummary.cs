namespace PrintMindAI.Application.Dashboard;

public sealed record DashboardSummary(int Completed, int Failed, int Cancelled, long Minutes,
    decimal Grams, decimal? Cost, int Unpriced)
{
    public decimal? SuccessRate => Completed + Failed == 0
        ? null
        : decimal.Round(100m * Completed / (Completed + Failed), 1, MidpointRounding.AwayFromZero);
}
