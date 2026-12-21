namespace PrintMindAI.Domain.Listings;

public sealed record ListingContent(
    string Title, string Summary, string Description, string Features, string Tags,
    string Printing, string Materials, string Assembly, string Notes)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title) || Title.Length > 160 || Summary is null or { Length: > 500 }
            || Tags is null or { Length: > 500 }
            || new[] { Description, Features, Printing, Materials, Assembly, Notes }
                .Any(value => value is null || value.Length > 4000)
            || new[] { Title, Summary, Description, Features, Tags, Printing, Materials, Assembly, Notes }
                .Any(value => value.Contains('\0')))
        {
            throw new ArgumentException("Check listing fields and lengths.");
        }
    }
}
