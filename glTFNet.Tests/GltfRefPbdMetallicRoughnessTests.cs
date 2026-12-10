using glTFNet.Specifications.Models;
using glTFNet.Tests.Helper;

namespace glTFNet.Tests;

[TestClass]
public class GltfRefPbdMetallicRoughnessTests
{
    // Example glTF model
    private static readonly Gltf Model = new()
    {
        Asset = new Asset { Version = "2.0" },
        Materials =
        [
            new Material
            {
                Name = "material #0",
                PbrMetallicRoughness = new MaterialPbrMetallicRoughness
                {
                    BaseColorTexture = new MaterialTextureInfo { Index = 0 },
                    MetallicRoughnessTexture = new MaterialTextureInfo { Index = 0 }
                }
            },
            new Material
            {
                Name = "material #1",
                PbrMetallicRoughness = new MaterialPbrMetallicRoughness()
            }
        ],
        Textures = [new Texture { Name = "texture #0" }]
    };


    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_BaseColorTexture()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[0].PbrMetallicRoughness()!.Value;
        var baseColorTexture = item.BaseColorTexture();
        Assert.IsTrue(baseColorTexture.HasValue);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_BaseColorTexture_Empty()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[1].PbrMetallicRoughness()!.Value;
        var baseColorTexture = item.BaseColorTexture();
        Assert.IsFalse(baseColorTexture.HasValue);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_TryGetBaseColorTexture()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[0].PbrMetallicRoughness()!.Value;
        Assert.IsTrue(item.TryGetBaseColorTexture(out var baseColorTexture));
        Assert.IsNotNull(baseColorTexture.Data);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_TryGetBaseColorTexture_Empty()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[1].PbrMetallicRoughness()!.Value;
        Assert.IsFalse(item.TryGetBaseColorTexture(out var baseColorTexture));
        Assert.IsNull(baseColorTexture.Data);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_MetallicRoughnessTexture()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[0].PbrMetallicRoughness()!.Value;
        var metallicRoughnessTexture = item.MetallicRoughnessTexture();
        Assert.IsTrue(metallicRoughnessTexture.HasValue);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_MetallicRoughnessTexture_Empty()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[1].PbrMetallicRoughness()!.Value;
        var metallicRoughnessTexture = item.MetallicRoughnessTexture();
        Assert.IsFalse(metallicRoughnessTexture.HasValue);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_TryGetMetallicRoughnessTexture()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[0].PbrMetallicRoughness()!.Value;
        Assert.IsTrue(item.TryGetMetallicRoughnessTexture(out var metallicRoughnessTexture));
        Assert.IsNotNull(metallicRoughnessTexture.Data);
    }

    [TestMethod]
    public void GltfRef_PbrMetallicRoughness_TryGetMetallicRoughnessTexture_Empty()
    {
        var gltf = Model.MockRef();

        var item = gltf.Materials()[1].PbrMetallicRoughness()!.Value;
        Assert.IsFalse(item.TryGetMetallicRoughnessTexture(out var metallicRoughnessTexture));
        Assert.IsNull(metallicRoughnessTexture.Data);
    }
}