using Bevel.Markdown;
using MoscardinoNetBevel.Data.Processors;

namespace MoscardinoNetBevel.Data.Posts;

[DataSource("Posts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record BlogPost : IDatedRoute
{
    // The route token for /{**Path} in Program.cs.
    public string Path => $"{Year}/{Month}/{Slug}";

    [Unique(IgnoreCase = true), Process<TitleSlugProcessor>(nameof(Title))]
    public string Slug { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public DateOnly Date { get; init; }
    public string? Description { get; init; }
    public string? Image { get; init; }

    [GroupBy<TagGrouper>("Tags")]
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

    [Process<ThumbnailProcessor>(nameof(Image))]
    public string? Thumbnail { get; init; }

    // Null for a remote image or none.
    [Process<ImageSizeProcessor>(nameof(Image))]
    public ImageSize? ImageSize { get; init; }

    // Plain text of the first paragraph, cut to ExcerptMaxLength (see SiteServices).
    [Process<ExcerptProcessor>(nameof(RawMarkdown))]
    public string Excerpt { get; init; } = string.Empty;

    // The meta and feed description: the front matter description, else the excerpt.
    public string Summary => string.IsNullOrWhiteSpace(Description) ? Excerpt : Description;

    public bool HasCodeBlocks => RawMarkdown.Contains("```");

    [Process<WordCountProcessor>(nameof(RawMarkdown))]
    public int WordCount { get; init; }

    [Process<ExternalLinkProcessor>(nameof(RawMarkdown))]
    public List<string> ExternalLinks { get; init; } = [];

    [Process<InternalLinkProcessor>(nameof(RawMarkdown))]
    public List<string> InternalLinks { get; init; } = [];
}
