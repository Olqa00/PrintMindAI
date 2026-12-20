using System.Xml.Linq;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class DependencyTests
{
    [TestMethod]
    [DataRow("Application", "PrintMindAI.Domain.csproj",
        "Microsoft.Extensions.DependencyInjection.Abstractions,Microsoft.Extensions.Logging.Abstractions")]
    [DataRow("Domain", "", "")]
    public void InnerLayersKeepOnlyApprovedReferences(string layer, string expected, string allowedPackage)
    {
        // Arrange
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "PrintMindAI.slnx")))
        {
            root = root.Parent;
        }

        Assert.IsNotNull(root);
        var name = $"PrintMindAI.{layer}";
        var project = XDocument.Load(Path.Combine(root.FullName, "src", "backend", name, name + ".csproj"));

        // Act
        var packages = project.Descendants("PackageReference")
            .Select(element => (string?)element.Attribute("Include") ?? "<unknown>")
            .Order(StringComparer.Ordinal);
        var references = project.Descendants("ProjectReference")
            .Select(element => Path.GetFileName((string?)element.Attribute("Include")));

        // Assert
        Assert.AreEqual(expected, string.Join(",", references));
        Assert.AreEqual(allowedPackage, string.Join(",", packages));
    }
}
