using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

internal sealed class DiagnosisQueryHandler(ICurrentUser user, IDiagnosisRepository repository)
    : IQueryHandler<DiagnosisQuery, DiagnosisRevision[]>
{
    public Task<DiagnosisRevision[]> HandleAsync(DiagnosisQuery query, CancellationToken token) =>
        repository.ReadAsync(user.UserId, query.Id, token);
}
