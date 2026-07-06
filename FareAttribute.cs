namespace GTFS;

/// <summary>
/// A single record of <c>fare_attributes.txt</c> (GTFS-Fares v1) — the cost and rules of a fare class.
/// </summary>
public class FareAttribute
{
    /// <summary>Identifies the fare class (<c>fare_id</c>).</summary>
    [FieldName("fare_id", true)]
    public required string ID { get; init; }

    /// <summary>Fare price, in the unit of <see cref="CurrencyType"/> (<c>price</c>).</summary>
    [FieldName("price")]
    public required decimal Price { get; init; }

    /// <summary>ISO 4217 alphabetic currency code of <see cref="Price"/> (<c>currency_type</c>).</summary>
    [FieldName("currency_type")]
    public required string CurrencyType { get; init; }

    /// <summary>Indicates when the fare must be paid (<c>payment_method</c>).</summary>
    [FieldName("payment_method")]
    public required PaymentMethod PaymentMethod { get; init; }

    /// <summary>
    /// Number of transfers permitted on this fare (<c>transfers</c>). A required field whose value may be
    /// empty; <c>null</c> here represents that empty value, meaning unlimited transfers are permitted.
    /// </summary>
    [FieldName("transfers")]
    public TransfersAllowed? Transfers { get; init; }

    /// <summary>
    /// Agency for which the fare applies, referencing <c>agency.txt</c> (<c>agency_id</c>). Conditionally
    /// Required — required when the dataset contains more than one agency.
    /// </summary>
    [FieldName("agency_id")]
    [ConditionallyRequired("Required when the dataset contains more than one agency; otherwise optional.")]
    public string? AgencyID { get; init; }

    /// <summary>Length of time in seconds before a transfer expires (<c>transfer_duration</c>).</summary>
    [FieldName("transfer_duration")]
    public int? TransferDuration { get; init; }
}
