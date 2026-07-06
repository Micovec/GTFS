namespace GTFS;

/// <summary>
/// A single record of <c>trips.txt</c> — a sequence of two or more stops that occurs during a specific
/// time period. Trips belong to a <see cref="Route"/> and follow a service (<see cref="Calendar"/>).
/// </summary>
public class Trip
{
    /// <summary>Route the trip belongs to, referencing <c>routes.txt</c> (<c>route_id</c>).</summary>
    [FieldName("route_id", true)]
    public required string RouteID { get; init; }

    /// <summary>
    /// Service on which the trip operates, referencing <c>calendar.txt</c>/<c>calendar_dates.txt</c>
    /// (<c>service_id</c>).
    /// </summary>
    [FieldName("service_id", true)]
    public required string ServiceID { get; init; }

    /// <summary>Identifies the trip (<c>trip_id</c>).</summary>
    [FieldName("trip_id", true)]
    public required string ID { get; init; }

    /// <summary>Text that appears on signage identifying the trip's destination to riders (<c>trip_headsign</c>).</summary>
    [FieldName("trip_headsign")]
    public string? Headsign { get; init; }

    /// <summary>Public-facing text used to identify the trip to riders, e.g. train numbers (<c>trip_short_name</c>).</summary>
    [FieldName("trip_short_name")]
    public string? ShortName { get; init; }

    /// <summary>Direction of travel for the trip (<c>direction_id</c>). Meaning is agency-defined.</summary>
    [FieldName("direction_id")]
    public DirectionId? DirectionID { get; init; }

    /// <summary>Identifies the block the trip belongs to — a set of trips run on the same vehicle (<c>block_id</c>).</summary>
    [FieldName("block_id")]
    public string? BlockID { get; init; }

    /// <summary>
    /// Geospatial shape describing the trip's path, referencing <c>shapes.txt</c> (<c>shape_id</c>).
    /// Conditionally Required — required when the trip has continuous pickup or drop-off behavior.
    /// </summary>
    [FieldName("shape_id")]
    [ConditionallyRequired("Required when the trip (or its route) defines continuous pickup/drop-off; otherwise optional.")]
    public string? ShapeID { get; init; }

    /// <summary>Indicates wheelchair accessibility for the trip (<c>wheelchair_accessible</c>).</summary>
    [FieldName("wheelchair_accessible")]
    public WheelchairAccessibility? WheelchairAccessible { get; init; }

    /// <summary>Indicates whether bikes are allowed on the trip (<c>bikes_allowed</c>).</summary>
    [FieldName("bikes_allowed")]
    public BikesAllowed? BikesAllowed { get; init; }

    /// <summary>Indicates whether cars are allowed on the trip, e.g. on a car ferry (<c>cars_allowed</c>).</summary>
    [FieldName("cars_allowed")]
    public CarsAllowed? CarsAllowed { get; init; }

    /// <summary>Multiplier applied to travel-time estimates calculated for on-demand (flexible) trips (<c>safe_duration_factor</c>).</summary>
    [FieldName("safe_duration_factor")]
    public double? SafeDurationFactor { get; init; }

    /// <summary>Fixed offset in seconds added to travel-time estimates calculated for on-demand (flexible) trips (<c>safe_duration_offset</c>).</summary>
    [FieldName("safe_duration_offset")]
    public double? SafeDurationOffset { get; init; }
}
