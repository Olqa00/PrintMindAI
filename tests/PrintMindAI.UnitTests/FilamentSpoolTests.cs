using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class FilamentSpoolTests
{
    private static readonly SpoolDetails Details = new("Maker", "PLA", "Mint");

    [TestMethod]
    public void DefaultThresholdIncludesBoundaryAndUnknownPriceStaysUnknown()
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        var spool = new FilamentSpool(ownerId, 750, 150, Details);

        // Assert
        Assert.AreEqual(150m, spool.LowStockThresholdGrams);
        Assert.AreEqual(20m, spool.RemainingPercentage);
        Assert.IsTrue(spool.IsLowStock);
        Assert.IsFalse(spool.IsEmpty);
        Assert.IsNull(spool.CostPerKilogram);
        Assert.AreEqual("PLN", spool.Currency);
    }

    [TestMethod]
    public void RejectsInvalidEditsWithoutChangingState()
    {
        // Arrange
        var spool = new FilamentSpool(Guid.NewGuid(), 100, 0, Details);

        // Act
        void Update(SpoolDetails invalid) => spool.Update(invalid);

        // Assert
        foreach (var invalid in new[]
                 {
                     Details with { PurchasePrice = -1 }, Details with { Currency = "GBP" },
                     Details with { PurchasePrice = 0.001m }, Details with { LowStockThresholdGrams = 101 },
                     Details with { LowStockThresholdGrams = -1 }, Details with { ColorHex = "#fake00" },
                     Details with { MaterialType = " " }, Details with { ColorName = "" }
                 })
        {
            Assert.Throws<ArgumentException>(() => Update(invalid));
        }

        Assert.IsTrue(spool.IsEmpty);
        Assert.IsNull(spool.PurchasePrice);
        spool.Archive();
        Assert.ThrowsExactly<InvalidOperationException>(() => spool.Update(Details));
    }

    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(-1, 0)]
    [DataRow(500, -1)]
    [DataRow(500, 501)]
    public void RejectsInvalidStock(int initial, int remaining)
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        void CreateInvalid() => _ = new FilamentSpool(ownerId, initial, remaining, Details);

        // Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(CreateInvalid);
    }

    [TestMethod]
    public void UsesOriginalNetWeightAndSupportsCustomThreshold()
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        var spool = new FilamentSpool(ownerId, 500, 50.5m,
            Details with { PurchasePrice = 19.99m, LowStockThresholdGrams = 50 });

        // Assert
        Assert.AreEqual(39.98m, spool.CostPerKilogram);
        Assert.IsFalse(spool.IsLowStock);
        spool.Update(Details with { Currency = "EUR", PurchasePrice = 0 });
        Assert.AreEqual(0m, spool.CostPerKilogram);
        Assert.AreEqual(50.5m, spool.RemainingWeightGrams);
    }
}
