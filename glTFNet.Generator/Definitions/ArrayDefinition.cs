namespace glTFNet.Generator.Definitions;

/// <summary>
///     Describes an array wrapper for <see cref="IDefinition" />.
/// </summary>
/// <param name="base">The base type.</param>
public class ArrayDefinition(IDefinition @base) : IDefinition
{
    /// <summary>
    ///     Gets the base type of the array.
    /// </summary>
    public IDefinition Base { get; } = @base;

    /// <inheritdoc />
    public string GetName(ContextDefinition context)
    {
        if (context.Contains("System.Collections.Generic"))
            return $"List<{Base.GetName(context)}>";

        return $"System.Collections.Generic.List<{Base.GetName(context)}>";
    }
}