namespace GTFS;

/// <summary>
/// A single record of <c>location_group_stops.txt</c> (GTFS-Flex) — assigns a stop to a location group.
/// </summary>
public class LocationGroupStop
{
    /// <summary>Location group the stop is assigned to, referencing <c>location_groups.txt</c> (<c>location_group_id</c>).</summary>
    [FieldName("location_group_id", true)]
    public required string LocationGroupID { get; init; }

    /// <summary>Stop assigned to the location group, referencing <c>stops.txt</c> (<c>stop_id</c>).</summary>
    [FieldName("stop_id", true)]
    public required string StopID { get; init; }
}
