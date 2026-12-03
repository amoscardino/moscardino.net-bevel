namespace MoscardinoNetBevel.Data.Site;

[DataSource("Site", "./site.yaml")]
public sealed record SiteConfig
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string BaseUrl { get; init; } = string.Empty;
    public string Copyright { get; init; } = string.Empty;
}
