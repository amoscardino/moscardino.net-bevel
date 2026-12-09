namespace MoscardinoNetBevel.Data.Processors;

// Hexo-style tag slugs: same rules as post slugs, but case is kept (/tags/PC-Build/).
public sealed class TagGrouper : IGrouper<string, string>
{
    private static readonly TitleSlugProcessor Slugger = new();

    public IEnumerable<GroupKey<string>> GetGroups(string value)
        => [new GroupKey<string>(value, value, Slugger.Slugify(value, lowercase: false))];
}
