using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>calendar.txt</c> — a service that operates on a weekly schedule over a date
/// range. Individual exceptions to this pattern are expressed in <c>calendar_dates.txt</c>
/// (<see cref="CalendarDate"/>).
/// </summary>
/// <remarks>
/// <c>calendar.txt</c> is itself Conditionally Required at the dataset level: it may be omitted entirely,
/// in which case every service must be defined exclusively through <c>calendar_dates.txt</c>.
/// </remarks>
public class Calendar
{
    /// <summary>Identifies the set of dates when service is available (<c>service_id</c>).</summary>
    [FieldName("service_id", true)]
    public required string ServiceID { get; init; }

    /// <summary>Whether the service operates on Mondays within the date range (<c>monday</c>).</summary>
    [FieldName("monday")]
    public required bool Monday { get; init; }

    /// <summary>Whether the service operates on Tuesdays within the date range (<c>tuesday</c>).</summary>
    [FieldName("tuesday")]
    public required bool Tuesday { get; init; }

    /// <summary>Whether the service operates on Wednesdays within the date range (<c>wednesday</c>).</summary>
    [FieldName("wednesday")]
    public required bool Wednesday { get; init; }

    /// <summary>Whether the service operates on Thursdays within the date range (<c>thursday</c>).</summary>
    [FieldName("thursday")]
    public required bool Thursday { get; init; }

    /// <summary>Whether the service operates on Fridays within the date range (<c>friday</c>).</summary>
    [FieldName("friday")]
    public required bool Friday { get; init; }

    /// <summary>Whether the service operates on Saturdays within the date range (<c>saturday</c>).</summary>
    [FieldName("saturday")]
    public required bool Saturday { get; init; }

    /// <summary>Whether the service operates on Sundays within the date range (<c>sunday</c>).</summary>
    [FieldName("sunday")]
    public required bool Sunday { get; init; }

    /// <summary>Start date of the service interval, inclusive (<c>start_date</c>).</summary>
    [FieldName("start_date")]
    public required LocalDate StartDate { get; init; }

    /// <summary>End date of the service interval, inclusive (<c>end_date</c>).</summary>
    [FieldName("end_date")]
    public required LocalDate EndDate { get; init; }
}
