using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;
using SkiaSharp;

namespace PrintMindAI.EvaluationTests.Cases;

internal sealed class ImageCases(IImageEditor editor)
{
    internal IEnumerable<Fixture> All()
    {
        yield return new("I01", () => Integrity(Pixels()));
        yield return new("I02", async () =>
        {
            using var output = await Render(Pixels(), new(new(0, 0, 4, 2), 2, 4, 90, false, false, new(0, 0, 0, 0)));
            return output.Width == 2 && output.Height == 4 && output.GetPixel(1, 0) == SKColors.Red
                && output.GetPixel(0, 3) == SKColors.Blue;
        });
        yield return new("I01b", async () =>
        {
            using var output = await Render(Pixels());
            return output.GetPixel(2, 1).Alpha == 0 && output.GetPixel(0, 0).Alpha == 255;
        });
        yield return new("I01c", async () =>
        {
            using var output = await Render(Pixels(), new(new(2, 0, 2, 2), 2, 2, 0, false, false, new(0, 0, 0, 0)));
            return output.Width == 2 && output.Height == 2 && output.GetPixel(1, 1) == SKColors.Blue
                && output.GetPixel(0, 0).Alpha == 0;
        });
        yield return new("I02b", async () =>
        {
            using var output = await Render(Pixels(), edge: 2);
            return output.Width == 2 && output.Height == 1;
        });
    }

    internal async Task<bool> Integrity(byte[] source)
    {
        var before = source.ToArray();
        using var codec = SKCodec.Create(new MemoryStream(source, false));
        if (codec == null || codec.EncodedFormat != SKEncodedImageFormat.Png
            || (long)codec.Info.Width * codec.Info.Height > 16000000)
        {
            return false;
        }

        using var output = await Render(source);
        return source.SequenceEqual(before) && output.Width == codec.Info.Width && output.Height == codec.Info.Height;
    }

    private static byte[] Pixels()
    {
        using var bitmap = new SKBitmap(4, 2);
        bitmap.Erase(SKColors.Transparent);
        bitmap.SetPixel(0, 0, SKColors.Red);
        bitmap.SetPixel(3, 1, SKColors.Blue);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private async Task<SKBitmap> Render(byte[] source, ImageEditRecipe? recipe = null, int? edge = null)
    {
        using var stream = new MemoryStream(source, false);
        var bytes = await editor.RenderAsync(stream, recipe, new ImageExportOptions("png", 100, edge), CancellationToken.None);
        return SKBitmap.Decode(bytes) ?? throw new InvalidDataException();
    }
}
