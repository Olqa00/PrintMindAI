namespace PrintMindAI.Application.AI;

public sealed record AiResult<T>(AiStatus Status, T? Output) where T : class
{
    public bool Simulated => true;
}
