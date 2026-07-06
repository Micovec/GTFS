namespace GTFS;

/// <summary>
/// A single record of <c>fare_rules.txt</c> (GTFS-Fares v1) — associates a fare class with routes and/or
/// fare zones (origin, destination, contains).
/// </summary>
public class FareRule
{
    /// <summary>Fare class the rule applies to, referencing <c>fare_attributes.txt</c> (<c>fare_id</c>).</summary>
    [FieldName("fare_id", true)]
    public required string FareID { get; init; }

    /// <summary>Route associated with the fare class, referencing <c>routes.txt</c> (<c>route_id</c>).</summary>
    [FieldName("route_id", true)]
    public string? RouteID { get; init; }

    /// <summary>Origin fare zone, matching <c>stops.zone_id</c> (<c>origin_id</c>).</summary>
    [FieldName("origin_id", true)]
    public string? OriginID { get; init; }

    /// <summary>Destination fare zone, matching <c>stops.zone_id</c> (<c>destination_id</c>).</summary>
    [FieldName("destination_id", true)]
    public string? DestinationID { get; init; }

    /// <summary>Fare zone the itinerary must pass through, matching <c>stops.zone_id</c> (<c>contains_id</c>).</summary>
    [FieldName("contains_id", true)]
    public string? ContainsID { get; init; }
}
