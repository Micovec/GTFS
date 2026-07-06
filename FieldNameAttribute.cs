namespace GTFS;

/// <summary>
/// Maps a property to the column name it is serialized to/from in the GTFS CSV (*.txt) files.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class FieldNameAttribute(string name, bool isIdentificator = false) : Attribute
{
    /// <summary>The exact GTFS column name (e.g. <c>agency_id</c>) this property maps to.</summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Whether this field is (part of) the record's identifier. Identifier fields are used to
    /// reference the record from other files (e.g. <c>agency_id</c> referenced by <c>routes.txt</c>).
    /// </summary>
    public bool IsIdentificator { get; private set; } = isIdentificator;
}
