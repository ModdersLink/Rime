using System.Linq;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Terrain;

public class TerrainOccluderTest
{
    [Fact]
    public void HolesSinkToZeroAndFlattenTheOccluders()
    {
        const int c_Side = 129;
        var s_Layers = new TerrainLayers
        {
            Height = new TerrainHeightmap
            {
                Width = c_Side,
                Height = c_Side,
                MinX = -64,
                MinZ = -64,
                Spacing = 1,
                HeightScale = 1024f / 65535,
                Samples = Enumerable.Repeat((ushort)20000, c_Side * c_Side).ToArray(),
            },
            Holes = new bool[c_Side * c_Side],
            Settings = new TerrainSettings
            {
                UnblurredSamplesPerNodeSidePot = 128,
                NodeSamplesPerSide = 133,
                NodeBorderWidth = 2,
                WorldSizeY = 1024,
                ResourceAtlasSampleCountX = 2048,
                ResourceAtlasSampleCountY = 2048,
                PhysicsMetersPerSample = -1,
            },
        };
        s_Layers.Holes[64 * c_Side + 64] = true;

        var (s_Bytes, _) = new TerrainWriter().Encode(s_Layers, "levels/x/terrain.streamingtree");

        var s_Tree = new TerrainStreamingTree();
        s_Tree.Deserialize(s_Bytes);
        var s_Root = (HeightfieldTreeNode)s_Tree.HeightfieldTree!.HeightfieldRootNode!;
        Assert.NotEmpty(s_Root.OccluderGridData);
        Assert.All(s_Root.OccluderGridData, p_Byte => Assert.Equal(0, p_Byte));
        Assert.Equal(0, s_Layers.Height.Samples[64 * c_Side + 64]);
        Assert.NotEqual(0, s_Root.EmbeddedData[0]);
    }
}
