namespace PrintMindAI.Api.Contracts.Listings;

public sealed record UpdateListingRequest(int ExpectedVersion, ListingFields Content);
