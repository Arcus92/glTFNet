using System.Collections;
using glTFNet.IO.Interfaces;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     A wrapper for a list of glTF model instances.
/// </summary>
/// <param name="context">The context this glTF was loaded from.</param>
/// <param name="source">The glTF list items.</param>
/// <typeparam name="T">The glTF model type.</typeparam>
[PublicAPI]
public readonly struct GltfListRef<T>(IGltfContext context, IList<T> source) : IReadOnlyList<GltfIndexedRef<T>>
{
    /// <inheritdoc />
    public IEnumerator<GltfIndexedRef<T>> GetEnumerator()
    {
        var context1 = context;
        return source.Select((item, index) => new GltfIndexedRef<T>(context1, item, index)).GetEnumerator();
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <inheritdoc />
    public int Count => source.Count;

    /// <inheritdoc />
    public GltfIndexedRef<T> this[int index] => new(context, source[index], index);

    /// <summary>
    ///     Gets an empty list reference.
    /// </summary>
    public static GltfListRef<T> Empty { get; } = new(null!, []);
}