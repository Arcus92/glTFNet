using glTFNet.Specifications.Models;
using JetBrains.Annotations;

namespace glTFNet;

/// <summary>
///     The extension class for <see cref="GltfRef{T}" /> with a <see cref="AnimationChannel" /> reference.
/// </summary>
[PublicAPI]
public static class GltfRefAnimationChannelExtensions
{
    /// <summary>
    ///     Gets the sampler of the glTF animation channel.
    /// </summary>
    /// <param name="instance">The glTF animation channel reference.</param>
    /// <value>Returns the animation sampler.</value>
    public static GltfIndexedRef<AnimationSampler>? Sampler(this GltfIndexedRef<AnimationChannel> instance)
    {
        var animation = instance.Context.Parent<Animation>();

        return instance.Context.Ref(animation.Samplers, instance.Data.Sampler);
    }
    
    /// <summary>
    ///     Gets the sampler of the glTF animation channel.
    /// </summary>
    /// <param name="instance">The glTF reference.</param>
    /// <param name="result">Returns the animation sampler if found.</param>
    /// <returns>Returns true, if the animation sampler was found.</returns>
    public static bool TryGetSampler(this GltfIndexedRef<AnimationChannel> instance,
        out GltfIndexedRef<AnimationSampler> result)
    {
        return instance.Sampler().TryGetValue(out result);
    }
}

