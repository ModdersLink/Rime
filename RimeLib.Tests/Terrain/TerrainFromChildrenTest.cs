using System;
using System.Linq;
using RimeLib.Terrain.Frostbite2013_2;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using Xunit;
using HeightfieldTree = RimeLib.Terrain.Frostbite2013_2.Frostbite.HeightfieldTree;

namespace RimeLib.Tests.Terrain;

public class TerrainFromChildrenTest
{
    private static byte[] Bytes(params int[] p_Values) => p_Values.SelectMany(p_V => BitConverter.GetBytes((ushort)p_V)).ToArray();

    /// <summary>MP_Siege disables the ground outside the map, and the game crashes on a root without heights.</summary>
    [Fact]
    public void BuildsATileNextToDisabledOnes()
    {
        // Nodes of 5 x 5 samples without a border: the edges are shared, so the children cover 9 x 9.
        var s_Heights = new HeightfieldTree { NodeSamplesPerSide = 5, NodeBorderWidth = 0, MinMaxStackDepth = 2, MinMaxStackSize = 10, OccluderGridStackSize = 4 };
        HeightfieldTreeNode Child(int p_X, int p_Y, int p_Base) => new()
        {
            ID = new QuadtreeNodeId { IndexX = (ushort)p_X, IndexY = (ushort)p_Y, Level = 1 },
            Disabled = p_Base == 0,
            HasData = p_Base != 0,
            EmbeddedData = p_Base == 0 ? [] : Bytes(Enumerable.Range(p_Base, 25).ToArray()),
            MinMaxData = p_Base == 0 ? [] : Bytes(Enumerable.Repeat(new[] { p_Base, p_Base + 24 }, 5).SelectMany(p_P => p_P).ToArray()),
        };

        var s_Node = new HeightfieldTreeNode { ID = new QuadtreeNodeId(), HasBeenPruned = true, Children = [Child(0, 0, 100), Child(1, 0, 0), Child(1, 1, 0), Child(0, 1, 200)] };
        TerrainStreamingTreePort.FromChildren(s_Node, s_Heights);

        Assert.True(s_Node is { HasData: true, HasPersistent: true, HasBeenPruned: false });
        // Left half: the children's own samples. Right half: the edge of the child to the left, on.
        Assert.Equal(Bytes(100, 102, 104, 104, 104, 110, 112, 114, 114, 114, 120, 122, 124, 124, 124, 210, 212, 214, 214, 214, 220, 222, 224, 224, 224), s_Node.EmbeddedData);
        Assert.Equal(Bytes(100, 224, 100, 124, 100, 224, 200, 224, 100, 224), s_Node.MinMaxData);
    }
}
