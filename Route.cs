namespace GTFS;

/// <summary>
/// A single record of <c>routes.txt</c> — a group of trips displayed to riders as a single service.
/// </summary>
public class Route
{
    /// <summary>Identifies the route (<c>route_id</c>).</summary>
    [FieldName("route_id", true)]
    public required string ID { get; init; }

    /// <summary>
    /// Agency operating the route, referencing <c>agency.txt</c> (<c>agency_id</c>). Conditionally
    /// Required — required when the feed contains more than one agency.
    /// </summary>
    [FieldName("agency_id")]
    [ConditionallyRequired("Required when agency.txt contains more than one agency; otherwise optional.")]
    public string? AgencyID { get; init; }

    /// <summary>
    /// Short name of the route, e.g. line number (<c>route_short_name</c>). Conditionally Required — at
    /// least one of <see cref="ShortName"/> or <see cref="LongName"/> must be provided.
    /// </summary>
    [FieldName("route_short_name")]
    [ConditionallyRequired("Required when LongName is empty; otherwise optional. At least one of ShortName/LongName must be set.")]
    public string? ShortName { get; init; }

    /// <summary>
    /// Full name of the route (<c>route_long_name</c>). Conditionally Required — at least one of
    /// <see cref="ShortName"/> or <see cref="LongName"/> must be provided.
    /// </summary>
    [FieldName("route_long_name")]
    [ConditionallyRequired("Required when ShortName is empty; otherwise optional. At least one of ShortName/LongName must be set.")]
    public string? LongName { get; init; }

    /// <summary>Description of the route that provides useful, quality information (<c>route_desc</c>).</summary>
    [FieldName("route_desc")]
    public string? Description { get; init; }

    /// <summary>Type of transportation used on the route (<c>route_type</c>).</summary>
    [FieldName("route_type")]
    public required RouteType Type { get; init; }

    /// <summary>URL of a web page about the route (<c>route_url</c>).</summary>
    [FieldName("route_url")]
    public Uri? Url { get; init; }

    /// <summary>Route color designation, as a six-character hex string without a leading "#" (<c>route_color</c>). Defaults to <c>FFFFFF</c>.</summary>
    [FieldName("route_color")]
    public string? Color { get; init; }

    /// <summary>Legible color for text drawn against <see cref="Color"/>, hex without "#" (<c>route_text_color</c>). Defaults to <c>000000</c>.</summary>
    [FieldName("route_text_color")]
    public string? TextColor { get; init; }

    /// <summary>Orders the route relative to others; smaller values are displayed first (<c>route_sort_order</c>).</summary>
    [FieldName("route_sort_order")]
    public int? SortOrder { get; init; }

    /// <summary>Whether riders can board anywhere along the route (continuous pickup) (<c>continuous_pickup</c>).</summary>
    [FieldName("continuous_pickup")]
    public PickupDropOffType? ContinuousPickup { get; init; }

    /// <summary>Whether riders can alight anywhere along the route (continuous drop-off) (<c>continuous_drop_off</c>).</summary>
    [FieldName("continuous_drop_off")]
    public PickupDropOffType? ContinuousDropOff { get; init; }

    /// <summary>
    /// Identifies the fare network the route belongs to (<c>network_id</c>). Conditionally Forbidden —
    /// must not be used when route networks are instead defined in <c>route_networks.txt</c>.
    /// </summary>
    [FieldName("network_id")]
    [ConditionallyRequired("Forbidden when route_networks.txt is present; otherwise optional.")]
    public string? NetworkID { get; init; }

    /// <summary>Whether riders can pay for trips on this route with a contactless EMV (cEMV) card/device (<c>cemv_support</c>).</summary>
    [FieldName("cemv_support")]
    public CemvSupport? CemvSupport { get; init; }
}
