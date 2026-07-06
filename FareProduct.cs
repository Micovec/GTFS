namespace GTFS;

/// <summary>
/// A single record of <c>fare_products.txt</c> (GTFS-Fares v2) — a fare product that can be purchased by
/// riders, optionally tied to a specific fare media.
/// </summary>
public class FareProduct
{
    /// <summary>Identifies the fare product (<c>fare_product_id</c>). Combined with <see cref="RiderCategoryID"/> and <see cref="FareMediaID"/> forms the key.</summary>
    [FieldName("fare_product_id", true)]
    public required string ID { get; init; }

    /// <summary>Name of the fare product, as displayed to riders (<c>fare_product_name</c>).</summary>
    [FieldName("fare_product_name")]
    public string? Name { get; init; }

    /// <summary>Rider category eligible for the fare product, referencing <c>rider_categories.txt</c> (<c>rider_category_id</c>).</summary>
    [FieldName("rider_category_id", true)]
    public string? RiderCategoryID { get; init; }

    /// <summary>Fare media the product can be used with, referencing <c>fare_media.txt</c> (<c>fare_media_id</c>).</summary>
    [FieldName("fare_media_id", true)]
    public string? FareMediaID { get; init; }

    /// <summary>Cost of the fare product, in the unit of <see cref="Currency"/> (<c>amount</c>).</summary>
    [FieldName("amount")]
    public required decimal Amount { get; init; }

    /// <summary>ISO 4217 alphabetic currency code of <see cref="Amount"/> (<c>currency</c>).</summary>
    [FieldName("currency")]
    public required string Currency { get; init; }
}
