using System.Text;

namespace glTFNet.Generator.Definitions;

/// <summary>
///     A reference to a generic type.
/// </summary>
/// <param name="type">The base type.</param>
/// <param name="genericTypes">The generic type arguments.</param>
public class NativeTypeGenericDefinition(IDefinition type, params IDefinition[] genericTypes) : IDefinition
{
    /// <summary>
    ///     Gets the internal type.
    /// </summary>
    public IDefinition Type { get; } = type;

    /// <summary>
    ///     Gets the generic types.
    /// </summary>
    public IDefinition[] GenericTypes { get; } = genericTypes;

    /// <inheritdoc />
    public string GetName(ContextDefinition context)
    {
        var builder = new StringBuilder();

        var name = Type.GetName(context);
        builder.Append(name);

        // Removing the `{n} in the generic type name
        var index = name.IndexOf('`');
        if (index >= 0) builder.Remove(index, builder.Length - index);

        // Adding all generic types
        builder.Append('<');
        for (var i = 0; i < GenericTypes.Length; i++)
        {
            if (i > 0) builder.Append(", ");
            builder.Append(GenericTypes[i].GetName(context));
        }

        builder.Append('>');
        return builder.ToString();
    }
}