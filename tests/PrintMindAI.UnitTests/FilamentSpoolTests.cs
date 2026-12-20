using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class FilamentSpoolTests
{
    private static readonly SpoolDetails Details = new("Maker", "PLA", "Mint");

    [TestMethod]
    public void DefaultThresholdIncludesBoundaryAndUnknownPriceStaysUnknown()
    {
        var spool = new FilamentSpool(Guid.NewGuid(), 750, 150, Details);
        Assert.AreEqual(150m, spool.LowStockThresholdGrams);
        Assert.AreEqual(20m, spool.RemainingPercentage);
        Assert.IsTrue(spool.IsLowStock);
        Assert.IsFalse(spool.IsEmpty);
        Assert.IsNull(spool.CostPerKilogram);
        Assert.AreEqual("PLN", spool.Currency);
    }

    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(-1, 0)]
    [DataRow(500, -1)]
    [DataRow(500, 501)]
    public void RejectsInvalidStock(int initial, int remaining)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new FilamentSpool(Guid.NewGuid(), initial, remaining, Details));
    }

    [TestMethod]
    public void UsesOriginalNetWeightAndSupportsCustomThreshold()
    {
        var spool = new FilamentSpool(Guid.NewGuid(), 500, 50.5m,
            Details with { PurchasePrice = 19.99m, LowStockThresholdGrams = 50 });
        Assert.AreEqual(39.98m, spool.CostPerKilogram);
        Assert.IsFalse(spool.IsLowStock);
        spool.Update(Details with { Currency = "EUR", PurchasePrice = 0 });
        Assert.AreEqual(0m, spool.CostPerKilogram);
        Assert.AreEqual(50.5m, spool.RemainingWeightGrams);
    }

    [TestMethod]
    public void RejectsInvalidEditsWithoutChangingState()
    {
        var spool = new FilamentSpool(Guid.NewGuid(), 100, 0, Details);
        foreach (var invalid in new[]
                 {
                     Details with { PurchasePrice = -1 }, Details with { Currency = "GBP" },
                     Details with { PurchasePrice = 0.001m }, Details with { LowStockThresholdGrams = 101 },
                     Details with { LowStockThresholdGrams = -1 }, Details with { ColorHex = "#fake00" },
                     Details with { MaterialType = " " }, Details with { ColorName = "" }
                 })
            Assert.Throws<ArgumentException>(() => spool.Update(invalid));
        Assert.IsTrue(spool.IsEmpty);
        Assert.IsNull(spool.PurchasePrice);
        spool.Archive();
        Assert.ThrowsExactly<InvalidOperationException>(() => spool.Update(Details));
    }
}
