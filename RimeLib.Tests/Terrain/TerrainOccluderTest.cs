using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Terrain;

public class TerrainOccluderTest
{
    [Fact]
    public void ClearsEveryNodesOccludersAndNothingElse()
    {
        var s_Leaf = new HeightfieldTreeNode { OccluderGridData = [1, 2, 0, 0], EmbeddedData = [5, 6], MinMaxData = [7, 8] };
        var s_Empty = new HeightfieldTreeNode();
        var s_Root = new HeightfieldTreeNode
        {
            OccluderGridData = [3, 4, 5, 6],
            Children = [new HeightfieldTreeNode { OccluderGridData = [9, 9, 9, 9], Children = [s_Leaf] }, s_Empty],
        };

        TerrainConverter.ClearOccluders(s_Root);

        Assert.Equal(new byte[4], s_Root.OccluderGridData);
        Assert.Equal(new byte[4], ((HeightfieldTreeNode)s_Root.Children[0]).OccluderGridData);
        Assert.Equal(new byte[4], s_Leaf.OccluderGridData);
        Assert.Equal(new byte[] { 5, 6 }, s_Leaf.EmbeddedData);
        Assert.Equal(new byte[] { 7, 8 }, s_Leaf.MinMaxData);
        Assert.Empty(s_Empty.OccluderGridData);
    }
}
