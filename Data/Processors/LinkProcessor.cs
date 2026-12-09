using Bevel.Markdown;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace MoscardinoNetBevel.Data.Processors;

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
    protected override bool Include(string url) => IsExternal(url);

    public static bool IsExternal(string? url)
        => url is not null
           && Uri.TryCreate(url.StartsWith("//") ? "https:" + url : url, UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}

// Root-relative URLs on this site ("/2021/05/some-post/").
public sealed class InternalLinkProcessor(IServiceProvider services) : LinkProcessor(services)
{
    protected override bool Include(string url) => url.StartsWith('/') && !url.StartsWith("//");
}