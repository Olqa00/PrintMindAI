namespace PrintMindAI.Application.Dashboard;

public sealed record PrintActivity(DateOnly Date, int Completed, int Failed, int Cancelled,
    long Minutes, decimal Grams, decimal? Cost, int Unpriced);
