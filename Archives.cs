using System.Globalization;
using MoscardinoNetBevel.Data.Posts;
using MoscardinoNetBevel.Pages;

namespace MoscardinoNetBevel;

// Archive pages are built from the posts at map time, so there is one page per year and per month that has posts.
// Year and Month are the route tokens (/{Year} and /{Year}/{Month}); posts keep the dataset order (newest first).
public sealed record YearArchive(string Year, IReadOnlyList<MonthArchive> Months)
{
    public int Count => Months.Sum(m => m.Posts.Count);
}

public sealed record MonthArchive(string Year, string Month, DateOnly Start, IReadOnlyList<BlogPost> Posts)
{
    public string Title => Start.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
}

// One page of an archive. Year, Month and PageNumber are the route tokens of the paged archive routes
// (/{Year}/page/{PageNumber} and /{Year}/{Month}/page/{PageNumber}); page 1 is served at the archive's own route.
public abstract record ArchivePageBase(int PageNumber, int TotalPages)
{
    public int? PreviousPage => PageNumber > 1 ? PageNumber - 1 : null;
    public int? NextPage => PageNumber < TotalPages ? PageNumber + 1 : null;
}

// Page 1 and the later pages are separate mappings (/{Year} and /{Year}/page/{PageNumber}). Bevel picks a mapping
// from the item's type, so each mapping gets its own sealed item type; the page's [Parameter] takes the shared base.

// Months holds only this page's posts, regrouped by month, so a month can continue onto the next page.
public abstract record YearArchivePageModel(YearArchive Archive, int PageNumber, int TotalPages, IReadOnlyList<MonthArchive> Months)
    : ArchivePageBase(PageNumber, TotalPages)
{
    public string Year => Archive.Year;

    public static YearArchivePageModel Create(YearArchive archive, int pageNumber, int totalPages, IReadOnlyList<MonthArchive> months) =>
        pageNumber == 1
            ? new YearArchiveFirstPage(archive, totalPages, months)
            : new YearArchiveLaterPage(archive, pageNumber, totalPages, months);
}

public sealed record YearArchiveFirstPage(YearArchive Archive, int TotalPages, IReadOnlyList<MonthArchive> Months)
    : YearArchivePageModel(Archive, 1, TotalPages, Months);

public sealed record YearArchiveLaterPage(YearArchive Archive, int PageNumber, int TotalPages, IReadOnlyList<MonthArchive> Months)
    : YearArchivePageModel(Archive, PageNumber, TotalPages, Months);

public abstract record MonthArchivePageModel(MonthArchive Archive, int PageNumber, int TotalPages, IReadOnlyList<BlogPost> Posts)
    : ArchivePageBase(PageNumber, TotalPages)
{
    public string Year => Archive.Year;
    public string Month => Archive.Month;

    public static MonthArchivePageModel Create(MonthArchive archive, int pageNumber, int totalPages, IReadOnlyList<BlogPost> posts) =>
        pageNumber == 1
            ? new MonthArchiveFirstPage(archive, totalPages, posts)
            : new MonthArchiveLaterPage(archive, pageNumber, totalPages, posts);
}

public sealed record MonthArchiveFirstPage(MonthArchive Archive, int TotalPages, IReadOnlyList<BlogPost> Posts)
    : MonthArchivePageModel(Archive, 1, TotalPages, Posts);

public sealed record MonthArchiveLaterPage(MonthArchive Archive, int PageNumber, int TotalPages, IReadOnlyList<BlogPost> Posts)
    : MonthArchivePageModel(Archive, PageNumber, TotalPages, Posts);

public static class Archives
{
    public const int PageSize = 10;

    public static IEnumerable<MonthArchive> Months(IEnumerable<BlogPost> posts) =>
        posts.GroupBy(p => (p.Year, p.Month))
            .Select(g => new MonthArchive(g.Key.Year, g.Key.Month, new DateOnly(g.First().Date.Year, g.First().Date.Month, 1), [.. g]))
            .OrderByDescending(m => m.Start);

    public static IEnumerable<YearArchive> Years(IEnumerable<BlogPost> posts) =>
        Months(posts)
            .GroupBy(m => m.Year)
            .Select(g => new YearArchive(g.Key, [.. g]))
            .OrderByDescending(y => y.Year);

    // Every page of every year archive, page 1 first.
    public static IEnumerable<YearArchivePageModel> YearPages(IEnumerable<BlogPost> posts) =>
        Years(posts).SelectMany(year =>
        {
            var chunks = year.Months.SelectMany(m => m.Posts).Chunk(PageSize).ToList();
            return chunks.Select((chunk, i) => YearArchivePageModel.Create(year, i + 1, chunks.Count, [.. Months(chunk)]));
        });

    // Every page of every month archive, page 1 first.
    public static IEnumerable<MonthArchivePageModel> MonthPages(IEnumerable<BlogPost> posts) =>
        Months(posts).SelectMany(month =>
        {
            var chunks = month.Posts.Chunk(PageSize).ToList();
            return chunks.Select((chunk, i) => MonthArchivePageModel.Create(month, i + 1, chunks.Count, chunk));
        });
}

// Links to archive pages. Each archive has two mappings (page 1 and the later pages), so route values such as
// new { Year } match both; these build an item of the right mapping's type instead.
public static class ArchiveLinks
{
    public static string YearArchive(this ISiteLinks links, string year, int pageNumber = 1)
    {
        var archive = new YearArchive(year, []);
        return pageNumber == 1
            ? links.To<YearArchivePage>(new YearArchiveFirstPage(archive, 0, []))
            : links.To<YearArchivePage>(new YearArchiveLaterPage(archive, pageNumber, 0, []));
    }

    public static string MonthArchive(this ISiteLinks links, string year, string month, int pageNumber = 1)
    {
        var archive = new MonthArchive(year, month, default, []);
        return pageNumber == 1
            ? links.To<MonthArchivePage>(new MonthArchiveFirstPage(archive, 0, []))
            : links.To<MonthArchivePage>(new MonthArchiveLaterPage(archive, pageNumber, 0, []));
    }
}
