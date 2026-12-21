namespace PrintMindAI.EvaluationTests.Cases;

internal sealed record PrivateInput(string Kind, string? Title, string? Description, string? Category,
    string? Assessment, string? Symptoms, bool? ExpectAbstention, string? PngBase64);
