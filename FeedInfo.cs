using NodaTime;

namespace GTFS;

/// <summary>
/// The single record of <c>feed_info.txt</c> — metadata about the dataset itself, such as its publisher
/// and the date range it covers.
/// </summary>
public class FeedInfo
{
    /// <summary>Full name of the organization that publishes the dataset (<c>feed_publisher_name</c>).</summary>
    [FieldName("feed_publisher_name")]
    public required string PublisherName { get; init; }

    /// <summary>URL of the dataset publisher's web page (<c>feed_publisher_url</c>).</summary>
    [FieldName("feed_publisher_url")]
    public required Uri PublisherUrl { get; init; }

    /// <summary>Default language used for the text in this dataset, as a IETF BCP 47 tag (<c>feed_lang</c>).</summary>
    [FieldName("feed_lang")]
    public required string Language { get; init; }

    /// <summary>Language used when the data consumer does not know the rider's language (<c>default_lang</c>).</summary>
    [FieldName("default_lang")]
    public string? DefaultLanguage { get; init; }

    /// <summary>
    /// First date the dataset provides complete and reliable schedule information for (<c>feed_start_date</c>).
    /// Recommended together with <see cref="EndDate"/>.
    /// </summary>
    [FieldName("feed_start_date")]
    public LocalDate? StartDate { get; init; }

    /// <summary>Last date the dataset provides complete and reliable schedule information for (<c>feed_end_date</c>).</summary>
    [FieldName("feed_end_date")]
    public LocalDate? EndDate { get; init; }

    /// <summary>Current version identifier of the dataset (<c>feed_version</c>).</summary>
    [FieldName("feed_version")]
    public string? Version { get; init; }

    /// <summary>Email address for communication regarding the dataset (<c>feed_contact_email</c>).</summary>
    [FieldName("feed_contact_email")]
    public string? ContactEmail { get; init; }

    /// <summary>URL for information, a web form or support desk regarding the dataset (<c>feed_contact_url</c>).</summary>
    [FieldName("feed_contact_url")]
    public Uri? ContactUrl { get; init; }
}
