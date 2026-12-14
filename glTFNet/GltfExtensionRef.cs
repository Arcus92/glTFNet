using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using glTFNet.IO.Interfaces;
using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     A wrapper to reference glTF extensions.
/// </summary>
/// <param name="context">The context this glTF was loaded from.</param>
/// <param name="data">The glTF model data.</param>
[PublicAPI]
public readonly struct GltfExtensionRef(IGltfContext context, GltfProperty data)
{
    /// <summary>
    ///     Gets the glTF model.
    /// </summary>
    public GltfProperty Data { get; } = data;

    /// <summary>
    ///     Gets the glTF context.
    /// </summary>
    internal IGltfContext Context { get; } = context;

    /// <summary>
    ///     Tries to get an extension object by the given name.
    /// </summary>
    /// <param name="extensionName">The name of the extension.</param>
    /// <param name="extension">Returns the extension if found.</param>
    /// <typeparam name="TExtension">The extension type.</typeparam>
    /// <returns>Returns true, if the extension was found.</returns>
    public bool TryGetValue<TExtension>(string extensionName, [MaybeNullWhen(false)] out TExtension extension)
        where TExtension : class
    {
        if (Data.Extensions is null || !Data.Extensions.TryGetValue(extensionName, out var extensionObject))
        {
            extension = null;
            return false;
        }

        // The extension is already cased
        if (extensionObject is TExtension extensionType)
        {
            extension = extensionType;
            return true;
        }

        // The extension is a JSON object and needs to be deserialized
        if (extensionObject is not JsonElement extensionJsonElement)
        {
            extension = null;
            return false;
        }

        // Getting the JSON type info
        var typeInfo = Context.As<IGltfSerializerContext>().GetTypeInfo<TExtension>();
        if (typeInfo is null)
        {
            extension = null;
            return false;
        }

        // Deserialize the extension
        extension = extensionJsonElement.Deserialize(typeInfo)!;
        return true;
    }

    /// <summary>
    ///     Sets an extension for a glTF instance.
    /// </summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extension">The extension to set. Set to <c>null</c> to remove the extension.</param>
    /// <typeparam name="TExtension">The extension type.</typeparam>
    public void Set<TExtension>(string extensionName, TExtension? extension)
        where TExtension : class
    {
        Data.Extensions ??= new Extensions();

        if (extension is null)
            Data.Extensions.Remove(extensionName);
        else
            Data.Extensions[extensionName] = extension;
    }
}