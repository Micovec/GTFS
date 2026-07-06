using NodaTime;

namespace GTFS;

/// <summary>
/// A single record of <c>agency.txt</c> — a transit agency (brand) whose service is described by the dataset.
/// </summary>
public class Agency
{
    /// <summary>
    /// Identifies the agency (<c>agency_id</c>). Conditionally Required — required when the dataset
    /// contains data for more than one agency; otherwise optional, but recommended.
    /// </summary>
    [FieldName("agency_id", true)]
    [ConditionallyRequired("Required when the dataset contains more than one agency; otherwise optional.")]
    public string? ID { get; init; }

    /// <summary>Full name of the transit agency (<c>agency_name</c>).</summary>
    [FieldName("agency_name")]
    public required string Name { get; init; }

    /// <summary>URL of the transit agency (<c>agency_url</c>).</summary>
    [FieldName("agency_url")]
    public required Uri Url { get; init; }

    /// <summary>Timezone where the transit agency is located (<c>agency_timezone</c>).</summary>
    [FieldName("agency_timezone")]
    public required DateTimeZone Timezone { get; init; }

    /// <summary>Primary language used by this transit agency, as an IETF BCP 47 tag (<c>agency_lang</c>).</summary>
    [FieldName("agency_lang")]
    public string? Language { get; init; }

    /// <summary>Voice telephone number for the agency (<c>agency_phone</c>).</summary>
    [FieldName("agency_phone")]
    public string? Phone { get; init; }

    /// <summary>URL of a web page where a rider can purchase tickets or fare passes (<c>agency_fare_url</c>).</summary>
    [FieldName("agency_fare_url")]
    public Uri? FareUrl { get; init; }

    /// <summary>Email address actively monitored by the agency's customer service department (<c>agency_email</c>).</summary>
    [FieldName("agency_email")]
    public string? Email { get; init; }

    /// <summary>
    /// Whether the agency accepts contactless EMV (bank card / cEMV) payments for fares (<c>cemv_support</c>).
    /// </summary>
    [FieldName("cemv_support")]
    public CemvSupport? CemvSupport { get; init; }
}
