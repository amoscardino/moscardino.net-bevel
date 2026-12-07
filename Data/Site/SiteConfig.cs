namespace MoscardinoNetBevel.Data.Site;

[DataSource("Site", "./site.yaml")]
public sealed record SiteConfig
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string BaseUrl { get; init; } = string.Empty;
    public string Copyright { get; init; } = string.Empty;

    // IANA zone id. Post dates have no time, so they mean midnight in this zone (feed pubDates are converted from it).
    public string TimeZone { get; init; } = "UTC";

    public DateTimeOffset StartOfDay(DateOnly date)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }

    // Absolute URL for a root-relative one from ISiteLinks (To/Asset already add the path base, and BaseUrl is the origin
    // only, so any path in BaseUrl is dropped rather than doubled). Absolute and protocol-relative URLs resolve as usual.
    public string AbsoluteUrl(string url) => new Uri(new Uri(BaseUrl), url).AbsoluteUri;
}
