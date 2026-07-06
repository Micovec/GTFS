namespace GTFS;

/// <summary>
/// A single record of <c>fare_media.txt</c> (GTFS-Fares v2) — a fare medium used to hold and/or validate
/// a fare, such as a paper ticket, a transit card, a contactless bank card or a mobile app.
/// </summary>
public class FareMedia
{
    /// <summary>Identifies the fare media (<c>fare_media_id</c>).</summary>
    [FieldName("fare_media_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the fare media, as displayed to riders (<c>fare_media_name</c>).</summary>
    [FieldName("fare_media_name")]
    public string? Name { get; init; }

    /// <summary>Type of the fare media (<c>fare_media_type</c>).</summary>
    [FieldName("fare_media_type")]
    public required FareMediaType Type { get; init; }
}
