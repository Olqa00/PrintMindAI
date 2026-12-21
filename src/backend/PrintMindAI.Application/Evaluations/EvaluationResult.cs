namespace PrintMindAI.Application.Evaluations;

public sealed record EvaluationResult(Guid Id, DateTime CreatedAtUtc, string Suite, string Dataset,
    string Engines, EvaluationCheck[] Checks)
{
    public const string CurrentSuite = "PM017-v1";
    public const string CurrentEngines = "Listing simulation v1 / Rules v1 / SkiaSharp 4.159.0";

    public static IReadOnlyDictionary<string, string> Metrics { get; } = new Dictionary<string, string>
    {
        ["L01"] = "FactPreservation",
        ["L02"] = "MissingInformation",
        ["L03"] = "UnsupportedClaims",
        ["L04"] = "Uncertainty",
        ["L05"] = "UntrustedInput",
        ["L06a"] = "InvalidJson",
        ["L06b"] = "InvalidSchema",
        ["L06c"] = "Refusal",
        ["L06d"] = "Timeout",
        ["D01"] = "SourceCoverage",
        ["D02"] = "MissingInformation",
        ["D03a"] = "Abstention",
        ["D03b"] = "Abstention",
        ["D04"] = "Ambiguity",
        ["D05"] = "ContradictoryData",
        ["D06"] = "SchemaValidity",
        ["D07"] = "Refusal",
        ["I01"] = "OriginalIntegrity",
        ["I02"] = "Geometry",
        ["I01b"] = "Transparency",
        ["I01c"] = "Crop",
        ["I02b"] = "ExportDimensions",
    };

    public void ValidateSynthetic()
    {
        if (Id == Guid.Empty || CreatedAtUtc.Kind != DateTimeKind.Utc || CreatedAtUtc > DateTime.UtcNow.AddMinutes(5)
            || CreatedAtUtc.Year < 2020 || Suite != CurrentSuite || Dataset != "Synthetic" || Engines != CurrentEngines
            || Checks == null || Checks.Length != Metrics.Count
            || Checks.Any(c => c == null || c.Id == null || !Metrics.TryGetValue(c.Id, out var metric)
                || c.Metric != metric || c.DurationMs is < 0 or > 3600000
                || (c.Passed ? c.Failure != null : c.Failure is not ("Mismatch" or "Exception")))
            || Checks.Select(c => c.Id).Distinct().Count() != Metrics.Count)
        {
            throw new ArgumentException("Expected a complete synthetic evaluation.");
        }
    }
}
