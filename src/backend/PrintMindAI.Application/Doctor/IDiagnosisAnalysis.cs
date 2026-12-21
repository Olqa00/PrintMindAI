using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public interface IDiagnosisAnalysis
{
    Task<DiagnosisReport> AnalyzeAsync(DiagnosisInputData input, CancellationToken token);
}
