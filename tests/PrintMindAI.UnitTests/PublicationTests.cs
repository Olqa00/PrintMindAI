using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Media;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class PublicationTests
{
    private static readonly Guid Photo = Guid.NewGuid();
    private static readonly PublicationSettings Settings = new(false,
        [new(Photo, Guid.NewGuid())], new("webp", 90, 800), "zip");

    [TestMethod]
    [DataRow(DesignKind.Remix)]
    [DataRow(DesignKind.ThirdParty)]
    public void MissingAttributionOnlyAllowsDrafts(DesignKind design)
    {
        // Arrange
        var revision = Approved();

        // Act
        (Settings with { Draft = true }).Validate(revision, design);

        // Assert
        Assert.Throws<InvalidOperationException>(() => Settings.Validate(revision, design));
    }

    [TestMethod]
    public void RejectsDuplicatePhotosAndUnrelatedSelections()
    {
        // Arrange
        var item = Settings.Photos[0];
        var revision = Approved();

        // Act
        var duplicate = Settings with { Photos = [item, item] };
        var unrelated = Settings with { Photos = [new(Guid.NewGuid(), item.VersionId)] };

        // Assert
        Assert.Throws<ArgumentException>(() => duplicate.Validate(revision, DesignKind.MyDesign));
        Assert.Throws<ArgumentException>(() => unrelated.Validate(revision, DesignKind.MyDesign));
    }

    [TestMethod]
    public void ExcludesUnreviewedAndRejectedEdits()
    {
        // Arrange
        var project = Guid.NewGuid();
        var image = new ImageAsset(Guid.NewGuid(), "clip.png", project, null);
        var edit = ImageVersion.Edited(image.Id,
            new(new(0, 0, 12, 12), 12, 12, 0, false, false, new(0, 0, 0, 0)), 42);
        image.AddEdit(edit);

        // Act
        var validate = () => PublicationSettings.CheckPhoto(image, project, edit.Id);

        // Assert
        Assert.Throws<InvalidOperationException>(() => validate());
        edit.Review(false);
        Assert.Throws<InvalidOperationException>(() => validate());
    }

    [TestMethod]
    public void RejectsMissingCoverAndUnsafeFormat()
    {
        // Arrange
        var revision = Approved();

        // Act
        var empty = Settings with { Photos = [] };
        var unsafeFormat = Settings with { Options = new("../png", 90, 800) };

        // Assert
        Assert.Throws<InvalidOperationException>(() => empty.Validate(revision, DesignKind.MyDesign));
        Assert.Throws<ArgumentException>(() => unsafeFormat.Validate(revision, DesignKind.MyDesign));
    }

    private static ListingRevision Approved()
    {
        var content = new ListingContent("Clip", "", "Fixture", "", "", "", "", "", "");
        var source = new ListingSource(Guid.NewGuid(), null, [Photo], "en", null, null, null, null, content);
        return new(Guid.NewGuid(), 3, DateTime.UtcNow, "Approve", ListingStatus.Approved, source, content);
    }
}
