namespace GTFS;

/// <summary>
/// A single record of <c>areas.txt</c> (GTFS-Fares v2) — a group of stops that can be referenced by fare
/// leg rules as an origin or destination area.
/// </summary>
public class Area
{
    /// <summary>Identifies the area (<c>area_id</c>).</summary>
    [FieldName("area_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the area, as displayed to riders (<c>area_name</c>).</summary>
    [FieldName("area_name")]
    public string? Name { get; init; }
}
