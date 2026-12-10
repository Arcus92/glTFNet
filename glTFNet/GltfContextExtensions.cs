using glTFNet.IO.Interfaces;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="IGltfContext"/>.
/// </summary>
internal static class GltfContextExtensions
{
    /// <summary>
    ///     Creates a glTF reference.
    /// </summary>
    /// <param name="context">The current glTF context.</param>
    /// <param name="instance">The glTF model to reference.</param>
    /// <typeparam name="TNew">The glTF instance type.</typeparam>
    /// <returns>Returns the referenced glTF model.</returns>
    public static GltfRef<TNew> Ref<TNew>(this IGltfContext context, TNew instance)
    {
        return new GltfRef<TNew>(context, instance);
    }

    /// <summary>
    ///     Creates a glTF reference to a root array item.
    /// </summary>
    /// <param name="context">The current glTF context.</param>
    /// <param name="source">The root glTF list to reference from.</param>
    /// <param name="index">The list index to reference from.</param>
    /// <typeparam name="TNew">The glTF instance type.</typeparam>
    /// <returns>Returns the referenced glTF model.</returns>
    public static GltfRef<TNew> Ref<TNew>(this IGltfContext context, IList<TNew> source, int index)
    {
        var instance = source[index];
        return new GltfRef<TNew>(context, instance)
        {
            Index = index
        };
    }

    /// <summary>
    ///     Creates a glTF reference list.
    /// </summary>
    /// <param name="context">The current glTF context.</param>
    /// <param name="list">The glTF list to reference.</param>
    /// <typeparam name="TNew">The glTF instance type.</typeparam>
    /// <returns>Returns the list of referenced glTF model.</returns>
    public static GltfListRef<TNew> RefList<TNew>(this IGltfContext context, IList<TNew> list)
    {
        return new GltfListRef<TNew>(context, list);
    }

    /// <summary>
    ///     Creates a glTF reference list by using an index list to reference a root array.
    /// </summary>
    /// <param name="context">The current glTF context.</param>
    /// <param name="source">The root glTF list to reference from.</param>
    /// <param name="indices">The index list to reference from.</param>
    /// <typeparam name="TNew">The glTF instance type.</typeparam>
    /// <returns>Returns the list of referenced glTF model.</returns>
    public static GltfIndexedListRef<TNew> RefIndexedList<TNew>(this IGltfContext context, IList<TNew> source, 
        IList<int> indices)
    {
        return new GltfIndexedListRef<TNew>(context, source, indices);
    }

    /// <summary>
    ///     Creates a glTF reference dictionary by using a key-to-index dictionary to reference a root array.
    /// </summary>
    /// <param name="context">The current glTF context.</param>
    /// <param name="source">The root glTF list to reference from.</param>
    /// <param name="dictionary">The key-to-index dictionary to reference from.</param>
    /// <typeparam name="TKey">The dictionary key.</typeparam>
    /// <typeparam name="TNew">The glTF instance type.</typeparam>
    /// <returns>Returns the dictionary of referenced glTF model.</returns>
    public static GltfIndexedDictionaryRef<TKey, TNew> RefIndexedDictionary<TKey, TNew>(this IGltfContext context, 
        IList<TNew> source, IDictionary<TKey, int> dictionary) where TKey : notnull
    {
        return new GltfIndexedDictionaryRef<TKey, TNew>(context, source, dictionary);
    }
}