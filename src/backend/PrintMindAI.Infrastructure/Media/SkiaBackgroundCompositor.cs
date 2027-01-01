using System.Runtime.InteropServices;
using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;
using SkiaSharp;

namespace PrintMindAI.Infrastructure.Media;

internal sealed class SkiaBackgroundCompositor(ImageLimits limits) : IBackgroundCompositor, IDisposable
{
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<(byte[] Png, int Width, int Height)> ComposeAsync(Stream source, Stream? custom,
        BackgroundSettings settings, byte[] mask, CancellationToken token)
    {
        await gate.WaitAsync(token);
        try
        {
            using var codec = Open(source);
            var (width, height) = Dimensions(codec);
            settings.Validate(mask, width, height);
            using var output = new SKBitmap(width, height);
            using (var canvas = new SKCanvas(output))
            {
                canvas.Clear(SKColors.White);
                if (settings.Style == "Custom")
                {
                    using var backdrop = Open(custom ?? throw new ArgumentException("Select a photo."));
                    var (w, h) = Dimensions(backdrop);
                    var scale = Math.Max((float)width / w, (float)height / h);
                    canvas.Translate((width - w * scale) / 2, (height - h * scale) / 2);
                    canvas.Scale(scale);
                    Draw(canvas, backdrop, w, h);
                }
                else
                {
                    ProceduralBackground.Draw(canvas, width, height, settings);
                }
            }

            token.ThrowIfCancellationRequested();
            using var foreground = new SKBitmap(width, height);
            using (var canvas = new SKCanvas(foreground))
            {
                canvas.Clear(SKColors.Transparent);
                Draw(canvas, codec, width, height);
            }

            CopySelection(foreground, output, settings, mask, token);
            using var encoded = output.Encode(SKEncodedImageFormat.Png, 100) ?? throw new InvalidDataException();
            return (encoded.ToArray(), width, height);
        }
        finally
        {
            gate.Release();
        }
    }

    public void Dispose() => gate.Dispose();

    private static void CopySelection(SKBitmap source, SKBitmap target, BackgroundSettings settings,
        byte[] mask, CancellationToken token)
    {
        var width = source.Width;
        var original = new int[width];
        var result = new int[width];
        var input = source.GetPixels();
        var output = target.GetPixels();
        for (var y = 0; y < source.Height; y++)
        {
            token.ThrowIfCancellationRequested();
            Marshal.Copy(input + y * source.RowBytes, original, 0, width);
            Marshal.Copy(output + y * target.RowBytes, result, 0, width);
            var row = (2 * y + 1) * settings.MaskHeight / (2 * source.Height) * settings.MaskWidth;
            for (var x = 0; x < width; x++)
            {
                var index = row + (2 * x + 1) * settings.MaskWidth / (2 * width);
                if ((mask[index >> 3] & (1 << (index % 8))) != 0)
                {
                    result[x] = original[x];
                }
            }

            Marshal.Copy(result, 0, output + y * target.RowBytes, width);
        }

        target.NotifyPixelsChanged();
    }

    private static (int Width, int Height) Dimensions(SKCodec codec) => (int)codec.EncodedOrigin >= 5
        ? (codec.Info.Height, codec.Info.Width) : (codec.Info.Width, codec.Info.Height);

    private static void Draw(SKCanvas canvas, SKCodec codec, int width, int height)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(codec.Info.Width, codec.Info.Height,
            SKColorType.Bgra8888, SKAlphaType.Premul));
        if (codec.GetPixels(bitmap.Info, bitmap.GetPixels()) != SKCodecResult.Success)
        {
            throw new InvalidDataException();
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var paint = new SKPaint();
        var recipe = new ImageEditRecipe(new ImageCrop(0, 0, width, height), width, height,
            0, false, false, new ImageAdjustment(0, 0, 0, 0));
        ImageGeometry.Draw(canvas, image, codec.EncodedOrigin, recipe, paint);
    }

    private SKCodec Open(Stream stream)
    {
        var codec = SKCodec.Create(stream) ?? throw new InvalidDataException();
        if (codec.Info.Width is <= 0 or > 32768 || codec.Info.Height is <= 0 or > 32768
            || (long)codec.Info.Width * codec.Info.Height > limits.MaxPixels)
        {
            codec.Dispose();
            throw new InvalidDataException();
        }

        return codec;
    }
}
