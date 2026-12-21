using System.Text.Json;

namespace PrintMindAI.EvaluationTests.Cases;

internal static class PrivateCases
{
    internal static PrivateInput[] Load(string folder, string root)
    {
        var path = Path.GetFullPath(folder);
        var relative = Path.GetRelativePath(root, path);
        if (!Path.IsPathFullyQualified(folder) || (!Path.IsPathRooted(relative)
            && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)))
        {
            throw new InvalidOperationException("Keep private cases outside the repository.");
        }

        var file = new FileInfo(Path.Combine(path, "cases.json"));
        if (!file.Exists || file.Length > 16 * 1024 * 1024 || file.LinkTarget != null)
        {
            throw new InvalidOperationException("Expected a local cases.json up to 16 MiB.");
        }

        var cases = JsonSerializer.Deserialize<PrivateInput[]>(File.ReadAllBytes(file.FullName), JsonSerializerOptions.Web);
        if (cases is not { Length: > 0 and <= 100 } || cases.Any(c => c == null || c.Kind is not ("Listing" or "Doctor" or "Image")))
        {
            throw new InvalidOperationException("Invalid private fixtures.");
        }

        return cases;
    }
}
