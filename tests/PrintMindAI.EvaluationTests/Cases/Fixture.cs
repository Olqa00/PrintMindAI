namespace PrintMindAI.EvaluationTests.Cases;

internal sealed record Fixture(string Id, Func<Task<bool>> Verify);
