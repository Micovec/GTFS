using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>stop_times.txt</c> — the time a vehicle arrives at and departs from a stop for
/// a given <see cref="Trip"/>.
/// </summary>
public class StopTime
{
    /// <summary>Trip this stop time belongs to, referencing <c>trips.txt</c> (<c>trip_id</c>).</summary>
    [FieldName("trip_id", true)]
    public required string TripID { get; init; }

    /// <summary>
    /// Arrival time at the stop (<c>arrival_time</c>). Measured from "noon minus 12h" of the service day,
    /// so values may exceed 24:00:00 for trips that continue past midnight — hence <see cref="Duration"/>
    /// rather than <c>LocalTime</c>. Conditionally Required — required for the first and last stop of a
    /// trip and for any timepoint; otherwise optional.
    /// </summary>
    [FieldName("arrival_time")]
    [ConditionallyRequired("Required for the first/last stop of a trip and for exact timepoints; otherwise optional.")]
    public Duration? ArrivalTime { get; init; }

    /// <summary>
    /// Departure time from the stop (<c>departure_time</c>). Same encoding as <see cref="ArrivalTime"/>.
    /// Conditionally Required — required for the first and last stop of a trip and for any timepoint.
    /// </summary>
    [FieldName("departure_time")]
    [ConditionallyRequired("Required for the first/last stop of a trip and for exact timepoints; otherwise optional.")]
    public Duration? DepartureTime { get; init; }

    /// <summary>
    /// Stop being served, referencing <c>stops.txt</c> (<c>stop_id</c>). Conditionally Required — required
    /// unless the record instead references a location group or GeoJSON location (flex).
    /// </summary>
    [FieldName("stop_id", true)]
    [ConditionallyRequired("Required unless the record references a location_group_id or location_id (GTFS-Flex).")]
    public string? StopID { get; init; }

    /// <summary>
    /// Identifies the group of stops for flexible (demand-responsive) service, referencing
    /// <c>location_groups.txt</c> (<c>location_group_id</c>). Conditionally Forbidden — mutually exclusive
    /// with <see cref="StopID"/> and <see cref="LocationID"/>.
    /// </summary>
    [FieldName("location_group_id", true)]
    [ConditionallyRequired("Forbidden when StopID or LocationID is defined; part of the GTFS-Flex stop reference.")]
    public string? LocationGroupID { get; init; }

    /// <summary>
    /// Identifies the GeoJSON location (zone) for flexible service, referencing <c>locations.geojson</c>
    /// (<c>location_id</c>). Conditionally Forbidden — mutually exclusive with <see cref="StopID"/> and
    /// <see cref="LocationGroupID"/>.
    /// </summary>
    [FieldName("location_id", true)]
    [ConditionallyRequired("Forbidden when StopID or LocationGroupID is defined; part of the GTFS-Flex stop reference.")]
    public string? LocationID { get; init; }

    /// <summary>Order of the stop within the trip. Must increase along the trip (<c>stop_sequence</c>).</summary>
    [FieldName("stop_sequence")]
    public required int Sequence { get; init; }

    /// <summary>Text on signage identifying the trip's destination to riders at this stop (<c>stop_headsign</c>).</summary>
    [FieldName("stop_headsign")]
    public string? Headsign { get; init; }

    /// <summary>
    /// Start of the on-demand pickup/drop-off window for flexible service (<c>start_pickup_drop_off_window</c>).
    /// Same time encoding as <see cref="ArrivalTime"/>. Conditionally Required for GTFS-Flex records.
    /// </summary>
    [FieldName("start_pickup_drop_off_window")]
    [ConditionallyRequired("Required when LocationGroupID or LocationID is defined; forbidden together with ArrivalTime/DepartureTime.")]
    public Duration? StartPickupDropOffWindow { get; init; }

    /// <summary>
    /// End of the on-demand pickup/drop-off window for flexible service (<c>end_pickup_drop_off_window</c>).
    /// Same time encoding as <see cref="ArrivalTime"/>. Conditionally Required for GTFS-Flex records.
    /// </summary>
    [FieldName("end_pickup_drop_off_window")]
    [ConditionallyRequired("Required when LocationGroupID or LocationID is defined; forbidden together with ArrivalTime/DepartureTime.")]
    public Duration? EndPickupDropOffWindow { get; init; }

    /// <summary>Indicates the pickup method for riders at this stop (<c>pickup_type</c>).</summary>
    [FieldName("pickup_type")]
    public PickupDropOffType? PickupType { get; init; }

    /// <summary>Indicates the drop-off method for riders at this stop (<c>drop_off_type</c>).</summary>
    [FieldName("drop_off_type")]
    public PickupDropOffType? DropOffType { get; init; }

    /// <summary>Whether riders can board anywhere between this stop and the next (<c>continuous_pickup</c>).</summary>
    [FieldName("continuous_pickup")]
    public PickupDropOffType? ContinuousPickup { get; init; }

    /// <summary>Whether riders can alight anywhere between this stop and the next (<c>continuous_drop_off</c>).</summary>
    [FieldName("continuous_drop_off")]
    public PickupDropOffType? ContinuousDropOff { get; init; }

    /// <summary>Distance traveled along the associated shape from the first stop to this stop (<c>shape_dist_traveled</c>).</summary>
    [FieldName("shape_dist_traveled")]
    public double? ShapeDistanceTraveled { get; init; }

    /// <summary>Whether the arrival/departure times are exact timepoints or approximate (<c>timepoint</c>).</summary>
    [FieldName("timepoint")]
    public Timepoint? Timepoint { get; init; }

    /// <summary>Booking rule for on-demand pickup, referencing <c>booking_rules.txt</c> (<c>pickup_booking_rule_id</c>).</summary>
    [FieldName("pickup_booking_rule_id")]
    public string? PickupBookingRuleID { get; init; }

    /// <summary>Booking rule for on-demand drop-off, referencing <c>booking_rules.txt</c> (<c>drop_off_booking_rule_id</c>).</summary>
    [FieldName("drop_off_booking_rule_id")]
    public string? DropOffBookingRuleID { get; init; }
}
