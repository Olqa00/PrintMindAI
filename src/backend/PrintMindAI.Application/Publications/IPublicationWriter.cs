using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

public interface IPublicationWriter
{
    Task<ImageContent> BuildAsync(PublicationExport export, ListingRevision revision, CancellationToken token);
}
