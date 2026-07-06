namespace GTFS;

/// <summary>
/// A single record of <c>fare_leg_join_rules.txt</c> (GTFS-Fares v2) — declares that two or more legs
/// across networks should be treated as a single effective fare leg (e.g. a through-service between two
/// networks that share a station), so that a single leg fare applies instead of one per leg.
/// </summary>
public class FareLegJoinRule
{
    /// <summary>Network of the first leg to join, referencing <c>networks.txt</c> (<c>from_network_id</c>).</summary>
    [FieldName("from_network_id", true)]
    public required string FromNetworkID { get; init; }

    /// <summary>Network of the second leg to join, referencing <c>networks.txt</c> (<c>to_network_id</c>).</summary>
    [FieldName("to_network_id", true)]
    public required string ToNetworkID { get; init; }

    /// <summary>
    /// Stop where the first leg ends, referencing <c>stops.txt</c> (<c>from_stop_id</c>). Conditionally
    /// Required — required together with <see cref="ToStopID"/> to pin the join to a specific stop; when
    /// both are omitted the join applies at any matching stop.
    /// </summary>
    [FieldName("from_stop_id", true)]
    [ConditionallyRequired("Required together with ToStopID; both may be omitted to join at any matching stop.")]
    public string? FromStopID { get; init; }

    /// <summary>
    /// Stop where the second leg begins, referencing <c>stops.txt</c> (<c>to_stop_id</c>). Conditionally
    /// Required — required together with <see cref="FromStopID"/>.
    /// </summary>
    [FieldName("to_stop_id", true)]
    [ConditionallyRequired("Required together with FromStopID; both may be omitted to join at any matching stop.")]
    public string? ToStopID { get; init; }
}
