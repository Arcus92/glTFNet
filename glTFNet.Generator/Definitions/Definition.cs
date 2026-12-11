using System.Numerics;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace glTFNet.Generator.Definitions;

/// <summary>
///     Describes a referenced type by a schema.
/// </summary>
public interface IDefinition
{
    /// <summary>
    ///     Gets the C# type name in the given context.
    /// </summary>
    /// <param name="context"></param>
    /// <returns>Returns the type name.</returns>
    string GetName(ContextDefinition context);
}

/// <summary>
///     Helper class for <see cref="IDefinition" />.
/// </summary>
public static class Definition
{
    /// <summary>
    ///     Gets the <see cref="object" /> type.
    /// </summary>
    public static IDefinition Object { get; } = From<object>();

    /// <summary>
    ///     Gets the <see cref="int" /> type.
    /// </summary>
    public static IDefinition Integer { get; } = From<int>();

    /// <summary>
    ///     Gets the <see cref="float" /> type.
    /// </summary>
    public static IDefinition Single { get; } = From<float>();

    /// <summary>
    ///     Gets the <see cref="string" /> type.
    /// </summary>
    public static IDefinition String { get; } = From<string>();

    /// <summary>
    ///     Gets the <see cref="bool" /> type.
    /// </summary>
    public static IDefinition Boolean { get; } = From<bool>();

    /// <summary>
    ///     Gets the <see cref="System.Numerics.Vector2" /> type.
    /// </summary>
    public static IDefinition Vector2 { get; } = From<Vector2>();

    /// <summary>
    ///     Gets the <see cref="System.Numerics.Vector3" /> type.
    /// </summary>
    public static IDefinition Vector3 { get; } = From<Vector3>();

    /// <summary>
    ///     Gets the <see cref="System.Numerics.Vector4" /> type.
    /// </summary>
    public static IDefinition Vector4 { get; } = From<Vector4>();

    /// <summary>
    ///     Gets the <see cref="System.Numerics.Quaternion" /> type.
    /// </summary>
    public static IDefinition Quaternion { get; } = From<Quaternion>();

    /// <summary>
    ///     Gets the <see cref="System.Numerics.Matrix4x4" /> type.
    /// </summary>
    public static IDefinition Matrix4x4 { get; } = From<Matrix4x4>();

    /// <summary>
    ///     Gets the <see cref="Dictionary" /> type.
    /// </summary>
    public static IDefinition Dictionary { get; } = From(typeof(Dictionary<,>));

    /// <summary>
    ///     Creates an array type information of this type.
    /// </summary>
    /// <param name="schema">The schema type.</param>
    /// <returns>Returns the new array type.</returns>
    public static IDefinition AsArray(this IDefinition schema)
    {
        return new ArrayDefinition(schema);
    }

    /// <summary>
    ///     Creates a nullable type information of this type.
    /// </summary>
    /// <param name="schema">The schema type.</param>
    /// <returns>Returns the new nullable type.</returns>
    public static IDefinition AsNullable(this IDefinition schema)
    {
        return new NullableDefinition(schema);
    }

    /// <summary>
    ///     Returns the type syntax.
    /// </summary>
    /// <param name="context">The current type context.</param>
    /// <param name="schema">The schema type.</param>
    /// <returns>Returns the type syntax.</returns>
    public static TypeSyntax AsTypeSyntax(this IDefinition schema, ContextDefinition context)
    {
        return SyntaxFactory.ParseTypeName(schema.GetName(context));
    }

    /// <summary>
    ///     Returns the attribute syntax name.
    /// </summary>
    /// <param name="context">The current type context.</param>
    /// <param name="schema">The schema type.</param>
    /// <returns>Returns the attribute syntax.</returns>
    public static AttributeSyntax AsAttributeSyntax(this IDefinition schema, ContextDefinition context)
    {
        var name = schema.GetName(context);
        if (name.EndsWith("Attribute")) name = name[..^9];
        return SyntaxFactory.Attribute(SyntaxFactory.ParseName(name));
    }

    /// <summary>
    ///     Returns a generic type reference from this type.
    /// </summary>
    /// <param name="types">The list of generic types.</param>
    /// <param name="schema">The schema type.</param>
    /// <returns>Returns a new type reference.</returns>
    public static NativeTypeGenericDefinition MakeGenericType(this IDefinition schema, params IDefinition[] types)
    {
        return new NativeTypeGenericDefinition(schema, types);
    }

    /// <summary>
    ///     Returns if this type matches the type information.
    /// </summary>
    /// <param name="schema">The schema type.</param>
    /// <typeparam name="T">The type to check.</typeparam>
    /// <returns>Returns true, if the type matches.</returns>
    public static bool Is<T>(this IDefinition schema)
    {
        if (schema is NativeTypeDefinition schemaTypeNative) return schemaTypeNative.Type == typeof(T);
        return false;
    }

    /// <summary>
    ///     Creates a new type info from the given C# type.
    /// </summary>
    /// <param name="type">The type to create.</param>
    /// <returns>Returns the type information instance.</returns>
    public static IDefinition From(Type type)
    {
        return new NativeTypeDefinition(type);
    }

    /// <summary>
    ///     Creates a new type info from the given C# type.
    /// </summary>
    /// <typeparam name="T">The type to create.</typeparam>
    /// <returns>Returns the type information instance.</returns>
    public static IDefinition From<T>()
    {
        return new NativeTypeDefinition(typeof(T));
    }
}