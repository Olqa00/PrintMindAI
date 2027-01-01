using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Media;
using PrintMindAI.Infrastructure;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class StorageTests
{
    [TestMethod]
    public async Task LinkedVersionCannotBeOpened()
    {
        // Arrange
        if (OperatingSystem.IsWindows())
        {
            Assert.Inconclusive("Link creation may require elevated privileges on Windows. Run on Linux.");
        }

        var root = Directory.CreateTempSubdirectory();
        try
        {
            await using var services = new ServiceCollection().AddImageStorage(root.FullName, new ImageLimits())
                .BuildServiceProvider();
            var storage = services.GetRequiredService<IImageStorage>();
            var asset = Guid.NewGuid();
            var owner = Guid.NewGuid();
            var version = Guid.NewGuid();
            await storage.WriteAsync(owner, asset, version, new byte[] { 1 }, CancellationToken.None);
            var original = root.GetFiles("*", SearchOption.AllDirectories).Single();
            var linked = Guid.NewGuid();
            File.CreateSymbolicLink(Path.Combine(original.DirectoryName!, linked.ToString("N")), original.FullName);

            // Act
            var error = Assert.Throws<IOException>(() => storage.Open(owner, asset, linked));

            // Assert
            StringAssert.Contains(error.Message, "Unexpected link");
        }
        finally
        {
            root.Delete(true);
        }
    }
}
