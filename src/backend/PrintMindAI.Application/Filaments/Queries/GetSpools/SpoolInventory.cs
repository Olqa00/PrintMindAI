namespace PrintMindAI.Application.Filaments.Queries.GetSpools;

public sealed record SpoolInventory(IReadOnlyList<SpoolView> Items)
{
    public int EmptyCount => Items.Count(item => item.Stock == SpoolStock.Empty);
    public int LowCount => Items.Count(item => item.Stock == SpoolStock.Low);
    public decimal RemainingGrams => Items.Sum(item => item.RemainingWeightGrams);
}
