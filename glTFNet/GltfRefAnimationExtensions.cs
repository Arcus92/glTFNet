using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="GltfRef{T}" /> with a <see cref="Animation" /> reference.
/// </summary>
[PublicAPI]
public static class GltfRefAnimationExtensions
{
    /// <summary>
    ///     Gets all channels from this animation.
    /// </summary>
    /// <param name="instance">The glTF animation reference.</param>
    public static GltfListRef<AnimationChannel> Channels(this GltfIndexedRef<Animation> instance)
    {
        var context = instance.NewContext();
        
        return instance.Data.Channels is null ? GltfListRef<AnimationChannel>.Empty : context.RefList(instance.Data.Channels);
    }
    
    /// <summary>
    ///     Gets all samplers from this animation.
    /// </summary>
    /// <param name="instance">The glTF animation reference.</param>
    public static GltfListRef<AnimationSampler> Samplers(this GltfIndexedRef<Animation> instance)
    {
        return instance.Data.Samplers is null ? GltfListRef<AnimationSampler>.Empty : instance.Context.RefList(instance.Data.Samplers);
    }
}