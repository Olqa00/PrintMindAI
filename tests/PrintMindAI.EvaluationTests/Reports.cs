using System.Text;
using System.Text.Json;
using PrintMindAI.Application.Evaluations;

namespace PrintMindAI.EvaluationTests;

internal static class Reports
{
    internal static void Write(string root, EvaluationResult run)
    {
        var path = Path.Combine(root, "evaluation-results", run.Id.ToString("N"));
        Directory.CreateDirectory(path);
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
        File.WriteAllText(Path.Combine(path, "results.json"), JsonSerializer.Serialize(run, json));
        var csv = new StringBuilder("Case,Metric,Passed,DurationMs,Failure\n");
        var review = new StringBuilder("Case,Metric,Reviewer,Date,Score0to2,Notes\n");
        var summary = new StringBuilder($"# Offline evaluation — {run.Dataset}\n\n")
            .AppendLine($"{run.CreatedAtUtc:O} · {run.Suite} · {run.Engines}")
            .AppendLine()
            .AppendLine($"Passed {run.Checks.Count(c => c.Passed)} of {run.Checks.Length} critical checks.")
            .AppendLine("Provider calls 0. Spend USD 0. Model quality and human scores unevaluated.")
            .AppendLine("Checks measure deterministic behavior on these fixtures only. No image understanding.")
            .AppendLine()
            .AppendLine("| Case | Metric | Result | Duration (ms) |")
            .AppendLine("|---|---|---|---:|");
        foreach (var c in run.Checks)
        {
            csv.AppendLine($"{c.Id},{c.Metric},{c.Passed},{c.DurationMs},{c.Failure}");
            review.AppendLine($"{c.Id},{c.Metric},,,,");
            summary.AppendLine($"| {c.Id} | {c.Metric} | {c.Failure ?? "Pass"} | {c.DurationMs} |");
        }

        File.WriteAllText(Path.Combine(path, "summary.md"), summary.ToString());
        File.WriteAllText(Path.Combine(path, "cases.csv"), csv.ToString());
        File.WriteAllText(Path.Combine(path, "human-review.csv"), review.ToString());
        Console.WriteLine($"{run.Dataset} report {run.Id:N} with {run.Checks.Length} checks.");
    }
}
