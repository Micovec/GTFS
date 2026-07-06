using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>frequencies.txt</c> — headway-based service for a <see cref="Trip"/> over a time
/// period, used instead of listing each individual departure in <c>stop_times.txt</c>.
/// </summary>
public class Frequency
{
    /// <summary>Trip to which the specified frequency applies, referencing <c>trips.txt</c> (<c>trip_id</c>).</summary>
    [FieldName("trip_id", true)]
    public required string TripID { get; init; }

    /// <summary>
    /// Time at which the first vehicle departs from the first stop of the trip (<c>start_time</c>).
    /// Encoded as elapsed time from noon minus 12h, so it may exceed 24:00:00.
    /// </summary>
    [FieldName("start_time")]
    public required Duration StartTime { get; init; }

    /// <summary>
    /// Time at which service changes to a different headway (or ceases) at the first stop (<c>end_time</c>).
    /// Same encoding as <see cref="StartTime"/>.
    /// </summary>
    [FieldName("end_time")]
    public required Duration EndTime { get; init; }

    /// <summary>Time between departures from the same stop for the trip, in seconds (<c>headway_secs</c>).</summary>
    [FieldName("headway_secs")]
    public required int HeadwaySeconds { get; init; }

    /// <summary>Whether the service is frequency-based or schedule-based with a fixed headway (<c>exact_times</c>).</summary>
    [FieldName("exact_times")]
    public FrequencyExactTimes? ExactTimes { get; init; }
}
