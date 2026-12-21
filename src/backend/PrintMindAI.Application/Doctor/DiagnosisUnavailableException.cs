using PrintMindAI.Application.AI;

namespace PrintMindAI.Application.Doctor;

public sealed class DiagnosisUnavailableException(AiStatus status) : Exception
{
    public AiStatus Status { get; } = status;
}
