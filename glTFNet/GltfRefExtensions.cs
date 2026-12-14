using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="GltfRef{T}" />.
/// </summary>
[PublicAPI]
public static class GltfRefExtensions
{
    /// <summary>
    ///     Tries to unwrap the nullable glTF reference.
    /// </summary>
    /// <param name="result">Returns the unwrapped reference.</param>
    /// <param name="instance">The glTF reference.</param>
    /// <returns>Returns true, if this nullable wrapper has a value.</returns>
    public static bool TryGetValue<T>(this GltfRef<T>? instance, out GltfRef<T> result)
    {
        if (!instance.HasValue)
        {
            result = default;
            return false;
        }

        result = instance.Value;
        return true;
    }

    /// <summary>
    ///     Tries to unwrap the nullable glTF reference.
    /// </summary>
    /// <param name="result">Returns the unwrapped reference.</param>
    /// <param name="instance">The glTF reference.</param>
    /// <returns>Returns true, if this nullable wrapper has a value.</returns>
    public static bool TryGetValue<T>(this GltfIndexedRef<T>? instance, out GltfIndexedRef<T> result)
    {
        if (!instance.HasValue)
        {
            result = default;
            return false;
        }

        result = instance.Value;
        return true;
    }

    
    /// <summary>
    ///     Gets the glTF extensions of this reference.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <returns>Returns the glTF extensions of this reference.</returns>
    public static GltfExtensionRef Extensions<T>(this GltfRef<T> instance) where T : GltfProperty
    {
        return new GltfExtensionRef(instance.Context, instance.Data);
    }
}