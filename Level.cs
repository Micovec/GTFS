namespace GTFS;

/// <summary>
/// A single record of <c>levels.txt</c> — a level within a station (e.g. a floor), referenced by stops and
/// used together with pathways to describe elevators and multi-level stations.
/// </summary>
public class Level
{
    /// <summary>Identifies the level (<c>level_id</c>).</summary>
    [FieldName("level_id", true)]
    public required string ID { get; init; }

    /// <summary>
    /// Numeric index of the level relative to others (<c>level_index</c>). Ground level is 0; levels below
    /// are negative and above are positive.
    /// </summary>
    [FieldName("level_index")]
    public required double Index { get; init; }

    /// <summary>Name of the level as displayed to riders, e.g. a floor label (<c>level_name</c>).</summary>
    [FieldName("level_name")]
    public string? Name { get; init; }
}
