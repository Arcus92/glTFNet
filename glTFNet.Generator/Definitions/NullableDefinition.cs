namespace glTFNet.Generator.Definitions;

/// <summary>
///     Describes a nullable wrapper for <see cref="IDefinition" />.
/// </summary>
/// <param name="base">The base type.</param>
public class NullableDefinition(IDefinition @base) : IDefinition
{
    /// <summary>
    ///     Gets the base type of the nullable.
    /// </summary>
    public IDefinition Base { get; } = @base;

    /// <inheritdoc />
    public string GetName(ContextDefinition context)
    {
        return $"{Base.GetName(context)}?";
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{Base}?";
    }
}