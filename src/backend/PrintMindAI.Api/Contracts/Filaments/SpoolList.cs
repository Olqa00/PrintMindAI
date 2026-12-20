namespace PrintMindAI.Api.Contracts.Filaments;

public sealed record SpoolList(SpoolResponse[] Items, decimal RemainingGrams, int LowCount, int EmptyCount);
