namespace PrintMindAI.Application.Media;

public interface IImageProcessor
{
    Task<ProcessedImage> DecodeAsync(byte[] data, string name, string mediaType, CancellationToken token);
}
