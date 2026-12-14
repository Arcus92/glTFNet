using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="GltfRef{T}" /> with a <see cref="Material" /> reference.
/// </summary>
[PublicAPI]
public static class GltfRefMaterialExtensions
{
    /// <summary>
    ///     Gets the pbr material properties of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF material reference.</param>
    /// <value>Returns the pbr material properties.</value>
    public static GltfRef<MaterialPbrMetallicRoughness>? PbrMetallicRoughness(this GltfIndexedRef<Material> instance)
    {
        if (instance.Data.PbrMetallicRoughness is null) return null;

        return instance.Context.Ref(instance.Data.PbrMetallicRoughness);
    }

    /// <summary>
    ///     Gets the pbr material properties of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the texture info if found.</param>
    /// <returns>Returns true, if the texture info was found.</returns>
    public static bool TryGetPbrMetallicRoughness(this GltfIndexedRef<Material> instance,
        out GltfRef<MaterialPbrMetallicRoughness> result)
    {
        return instance.PbrMetallicRoughness().TryGetValue(out result);
    }

    /// <summary>
    ///     Gets the normal texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF material reference.</param>
    /// <value>Returns the texture info.</value>
    public static GltfRef<MaterialNormalTextureInfo>? NormalTexture(this GltfIndexedRef<Material> instance)
    {
        if (instance.Data.NormalTexture is null) return null;

        return instance.Context.Ref(instance.Data.NormalTexture);
    }

    /// <summary>
    ///     Gets the normal texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the texture info if found.</param>
    /// <returns>Returns true, if the texture info was found.</returns>
    public static bool TryGetNormalTexture(this GltfIndexedRef<Material> instance,
        out GltfRef<MaterialNormalTextureInfo> result)
    {
        return instance.NormalTexture().TryGetValue(out result);
    }

    /// <summary>
    ///     Gets the occlusion texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF material reference.</param>
    /// <value>Returns the texture info.</value>
    public static GltfRef<MaterialOcclusionTextureInfo>? OcclusionTexture(this GltfIndexedRef<Material> instance)
    {
        if (instance.Data.OcclusionTexture is null) return null;

        return instance.Context.Ref(instance.Data.OcclusionTexture);
    }

    /// <summary>
    ///     Gets the occlusion texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the texture info if found.</param>
    /// <returns>Returns true, if the texture info was found.</returns>
    public static bool TryGetOcclusionTexture(this GltfIndexedRef<Material> instance,
        out GltfRef<MaterialOcclusionTextureInfo> result)
    {
        return instance.OcclusionTexture().TryGetValue(out result);
    }

    /// <summary>
    ///     Gets the emissive texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF material reference.</param>
    /// <value>Returns the texture info.</value>
    public static GltfRef<MaterialTextureInfo>? EmissiveTexture(this GltfIndexedRef<Material> instance)
    {
        if (instance.Data.EmissiveTexture is null) return null;

        return instance.Context.Ref(instance.Data.EmissiveTexture);
    }

    /// <summary>
    ///     Gets the emissive texture info of the glTF material.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the texture info if found.</param>
    /// <returns>Returns true, if the texture info was found.</returns>
    public static bool TryGetEmissiveTexture(this GltfIndexedRef<Material> instance,
        out GltfRef<MaterialTextureInfo> result)
    {
        return instance.EmissiveTexture().TryGetValue(out result);
    }
}