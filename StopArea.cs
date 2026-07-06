namespace GTFS;

/// <summary>
/// A single record of <c>stop_areas.txt</c> (GTFS-Fares v2) — assigns a stop to an area. A stop may belong
/// to multiple areas and an area may contain multiple stops.
/// </summary>
public class StopArea
{
    /// <summary>Area the stop is assigned to, referencing <c>areas.txt</c> (<c>area_id</c>).</summary>
    [FieldName("area_id", true)]
    public required string AreaID { get; init; }

    /// <summary>Stop assigned to the area, referencing <c>stops.txt</c> (<c>stop_id</c>).</summary>
    [FieldName("stop_id", true)]
    public required string StopID { get; init; }
}
