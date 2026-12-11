namespace glTFNet.Generator.Definitions;

/// <summary>
///     Defines a class from a JSON schema.
/// </summary>
public class ClassDefinition : ITypeDefinition
{
    /// <summary>
    ///     Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    ///     Gets the parent class.
    /// </summary>
    public IDefinition? ParentClassType { get; init; }

    /// <summary>
    ///     Gets the properties in this class.
    /// </summary>
    public List<PropertyDefinition> Properties { get; init; } = [];

    /// <summary>
    ///     Gets the class type name.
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