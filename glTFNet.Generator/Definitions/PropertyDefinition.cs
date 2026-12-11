using System.Text.Json.Nodes;

namespace glTFNet.Generator.Definitions;

/// <summary>
///     Defines a property of a <see cref="ClassDefinition" />.
/// </summary>
public class PropertyDefinition
{
    /// <summary>
    ///     Gets the property name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the property type.
    /// </summary>
    public required IDefinition Type { get; init; }

    /// <summary>
    ///     Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    ///     Gets if this property is required.
    /// </summary>
    public bool IsRequired { get; init; }

    /// <summary>
    ///     Gets the default value of the property.
    /// </summary>
    public JsonNode? Default { get; init; }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{Type} {Name}";
    }
}