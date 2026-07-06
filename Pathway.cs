namespace GTFS;

/// <summary>
/// A single record of <c>pathways.txt</c> — a directed edge between two locations within a station,
/// describing how riders move (walkways, stairs, elevators, fare gates, etc.).
/// </summary>
public class Pathway
{
    /// <summary>Identifies the pathway (<c>pathway_id</c>).</summary>
    [FieldName("pathway_id", true)]
    public required string ID { get; init; }

    /// <summary>Location where the pathway begins, referencing <c>stops.txt</c> (<c>from_stop_id</c>).</summary>
    [FieldName("from_stop_id", true)]
    public required string FromStopID { get; init; }

    /// <summary>Location where the pathway ends, referencing <c>stops.txt</c> (<c>to_stop_id</c>).</summary>
    [FieldName("to_stop_id", true)]
    public required string ToStopID { get; init; }

    /// <summary>Type of pathway between the two locations (<c>pathway_mode</c>).</summary>
    [FieldName("pathway_mode")]
    public required PathwayMode Mode { get; init; }

    /// <summary>
    /// Whether the pathway can be traversed in both directions (<c>is_bidirectional</c>). GTFS encodes this
    /// as 0 (one-way, from → to only) or 1 (bidirectional).
    /// </summary>
    [FieldName("is_bidirectional")]
    public required bool IsBidirectional { get; init; }

    /// <summary>Horizontal length of the pathway, in meters (<c>length</c>).</summary>
    [FieldName("length")]
    public double? Length { get; init; }

    /// <summary>Average time in seconds needed to traverse the pathway (<c>traversal_time</c>).</summary>
    [FieldName("traversal_time")]
    public int? TraversalTime { get; init; }

    /// <summary>Number of stairs of the pathway; positive ascends from → to, negative descends (<c>stair_count</c>).</summary>
    [FieldName("stair_count")]
    public int? StairCount { get; init; }

    /// <summary>Maximum slope ratio of the pathway; positive ascends, negative descends (<c>max_slope</c>).</summary>
    [FieldName("max_slope")]
    public double? MaxSlope { get; init; }

    /// <summary>Minimum width of the pathway, in meters (<c>min_width</c>).</summary>
    [FieldName("min_width")]
    public double? MinWidth { get; init; }

    /// <summary>Text on signage that riders can follow to use the pathway from → to (<c>signposted_as</c>).</summary>
    [FieldName("signposted_as")]
    public string? SignpostedAs { get; init; }

    /// <summary>Text on signage that riders can follow to use the pathway to → from (<c>reversed_signposted_as</c>).</summary>
    [FieldName("reversed_signposted_as")]
    public string? ReversedSignpostedAs { get; init; }
}
