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
