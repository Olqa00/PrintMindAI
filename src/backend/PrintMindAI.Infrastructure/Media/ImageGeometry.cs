using PrintMindAI.Domain.Media;
using SkiaSharp;

namespace PrintMindAI.Infrastructure.Media;

internal static class ImageGeometry
{
    internal static void Draw(SKCanvas canvas, SKImage image, SKEncodedOrigin origin,
        ImageEditRecipe recipe, SKPaint paint)
    {
        var crop = recipe.Crop;
        var turn = recipe.Rotation is 90 or 270;
        canvas.Translate(recipe.Width / 2f, recipe.Height / 2f);
        canvas.Scale((float)recipe.Width / (turn ? crop.Height : crop.Width),
            (float)recipe.Height / (turn ? crop.Width : crop.Height));
        canvas.RotateDegrees(recipe.Rotation);
        canvas.Scale(recipe.FlipX ? -1 : 1, recipe.FlipY ? -1 : 1);
        canvas.Translate(-crop.X - crop.Width / 2f, -crop.Y - crop.Height / 2f);

        // Align the raw pixels with the EXIF-oriented coordinates used by the browser.
        var swapped = (int)origin >= 5;
        canvas.Translate((swapped ? image.Height : image.Width) / 2f, (swapped ? image.Width : image.Height) / 2f);
        canvas.RotateDegrees((int)origin switch { 3 or 4 => 180, 5 or 6 => 90, 7 or 8 => -90, _ => 0 });
        canvas.Scale((int)origin is 2 or 4 ? -1 : 1, (int)origin is 5 or 7 ? -1 : 1);
        canvas.DrawImage(image, -image.Width / 2f, -image.Height / 2f,
            new SKSamplingOptions(SKFilterMode.Linear), paint);
    }
}
