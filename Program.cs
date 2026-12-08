using System.Text.Json;
using Bevel.Markdown;
using MoscardinoNetBevel;
using MoscardinoNetBevel.Data;
using MoscardinoNetBevel.Pages;

var builder = WebApplication.CreateBuilder(args);

builder.AddBevel(options =>
{
    options.OutputStyle = BevelOutputStyle.DirectoryIndex;
    options.OutputPath = "dist";
    options.CleanOutputDirectory = true;
    options.TrailingSlash = BevelTrailingSlash.Never;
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
app.MapStatic<StyleTestPage>("/style-test");
app.MapStatic<StatsPage>("/stats");
app.MapStatic<PrivacyPage>("/privacy");

// Non-HTML static endpoints.
app.MapStatic(
    "/rss.xml",
    (ISiteData data, ISiteLinks links, IBevelMarkdown markdown) => BevelResults.Xml(SyndicationBuilder.BuildRss(data.Site, data.Posts, links, markdown))
);

app.MapStatic(
    "/search.json",
    (ISiteData data, ISiteLinks links) => BevelResults.Json(SearchIndexBuilder.Build(data.Posts, links), JsonSerializerOptions.Web)
);

app.MapStatic(
    "/sitemap.xml",
    async (ISiteData data, ISiteLinks links, BevelEndpointRegistry reg, IServiceProvider sp) => BevelResults.Xml(SyndicationBuilder.BuildSitemap(data.Site.BaseUrl, links, await reg.GetRoutesAsync(sp)))
);

app.Run();
