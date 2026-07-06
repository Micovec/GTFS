namespace GTFS;

/// <summary>
/// A single record of <c>translations.txt</c> — a translation of a translatable field of another dataset
/// file into a given language.
/// </summary>
public class Translation
{
    /// <summary>Dataset file containing the field to translate (<c>table_name</c>).</summary>
    [FieldName("table_name", true)]
    public required TranslationTable TableName { get; init; }

    /// <summary>Name of the field to translate in <see cref="TableName"/> (<c>field_name</c>).</summary>
    [FieldName("field_name", true)]
    public required string FieldName { get; init; }

    /// <summary>Language of the translation, as an IETF BCP 47 tag (<c>language</c>).</summary>
    [FieldName("language", true)]
    public required string Language { get; init; }

    /// <summary>Translated value of the field (<c>translation</c>).</summary>
    [FieldName("translation")]
    public required string Value { get; init; }

    /// <summary>
    /// Identifier of the record to translate (<c>record_id</c>). Conditionally Required — used to target a
    /// specific record; forbidden when <see cref="FieldValue"/> is used, and unused for <c>feed_info</c>.
    /// </summary>
    [FieldName("record_id", true)]
    [ConditionallyRequired("Required to target a record unless FieldValue is used; forbidden for feed_info and when FieldValue is set.")]
    public string? RecordID { get; init; }

    /// <summary>
    /// Secondary identifier of the record to translate, for tables with a composite key such as
    /// <c>stop_times</c> (<c>record_sub_id</c>). Conditionally Required together with <see cref="RecordID"/>.
    /// </summary>
    [FieldName("record_sub_id", true)]
    [ConditionallyRequired("Required when RecordID targets a table with a composite key (e.g. stop_times); forbidden otherwise.")]
    public string? RecordSubID { get; init; }

    /// <summary>
    /// Original value of the field to translate, used instead of a record id (<c>field_value</c>).
    /// Conditionally Required — mutually exclusive with <see cref="RecordID"/>/<see cref="RecordSubID"/>.
    /// </summary>
    [FieldName("field_value")]
    [ConditionallyRequired("Used instead of RecordID/RecordSubID; the two approaches are mutually exclusive.")]
    public string? FieldValue { get; init; }
}
