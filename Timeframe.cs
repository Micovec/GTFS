using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>timeframes.txt</c> (GTFS-Fares v2) — a named time interval on given service days,
/// used by fare leg rules to apply time-of-day-dependent fares (e.g. peak/off-peak).
/// </summary>
public class Timeframe
{
    /// <summary>Identifies the group of time frames this interval belongs to (<c>timeframe_group_id</c>).</summary>
    [FieldName("timeframe_group_id", true)]
    public required string TimeframeGroupID { get; init; }

    /// <summary>
    /// Start time of the interval, inclusive (<c>start_time</c>). Unlike stop times this is a wall-clock
    /// time within the service day (00:00:00–24:00:00). Conditionally Required — required when
    /// <see cref="EndTime"/> is defined; defaults to 00:00:00 when omitted.
    /// </summary>
    [FieldName("start_time")]
    [ConditionallyRequired("Required when EndTime is defined; otherwise defaults to the start of the service day.")]
    public Duration? StartTime { get; init; }

    /// <summary>
    /// End time of the interval, exclusive (<c>end_time</c>). Conditionally Required — required when
    /// <see cref="StartTime"/> is defined; defaults to the end of the service day when omitted.
    /// </summary>
    [FieldName("end_time")]
    [ConditionallyRequired("Required when StartTime is defined; otherwise defaults to the end of the service day.")]
    public Duration? EndTime { get; init; }

    /// <summary>Service days on which the time frame is active, referencing <c>calendar</c>/<c>calendar_dates</c> (<c>service_id</c>).</summary>
    [FieldName("service_id", true)]
    public required string ServiceID { get; init; }
}
