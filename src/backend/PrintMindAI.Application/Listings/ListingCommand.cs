using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.Listings;

public sealed record ListingCommand(
    Guid? DraftId, string Action, int ExpectedVersion, ListingContent? Content = null,
    int? RestoreVersion = null, ListingSource? Input = null) : ICommand<ListingRevision?>;
