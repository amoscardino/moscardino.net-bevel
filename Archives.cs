using MoscardinoNetBevel.Data.Posts;

namespace MoscardinoNetBevel;

public static class Archives
{
    public const int PageSize = 10;

    public static IEnumerable<IDatedRoute> Routes(PostsCollection posts) =>
        posts.Cast<IDatedRoute>().Concat(Pages(posts));

    public static IEnumerable<ArchivePageModel> Pages(IEnumerable<BlogPost> posts)
    {
        var list = posts.ToList();
        var years = list
            .GroupBy(p => p.Year)
            .Select(g =>
                (g.Key, Month: (string?)null, Posts: g.ToList()));
        var months = list
            .GroupBy(p => (p.Year, p.Month)).Select(g => (g.Key.Year, Month: (string?)g.Key.Month, Posts: g.ToList()));

        foreach (var (year, month, items) in
                 years.Concat(months))
        {
            var chunks = items.Chunk(PageSize).ToList();
            for (var i = 0; i < chunks.Count; i++)
                yield return new ArchivePageModel(year, month,
                    i + 1, chunks.Count, chunks[i]);
        }
    }
}
