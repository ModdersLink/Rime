using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// The game's terrain under edited layers. It tells which nodes the edits leave as they are, so that they keep the game's
/// bytes and chunks.
/// </summary>
/// <remarks>
/// The height pipeline does not give the game's exact bytes: the occluder grids and the border outside the world differ. So
/// the game's own heights go through the pipeline as well, and an edit changed only the samples that differ between both
/// results. The shared borders of the neighbours and the filtered samples of the coarser nodes are among them.
/// </remarks>
internal sealed class GameTerrain
{
    private readonly Dictionary<RasterTreeNode, ArraySegment<byte>> m_Streamed;
    private readonly HashSet<QuadtreeNodeId> m_Changed = new();
    private readonly HashSet<QuadtreeNodeId> m_ChangedHeights = new();

    public TerrainStreamingTree Tree { get; } = new();
    public TerrainHeightmap Height { get; }

    public GameTerrain(byte[] p_Tree, TerrainHeightmap p_Height, Func<GUID, byte[]?> p_ReadChunk)
    {
        Tree.Deserialize(p_Tree);
        Height = p_Height;
        m_Streamed = TerrainChunkLayout.ReadStreamed(Tree, p_ReadChunk, [], []);
    }

    /// <summary>
    /// Whether the node of <paramref name="p_Heights"/> needs no children: the game's tree has none there, and the heights
    /// in the node are the game's.
    /// </summary>
    public bool IsLeaf(TerrainHeightmap p_Heights, int p_Level, int p_X, int p_Y)
    {
        var s_Id = new QuadtreeNodeId { Level = (byte)p_Level, IndexX = (ushort)p_X, IndexY = (ushort)p_Y };
        if (TerrainChunkLayout.Find(Tree.HeightfieldTree!.RootNode, s_Id) is { Children.Length: > 0 })
            return false;

        var s_Intervals = (p_Heights.Width - 1) >> p_Level;
        for (var z = p_Y * s_Intervals; z <= (p_Y + 1) * s_Intervals; ++z)
        {
            var s_Row = z * p_Heights.Width + p_X * s_Intervals;
            if (!p_Heights.Samples.AsSpan(s_Row, s_Intervals + 1).SequenceEqual(Height.Samples.AsSpan(s_Row, s_Intervals + 1)))
                return false;
        }

        return true;
    }

    /// <summary>
    /// The data of every streamed node of <paramref name="p_Edited"/>, with the game's bytes where the edits change
    /// nothing. The nodes that <paramref name="p_Tree"/> keeps itself get the game's bytes in the same way.
    /// </summary>
    public Dictionary<QuadtreeNodeId, byte[]> KeepHeights(HeightfieldBuildResult p_Game, HeightfieldBuildResult p_Edited, HeightfieldTree p_Tree)
    {
        var s_GameNodes = p_Game.Nodes().ToDictionary(p_N => p_N.ID);
        var s_Streamed = new Dictionary<QuadtreeNodeId, byte[]>();

        foreach (var s_Edited in p_Edited.Nodes().Where(p_N => p_N.HasData))
        {
            var s_Data = s_Edited.NodeData;
            var s_Node = p_Tree.TryFindNode(s_Edited.ID)!;

            if (Tree.HeightfieldTree!.TryFindNode(s_Edited.ID) is { HasData: true } s_GameNode && s_GameNodes.TryGetValue(s_Edited.ID, out var s_Game))
            {
                byte[] s_GameData = s_GameNode.HasPersistent
                    ? [.. s_GameNode.EmbeddedData, .. s_GameNode.MinMaxData, .. s_GameNode.OccluderGridData]
                    : [.. m_Streamed[s_GameNode]];
                Keep(s_Data, s_Game.NodeData, s_GameData);

                if (s_Edited.BoundingBoxMin.SequenceEqual(s_Game.BoundingBoxMin) && s_Edited.BoundingBoxMax.SequenceEqual(s_Game.BoundingBoxMax))
                    s_Node.BoundingBox = s_GameNode.BoundingBox;
            }

            if (!s_Node.HasPersistent)
            {
                s_Streamed.Add(s_Edited.ID, s_Data);
                continue;
            }

            var s_MinMax = s_Node.EmbeddedData.Length;
            var s_Occluders = s_MinMax + s_Node.MinMaxData.Length;
            s_Node.EmbeddedData = s_Data[..s_MinMax];
            s_Node.MinMaxData = s_Data[s_MinMax..s_Occluders];
            s_Node.OccluderGridData = s_Data[s_Occluders..];
        }

        return s_Streamed;
    }

    /// <summary>Puts the game's samples in <paramref name="p_Data"/> where both results of the pipeline have the same ones.</summary>
    private static void Keep(byte[] p_Data, byte[] p_Pipeline, byte[] p_Game)
    {
        if (p_Data.Length != p_Game.Length || p_Pipeline.Length != p_Game.Length)
            throw new InvalidDataException($"A node of the game's terrain has {p_Game.Length} bytes of heights, the rebuilt one {p_Data.Length}.");

        var s_Data = MemoryMarshal.Cast<byte, ushort>(p_Data.AsSpan());
        var s_Pipeline = MemoryMarshal.Cast<byte, ushort>(p_Pipeline.AsSpan());
        var s_Game = MemoryMarshal.Cast<byte, ushort>(p_Game.AsSpan());
        for (var i = 0; i < s_Data.Length; ++i)
        {
            if (s_Data[i] == s_Pipeline[i])
                s_Data[i] = s_Game[i];
        }
    }

    /// <summary>Finds the nodes whose streamed data is not the game's.</summary>
    public void Compare(TerrainStreamingTree p_Tree, Func<RasterTreeNode, byte[]> p_Data)
    {
        for (var s_Type = 0; s_Type < (int)RasterTree.RasterTreeTypes.StreamableRasterTreeTypeCount; ++s_Type)
        {
            var s_Game = Streamable(Tree.RasterTrees[s_Type]);
            var s_Edited = Streamable(p_Tree.RasterTrees[s_Type]);

            foreach (var s_Id in s_Game.Keys.Union(s_Edited.Keys))
            {
                if (s_Game.TryGetValue(s_Id, out var s_GameNode) && s_Edited.TryGetValue(s_Id, out var s_Node) &&
                    p_Data(s_Node).AsSpan().SequenceEqual(m_Streamed.GetValueOrDefault(s_GameNode)))
                    continue;

                AddWithParents(m_Changed, s_Id);
                if (s_Type == (int)RasterTree.RasterTreeTypes.HeightfieldTreeType)
                    AddWithParents(m_ChangedHeights, s_Id);
            }
        }
    }

    private static Dictionary<QuadtreeNodeId, RasterTreeNode> Streamable(RasterTree? p_Tree) =>
        p_Tree?.RootNode is { } s_Root
            ? TerrainCodec.Walk<RasterTreeNode>(s_Root).Where(p_N => TerrainChunkLayout.IsStreamable(p_Tree, p_N)).ToDictionary(p_N => p_N.ID)
            : new();

    private static void AddWithParents(HashSet<QuadtreeNodeId> p_Ids, QuadtreeNodeId p_Id)
    {
        for (var s_Shift = 0; s_Shift <= p_Id.Level; ++s_Shift)
        {
            p_Ids.Add(new QuadtreeNodeId
            {
                Level = (byte)(p_Id.Level - s_Shift),
                IndexX = (ushort)(p_Id.IndexX >> s_Shift),
                IndexY = (ushort)(p_Id.IndexY >> s_Shift),
            });
        }
    }

    /// <summary>Whether the node or one below it has other streamed data than the game's.</summary>
    public bool IsChanged(QuadtreeNodeId p_Id) => m_Changed.Contains(p_Id);

    /// <summary>The same for the heights alone.</summary>
    public bool HasChangedHeights(QuadtreeNodeId p_Id) => m_ChangedHeights.Contains(p_Id);
}
