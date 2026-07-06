namespace GTFS;

/// <summary>
/// A single record of <c>fare_transfer_rules.txt</c> (GTFS-Fares v2) — the cost and rules of transferring
/// between two fare legs.
/// </summary>
public class FareTransferRule
{
    /// <summary>Leg group the rider transfers from, referencing <c>fare_leg_rules.leg_group_id</c> (<c>from_leg_group_id</c>).</summary>
    [FieldName("from_leg_group_id", true)]
    public string? FromLegGroupID { get; init; }

    /// <summary>Leg group the rider transfers to, referencing <c>fare_leg_rules.leg_group_id</c> (<c>to_leg_group_id</c>).</summary>
    [FieldName("to_leg_group_id", true)]
    public string? ToLegGroupID { get; init; }

    /// <summary>
    /// Number of consecutive transfers the rule applies to (<c>transfer_count</c>). Conditionally Required —
    /// used (and required) only when <see cref="FromLegGroupID"/> equals <see cref="ToLegGroupID"/>;
    /// forbidden otherwise.
    /// </summary>
    [FieldName("transfer_count")]
    [ConditionallyRequired("Required when FromLegGroupID equals ToLegGroupID; forbidden otherwise.")]
    public int? TransferCount { get; init; }

    /// <summary>Duration limit of the transfer, in seconds (<c>duration_limit</c>).</summary>
    [FieldName("duration_limit")]
    public int? DurationLimit { get; init; }

    /// <summary>
    /// How <see cref="DurationLimit"/> is measured (<c>duration_limit_type</c>). Conditionally Required —
    /// required when <see cref="DurationLimit"/> is defined; forbidden otherwise.
    /// </summary>
    [FieldName("duration_limit_type")]
    [ConditionallyRequired("Required when DurationLimit is defined; forbidden otherwise.")]
    public DurationLimitType? DurationLimitType { get; init; }

    /// <summary>How the cost of the transfer is calculated (<c>fare_transfer_type</c>).</summary>
    [FieldName("fare_transfer_type")]
    public required FareTransferType FareTransferType { get; init; }

    /// <summary>Fare product required to transfer, referencing <c>fare_products.txt</c> (<c>fare_product_id</c>).</summary>
    [FieldName("fare_product_id", true)]
    public string? FareProductID { get; init; }
}
