namespace PrintMindAI.Api.Contracts.Listings;

public sealed record GenerateListingRequest(
    Guid ProjectId, Guid? JobId, Guid[] PhotoIds, string Language, string Materials, string Printing,
    string Features, string Assembly, string Notes, string Tags, int ExpectedVersion = 0);
