namespace MoscardinoNetBevel.Data.Site;

[DataSource("Site", "./site.yaml")]
public sealed record SiteConfig
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string AuthorEmail { get; init; } = string.Empty;

    // IANA zone id. Post dates have no time, so they mean midnight in this zone (feed pubDates are converted from it).
    public string TimeZone { get; init; } = "UTC";

    public DateTimeOffset StartOfDay(DateOnly date)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
        var local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }
}
