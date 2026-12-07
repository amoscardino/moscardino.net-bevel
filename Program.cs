using System.Text.Json;
using Bevel.Markdown;
using MoscardinoNetBevel;
using MoscardinoNetBevel.Pages;

var builder = WebApplication.CreateBuilder(args);

builder.AddBevel(options =>
{
    options.OutputStyle = BevelOutputStyle.DirectoryIndex;
    options.OutputPath = "dist";
    options.CleanOutputDirectory = true;
});

// Markdown rendering (Markdig with advanced extensions) for the <MarkdownContent> component.
builder.Services.AddSiteMarkdown();

var app = builder.Build();

app.UseStaticFiles();

// Unknown URLs render the Bevel /404.html page and keep the 404 status.
app.UseStatusCodePagesWithReExecute("/404.html");
app.MapStatic<NotFoundPage>("/404.html");

// Home is a paged collection: page 1 is served at "/", the rest at /page/{PageNumber}.
app.MapStaticPaged<HomePage>("/page/{PageNumber}", (ISiteData data) => data.Posts, mapFirstPageAtRoot: true);

// One page per post. The item type comes from the delegate's return type and flows into the page's typed [Parameter];
// route tokens bind to item properties.
app.MapStatic<PostPage>("/{Year}/{Month}/{Slug}", (ISiteData data) => data.Posts);

// Date archives: /yyyy lists a year's posts by month, /yyyy/mm lists one month's posts.
// Each archive is paged within itself: page 1 at the archive route, the rest at .../page/{PageNumber}.
app.MapStatic<YearArchivePage>("/{Year}", (ISiteData data) => Archives.YearPages(data.Posts).OfType<YearArchiveFirstPage>());
app.MapStatic<YearArchivePage>("/{Year}/page/{PageNumber}", (ISiteData data) => Archives.YearPages(data.Posts).OfType<YearArchiveLaterPage>());
app.MapStatic<MonthArchivePage>("/{Year}/{Month}", (ISiteData data) => Archives.MonthPages(data.Posts).OfType<MonthArchiveFirstPage>());
app.MapStatic<MonthArchivePage>("/{Year}/{Month}/page/{PageNumber}", (ISiteData data) => Archives.MonthPages(data.Posts).OfType<MonthArchiveLaterPage>());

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
