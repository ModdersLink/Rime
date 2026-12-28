using System;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Destruction;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// The terrain resource holds the name of the streaming tree the server and the client's physics take the ground from; the visual terrain
/// names the one that is drawn. In the game's own levels it is the same.
/// </summary>
public class TerrainPhysics : ITerrainPhysics
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public string TreeOf(byte[] p_Terrain) => Encoding.ASCII.GetString(p_Terrain).TrimEnd('\0');

    public byte[] Terrain(string p_Tree) => Encoding.ASCII.GetBytes(p_Tree + '\0');

    public byte[] Tree(byte[] p_Tree, Func<double, double, double, float?> p_Heights)
    {
        var s_Tree = new TerrainStreamingTree();
        s_Tree.Deserialize(p_Tree);
        if (s_Tree.HeightfieldTree is not HeightfieldTree { RootNode: HeightfieldTreeNode s_Root } s_Ground)
            throw new InvalidDataException("The streaming tree has no heightfield.");

        // What a tree names chunks for, the client only loads as far as it draws it.
        if (s_Ground.PersistentNodeCount == 0 || s_Tree.NodeCount != 1)
            throw new InvalidDataException("The ground's samples are not all in the streaming tree.");

        var (s_Side, s_Border) = ((int)s_Ground.NodeSamplesPerSide, (int)s_Ground.NodeBorderWidth);
        foreach (var s_Node in TerrainCodec.Walk<HeightfieldTreeNode>(s_Root).Where(p_N => p_N.EmbeddedData.Length > 0))
        {
            var s_Box = s_Node.BoundingBox;
            var s_Step = (double)(s_Box.max.x - s_Box.min.x) / (s_Side - 2 * s_Border - 1);
            for (var i = 0; i < s_Side * s_Side; ++i)
            {
                if (p_Heights(s_Box.min.x + (i % s_Side - s_Border) * s_Step, s_Box.min.z + (i / s_Side - s_Border) * s_Step, s_Step) is { } s_Height)
                    BitConverter.TryWriteBytes(s_Node.EmbeddedData.AsSpan(2 * i), (ushort)System.Math.Clamp((int)(s_Height / s_Ground.WorldSizeY * ushort.MaxValue), 1, ushort.MaxValue));
            }
        }

        s_Tree.RasterTreeOrder.RemoveAll(p_T => p_T.Type is not ((int)RasterTree.RasterTreeTypes.HeightfieldTreeType or (int)RasterTree.RasterTreeTypes.TerrainMaterialTreeType
            or (int)RasterTree.RasterTreeTypes.DestructionDepthTreeType));
        if (s_Tree.DestructionTree is DestructionDepthTree s_Depths)
            s_Tree.RasterTrees[(int)RasterTree.RasterTreeTypes.DestructionDepthTreeType] = Undiggable(s_Depths);

        if (!s_Tree.Serialize(out var s_Data))
            throw new InvalidDataException("The streaming tree could not be written.");

        // What another reader has behind the tree stays there.
        using var s_Reader = new IO.RimeReader(new MemoryStream(p_Tree, false));
        new TerrainStreamingTree().Deserialize(s_Reader);
        return [.. s_Data, .. p_Tree.AsSpan((int)s_Reader.Position)];
    }

    private static DestructionDepthTree Undiggable(DestructionDepthTree p_Tree)
    {
        var s_Side = (int)p_Tree.NodeSamplesPerSide;
        var s_Lines = TerrainRle.Encode(new byte[s_Side * s_Side], s_Side, s_Side, out var s_Sizes);
        var s_Root = new DestructionDepthTreeNode { HasData = true, HasPersistent = true, RleData = s_Lines, LineSizes = s_Sizes };
        return new DestructionDepthTree
        {
            NodeSamplesPerSide = p_Tree.NodeSamplesPerSide, BlurrinessFactor = p_Tree.BlurrinessFactor, BlurrinessFactorExponent = p_Tree.BlurrinessFactorExponent,
            NodeSamplesPerSidePot = p_Tree.NodeSamplesPerSidePot, NodeBorderWidth = p_Tree.NodeBorderWidth, TreeCoverage = p_Tree.TreeCoverage,
            NodeCount = 1, PersistentNodeCount = 1, LevelMax = 0, RootNode = s_Root,
        };
    }
}
