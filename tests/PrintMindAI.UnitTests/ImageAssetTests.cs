using PrintMindAI.Domain.Media;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ImageAssetTests
{
    [TestMethod]
    public void PurgeRequiresTrashAndBlocksRestore()
    {
        // Arrange
        var item = new ImageAsset(Guid.NewGuid(), "clip.jpg", Guid.NewGuid(), null);
        Assert.ThrowsExactly<InvalidOperationException>(item.BeginPurge);

        // Act
        item.SelectCover();
        item.Trash();
        item.BeginPurge();

        // Assert
        Assert.IsNull(item.CoverSelectedAtUtc);
        Assert.ThrowsExactly<InvalidOperationException>(item.Restore);
    }

    [TestMethod]
    public void RejectsPathsAndUnlinkedJobs()
    {
        // Arrange
        var owner = Guid.NewGuid();

        // Act
        void Create(string name, Guid? job) => _ = new ImageAsset(owner, name, null, job);

        // Assert
        Assert.ThrowsExactly<ArgumentException>(() => Create("../clip.jpg", null));
        Assert.ThrowsExactly<ArgumentException>(() => Create("clip.jpg", Guid.NewGuid()));
    }
}
