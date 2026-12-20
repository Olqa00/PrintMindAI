using PrintMindAI.Domain.Projects;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ProjectTests
{
    private static readonly ProjectDetails Input = new(" Clip ", ProjectStatus.Idea, DesignKind.MyDesign);

    [TestMethod]
    public void InvalidEditPreservesDetails()
    {
        // Arrange
        var project = new Project(Guid.NewGuid(), Input);

        // Act
        void Update(ProjectDetails invalid) => project.Update(invalid);

        // Assert
        foreach (var invalid in new[]
                 {
                     Input with { Title = " " }, Input with { AttachmentNames = ["../file"] },
                     Input with { OriginalUrl = "https://example.org" }, Input with { Status = (ProjectStatus)99 }
                 })
        {
            Assert.ThrowsExactly<ArgumentException>(() => Update(invalid));
        }

        Assert.AreEqual("Clip", project.Title);
    }

    [TestMethod]
    [DataRow("makerworld.com", ModelSource.MakerWorld)]
    [DataRow("www.printables.com", ModelSource.Printables)]
    [DataRow("thingiverse.com", ModelSource.Thingiverse)]
    [DataRow("cults3d.com", ModelSource.Cults3D)]
    [DataRow("makerworld.com.example.org", ModelSource.Other)]
    public void RecognizesExactHosts(string host, ModelSource expected)
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        var project = new Project(ownerId, Input with { ModelUrl = $"https://{host}/model" });

        // Assert
        Assert.AreEqual(expected, project.Source);
        Assert.AreEqual("Clip", project.Title);
    }

    [TestMethod]
    [DataRow("http://makerworld.com/")]
    [DataRow("https://makerworld.com@evil.example/")]
    [DataRow("javascript:alert(1)")]
    [DataRow("https://127.0.0.1/")]
    [DataRow("https://makerworld.com:8888")]
    [DataRow("https://makerworld.com.example.org/")]
    public void RejectsUnsafeOrMismatchedLinks(string url)
    {
        // Arrange
        var ownerId = Guid.NewGuid();

        // Act
        void CreateInvalid() => _ = new Project(ownerId,
            Input with { Source = ModelSource.MakerWorld, ModelUrl = url });

        // Assert
        Assert.ThrowsExactly<ArgumentException>(CreateInvalid);
    }
}
