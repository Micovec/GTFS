namespace GTFS;

/// <summary>
/// A single record of <c>networks.txt</c> (GTFS-Fares v2) — a network that groups routes for fare
/// purposes. Routes are assigned to a network here or via <c>routes.network_id</c>, but not both.
/// </summary>
public class Network
{
    /// <summary>Identifies the network (<c>network_id</c>).</summary>
    [FieldName("network_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the network, as displayed to riders (<c>network_name</c>).</summary>
    [FieldName("network_name")]
    public string? Name { get; init; }
}
