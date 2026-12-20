using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class SpoolViewTests
{
    [TestMethod]
    public void InventoryCountsEmptyAndLowStockSeparately()
    {
        // Arrange
        var details = new SpoolDetails("Maker", "PLA", "Mint");
        var owner = Guid.NewGuid();
        var views = new[] { 0m, 20m, 20.01m }
            .Select(weight => SpoolView.From(new FilamentSpool(owner, 100, weight, details)))
            .ToArray();

        // Act
        var inventory = new SpoolInventory(views);

        // Assert
        Assert.AreEqual(1, inventory.EmptyCount);
        Assert.AreEqual(1, inventory.LowCount);
        Assert.AreEqual(40.01m, inventory.RemainingGrams);
    }

    [TestMethod]
    public void SnapshotPreservesOriginalDetailsAfterModelChanges()
    {
        // Arrange
        var details = new SpoolDetails("Maker", "PLA", "Mint", PurchasePrice: 10);
        var spool = new FilamentSpool(Guid.NewGuid(), 750, 150, details);

        // Act
        var snapshot = SpoolView.From(spool);
        spool.Update(details with { ColorName = "Blue", PurchasePrice = null });
        spool.Archive();

        // Assert
        Assert.IsNull(snapshot.ArchivedAtUtc);
        Assert.AreEqual("Mint", snapshot.Details.ColorName);
        Assert.AreEqual(10m * 1000m / 750m, snapshot.CostPerKilogram);
        Assert.AreEqual(SpoolStock.Low, snapshot.Stock);
    }
}
