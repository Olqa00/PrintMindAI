using PrintMindAI.Domain.Listings;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ListingDraftTests
{
    [TestMethod]
    public void ReviewRequiresSavedDescription()
    {
        // Arrange
        var draft = new ListingDraft(Guid.NewGuid(), Guid.NewGuid());
        var content = new ListingContent("Clip", "", "", "", "", "", "", "", "");
        var source = new ListingSource(draft.ProjectId, null, [Guid.NewGuid()], "en", null, null, null, null, content);
        var first = draft.Append(0, "Generate", source, content);

        // Act
        var review = () => draft.Append(1, "Review", source, content, first);

        // Assert
        Assert.Throws<InvalidOperationException>(() => review());
        Assert.AreEqual(1, draft.Version);
    }

    [TestMethod]
    [DataRow("fr", 1)]
    [DataRow("en", 0)]
    [DataRow("pl", 2)]
    public void RejectsUnsupportedLanguageAndInvalidPhotos(string language, int count)
    {
        // Arrange
        var content = new ListingContent("Clip", "", "", "", "", "", "", "", "");
        var photos = Enumerable.Repeat(Guid.NewGuid(), count).ToArray();
        var source = new ListingSource(Guid.NewGuid(), null, photos, language, null, null, null, null, content);

        // Act
        var validate = source.Validate;

        // Assert
        Assert.Throws<ArgumentException>(validate);
    }
}
