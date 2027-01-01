namespace PrintMindAI.Api.Contracts.Media;

public sealed record CompositionRequest(byte[] Mask, int Width, int Height, string Style,
    int Variant, Guid? SourceId, bool Approved);
