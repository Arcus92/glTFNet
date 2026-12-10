using glTFNet.Specifications.Models;
using glTFNet.Tests.Helper;

namespace glTFNet.Tests;

[TestClass]
public class GltfRefAnimationTests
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
    public void GltfRef_Animation_Channels()
    {
        var gltf = Model.MockRef();

        var item = gltf.Animations()[0];
        var channels = item.Channels();
        Assert.AreEqual(1, channels.Count);
        Assert.AreEqual(0, channels[0].Index);
    }
    
    [TestMethod]
    public void GltfRef_Animation_Samplers()
    {
        var gltf = Model.MockRef();

        var item = gltf.Animations()[0];
        var samplers = item.Samplers();
        Assert.AreEqual(1, samplers.Count);
        Assert.AreEqual(0, samplers[0].Index);
    }
}