namespace GTFS;

/// <summary>
/// A single record of <c>transfers.txt</c> — rules for making connections at a point between routes.
/// </summary>
public class Transfer
{
    /// <summary>
    /// Stop or station where a connection begins, referencing <c>stops.txt</c> (<c>from_stop_id</c>).
    /// Conditionally Required — required for stop/route transfer types, optional for in-seat transfers.
    /// </summary>
    [FieldName("from_stop_id", true)]
    [ConditionallyRequired("Required when TransferType is Recommended, Timed, RequiresMinimumTime or NotPossible; optional for in-seat transfers.")]
    public string? FromStopID { get; init; }

    /// <summary>
    /// Stop or station where a connection ends, referencing <c>stops.txt</c> (<c>to_stop_id</c>).
    /// Conditionally Required — required for stop/route transfer types, optional for in-seat transfers.
    /// </summary>
    [FieldName("to_stop_id", true)]
    [ConditionallyRequired("Required when TransferType is Recommended, Timed, RequiresMinimumTime or NotPossible; optional for in-seat transfers.")]
    public string? ToStopID { get; init; }

    /// <summary>Route a rider transfers from, referencing <c>routes.txt</c> (<c>from_route_id</c>).</summary>
    [FieldName("from_route_id", true)]
    public string? FromRouteID { get; init; }

    /// <summary>Route a rider transfers to, referencing <c>routes.txt</c> (<c>to_route_id</c>).</summary>
    [FieldName("to_route_id", true)]
    public string? ToRouteID { get; init; }

    /// <summary>Trip a rider transfers from, referencing <c>trips.txt</c> (<c>from_trip_id</c>). Required for in-seat transfers.</summary>
    [FieldName("from_trip_id", true)]
    [ConditionallyRequired("Required when TransferType is InSeatAllowed or InSeatNotAllowed; otherwise optional.")]
    public string? FromTripID { get; init; }

    /// <summary>Trip a rider transfers to, referencing <c>trips.txt</c> (<c>to_trip_id</c>). Required for in-seat transfers.</summary>
    [FieldName("to_trip_id", true)]
    [ConditionallyRequired("Required when TransferType is InSeatAllowed or InSeatNotAllowed; otherwise optional.")]
    public string? ToTripID { get; init; }

    /// <summary>Type of connection between the two stops (<c>transfer_type</c>).</summary>
    [FieldName("transfer_type")]
    public required TransferType TransferType { get; init; }

    /// <summary>
    /// Amount of time, in seconds, that must be available to make the transfer (<c>min_transfer_time</c>).
    /// Conditionally Required — meaningful (and expected) only when <see cref="TransferType"/> is
    /// <see cref="TransferType.RequiresMinimumTime"/>.
    /// </summary>
    [FieldName("min_transfer_time")]
    [ConditionallyRequired("Expected when TransferType is RequiresMinimumTime; otherwise ignored/optional.")]
    public int? MinTransferTime { get; init; }
}
