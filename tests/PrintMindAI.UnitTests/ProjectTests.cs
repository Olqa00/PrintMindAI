using PrintMindAI.Domain.Projects;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ProjectTests
{
    private static readonly ProjectDetails Input = new(" Clip ", ProjectStatus.Idea, DesignKind.MyDesign);

    [TestMethod]
    [DataRow("makerworld.com", ModelSource.MakerWorld)]
    [DataRow("www.printables.com", ModelSource.Printables)]
    [DataRow("thingiverse.com", ModelSource.Thingiverse)]
    [DataRow("cults3d.com", ModelSource.Cults3D)]
    [DataRow("makerworld.com.example.org", ModelSource.Other)]
    public void RecognizesExactHosts(string host, ModelSource expected)
    {
        var project = new Project(Guid.NewGuid(), Input with { ModelUrl = $"https://{host}/model" });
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
        Assert.ThrowsExactly<ArgumentException>(() => new Project(Guid.NewGuid(),
            Input with { Source = ModelSource.MakerWorld, ModelUrl = url }));
    }

    [TestMethod]
    public void InvalidEditPreservesDetails()
    {
        var project = new Project(Guid.NewGuid(), Input);
        foreach (var invalid in new[]
                 {
                     Input with { Title = " " }, Input with { AttachmentNames = ["../file"] },
                     Input with { OriginalUrl = "https://example.org" }, Input with { Status = (ProjectStatus)99 }
                 })
            Assert.ThrowsExactly<ArgumentException>(() => project.Update(invalid));
        Assert.AreEqual("Clip", project.Title);
    }
}
