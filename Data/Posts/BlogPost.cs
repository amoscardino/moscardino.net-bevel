using Bevel.Markdown;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace MoscardinoNetBevel.Data.Posts;

// Each Markdown file under Data/Posts is one post. The slug is the kebab-cased title (see TitleSlug); the front matter
// supplies the other fields.
[DataSource("Posts", "./**/*.md", OrderBy = "Date desc, Title")]
public sealed record BlogPost
{
    [Unique(IgnoreCase = true), Process<TitleSlugProcessor>(nameof(Title))]
    public string Slug { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public DateOnly Date { get; init; }
    public string? Description { get; init; }
    public string? Image { get; init; }

    [GroupBy("Tags")]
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

    [Process<WordCountProcessor>(nameof(RawMarkdown))]
    public int WordCount { get; init; }

    [Process<ExternalLinkProcessor>(nameof(RawMarkdown))]
    public List<string> ExternalLinks { get; init; } = [];

    [Process<InternalLinkProcessor>(nameof(RawMarkdown))]
    public List<string> InternalLinks { get; init; } = [];
}

public sealed class TitleSlugProcessor : IProcessor<string, string>
{
    public string Process(string title) => BevelSlug.Slugify(title);
}

// Collects link targets (not images) from a post's Markdown by walking Markdig's syntax tree, so links inside code are
// ignored and reference-style links, auto-links and links with titles are all handled.
public abstract class LinkProcessor(IServiceProvider services) : IProcessor<string, List<string>>
{
    private readonly MarkdownPipeline pipeline = services.GetRequiredService<IBevelMarkdown>().Pipeline;

    protected abstract bool Include(string url);

    public List<string> Process(string markdown)
        => [.. Markdown.Parse(markdown, pipeline)
                .Descendants<LinkInline>()
                .Where(link => !link.IsImage && !string.IsNullOrWhiteSpace(link.Url))
                .Select(link => link.Url!)
                .Where(Include)];
}

// Absolute http(s) URLs, including protocol-relative ones ("//example.com").
public sealed class ExternalLinkProcessor(IServiceProvider services) : LinkProcessor(services)
{
    protected override bool Include(string url)
        => Uri.TryCreate(url.StartsWith("//") ? "https:" + url : url, UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}

// Root-relative URLs on this site ("/2021/05/some-post/").
public sealed class InternalLinkProcessor(IServiceProvider services) : LinkProcessor(services)
{
    protected override bool Include(string url) => url.StartsWith('/') && !url.StartsWith("//");
}
