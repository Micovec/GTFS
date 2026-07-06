namespace GTFS;

/// <summary>
/// A single record of <c>stops.txt</c> — a location where vehicles pick up or drop off riders.
/// Depending on <see cref="LocationType"/> the same entity also models stations, entrances/exits,
/// generic pathway nodes and boarding areas.
/// </summary>
public class Stop
{
    /// <summary>Identifies the location (<c>stop_id</c>).</summary>
    [FieldName("stop_id", true)]
    public required string ID { get; init; }

    /// <summary>Short text or number that uniquely identifies the location for riders (<c>stop_code</c>).</summary>
    [FieldName("stop_code")]
    public string? Code { get; init; }

    /// <summary>
    /// Name of the location (<c>stop_name</c>). Conditionally Required — required for stops, stations and
    /// entrances/exits; optional for generic nodes and boarding areas.
    /// </summary>
    [FieldName("stop_name")]
    [ConditionallyRequired("Required when LocationType is StopOrPlatform, Station or EntranceOrExit; optional otherwise.")]
    public string? Name { get; init; }

    /// <summary>Readable version of <see cref="Name"/> for text-to-speech, spelling out abbreviations (<c>tts_stop_name</c>).</summary>
    [FieldName("tts_stop_name")]
    public string? TextToSpeechName { get; init; }

    /// <summary>Description of the location that provides useful, quality information (<c>stop_desc</c>).</summary>
    [FieldName("stop_desc")]
    public string? Description { get; init; }

    /// <summary>
    /// Latitude of the location (<c>stop_lat</c>). Conditionally Required — required for stops, stations
    /// and entrances/exits; optional otherwise.
    /// </summary>
    [FieldName("stop_lat")]
    [ConditionallyRequired("Required when LocationType is StopOrPlatform, Station or EntranceOrExit; optional otherwise.")]
    public double? Latitude { get; init; }

    /// <summary>
    /// Longitude of the location (<c>stop_lon</c>). Conditionally Required — required for stops, stations
    /// and entrances/exits; optional otherwise.
    /// </summary>
    [FieldName("stop_lon")]
    [ConditionallyRequired("Required when LocationType is StopOrPlatform, Station or EntranceOrExit; optional otherwise.")]
    public double? Longitude { get; init; }

    /// <summary>Identifies the fare zone for a stop, used in <c>fare_rules.txt</c> (<c>zone_id</c>).</summary>
    [FieldName("zone_id")]
    public string? ZoneID { get; init; }

    /// <summary>URL of a web page about the location (<c>stop_url</c>).</summary>
    [FieldName("stop_url")]
    public Uri? Url { get; init; }

    /// <summary>Type of the location (<c>location_type</c>). Defaults to <see cref="LocationType.StopOrPlatform"/> when empty.</summary>
    [FieldName("location_type")]
    public LocationType? LocationType { get; init; }

    /// <summary>
    /// Identifies the parent station this location belongs to (<c>parent_station</c>). Conditionally
    /// Required — forbidden for stations, required for entrances/exits, generic nodes and boarding areas.
    /// </summary>
    [FieldName("parent_station")]
    [ConditionallyRequired("Required for EntranceOrExit, GenericNode and BoardingArea; forbidden for Station; optional for StopOrPlatform.")]
    public string? ParentStation { get; init; }

    /// <summary>Timezone of the location (<c>stop_timezone</c>).</summary>
    [FieldName("stop_timezone")]
    public NodaTime.DateTimeZone? Timezone { get; init; }

    /// <summary>Indicates whether wheelchair boardings are possible from the location (<c>wheelchair_boarding</c>).</summary>
    [FieldName("wheelchair_boarding")]
    public WheelchairAccessibility? WheelchairBoarding { get; init; }

    /// <summary>
    /// Indicates how a stop/platform within a station may be accessed (<c>stop_access</c>). Conditionally
    /// Forbidden — only allowed for a <see cref="LocationType.StopOrPlatform"/> that has a
    /// <see cref="ParentStation"/>; forbidden for all other location types and when no parent station is set.
    /// </summary>
    [FieldName("stop_access")]
    [ConditionallyRequired("Allowed only for StopOrPlatform with a ParentStation; forbidden otherwise.")]
    public StopAccess? Access { get; init; }

    /// <summary>Level of the location, referencing <c>levels.txt</c> (<c>level_id</c>).</summary>
    [FieldName("level_id")]
    public string? LevelID { get; init; }

    /// <summary>Platform identifier for a platform stop, without the word "platform" (<c>platform_code</c>).</summary>
    [FieldName("platform_code")]
    public string? PlatformCode { get; init; }
}
