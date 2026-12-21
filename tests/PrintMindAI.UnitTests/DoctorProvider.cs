using PrintMindAI.Application.AI;

namespace PrintMindAI.UnitTests;

internal sealed class DoctorProvider(AiStatus status) : IPrintDiagnostician
{
    public Task<AiResult<DiagnosisResult>> DiagnoseAsync(DiagnosisInput input, CancellationToken token) =>
        Task.FromResult(new AiResult<DiagnosisResult>(status, null));
}
