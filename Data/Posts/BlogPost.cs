namespace MoscardinoNetBevel.Data.Posts;

// Each Markdown file under Data/Posts is one post. The slug is the kebab-cased title (see TitleSlug); the front matter
// supplies the other fields.
[DataSource("Posts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record BlogPost
{
    [Unique(IgnoreCase = true)]
    [Process<TitleSlug>(nameof(Title))]
    public string Slug { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public DateOnly Date { get; init; }
    public string? Description { get; init; }
    public string? Image { get; init; }
    public string[]? Tags { get; init; }
    public string RawMarkdown { get; init; } = string.Empty;

    // Route tokens for /{Year}/{Month}/{Slug}. A single {Date:yyyy/MM} token can't be used: Bevel strips the format
    // for live routing, leaving one {Date} segment that never matches "2026/07".
    public string Year => Date.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture);
    public string Month => Date.ToString("MM", System.Globalization.CultureInfo.InvariantCulture);

    // Some posts' front matter gives the image as "images/foo.jpg" rather than "/images/foo.jpg". A relative URL breaks
    // on post pages (it resolves under /{Year}/{Month}/), so make it root-relative. Absolute URLs pass through.
    public string? ImageUrl => string.IsNullOrWhiteSpace(Image)
        ? null
        : Image.StartsWith('/') || Uri.IsWellFormedUriString(Image, UriKind.Absolute)
            ? Image
            : "/" + Image;

    public bool HasCodeBlocks => RawMarkdown.Contains("```");
}

public sealed class TitleSlug : IProcessor<string, string>
{
    public string Process(string title) => BevelSlug.Slugify(title);
}
