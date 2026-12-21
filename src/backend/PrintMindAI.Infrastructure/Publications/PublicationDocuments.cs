using System.Text;
using System.Text.Json;
using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Infrastructure.Publications;

internal static class PublicationDocuments
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    internal static Dictionary<string, string> Create(PublicationExport export, ListingRevision revision)
    {
        var settings = export.Settings;
        var pl = export.Language == "pl";
        var c = revision.Content;
        var s = revision.Source;
        var attribution = string.Join("\n", new[]
        {
            (pl ? "Autor" : "Author", s.Author),
            (pl ? "Licencja" : "License", s.License),
            (pl ? "Oryginał" : "Original", s.OriginalUrl),
            (pl ? "Model" : "Model", s.ModelUrl)
        }.Where(pair => !string.IsNullOrWhiteSpace(pair.Item2)).Select(pair => $"{pair.Item1}: {pair.Item2}"));
        var sections = new[]
        {
            (pl ? "Krótki opis" : "Short description", c.Summary),
            (pl ? "Opis" : "Description", c.Description),
            (pl ? "Cechy" : "Features", c.Features),
            (pl ? "Tagi" : "Tags", c.Tags),
            (pl ? "Parametry druku" : "Printing details", c.Printing),
            (pl ? "Materiały" : "Materials", c.Materials),
            (pl ? "Instrukcja montażu" : "Assembly", c.Assembly),
            (pl ? "Uwagi" : "Notes", c.Notes),
            (pl ? "Autor i źródła" : "Attribution", attribution)
        };
        var mark = settings.Draft ? "[DRAFT]\n\n" : "";
        var text = new StringBuilder(mark).AppendLine(c.Title);
        var markdown = new StringBuilder(mark).Append("# ").AppendLine(Escape(c.Title));
        foreach (var (title, value) in sections.Where(pair => !string.IsNullOrWhiteSpace(pair.Item2)))
        {
            text.AppendLine().AppendLine(title).AppendLine(value);
            markdown.AppendLine().Append("## ").AppendLine(title).AppendLine().AppendLine(Escape(value));
        }

        var manifest = new
        {
            export.Id,
            export.DraftId,
            export.Version,
            export.CreatedAtUtc,
            export.Language,
            export.Platform,
            settings.Label,
            settings.Options,
            settings.Output,
            s.Template,
            s.Author,
            s.License,
            s.ModelUrl,
            s.OriginalUrl,
            revision.Content,
            Images = settings.Photos.Select((photo, index) => new
            {
                photo.Id,
                photo.VersionId,
                Cover = index == 0,
                File = ImagePath(settings, index)
            })
        };
        return new()
        {
            ["attribution.txt"] = mark + attribution,
            ["listing.md"] = markdown.ToString(),
            ["listing.txt"] = text.ToString(),
            ["manifest.json"] = JsonSerializer.Serialize(manifest, Json),
            ["tags.txt"] = mark + c.Tags
        };
    }

    internal static string ImagePath(PublicationSettings settings, int index)
    {
        var extension = settings.Options.Format == "jpeg" ? "jpg" : settings.Options.Format;
        var role = index == 0 ? "cover" : "photo";
        return $"images/{index + 1:00}-{role}.{extension}";
    }

    private static string Escape(string value)
    {
        var result = new StringBuilder();
        foreach (var character in value)
        {
            if (character is >= '!' and <= '~' && !char.IsAsciiLetterOrDigit(character))
            {
                result.Append('\\');
            }

            result.Append(character);
        }

        return result.ToString();
    }
}
