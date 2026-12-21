using PrintMindAI.Application.AI;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Infrastructure.AI;

internal static class ListingTemplate
{
    internal static ListingResult Create(ListingSource source)
    {
        source.Validate();
        var facts = source.Facts;
        var polish = source.Language == "pl";
        var summary = (polish ? "Model do druku 3D — " : "3D print — ") + facts.Title;
        var content = facts with { Summary = summary };
        var missing = new List<string>();
        foreach (var (value, label) in new[]
        {
            (content.Description, polish ? "Opis" : "Description"),
            (content.Features, polish ? "Cechy" : "Features"),
            (content.Materials, polish ? "Materiały" : "Materials"),
            (content.Printing, polish ? "Parametry druku" : "Print settings")
        })
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                missing.Add(label);
            }
        }

        return new(content.Title, content.Description, missing.ToArray(), content);
    }
}
