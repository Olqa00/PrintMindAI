using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media;

public interface IImageEditor
{
    Task<byte[]> RenderAsync(Stream source, ImageEditRecipe? recipe, ImageExportOptions options, CancellationToken token);
}
