using System.Text.RegularExpressions;
using Markdig;
using MoscardinoNetBevel.Data.Posts;

namespace MoscardinoNetBevel;

// Builds the documents behind /search.json. The browser indexes them with MiniSearch (wwwroot/js/search.js), so this
// only flattens each post to plain text; no index is built here.
public static partial class SearchIndexBuilder
{
    public sealed record SearchDocument(
        int Id,
        string Title,
        string Url,
        string Date,
        string? Description,
        string[] Tags,
        string Body,
        string? Thumbnail);

    public static IReadOnlyList<SearchDocument> Build(IReadOnlyList<BlogPost> posts, ISiteLinks links)
        => [.. posts.Select((post, i) => new SearchDocument(
                Id: i,
                Title: post.Title,
                Url: links.To(post),
                Date: post.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                Description: post.Description,
                Tags: post.Tags ?? [],
                Body: ToPlainText(post.RawMarkdown),
                Thumbnail: post.Thumbnail))];

    // Same extensions the site renders with (tables, footnotes, ...) so their syntax doesn't leak into the text.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    // Markdig's plain-text renderer drops markup, links and images but keeps the words (code blocks included); collapse
    // the whitespace it leaves so the JSON stays small.
    private static string ToPlainText(string markdown) => Whitespace().Replace(Markdown.ToPlainText(markdown, Pipeline), " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
