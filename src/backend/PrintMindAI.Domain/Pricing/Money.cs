namespace PrintMindAI.Domain.Pricing;

internal static class Money
{
    internal static decimal? Round(decimal? value) =>
        value.HasValue ? decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero) : null;
}
