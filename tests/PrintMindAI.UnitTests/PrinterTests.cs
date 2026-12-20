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
    [DataRow(0, 1, 1)]
    [DataRow(1, -1, 1)]
    [DataRow(1, 1, 0)]
    public void DimensionsMustBePositive(int x, int y, int z)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BuildVolume(x, y, z));
    }

    [TestMethod]
    public void InvalidEditLeavesPrinterUnchanged()
    {
        var p = Create();
        Assert.ThrowsExactly<ArgumentException>(() => p.Update(" ", "A", "B", p.BuildVolume, null));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => p.Update("New", "A", "B", p.BuildVolume, -1));
        Assert.AreEqual("Desk", p.Name);
        Assert.IsNull(p.DefaultPowerWatts);
    }

    [TestMethod]
    public void ArchivePreservesIdentityAndHistory()
    {
        var p = Create();
        var id = p.Id;
        p.Update("New", "A", "B", new BuildVolume(10, 20, 30), 42.5m);
        p.Archive();
        var archived = p.ArchivedAtUtc;
        p.Archive();
        Assert.IsNotNull(archived);
        Assert.AreEqual(archived, p.ArchivedAtUtc);
        Assert.AreEqual(id, p.Id);
        Assert.AreEqual(42.5m, p.DefaultPowerWatts);
        Assert.ThrowsExactly<InvalidOperationException>(() => p.Update("X", "A", "B", p.BuildVolume, null));
    }
}
