using glTFNet.IO;
using glTFNet.IO.Interfaces;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     A wrapper to reference a loaded glTF data instance.
///     The wrapper adds easier access to referenced sub models via internal ids.
/// </summary>
/// <param name="context">The context this glTF was loaded from.</param>
/// <param name="data">The glTF model data.</param>
/// <typeparam name="T">The glTF model type.</typeparam>
[PublicAPI]
public readonly struct GltfRef<T>(IGltfContext context, T data)
{
    /// <summary>
    ///     Gets the underlying glTF model.
    /// </summary>
    public T Data { get; } = data;

    /// <summary>
    ///     Gets the index of this reference in the array of the root glTF instance. This can be used as unique id.
    /// </summary>
    public int Index { get; init; } = -1;

    /// <summary>
    ///     Gets the glTF context.
    /// </summary>
    internal IGltfContext Context { get; } = context;

    /// <summary>
    ///     Creates a new context for this model.
    /// </summary>
    /// <returns>Returns a new context.</returns>
    internal GltfNodeContext<T> NewContext()
    {
        return new GltfNodeContext<T>(Data, Context);
    }

    /// <summary>
    ///     Casts the GlTF reference to the model.
    /// </summary>
    /// <param name="gltfRef">The reference struct.</param>
    /// <returns>Returns the model.</returns>
    public static implicit operator T(GltfRef<T> gltfRef)
    {
        return gltfRef.Data;
    }
}