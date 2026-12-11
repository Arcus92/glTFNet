namespace glTFNet.Generator.Definitions;

/// <summary>
///     Describes a reference to a generated type.
/// </summary>
/// <param name="name">The type name.</param>
/// <param name="ns">The namespace.</param>
public class ReferenceDefinition(string name, string ns) : IDefinition
{
    /// <summary>
    ///     Gets the type name.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    ///     Gets the namespace.
    /// </summary>
    public string Namespace { get; } = ns;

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
        return $"{Namespace}.{Name}?";
    }
}