using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public interface IDiagnosisRepository
{
    void Add(DiagnosisRevision revision);
    Task CheckLinksAsync(Guid owner, DiagnosisInputData input, CancellationToken token);
    Task<DiagnosisRevision[]> ReadAsync(Guid owner, Guid? id, CancellationToken token);
}
