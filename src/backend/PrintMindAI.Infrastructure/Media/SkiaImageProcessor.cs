using System.Buffers.Binary;
using PrintMindAI.Application.Media;
using SkiaSharp;

namespace PrintMindAI.Infrastructure.Media;

internal sealed class SkiaImageProcessor(ImageLimits limits) : IImageProcessor, IDisposable
{
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<ProcessedImage> DecodeAsync(byte[] data, string name, string mediaType, CancellationToken token)
    {
        if (data.Length < 12 || data.Length > limits.MaxBytes)
        {
            throw new InvalidDataException();
        }

        await gate.WaitAsync(token);
        try
        {
            using var source = new SKMemoryStream(data);
            using var codec = SKCodec.Create(source) ?? throw new InvalidDataException();
            var width = codec.Info.Width;
            var height = codec.Info.Height;
            if (width <= 0 || height <= 0 || (long)width * height > limits.MaxPixels ||
                width > 32768 || height > 32768 || !Matches(codec.EncodedFormat, name, mediaType, data) ||
                codec.FrameCount > 1)
            {
                throw new InvalidDataException();
            }

            using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
            if (codec.GetPixels(bitmap.Info, bitmap.GetPixels()) != SKCodecResult.Success)
            {
                throw new InvalidDataException();
            }

            token.ThrowIfCancellationRequested();
            return Preview(bitmap, mediaType, codec.EncodedOrigin);
        }
        finally
        {
            gate.Release();
        }
    }

    public void Dispose() => gate.Dispose();

    private static bool Matches(SKEncodedImageFormat format, string name, string type, ReadOnlySpan<byte> data)
    {
        var ext = Path.GetExtension(name).ToLowerInvariant();
        return format switch
        {
            SKEncodedImageFormat.Jpeg => ext is ".jpg" or ".jpeg" && type == "image/jpeg" &&
                data[0] == 255 && data[1] == 216 && data[^2] == 255 && data[^1] == 217,
            SKEncodedImageFormat.Png => ext == ".png" && type == "image/png" &&
                data[1..4].SequenceEqual("PNG"u8) && data[^8..^4].SequenceEqual("IEND"u8) && data.IndexOf("acTL"u8) < 0,
            SKEncodedImageFormat.Webp => ext == ".webp" && type == "image/webp" &&
                data[..4].SequenceEqual("RIFF"u8) && data[8..12].SequenceEqual("WEBP"u8) &&
                BinaryPrimitives.ReadUInt32LittleEndian(data[4..8]) == data.Length - 8,
            _ => false
        };
    }

    private static ProcessedImage Preview(SKBitmap bitmap, string type, SKEncodedOrigin origin)
    {
        var scale = Math.Min(1d, 640d / Math.Max(bitmap.Width, bitmap.Height));
        var w = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
        var h = Math.Max(1, (int)Math.Round(bitmap.Height * scale));
        var swap = (int)origin >= 5;
        using var preview = new SKBitmap(swap ? h : w, swap ? w : h);
        using var canvas = new SKCanvas(preview);
        canvas.Clear(SKColors.Transparent);
        canvas.Translate(preview.Width / 2f, preview.Height / 2f);
        canvas.RotateDegrees((int)origin switch { 3 or 4 => 180, 5 or 6 => 90, 7 or 8 => -90, _ => 0 });
        if ((int)origin is 2 or 4 or 5 or 7)
        {
            canvas.Scale(1, (int)origin is 5 or 7 ? -1 : 1);
            if ((int)origin is 2 or 4)
            {
                canvas.Scale(-1, 1);
            }
        }

        using var image = SKImage.FromBitmap(bitmap);
        canvas.DrawImage(image, SKRect.Create(-w / 2f, -h / 2f, w, h), new SKSamplingOptions(SKFilterMode.Linear));
        using var encoded = preview.Encode(SKEncodedImageFormat.Png, 100) ?? throw new InvalidDataException();
        return new ProcessedImage(type, bitmap.Width, bitmap.Height, encoded.ToArray(), preview.Width, preview.Height);
    }
}
