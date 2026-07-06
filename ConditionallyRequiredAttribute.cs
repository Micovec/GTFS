namespace GTFS;

/// <summary>
/// Marks a property whose GTFS field is <b>Conditionally Required</b> — it is mandatory only when a
/// certain condition holds (for example another field having a particular value), and optional otherwise.
/// </summary>
/// <remarks>
/// The <c>required</c> C# modifier can only express "always required", so it cannot be used here.
/// The chosen solution is:
/// <list type="bullet">
///   <item>Declare the property as <b>nullable</b> (no <c>required</c>), so the compiler never forces a value.</item>
///   <item>Annotate it with this attribute, describing the rule in <see cref="Condition"/>.</item>
///   <item>Enforce the rule at runtime in a dedicated validation step (see <c>Validate</c> on the owning
///   entity) rather than through the type system.</item>
/// </list>
/// This keeps the model easy to deserialize (any field may be absent in the CSV) while still capturing the
/// specification's conditional requirements in a discoverable, machine-readable way.
/// </remarks>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ConditionallyRequiredAttribute(string condition) : Attribute
{
    /// <summary>Human-readable description of when the field is required.</summary>
    public string Condition { get; } = condition;
}
