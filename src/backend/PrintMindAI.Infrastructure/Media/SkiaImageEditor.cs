using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;
using SkiaSharp;

namespace PrintMindAI.Infrastructure.Media;

internal sealed class SkiaImageEditor(ImageLimits limits) : IImageEditor, IDisposable
{
    private readonly SemaphoreSlim gate = new(1, 1);

    public void Dispose() => gate.Dispose();

    public async Task<byte[]> RenderAsync(Stream source, ImageEditRecipe? recipe, ImageExportOptions options,
        CancellationToken token)
    {
        options.Validate();
        await gate.WaitAsync(token);
        try
        {
            using var codec = SKCodec.Create(source) ?? throw new InvalidDataException();
            var swap = (int)codec.EncodedOrigin >= 5;
            var width = swap ? codec.Info.Height : codec.Info.Width;
            var height = swap ? codec.Info.Width : codec.Info.Height;
            if ((long)width * height > limits.MaxPixels || width <= 0 || height <= 0)
            {
                throw new InvalidDataException();
            }

            var scale = Math.Min(1d, (double)(options.MaxEdge ?? 32768) / Math.Max(width, height));
            recipe ??= new ImageEditRecipe(new ImageCrop(0, 0, width, height),
                Math.Max(1, (int)Math.Round(width * scale)), Math.Max(1, (int)Math.Round(height * scale)),
                0, false, false, new ImageAdjustment(0, 0, 0, 0));
            recipe.Validate(width, height, limits.MaxPixels);
            using var pixels = new SKBitmap(new SKImageInfo(codec.Info.Width, codec.Info.Height,
                SKColorType.Bgra8888, SKAlphaType.Premul));
            if (codec.GetPixels(pixels.Info, pixels.GetPixels()) != SKCodecResult.Success)
            {
                throw new InvalidDataException();
            }

            token.ThrowIfCancellationRequested();
            using var image = SKImage.FromBitmap(pixels);
            using var output = new SKBitmap(recipe.Width, recipe.Height);
            using var canvas = new SKCanvas(output);
            canvas.Clear(options.Format == "jpeg" ? SKColors.White : SKColors.Transparent);
            using var filter = ColorFilter(recipe.Adjustment);
            using var paint = new SKPaint { ColorFilter = filter };
            ImageGeometry.Draw(canvas, image, codec.EncodedOrigin, recipe, paint);
            token.ThrowIfCancellationRequested();
            var format = options.Format switch
            {
                "jpeg" => SKEncodedImageFormat.Jpeg,
                "webp" => SKEncodedImageFormat.Webp,
                _ => SKEncodedImageFormat.Png
            };
            using var encoded = output.Encode(format, options.Quality) ?? throw new InvalidDataException();
            return encoded.ToArray();
        }
        finally
        {
            gate.Release();
        }
    }

    private static SKColorFilter ColorFilter(ImageAdjustment adjustment)
    {
        var c = 1 + adjustment.Contrast / 100f;
        var s = 1 + adjustment.Saturation / 100f;
        var offset = adjustment.Brightness / 100f + (1 - c) / 2;
        var warmth = adjustment.Temperature / 500f;
        var r = .2126f * (1 - s) * c;
        var g = .7152f * (1 - s) * c;
        var b = .0722f * (1 - s) * c;
        float[] matrix =
        [
            r + s * c, g, b, 0, offset + warmth,
            r, g + s * c, b, 0, offset,
            r, g, b + s * c, 0, offset - warmth,
            0, 0, 0, 1, 0
        ];
        return SKColorFilter.CreateColorMatrix(matrix);
    }
}
