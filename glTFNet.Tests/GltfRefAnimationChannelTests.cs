using glTFNet.Specifications.Models;
using glTFNet.Tests.Helper;

namespace glTFNet.Tests;

[TestClass]
public class GltfRefAnimationChannelTests
{
    // Example glTF model
    private static readonly Gltf Model = new()
    {
        Asset = new Asset { Version = "2.0" },
        Animations =
        [
            new Animation
            {
                Name = "animation #0",
                Channels =
                [
                    new AnimationChannel
                    {
                        Sampler = 0,
                        Target = new AnimationChannelTarget { Path = AnimationChannelTargetPath.Translation }
                    }
                ],
                Samplers = 
                [
                    new AnimationSampler
                    {
                        Output = 0,
                        Input = 0
                    }
                ]
            }
        ]
    };

    [TestMethod]
    public void GltfRef_AnimationChannel_Sampler()
    {
        var gltf = Model.MockRef();

        var item = gltf.Animations()[0];
        var channel = item.Channels()[0];
        var sampler = channel.Sampler();
        Assert.IsTrue(sampler.HasValue);
        Assert.AreEqual(0, sampler!.Value.Index);
    }
    
    [TestMethod]
    public void GltfRef_AnimationChannel_TryGetSampler()
    {
        var gltf = Model.MockRef();

        var item = gltf.Animations()[0];
        var channel = item.Channels()[0];
        Assert.IsTrue(channel.TryGetSampler(out var sampler));
        Assert.AreEqual(0, sampler.Index);
    }
}