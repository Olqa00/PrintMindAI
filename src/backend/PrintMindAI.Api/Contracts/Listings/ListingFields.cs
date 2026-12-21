using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Api.Contracts.Listings;

public sealed record ListingFields(
    string Title, string Summary, string Description, string Features, string Tags,
    string Printing, string Materials, string Assembly, string Notes)
{
    public static ListingFields From(ListingContent c) => new(c.Title, c.Summary, c.Description,
        c.Features, c.Tags, c.Printing, c.Materials, c.Assembly, c.Notes);

    public ListingContent ToContent() => new(Title, Summary, Description, Features, Tags, Printing, Materials, Assembly, Notes);
}
