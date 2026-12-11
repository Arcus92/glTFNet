namespace glTFNet.Generator.JsonSchema;

/// <summary>
///     Defines a list for multiple entries in the <see cref="Schema.Type" /> property.
/// </summary>
/// <param name="Types">The different type names.</param>
public record struct SchemaTypeList(params string[] Types)
{
    /// <summary>
    ///     Returns if this type list has one value and matches the given type.
    /// </summary>
    /// <param name="type">The type name to match.</param>
    /// <returns>Returns true, if the type matches the type list.</returns>
    public bool Is(string type)
    {
        return Types.Length == 1 && Types[0] == type;
    }

    /// <summary>
    /// Checks if the type list matches the given type name.
    /// </summary>
    /// <param name="list">The type list.</param>
    /// <param name="type">The type name.</param>
    /// <returns>Returns true, if the type list matches the type name.</returns>
    public static bool operator ==(SchemaTypeList? list, string? type)
    {
        if (list is null && type is null) return true;
        if (list is null || type is null) return false;

        return list.Value.Is(type);
    }

    /// <summary>
    /// Checks if the type list doesn't match the given type name.
    /// </summary>
    /// <param name="list">The type list.</param>
    /// <param name="type">The type name.</param>
    /// <returns>Returns true, if the type list doesn't match the type name.</returns>
    public static bool operator !=(SchemaTypeList? list, string? type)
    {
        if (list is null && type is null) return false;
        if (list is null || type is null) return true;

        return !list.Value.Is(type);
    }
}