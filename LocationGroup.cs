namespace GTFS;

/// <summary>
/// A single record of <c>location_groups.txt</c> (GTFS-Flex) — a group of stops that share flexible,
/// on-demand service, referenced from <c>stop_times.location_group_id</c>.
/// </summary>
public class LocationGroup
{
    /// <summary>Identifies the location group (<c>location_group_id</c>).</summary>
    [FieldName("location_group_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the location group, as displayed to riders (<c>location_group_name</c>).</summary>
    [FieldName("location_group_name")]
    public string? Name { get; init; }
}
