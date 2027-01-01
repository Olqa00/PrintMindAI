using PrintMindAI.Domain.Media;
using SkiaSharp;

namespace PrintMindAI.Infrastructure.Media;

internal static class ProceduralBackground
{
    internal static void Draw(SKCanvas canvas, int width, int height, BackgroundSettings settings)
    {
        string[] palette = settings.Style switch
        {
            "Minimalist" => ["f6efe4", "d2bdab", "d3eee3", "98bfb8", "dae6fa", "99adce"],
            "Studio" => ["67768e", "121a27", "59918d", "122e35", "a88498", "301f36"],
            "Seasonal" => ["fff4db", "d67748", "f7fafc", "7ba6bd", "ffdce8", "9187be"],
            "Lifestyle" => ["f3e5cd", "ab805e", "c5d6c6", "805d4e", "ebdad1", "97797c"],
            _ => throw new ArgumentException("Unknown style.")
        };
        var colors = palette.Skip(settings.Variant * 2).Take(2).Select(hex => SKColor.Parse(hex)).ToArray();
        using var shader = settings.Style == "Studio"
            ? SKShader.CreateRadialGradient(new SKPoint(width / 2f, height * .38f),
                Math.Max(width, height) * .68f, colors, SKShaderTileMode.Clamp)
            : SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, height), colors, SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader };
        canvas.DrawPaint(paint);
        using var accent = new SKPaint { Color = colors[1], IsAntialias = true };
        if (settings.Style == "Lifestyle")
        {
            canvas.DrawRect(0, height * .7f, width, height * .3f, accent);
        }
        else if (settings.Style == "Seasonal")
        {
            accent.Color = SKColors.White.WithAlpha(80);
            for (var i = 0; i < 32; i++)
            {
                canvas.DrawCircle(i * 37 % 101 * width / 101f, i * 23 % 89 * height / 89f,
                    (i % 5 + 1) * Math.Min(width, height) / 180f, accent);
            }
        }
    }
}
