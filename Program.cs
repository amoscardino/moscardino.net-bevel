using System.Text.Json;
using MoscardinoNetBevel;
using MoscardinoNetBevel.Data;
using MoscardinoNetBevel.Data.Posts;
using MoscardinoNetBevel.Pages;

var builder = WebApplication.CreateBuilder(args);

builder.AddBevel(options =>
{
    options.OutputStyle = BevelOutputStyle.DirectoryIndex;
    options.OutputPath = "dist";
    options.CleanOutputDirectory = true;
    options.TrailingSlash = BevelTrailingSlash.Always;
    // Public origin: canonical/Open Graph URLs (ISiteLinks.AbsoluteUrl), the feeds and the sitemap.
    options.SiteUrl = "https://moscardino.net";
});

// Markdown rendering (Markdig with advanced extensions) for the <MarkdownContent> component.
builder.Services.AddSiteMarkdown();

var app = builder.Build();

app.UseStaticFiles();

// Unknown URLs render the Bevel /404.html page and keep the 404 status.
app.UseStatusCodePagesWithReExecute("/404.html");
app.MapStatic<NotFoundPage>("/404.html");

// Home is a paged collection: page 1 is served at "/", the rest at /page/{PageNumber}.
app.MapStaticPaged<HomePage>("/page/{PageNumber}", (ISiteData data) => data.Posts, pageSize: Archives.PageSize, mapFirstPageAtRoot: true);

// Everything under /yyyy is one registration:
// - posts (/yyyy/mm/slug)
// - archives (/yyyy, /yyyy/mm, .../page/n).
// Each item supplies its own Path.
app.MapStatic<DatedPage>("/{**Path}", (ISiteData data) => Archives.Routes(data.Posts));

app.MapStatic<TagsPage>("/tags");
app.MapStatic<TagPage>("/tags/{Slug}", (ISiteData data) => data.Posts.Tags);

app.MapStatic<SearchPage>("/search");
app.MapStatic<StyleTestPage>("/style-test").ExcludeFromSitemap();
app.MapStatic<StatsPage>("/stats");
app.MapStatic<PrivacyPage>("/privacy");

// Feeds (Bevel.Feeds): one description, three formats.
app.MapRssFeed("/rss.xml", SyndicationBuilder.Build);
app.MapAtomFeed("/atom.xml", SyndicationBuilder.Build);
app.MapJsonFeed("/feed.json", SyndicationBuilder.Build);

// Search data JSON (not the index, which is built in the browser)
app.MapStatic(
    "/search.json",
    (ISiteData data, ISiteLinks links) => BevelResults.Json(SearchIndexBuilder.Build(data.Posts, links), JsonSerializerOptions.Web)
);

// Every exported HTML page except /404.html and routes marked ExcludeFromSitemap(), with URLs shaped like ISiteLinks
// links (so they follow TrailingSlash). Posts get their date as lastmod.
app.MapSitemap(lastModified: item => item is BlogPost post ? new DateTimeOffset(post.Date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) : null);

app.Run();
