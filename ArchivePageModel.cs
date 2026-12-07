using System.Globalization;
using MoscardinoNetBevel.Data.Posts;

namespace MoscardinoNetBevel;

// One model for every archive page: /yyyy, /yyyy/page/n, /yyyy/mm, /yyyy/mm/page/n.
// Path is the route token, so these share the /{**Path} registration with posts.
public sealed record ArchivePageModel(string Year, string? Month, int PageNumber,
    int TotalPages, IReadOnlyList<BlogPost> Posts)
    : IDatedRoute
{
    public string Path =>
        (Month is null ? Year : $"{Year}/{Month}")
        + (PageNumber > 1 ? $"/page/{PageNumber}" : "");

    public bool IsYear => Month is null;

    public string Title => IsYear
        ? Year
        : new DateOnly(int.Parse(Year),
            int.Parse(Month!), 1)
            .ToString("MMMM yyyy", CultureInfo.InvariantCulture);

    // Link targets only need the route token, so a stub is enough.
    public static ArchivePageModel Link(string year, string? month = null, int pageNumber = 1) =>
        new(year, month, pageNumber, 0, []);
}