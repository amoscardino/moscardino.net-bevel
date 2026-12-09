using System.Text.RegularExpressions;
using Bevel.Markdown;
using MoscardinoNetBevel.Data.Posts;

namespace MoscardinoNetBevel;

// One feed description, written as RSS (/rss.xml), Atom (/atom.xml) and JSON Feed (/feed.json) by Bevel.Feeds.
public static partial class SyndicationBuilder
{
    private const int FeedItemLimit = 10;
    private const string TocMarker = "<!-- toc -->";
    private const string FeedImage = "/images/icons/android-chrome-512x512.png";

    public static BevelFeed Build(IServiceProvider services)
    {
        var data = services.GetRequiredService<ISiteData>();
        var links = services.GetRequiredService<ISiteLinks>();
        var markdown = services.GetRequiredService<IBevelMarkdown>();
        var site = data.Site;

        // Posts are already newest first (the data source's OrderBy). Take the items here rather than with MaxItems,
        // so only the posts that make it into the feed get their Markdown rendered.
        var items = data.Posts
            .Take(FeedItemLimit)
            .Select(post => new BevelFeedItem(links.To(post), post.Title)
            {
                Summary = post.Summary,
                ContentHtml = FeedHtml(post, links, markdown),
                Published = site.StartOfDay(post.Date),
                Authors = [new(site.Author) { Email = site.AuthorEmail, Url = links.AbsoluteUrl("/") }],
                Categories = post.Tags ?? [],
                ImageUrl = ImageUrl(post, links),
            });

        return new BevelFeed(site.Title, items)
        {
            Description = site.Description,
            Language = "en-US",
            Authors = [new(site.Author) { Email = site.AuthorEmail, Url = links.AbsoluteUrl("/") }],
            ImageUrl = links.Asset(FeedImage),
        };
    }

    // Lead image (JSON Feed only). Remote images pass through; local ones go through links.Asset for the path base.
    private static string? ImageUrl(BlogPost post, ISiteLinks links)
        => post.ImageUrl is { } url && url.StartsWith('/')
            ? links.Asset(url)
            : post.ImageUrl;

    // The post body as feed readers get it: the TOC marker is dropped (the TOC's in-page anchors are no use in a
    // reader) and root-relative URLs are made absolute, since readers don't reliably resolve them against the item link.
    // (Bevel.Feeds leaves links inside ContentHtml alone, and links.RewriteHtmlLinks only adds the path base.)
    private static string FeedHtml(BlogPost post, ISiteLinks links, IBevelMarkdown markdown)
    {
        var html = markdown.Render(post.RawMarkdown, null).Html.Replace(TocMarker, string.Empty);

        return RootRelativeUrl().Replace(html, m => $"{m.Groups[1].Value}=\"{links.AbsoluteUrl(m.Groups[2].Value)}");
    }

    [GeneratedRegex("""\b(src|href)="(/(?!/)[^"]*)""")]
    private static partial Regex RootRelativeUrl();
}
