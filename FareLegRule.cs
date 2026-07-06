namespace GTFS;

/// <summary>
/// A single record of <c>fare_leg_rules.txt</c> (GTFS-Fares v2) — assigns a fare product to a single leg
/// of travel, matched by network, origin/destination areas and time frames.
/// </summary>
public class FareLegRule
{
    /// <summary>Groups leg rules together so they can be referenced by <c>fare_transfer_rules.txt</c> (<c>leg_group_id</c>).</summary>
    [FieldName("leg_group_id", true)]
    public string? LegGroupID { get; init; }

    /// <summary>Network the leg belongs to, referencing <c>networks.txt</c>/<c>routes.network_id</c> (<c>network_id</c>).</summary>
    [FieldName("network_id", true)]
    public string? NetworkID { get; init; }

    /// <summary>Area in which the leg originates, referencing <c>areas.txt</c> (<c>from_area_id</c>).</summary>
    [FieldName("from_area_id", true)]
    public string? FromAreaID { get; init; }

    /// <summary>Area in which the leg ends, referencing <c>areas.txt</c> (<c>to_area_id</c>).</summary>
    [FieldName("to_area_id", true)]
    public string? ToAreaID { get; init; }

    /// <summary>Time frame for the start of the leg, referencing <c>timeframes.txt</c> (<c>from_timeframe_group_id</c>).</summary>
    [FieldName("from_timeframe_group_id", true)]
    public string? FromTimeframeGroupID { get; init; }

    /// <summary>Time frame for the end of the leg, referencing <c>timeframes.txt</c> (<c>to_timeframe_group_id</c>).</summary>
    [FieldName("to_timeframe_group_id", true)]
    public string? ToTimeframeGroupID { get; init; }

    /// <summary>Fare product required to travel the leg, referencing <c>fare_products.txt</c> (<c>fare_product_id</c>).</summary>
    [FieldName("fare_product_id", true)]
    public required string FareProductID { get; init; }

    /// <summary>Priority used to break ties when multiple leg rules match; higher values win (<c>rule_priority</c>).</summary>
    [FieldName("rule_priority")]
    public int? RulePriority { get; init; }
}
