using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class DependencyTests
{
    [TestMethod]
    [DataRow("Domain", "")]
    [DataRow("Application", "PrintMindAI.Domain.csproj")]
    public void InnerLayersKeepOnlyApprovedReferences(string layer, string expected)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "PrintMindAI.slnx")))
        {
            root = root.Parent;
        }

        Assert.IsNotNull(root);
        var name = $"PrintMindAI.{layer}";
        var project = XDocument.Load(Path.Combine(root.FullName, "src", "backend", name, name + ".csproj"));
        var references = project.Descendants("ProjectReference")
            .Select(element => Path.GetFileName((string?)element.Attribute("Include")));
        Assert.AreEqual(expected, string.Join(",", references));
        Assert.IsEmpty(project.Descendants("PackageReference").ToArray());
    }
}
