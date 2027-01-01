using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;
using PrintMindAI.Infrastructure;
using SkiaSharp;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class EditorPixelTests
{
    [TestMethod]
    [DataRow("Minimalist")]
    [DataRow("Seasonal")]
    [DataRow("Lifestyle")]
    [DataRow("Studio")]
    [DataRow("Custom")]
    public async Task CompositorPreservesOnePixelDetails(string style)
    {
        // Arrange
        await using var services = new ServiceCollection().AddImageStorage(Path.GetTempPath(), new ImageLimits())
            .BuildServiceProvider();
        var compositor = services.GetRequiredService<IBackgroundCompositor>();
        using var bitmap = new SKBitmap(3, 1);
        bitmap.SetPixel(0, 0, SKColors.Blue);
        bitmap.SetPixel(1, 0, SKColors.Red);
        bitmap.SetPixel(2, 0, SKColors.Green);
        using var image = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        bitmap.Erase(SKColors.Yellow);
        using var backdrop = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        var settings = new BackgroundSettings(Guid.NewGuid(), 3, 1, style, 0,
            style == "Custom" ? Guid.NewGuid() : null, DateTimeOffset.UtcNow);

        // Act
        using var source = new MemoryStream(image.ToArray());
        using var custom = style == "Custom" ? new MemoryStream(backdrop.ToArray()) : null;
        var output = await compositor.ComposeAsync(source, custom, settings, [5], CancellationToken.None);
        using var result = SKBitmap.Decode(output.Png);

        // Assert
        Assert.AreEqual(SKColors.Blue, result.GetPixel(0, 0));
        Assert.AreEqual(SKColors.Green, result.GetPixel(2, 0));
        Assert.AreNotEqual(SKColors.Red, result.GetPixel(1, 0));
        if (style == "Custom")
        {
            Assert.AreEqual(SKColors.Yellow, result.GetPixel(1, 0));
        }
    }

    [TestMethod]
    public async Task CropsFlipsAndRotatesPixels()
    {
        // Arrange
        var recipe = new ImageEditRecipe(new ImageCrop(1, 0, 2, 1), 1, 2, 90, true, false, new(0, 0, 0, 0));

        // Act
        using var output = await Render(recipe);

        // Assert
        Assert.AreEqual(1, output.Width);
        Assert.AreEqual(2, output.Height);
        Assert.AreEqual(SKColors.Blue, output.GetPixel(0, 0));
        Assert.AreEqual(SKColors.Red, output.GetPixel(0, 1));
    }

    [TestMethod]
    public async Task GrayscaleAndBrightnessPreserveAlpha()
    {
        // Arrange
        var recipe = new ImageEditRecipe(new ImageCrop(0, 0, 3, 1), 3, 1, 0, false, false, new(20, 0, -100, 0));

        // Act
        using var output = await Render(recipe);
        var pixel = output.GetPixel(1, 0);

        // Assert
        Assert.AreEqual(0, (int)output.GetPixel(0, 0).Alpha);
        Assert.AreEqual(pixel.Blue, pixel.Red);
        Assert.AreEqual(pixel.Green, pixel.Red);
        Assert.IsTrue(pixel.Red is >= 104 and <= 106);
    }

    private static async Task<SKBitmap> Render(ImageEditRecipe recipe)
    {
        using var services = new ServiceCollection().AddImageStorage(Path.GetTempPath(), new ImageLimits())
            .BuildServiceProvider();
        using var source = new SKBitmap(3, 1);
        source.Erase(SKColors.Transparent);
        source.SetPixel(1, 0, SKColors.Red);
        source.SetPixel(2, 0, SKColors.Blue);
        using var data = source.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = new MemoryStream(data.ToArray());
        var bytes = await services.GetRequiredService<IImageEditor>().RenderAsync(stream, recipe,
            new ImageExportOptions("png", 100, null), CancellationToken.None);
        return SKBitmap.Decode(bytes);
    }
}
