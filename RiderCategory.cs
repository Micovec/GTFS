namespace GTFS;

/// <summary>
/// A single record of <c>rider_categories.txt</c> (GTFS-Fares v2) — a category of rider (e.g. adult,
/// child, senior) that fare products can be priced for.
/// </summary>
public class RiderCategory
{
    /// <summary>Identifies the rider category (<c>rider_category_id</c>).</summary>
    [FieldName("rider_category_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the rider category, as displayed to riders (<c>rider_category_name</c>).</summary>
    [FieldName("rider_category_name")]
    public required string Name { get; init; }

    /// <summary>
    /// Whether this is the default fare category, applied when no other rider category matches
    /// (<c>is_default_fare_category</c>). GTFS encodes this as 0 (not default) or 1 (default).
    /// </summary>
    [FieldName("is_default_fare_category")]
    public required bool IsDefaultFareCategory { get; init; }

    /// <summary>URL of a web page describing eligibility rules for the rider category (<c>eligibility_url</c>).</summary>
    [FieldName("eligibility_url")]
    public Uri? EligibilityUrl { get; init; }
}
