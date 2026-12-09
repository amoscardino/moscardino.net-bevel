using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Bevel.Markdown;
using MoscardinoNetBevel.Data.Posts;
using MoscardinoNetBevel.Data.Site;

namespace MoscardinoNetBevel;

public static partial class SyndicationBuilder
{
    private const int FeedItemLimit = 10;
    private const int DescriptionMaxLength = 200;
    private const string TocMarker = "<!-- toc -->";

    private static readonly XNamespace Atom = "http://www.w3.org/2005/Atom";
    private static readonly XNamespace Content = "http://purl.org/rss/1.0/modules/content/";

    public static string BuildRss(SiteConfig site, PostsCollection posts, ISiteLinks links, IBevelMarkdown markdown)
    {
        var items = posts.Take(FeedItemLimit).ToList();

        var channel = new XElement("channel",
            new XElement("title", site.Title),
            new XElement("link", links.AbsoluteUrl(links.Asset("/"))), // blog home, including the path base
            new XElement(Atom + "link",
                new XAttribute("href", links.AbsoluteUrl(links.Asset("/rss.xml"))),
                new XAttribute("rel", "self"),
                new XAttribute("type", "application/rss+xml")),
            new XElement("description", site.Description),
            new XElement("language", "en-us"),
            new XElement("copyright", $"© {DateTime.UtcNow.Year} {site.Author}"),
            items.Count > 0 ? new XElement("pubDate", Rfc822(site, items[0].Date)) : null,
            items.Select(post => BuildItem(site, posts, post, links, markdown)));

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss",
                new XAttribute("version", "2.0"),
                new XAttribute(XNamespace.Xmlns + "atom", Atom),
                new XAttribute(XNamespace.Xmlns + "content", Content),
                channel));

        return SerializeXml(doc);
    }

    private static XElement BuildItem(SiteConfig site,
                                      PostsCollection posts,
                                      BlogPost post,
                                      ISiteLinks links,
                                      IBevelMarkdown markdown)
    {
        var url = links.AbsoluteUrl(links.To(post));

        // Posts without a front matter description fall back to a plain-text excerpt of the first paragraph.
        var description = string.IsNullOrWhiteSpace(post.Description)
            ? markdown.Excerpt(post.RawMarkdown, DescriptionMaxLength)
            : post.Description;

        return new XElement("item",
            new XElement("title", post.Title),
            new XElement("link", url),
            new XElement("guid", new XAttribute("isPermaLink", "true"), url),
            new XElement("pubDate", Rfc822(site, post.Date)),
            new XElement("description", description),
            new XElement("author", $"{site.AuthorEmail} ({site.Author})"),
            new XElement(Content + "encoded", new XCData(FeedHtml(post, links, markdown))),
            (post.Tags ?? []).Select(tag =>
            {
                var group = posts.Tags.First(t => t.Text == tag);
                return new XElement("category", new XAttribute("domain", links.AbsoluteUrl(links.To(group))), tag);
            }));
    }

    // The post body as feed readers get it: the TOC marker is dropped (the TOC's in-page anchors are no use in a
    // reader) and root-relative URLs are made absolute, since readers don't reliably resolve them against the item link.
    private static string FeedHtml(BlogPost post, ISiteLinks links, IBevelMarkdown markdown)
    {
        var html = markdown.Render(post.RawMarkdown, null).Html.Replace(TocMarker, string.Empty);
        return RootRelativeUrl().Replace(html, m => $"{m.Groups[1].Value}=\"{links.AbsoluteUrl(m.Groups[2].Value)}");
    }

    [GeneratedRegex("""\b(src|href)="(/(?!/)[^"]*)""")]
    private static partial Regex RootRelativeUrl();

    private static string Rfc822(SiteConfig site, DateOnly date) => site.StartOfDay(date).UtcDateTime.ToString("R");

    private static string SerializeXml(XDocument doc)
    {
        using var ms = new MemoryStream();
        using (var writer = XmlWriter.Create(ms, new XmlWriterSettings
        {
            Indent = true,
            OmitXmlDeclaration = false,
            Encoding = new UTF8Encoding(false)
        }))
        {
            doc.Save(writer);
        }

        return Encoding.UTF8.GetString(ms.ToArray());
    }
}
