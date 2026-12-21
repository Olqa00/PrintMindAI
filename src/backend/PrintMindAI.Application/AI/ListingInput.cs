using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.AI;

public sealed record ListingInput(string Title, string? Description, Guid? PhotoId, ListingSource? Source = null);
