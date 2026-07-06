namespace GTFS;

/// <summary>Type of a location in <c>stops.txt</c> (<c>location_type</c>).</summary>
public enum LocationType
{
    /// <summary>Stop or platform where riders board or alight. The default when the field is empty.</summary>
    StopOrPlatform = 0,

    /// <summary>Physical structure or area that contains one or more platforms.</summary>
    Station = 1,

    /// <summary>Location where riders can enter or exit a station.</summary>
    EntranceOrExit = 2,

    /// <summary>Location within a station, not matching any other type, used to link pathways.</summary>
    GenericNode = 3,

    /// <summary>Specific location on a platform where riders board and/or alight a vehicle.</summary>
    BoardingArea = 4,
}

/// <summary>How a stop/platform inside a station may be accessed by riders (<c>stops.stop_access</c>).</summary>
public enum StopAccess
{
    /// <summary>
    /// The stop/platform cannot be accessed directly from the street; it must be reached via a station
    /// entrance (if defined) or via pathways.
    /// </summary>
    ViaEntranceOrPathway = 0,

    /// <summary>
    /// Applications should generate directions directly to the stop, independent of the parent station's
    /// entrances or pathways.
    /// </summary>
    Direct = 1,
}

/// <summary>Type of transportation used on a route in <c>routes.txt</c> (<c>route_type</c>).</summary>
public enum RouteType
{
    /// <summary>Tram, streetcar or light rail.</summary>
    Tram = 0,

    /// <summary>Subway or metro.</summary>
    Subway = 1,

    /// <summary>Long- or short-distance rail.</summary>
    Rail = 2,

    /// <summary>Bus.</summary>
    Bus = 3,

    /// <summary>Ferry.</summary>
    Ferry = 4,

    /// <summary>Cable tram (street-level with a cable, e.g. San Francisco).</summary>
    CableTram = 5,

    /// <summary>Aerial lift, suspended cable car (gondola, aerial tramway).</summary>
    AerialLift = 6,

    /// <summary>Funicular.</summary>
    Funicular = 7,

    /// <summary>Trolleybus.</summary>
    Trolleybus = 11,

    /// <summary>Monorail.</summary>
    Monorail = 12,
}

/// <summary>Indicates whether a rider can board/alight, and how, at a stop time.</summary>
public enum PickupDropOffType
{
    /// <summary>Regularly scheduled pickup/drop-off. The default when empty.</summary>
    Regular = 0,

    /// <summary>No pickup/drop-off available.</summary>
    None = 1,

    /// <summary>Must phone the agency to arrange pickup/drop-off.</summary>
    PhoneAgency = 2,

    /// <summary>Must coordinate with the driver to arrange pickup/drop-off.</summary>
    CoordinateWithDriver = 3,
}

/// <summary>Whether a stop time is a fixed ("exact") timepoint (<c>stop_times.timepoint</c>).</summary>
public enum Timepoint
{
    /// <summary>Times are considered approximate.</summary>
    Approximate = 0,

    /// <summary>Times are considered exact. The default when empty.</summary>
    Exact = 1,
}

/// <summary>Direction of travel for a trip (<c>trips.direction_id</c>). Meaning is agency-defined.</summary>
public enum DirectionId
{
    /// <summary>Travel in one direction (e.g. outbound).</summary>
    Outbound = 0,

    /// <summary>Travel in the opposite direction (e.g. inbound).</summary>
    Inbound = 1,
}

/// <summary>Whether bikes are allowed (<c>trips.bikes_allowed</c>).</summary>
public enum BikesAllowed
{
    /// <summary>No bike information for the trip.</summary>
    NoInformation = 0,

    /// <summary>The vehicle can accommodate at least one bicycle.</summary>
    Allowed = 1,

    /// <summary>No bicycles are allowed on this trip.</summary>
    NotAllowed = 2,
}

/// <summary>Whether cars are allowed on a trip, e.g. on a car ferry (<c>trips.cars_allowed</c>).</summary>
public enum CarsAllowed
{
    /// <summary>No car information for the trip.</summary>
    NoInformation = 0,

    /// <summary>The vehicle used on this trip can accommodate at least one car.</summary>
    Allowed = 1,

    /// <summary>No cars are allowed on this trip.</summary>
    NotAllowed = 2,
}

/// <summary>Wheelchair accessibility, shared by stops, trips and other entities.</summary>
public enum WheelchairAccessibility
{
    /// <summary>No accessibility information.</summary>
    NoInformation = 0,

    /// <summary>Accessible for wheelchairs (at least in some cases).</summary>
    Accessible = 1,

    /// <summary>Not accessible for wheelchairs.</summary>
    NotAccessible = 2,
}

/// <summary>Type of service exception in <c>calendar_dates.txt</c> (<c>exception_type</c>).</summary>
public enum ServiceExceptionType
{
    /// <summary>Service has been added for the specified date.</summary>
    Added = 1,

    /// <summary>Service has been removed for the specified date.</summary>
    Removed = 2,
}

/// <summary>Type of connection between two stops in <c>transfers.txt</c> (<c>transfer_type</c>).</summary>
public enum TransferType
{
    /// <summary>Recommended transfer point between routes. The default when empty.</summary>
    Recommended = 0,

    /// <summary>Timed transfer: the departing vehicle waits for the arriving one.</summary>
    Timed = 1,

    /// <summary>Transfer requires a minimum amount of time (<c>min_transfer_time</c>).</summary>
    RequiresMinimumTime = 2,

    /// <summary>Transfer is not possible between the routes at this location.</summary>
    NotPossible = 3,

    /// <summary>In-seat transfer: riders stay on the vehicle between two trips of the same block.</summary>
    InSeatAllowed = 4,

    /// <summary>In-seat transfer not allowed: riders must alight and re-board between two trips of the same block.</summary>
    InSeatNotAllowed = 5,
}

/// <summary>Whether contactless EMV (bank card / cEMV) fare payment is supported (<c>agency.cemv_support</c>, <c>routes.cemv_support</c>).</summary>
public enum CemvSupport
{
    /// <summary>No information about contactless EMV payment support.</summary>
    NoInformation = 0,

    /// <summary>Contactless EMV payment is supported.</summary>
    Supported = 1,

    /// <summary>Contactless EMV payment is not supported.</summary>
    NotSupported = 2,
}

/// <summary>Whether an <c>exact_times</c> frequency defines exact or headway-based service.</summary>
public enum FrequencyExactTimes
{
    /// <summary>Frequency-based (headway) trips. The default when empty.</summary>
    FrequencyBased = 0,

    /// <summary>Schedule-based trips with the exact same headway throughout the period.</summary>
    ScheduleBased = 1,
}

/// <summary>When a fare must be paid (<c>fare_attributes.payment_method</c>).</summary>
public enum PaymentMethod
{
    /// <summary>Fare is paid on board.</summary>
    OnBoard = 0,

    /// <summary>Fare must be paid before boarding.</summary>
    BeforeBoarding = 1,
}

/// <summary>
/// Number of transfers permitted on a fare (<c>fare_attributes.transfers</c>). A <c>null</c> value
/// (empty field) means an unlimited number of transfers is permitted.
/// </summary>
public enum TransfersAllowed
{
    /// <summary>No transfers permitted on this fare.</summary>
    None = 0,

    /// <summary>Riders may transfer once.</summary>
    Once = 1,

    /// <summary>Riders may transfer twice.</summary>
    Twice = 2,
}

/// <summary>Type of fare media used to hold and/or validate a fare (<c>fare_media.fare_media_type</c>).</summary>
public enum FareMediaType
{
    /// <summary>No fare media involved (e.g. cash payment to a driver, with no physical ticket issued).</summary>
    None = 0,

    /// <summary>Physical paper ticket.</summary>
    PhysicalPaperTicket = 1,

    /// <summary>Physical transit card with stored value or passes.</summary>
    PhysicalTransitCard = 2,

    /// <summary>Contactless EMV (cEMV) bank card used as fare media.</summary>
    ContactlessEmv = 3,

    /// <summary>Mobile app holding virtual tickets/passes.</summary>
    MobileApp = 4,
}

/// <summary>How the transfer duration limit is measured (<c>fare_transfer_rules.duration_limit_type</c>).</summary>
public enum DurationLimitType
{
    /// <summary>Between the departure of the current leg and the arrival of the next.</summary>
    DepartureToArrival = 0,

    /// <summary>Between the departure of the current leg and the departure of the next.</summary>
    DepartureToDeparture = 1,

    /// <summary>Between the arrival of the current leg and the departure of the next.</summary>
    ArrivalToDeparture = 2,

    /// <summary>Between the arrival of the current leg and the arrival of the next.</summary>
    ArrivalToArrival = 3,
}

/// <summary>How the cost of a transfer between legs is calculated (<c>fare_transfer_rules.fare_transfer_type</c>).</summary>
public enum FareTransferType
{
    /// <summary>From-leg fare plus the transfer fare.</summary>
    FromLegPlusTransfer = 0,

    /// <summary>From-leg fare plus the transfer fare plus the to-leg fare.</summary>
    FromLegPlusTransferPlusToLeg = 1,

    /// <summary>Only the transfer fare is charged.</summary>
    TransferOnly = 2,
}

/// <summary>Type of pathway between two locations (<c>pathways.pathway_mode</c>).</summary>
public enum PathwayMode
{
    /// <summary>Walkway.</summary>
    Walkway = 1,

    /// <summary>Stairs.</summary>
    Stairs = 2,

    /// <summary>Moving sidewalk / travelator.</summary>
    MovingSidewalk = 3,

    /// <summary>Escalator.</summary>
    Escalator = 4,

    /// <summary>Elevator.</summary>
    Elevator = 5,

    /// <summary>Fare gate (paid area boundary requiring payment/validation to cross).</summary>
    FareGate = 6,

    /// <summary>Exit gate (paid area boundary that can only be exited through).</summary>
    ExitGate = 7,
}

/// <summary>How far in advance flexible service must be booked (<c>booking_rules.booking_type</c>).</summary>
public enum BookingType
{
    /// <summary>Real-time booking.</summary>
    RealTime = 0,

    /// <summary>Up to same-day booking, with an advance notice.</summary>
    SameDay = 1,

    /// <summary>Up to a prior day(s) booking.</summary>
    PriorDays = 2,
}

/// <summary>Dataset file a translation record applies to (<c>translations.table_name</c>).</summary>
public enum TranslationTable
{
    /// <summary><c>agency.txt</c></summary>
    Agency,

    /// <summary><c>stops.txt</c></summary>
    Stops,

    /// <summary><c>routes.txt</c></summary>
    Routes,

    /// <summary><c>trips.txt</c></summary>
    Trips,

    /// <summary><c>stop_times.txt</c></summary>
    StopTimes,

    /// <summary><c>pathways.txt</c></summary>
    Pathways,

    /// <summary><c>levels.txt</c></summary>
    Levels,

    /// <summary><c>feed_info.txt</c></summary>
    FeedInfo,

    /// <summary><c>attributions.txt</c></summary>
    Attributions,
}
