using System;
using System.Linq;
using RimeLib.Terrain.Frostbite2013_2;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using Xunit;

namespace RimeLib.Tests.Terrain;

/// <summary>Tiles of four steps and a border of one, made into tiles of eight.</summary>
public class HeightfieldTilesTest
{
    private const int c_Side = 7;

    private static byte[] Bytes(params int[] p_Values) => p_Values.SelectMany(p_V => BitConverter.GetBytes((ushort)p_V)).ToArray();
    private static int[] Values(byte[] p_Data) => Enumerable.Range(0, p_Data.Length / 2).Select(p_I => (int)BitConverter.ToUInt16(p_Data, 2 * p_I)).ToArray();

    /// <summary>A slope: the height is 100, 10 a metre along x and 1000 along y. The whole ground is 16 m wide.</summary>
    private static HeightfieldTreeNode Tile(int p_Level, int p_X, int p_Y, params RasterTreeNode[] p_Children)
    {
        var s_Step = 4 >> p_Level;
        int Height(int p_AtX, int p_AtY) => 1100 + 10 * (p_AtX - 1 + 4 * p_X) * s_Step + 1000 * (p_AtY - 1 + 4 * p_Y) * s_Step;
        return new HeightfieldTreeNode
        {
            ID = new QuadtreeNodeId { IndexX = (ushort)p_X, IndexY = (ushort)p_Y, Level = (byte)p_Level }, HasData = true, HasPersistent = true, Children = p_Children,
            EmbeddedData = Bytes(Enumerable.Range(0, c_Side * c_Side).Select(p_I => System.Math.Max(1, Height(p_I % c_Side, p_I / c_Side))).ToArray()),
            MinMaxData = Bytes(Height(1, 1), Height(5, 5)),
            OccluderGridData = Bytes(Height(1, 1), Height(5, 1), Height(1, 5), Height(5, 5)),
        };
    }

    private static HeightfieldTreeNode[] Quarters(int p_Level, int p_X, int p_Y) => [Tile(p_Level, p_X, p_Y), Tile(p_Level, p_X + 1, p_Y), Tile(p_Level, p_X, p_Y + 1), Tile(p_Level, p_X + 1, p_Y + 1)];

    [Fact]
    public void TakesTheGroundOfTheChildren()
    {
        var s_Tiles = new HeightfieldTiles(c_Side, 1, 1, 1);
        var s_Tile = s_Tiles.Merge(Tile(0, 0, 0, Quarters(1, 0, 0)));

        Assert.Empty(s_Tile.Children);
        Assert.Equal(11, s_Tiles.Side);
        // The inner samples, two metres apart.
        for (var i = 0; i < 81; ++i)
            Assert.Equal(1100 + 20 * (i % 9) + 2000 * (i / 9), Values(s_Tile.EmbeddedData)[i % 9 + 1 + (i / 9 + 1) * 11]);
        Assert.Equal([1100, 17260, 1100, 9180, 1180, 9260, 9100, 17180, 9180, 17260], Values(s_Tile.MinMaxData));
        Assert.Equal([1100, 1100, 1100, 1100, 1100, 1180, 1260, 9100, 9180, 9260, 17100, 17180, 17260], Values(s_Tile.OccluderGridData));
    }

    /// <summary>A quarter that a level leaves out is still left out, and the tile over it has the ground it had there.</summary>
    [Fact]
    public void KeepsAQuarterWithoutGround()
    {
        var s_Quarters = Quarters(1, 0, 0);
        s_Quarters[3] = new HeightfieldTreeNode { ID = s_Quarters[3].ID, Disabled = true };
        var s_Tile = new HeightfieldTiles(c_Side, 1, 1, 1).Merge(Tile(0, 0, 0, s_Quarters));

        Assert.Equal([false, false, false, true], s_Tile.Children.Cast<HeightfieldTreeNode>().Select(p_C => p_C.Disabled));
        Assert.All(s_Tile.Children.Cast<HeightfieldTreeNode>().Take(3), p_C => Assert.Equal(11 * 11 * 2, p_C.EmbeddedData.Length));
        for (var i = 0; i < 81; ++i)
            Assert.Equal(1100 + 20 * (i % 9) + 2000 * (i / 9), Values(s_Tile.EmbeddedData)[i % 9 + 1 + (i / 9 + 1) * 11]);
    }

    /// <summary>Between ground and none is none.</summary>
    [Fact]
    public void KeepsAHoleAsWide()
    {
        var s_Quarters = Quarters(1, 0, 0);
        s_Quarters[1].Children = Quarters(2, 2, 0);
        s_Quarters[0].EmbeddedData[2 * (3 + 3 * c_Side)] = s_Quarters[0].EmbeddedData[2 * (3 + 3 * c_Side) + 1] = 0;
        var s_Tile = (HeightfieldTreeNode)new HeightfieldTiles(c_Side, 1, 1, 1).Merge(Tile(0, 0, 0, s_Quarters)).Children[0];

        var s_Holes = Values(s_Tile.EmbeddedData).Index().Where(p_S => p_S.Item == 0).Select(p_S => (p_S.Index % 11 - 1, p_S.Index / 11 - 1));
        Assert.Equal([(3, 3), (4, 3), (5, 3), (3, 4), (4, 4), (5, 4), (3, 5), (4, 5), (5, 5)], s_Holes);
    }
}
