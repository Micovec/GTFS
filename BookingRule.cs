using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>booking_rules.txt</c> (GTFS-Flex) — the rules for booking flexible, on-demand
/// service, referenced from <c>stop_times</c> pickup/drop-off booking rule ids.
/// </summary>
public class BookingRule
{
    /// <summary>Identifies the booking rule (<c>booking_rule_id</c>).</summary>
    [FieldName("booking_rule_id", true)]
    public required string ID { get; init; }

    /// <summary>How far in advance booking is required (<c>booking_type</c>).</summary>
    [FieldName("booking_type")]
    public required BookingType BookingType { get; init; }

    /// <summary>
    /// Minimum number of minutes before travel to make the booking request (<c>prior_notice_duration_min</c>).
    /// Conditionally Required — required for same-day booking; forbidden otherwise.
    /// </summary>
    [FieldName("prior_notice_duration_min")]
    [ConditionallyRequired("Required when BookingType is SameDay; forbidden otherwise.")]
    public int? PriorNoticeDurationMin { get; init; }

    /// <summary>
    /// Maximum number of minutes before travel a booking request is accepted (<c>prior_notice_duration_max</c>).
    /// Conditionally Forbidden — only allowed for same-day booking.
    /// </summary>
    [FieldName("prior_notice_duration_max")]
    [ConditionallyRequired("Allowed only when BookingType is SameDay; forbidden otherwise.")]
    public int? PriorNoticeDurationMax { get; init; }

    /// <summary>
    /// Last day before travel by which booking must be made (<c>prior_notice_last_day</c>). Conditionally
    /// Required — required for prior-days booking; forbidden otherwise.
    /// </summary>
    [FieldName("prior_notice_last_day")]
    [ConditionallyRequired("Required when BookingType is PriorDays; forbidden otherwise.")]
    public int? PriorNoticeLastDay { get; init; }

    /// <summary>
    /// Latest time on <see cref="PriorNoticeLastDay"/> by which booking must be made (<c>prior_notice_last_time</c>).
    /// Conditionally Required — required when <see cref="PriorNoticeLastDay"/> is defined.
    /// </summary>
    [FieldName("prior_notice_last_time")]
    [ConditionallyRequired("Required when PriorNoticeLastDay is defined; forbidden otherwise.")]
    public Duration? PriorNoticeLastTime { get; init; }

    /// <summary>Earliest day before travel from which booking is accepted (<c>prior_notice_start_day</c>).</summary>
    [FieldName("prior_notice_start_day")]
    [ConditionallyRequired("Forbidden when BookingType is SameDay with a prior_notice_duration_max; otherwise optional for PriorDays.")]
    public int? PriorNoticeStartDay { get; init; }

    /// <summary>
    /// Earliest time on <see cref="PriorNoticeStartDay"/> from which booking is accepted (<c>prior_notice_start_time</c>).
    /// Conditionally Required — required when <see cref="PriorNoticeStartDay"/> is defined.
    /// </summary>
    [FieldName("prior_notice_start_time")]
    [ConditionallyRequired("Required when PriorNoticeStartDay is defined; forbidden otherwise.")]
    public Duration? PriorNoticeStartTime { get; init; }

    /// <summary>
    /// Service days defining the calendar on which prior-notice days are counted, referencing
    /// <c>calendar</c>/<c>calendar_dates</c> (<c>prior_notice_service_id</c>). Conditionally Forbidden —
    /// only allowed for prior-days booking.
    /// </summary>
    [FieldName("prior_notice_service_id", true)]
    [ConditionallyRequired("Allowed only when BookingType is PriorDays; forbidden otherwise.")]
    public string? PriorNoticeServiceID { get; init; }

    /// <summary>Message to riders describing how to book the service (<c>message</c>).</summary>
    [FieldName("message")]
    public string? Message { get; init; }

    /// <summary>Message to riders shown for pickup booking (<c>pickup_message</c>).</summary>
    [FieldName("pickup_message")]
    public string? PickupMessage { get; init; }

    /// <summary>Message to riders shown for drop-off booking (<c>drop_off_message</c>).</summary>
    [FieldName("drop_off_message")]
    public string? DropOffMessage { get; init; }

    /// <summary>Phone number to call to make the booking (<c>phone_number</c>).</summary>
    [FieldName("phone_number")]
    public string? PhoneNumber { get; init; }

    /// <summary>URL providing information about the booking rule (<c>info_url</c>).</summary>
    [FieldName("info_url")]
    public Uri? InfoUrl { get; init; }

    /// <summary>URL of a web page where the service can be booked (<c>booking_url</c>).</summary>
    [FieldName("booking_url")]
    public Uri? BookingUrl { get; init; }
}
