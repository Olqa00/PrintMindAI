using PrintMindAI.Application.Projects;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ProjectViewTests
{
    [TestMethod]
    public void SnapshotKeepsAnIndependentCopyOfAttachmentNames()
    {
        // Arrange
        var details = new ProjectDetails("Clip", ProjectStatus.Idea, DesignKind.MyDesign,
            AttachmentNames: ["clip.3mf"]);
        var project = new Project(Guid.NewGuid(), details);

        // Act
        var view = ProjectView.From(project);
        project.AttachmentNames[0] = "changed.3mf";
        project.Archive();

        // Assert
        Assert.AreEqual("clip.3mf", view.AttachmentNames.Single());
        Assert.AreEqual(ProjectStatus.Idea, view.Status);
        Assert.IsNull(view.ArchivedAtUtc);
    }
}
