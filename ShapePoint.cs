namespace GTFS;

/// <summary>
/// A single record of <c>shapes.txt</c> — one point along the physical path a vehicle takes. Points that
/// share a <see cref="ShapeID"/> form an ordered polyline describing a trip's route on a map.
/// </summary>
public class ShapePoint
{
    /// <summary>Identifies the shape this point belongs to (<c>shape_id</c>).</summary>
    [FieldName("shape_id", true)]
    public required string ShapeID { get; init; }

    /// <summary>Latitude of the shape point (<c>shape_pt_lat</c>).</summary>
    [FieldName("shape_pt_lat")]
    public required double Latitude { get; init; }

    /// <summary>Longitude of the shape point (<c>shape_pt_lon</c>).</summary>
    [FieldName("shape_pt_lon")]
    public required double Longitude { get; init; }

    /// <summary>Order of the point along the shape. Values must increase along the path (<c>shape_pt_sequence</c>).</summary>
    [FieldName("shape_pt_sequence")]
    public required int Sequence { get; init; }

    /// <summary>Distance traveled along the shape from the first point to this point (<c>shape_dist_traveled</c>).</summary>
    [FieldName("shape_dist_traveled")]
    public double? DistanceTraveled { get; init; }
}
