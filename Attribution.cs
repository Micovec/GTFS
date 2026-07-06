namespace GTFS;

/// <summary>
/// A single record of <c>attributions.txt</c> — an attribution for the dataset or for a specific agency,
/// route or trip, identifying an organization that produced, operates or is the authority for the data.
/// </summary>
public class Attribution
{
    /// <summary>Identifies the attribution (<c>attribution_id</c>).</summary>
    [FieldName("attribution_id", true)]
    public string? ID { get; init; }

    /// <summary>Agency the attribution applies to, referencing <c>agency.txt</c> (<c>agency_id</c>).</summary>
    [FieldName("agency_id", true)]
    public string? AgencyID { get; init; }

    /// <summary>Route the attribution applies to, referencing <c>routes.txt</c> (<c>route_id</c>).</summary>
    [FieldName("route_id", true)]
    public string? RouteID { get; init; }

    /// <summary>Trip the attribution applies to, referencing <c>trips.txt</c> (<c>trip_id</c>).</summary>
    [FieldName("trip_id", true)]
    public string? TripID { get; init; }

    /// <summary>Name of the organization the dataset is attributed to (<c>organization_name</c>).</summary>
    [FieldName("organization_name")]
    public required string OrganizationName { get; init; }

    /// <summary>
    /// Whether the organization is a producer of the dataset (<c>is_producer</c>). GTFS encodes this as
    /// 0 (no) or 1 (yes). At least one of producer/operator/authority should be set.
    /// </summary>
    [FieldName("is_producer")]
    public bool? IsProducer { get; init; }

    /// <summary>Whether the organization is an operator of the service (<c>is_operator</c>).</summary>
    [FieldName("is_operator")]
    public bool? IsOperator { get; init; }

    /// <summary>Whether the organization is the authority for the data (<c>is_authority</c>).</summary>
    [FieldName("is_authority")]
    public bool? IsAuthority { get; init; }

    /// <summary>URL of the organization the attribution applies to (<c>attribution_url</c>).</summary>
    [FieldName("attribution_url")]
    public Uri? Url { get; init; }

    /// <summary>Email address of the organization the attribution applies to (<c>attribution_email</c>).</summary>
    [FieldName("attribution_email")]
    public string? Email { get; init; }

    /// <summary>Phone number of the organization the attribution applies to (<c>attribution_phone</c>).</summary>
    [FieldName("attribution_phone")]
    public string? Phone { get; init; }
}
