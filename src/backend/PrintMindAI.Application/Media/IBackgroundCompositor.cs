using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media;

public interface IBackgroundCompositor
{
    Task<(byte[] Png, int Width, int Height)> ComposeAsync(Stream source, Stream? custom,
        BackgroundSettings settings, byte[] mask, CancellationToken token);
}
