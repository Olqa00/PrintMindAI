using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

public interface IPublicationHistory
{
    Task AddAsync(PublicationExport export, CancellationToken token);
    Task<PublicationExport[]> ListAsync(Guid owner, Guid draftId, CancellationToken token);
}
