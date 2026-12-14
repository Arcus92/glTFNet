using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="GltfRef{T}" /> with a <see cref="MaterialTextureInfo" /> reference.
/// </summary>
[PublicAPI]
public static class GltfRefMaterialTextureInfoExtensions
{
    /// <summary>
    ///     Gets the texture from the glTF texture info.
    /// </summary>
    /// <param name="instance">The glTF texture info reference.</param>
    /// <value>Returns the texture.</value>
    public static GltfIndexedRef<Texture>? Texture<T>(this GltfRef<T> instance) where T : MaterialTextureInfo
    {
        var root = instance.Context.Parent<Gltf>();
        if (root.Textures is null) return null;

        return instance.Context.Ref(root.Textures, instance.Data.Index);
    }

    /// <summary>
    ///     Gets the texture of the glTF texture info.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the texture if found.</param>
    /// <returns>Returns true, if the texture was found.</returns>
    public static bool TryGetTexture<T>(this GltfRef<T> instance, out GltfIndexedRef<Texture> result)
        where T : MaterialTextureInfo
    {
        return instance.Texture().TryGetValue(out result);
    }
}