using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>calendar_dates.txt</c> — an exception (added or removed service) for a specific
/// date, either modifying the weekly pattern of a <see cref="Calendar"/> or, when <c>calendar.txt</c> is
/// absent, defining the service outright.
/// </summary>
public class CalendarDate
{
    /// <summary>Identifies the service affected by the exception (<c>service_id</c>).</summary>
    [FieldName("service_id", true)]
    public required string ServiceID { get; init; }

    /// <summary>Date of the exception (<c>date</c>).</summary>
    [FieldName("date", true)]
    public required LocalDate Date { get; init; }

    /// <summary>Whether service is added or removed on <see cref="Date"/> (<c>exception_type</c>).</summary>
    [FieldName("exception_type")]
    public required ServiceExceptionType ExceptionType { get; init; }
}
