namespace PrintMindAI.Application.AI;

public interface IPrintDiagnostician
{
    Task<AiResult<DiagnosisResult>> DiagnoseAsync(DiagnosisInput input, CancellationToken token);
}
