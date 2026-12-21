using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.AI;

public sealed record ListingResult(string Title, string? Description, string[] MissingFacts, ListingContent? Sections = null);
