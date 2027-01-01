namespace PrintMindAI.Api.Diagnostics;

public sealed class ResourceOptions
{
    public int MaxConcurrentWrites { get; set; } = 4;
    public int MaxJsonBytes { get; set; } = 1048576;
}
