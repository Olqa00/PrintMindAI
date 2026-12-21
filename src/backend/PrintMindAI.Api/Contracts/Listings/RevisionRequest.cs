namespace PrintMindAI.Api.Contracts.Listings;

public sealed record RevisionRequest(int ExpectedVersion, int? RestoreVersion = null);
