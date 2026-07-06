namespace GTFS;

/// <summary>
/// A single record of <c>route_networks.txt</c> (GTFS-Fares v2) — assigns a route to a network. Must not
/// be used together with <c>routes.network_id</c> for the same routes.
/// </summary>
public class RouteNetwork
{
    /// <summary>Network the route is assigned to, referencing <c>networks.txt</c> (<c>network_id</c>).</summary>
    [FieldName("network_id", true)]
    public required string NetworkID { get; init; }

    /// <summary>Route assigned to the network, referencing <c>routes.txt</c> (<c>route_id</c>).</summary>
    [FieldName("route_id", true)]
    public required string RouteID { get; init; }
}
