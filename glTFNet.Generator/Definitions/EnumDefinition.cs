namespace glTFNet.Generator.Definitions;

/// <summary>
///     Defines an enum from the JSON schema.
/// </summary>
public class EnumDefinition : ITypeDefinition
{
    /// <summary>
    ///     Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    ///     Gets the enum type. Only string or integer are supported.
    /// </summary>
    public required IDefinition Type { get; init; }

    /// <summary>
    ///     Gets the enum values.
    /// </summary>
    public List<EnumValueDefinition> Values { get; init; } = [];

    /// <summary>
    ///     Gets the enum name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the namespace.
    /// </summary>
    public required string Namespace { get; init; }

    /// <inheritdoc />
    public string GetName(ContextDefinition context)
    {
        if (context.Contains(Namespace))
            return Name;

        return $"{Namespace}.{Name}";
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{Namespace}.{Name}";
    }
}