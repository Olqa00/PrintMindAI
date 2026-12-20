using PrintMindAI.Domain.Printers;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class PrinterTests
{
    private static Printer Create()
    {
        return new Printer(Guid.NewGuid(), " Desk ", "Maker", "Model", new BuildVolume(1, 2, 3), null);
    }

    [TestMethod]
    public void ArchivePreservesIdentityAndHistory()
    {
        // Arrange
        var p = Create();
        var id = p.Id;

        // Act
        p.Update("New", "A", "B", new BuildVolume(10, 20, 30), 42.5m);
        p.Archive();
        var archived = p.ArchivedAtUtc;
        p.Archive();

        // Assert
        Assert.IsNotNull(archived);
        Assert.AreEqual(archived, p.ArchivedAtUtc);
        Assert.AreEqual(id, p.Id);
        Assert.AreEqual(42.5m, p.DefaultPowerWatts);
        Assert.ThrowsExactly<InvalidOperationException>(() => p.Update("X", "A", "B", p.BuildVolume, null));
    }

    [TestMethod]
    [DataRow(0, 1, 1)]
    [DataRow(1, -1, 1)]
    [DataRow(1, 1, 0)]
    public void DimensionsMustBePositive(int x, int y, int z)
    {
        // Arrange
        var dimensions = (x, y, z);

        // Act
        void CreateInvalid() => _ = new BuildVolume(dimensions.x, dimensions.y, dimensions.z);

        // Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(CreateInvalid);
    }

    [TestMethod]
    public void InvalidEditLeavesPrinterUnchanged()
    {
        // Arrange
        var p = Create();

        // Act
        void ClearName() => p.Update(" ", "A", "B", p.BuildVolume, null);
        void SetNegativePower() => p.Update("New", "A", "B", p.BuildVolume, -1);

        // Assert
        Assert.ThrowsExactly<ArgumentException>(ClearName);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(SetNegativePower);
        Assert.AreEqual("Desk", p.Name);
        Assert.IsNull(p.DefaultPowerWatts);
    }
}
