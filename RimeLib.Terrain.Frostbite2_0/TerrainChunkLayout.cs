using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// Where each raster tree node's data sits in one streamed terrain chunk.
/// </summary>
/// <remarks>
/// Follows TerrainStreamingTree::getRasterTreeNodes and endDataLoad: for each streamable tree in type order
/// (heights, masks, colour), the lod0 chunk holds the node with the streaming node's id, and the lod1 chunk
/// holds up to four streamable descendants, depth first with the last child first. A node is streamable when
/// it has data that the tree itself does not keep.
/// </remarks>
public sealed class TerrainChunkLayout
{
    /// <summary>One node's bytes in the chunk.</summary>
    public sealed record Entry(RasterTree.RasterTreeTypes Type, RasterTreeNode Node, int Offset, int Length);

    public IReadOnlyList<Entry> Entries { get; }

    private TerrainChunkLayout(IReadOnlyList<Entry> p_Entries) => Entries = p_Entries;

    /// <summary>
    /// The layout of <paramref name="p_StreamNode"/>'s lod0 or lod1 chunk, or null with <paramref name="p_Error"/>
    /// set when the sizes the trees give do not add up to <paramref name="p_ChunkLength"/>.
    /// </summary>
    public static TerrainChunkLayout? Create(TerrainStreamingTree p_Tree, HeightfieldNode p_StreamNode, bool p_Lod1,
        int p_ChunkLength, out string? p_Error)
    {
        var s_Entries = new List<Entry>();
        var s_Offset = 0;

        for (var s_Type = RasterTree.RasterTreeTypes.HeightfieldTreeType;
             s_Type < RasterTree.RasterTreeTypes.StreamableRasterTreeTypeCount;
             ++s_Type)
        {
            var s_Tree = p_Tree.RasterTrees[(int)s_Type];
            if (Find(s_Tree?.RootNode, p_StreamNode.ID) is not { } s_Node)
                continue;

            var s_Nodes = p_Lod1 ? Descendants(s_Tree!, s_Node) : IsStreamable(s_Tree!, s_Node) ? [s_Node] : [];
            foreach (var s_Streamed in s_Nodes)
            {
                var s_Length = DataLength(s_Tree!, s_Streamed);
                s_Entries.Add(new Entry(s_Type, s_Streamed, s_Offset, s_Length));
                s_Offset += s_Length;
            }
        }

        if (s_Offset != p_ChunkLength)
        {
            var s_Id = p_StreamNode.ID;
            p_Error = $"the {(p_Lod1 ? "lod1" : "lod0")} terrain chunk of node {s_Id.Level} ({s_Id.IndexX}, {s_Id.IndexY}) " +
                      $"has {p_ChunkLength} bytes, the trees say it holds {s_Offset}";
            return null;
        }

        p_Error = null;
        return new TerrainChunkLayout(s_Entries);
    }

    /// <summary>
    /// Every streamed raster tree node's bytes, from the lod0 and lod1 chunks the streaming tree names. A chunk that is
    /// not mounted goes to <paramref name="p_Missing"/>, and one whose size does not fit the trees to
    /// <paramref name="p_Errors"/>. Their nodes are left out.
    /// </summary>
    public static Dictionary<RasterTreeNode, ArraySegment<byte>> ReadStreamed(TerrainStreamingTree p_Tree, Func<GUID, byte[]?> p_ReadChunk,
        List<GUID> p_Missing, List<string> p_Errors)
    {
        var s_Data = new Dictionary<RasterTreeNode, ArraySegment<byte>>();

        void Read(HeightfieldNode p_Node, bool p_Lod1, GUID p_Chunk, uint p_Size)
        {
            if (p_Size == 0)
                return;

            if (p_ReadChunk(p_Chunk) is not { } s_Bytes)
            {
                p_Missing.Add(p_Chunk);
                return;
            }

            var s_Layout = Create(p_Tree, p_Node, p_Lod1, s_Bytes.Length, out var s_Error);
            if (s_Layout == null || s_Bytes.Length != p_Size)
            {
                p_Errors.Add(s_Error ?? $"terrain chunk {p_Chunk} has {s_Bytes.Length} bytes, the streaming tree says {p_Size}");
                return;
            }

            foreach (var s_Entry in s_Layout.Entries)
                s_Data.TryAdd(s_Entry.Node, new ArraySegment<byte>(s_Bytes, s_Entry.Offset, s_Entry.Length));
        }

        void Walk(HeightfieldNode p_Node)
        {
            Read(p_Node, false, p_Node.Lod0ChunkID, p_Node.Lod0ChunkSize);
            Read(p_Node, true, p_Node.Lod1ChunkID, p_Node.Lod1ChunkSize);
            foreach (var s_Child in p_Node.Children)
                Walk(s_Child);
        }

        Walk(p_Tree.RootNode);
        return s_Data;
    }

    /// <summary>The node with the given id in a raster tree, found by walking down from the root.</summary>
    public static RasterTreeNode? Find(RasterTreeNode? p_Root, QuadtreeNodeId p_Id)
    {
        var s_Node = p_Root;
        for (var s_Level = 0; s_Node != null && s_Level < p_Id.Level; ++s_Level)
        {
            if (s_Node.Children.Length != 4)
                return null;

            var s_Shift = p_Id.Level - s_Level - 1;
            var s_X = (p_Id.IndexX >> s_Shift) & 1;
            var s_Y = (p_Id.IndexY >> s_Shift) & 1;
            s_Node = s_Node.Children[s_X == 0 ? (s_Y == 0 ? 0 : 3) : (s_Y == 0 ? 1 : 2)];
        }

        return s_Node;
    }

    /// <summary>TerrainStreamingTree::getRasterTreeNodesRecursive: a stack, so the last child comes first.</summary>
    private static List<RasterTreeNode> Descendants(RasterTree p_Tree, RasterTreeNode p_Node)
    {
        var s_Result = new List<RasterTreeNode>();
        var s_Stack = new Stack<RasterTreeNode>();
        s_Stack.Push(p_Node);

        while (s_Stack.Count > 0)
        {
            var s_Current = s_Stack.Pop();
            if (s_Result.Count < 4 && s_Current != p_Node && IsStreamable(p_Tree, s_Current))
                s_Result.Add(s_Current);

            foreach (var s_Child in s_Current.Children)
                s_Stack.Push(s_Child);
        }

        return s_Result;
    }

    /// <summary>Whether the engine flags the node CanBeStreamedIn and nothing else.</summary>
    public static bool IsStreamable(RasterTree p_Tree, RasterTreeNode p_Node) => p_Node switch
    {
        HeightfieldTreeNode s_Height => !s_Height.Disabled && s_Height.HasData && !s_Height.HasPersistent,
        TerrainMaskTree.Node s_Mask => (s_Mask.Subtiles.Count > 0 || s_Mask.HasBeenPruned) && !s_Mask.Persistent,
        TerrainColorTree.Node s_Colour => s_Colour.HasData && !s_Colour.HasPersistent,
        _ => false,
    };

    /// <summary>
    /// A streamed node's bytes: heights then the min/max and occluder grid stacks, a mask tile per subtile that
    /// is not full, or one colour tile.
    /// </summary>
    public static int DataLength(RasterTree p_Tree, RasterTreeNode p_Node) => (p_Tree, p_Node) switch
    {
        (HeightfieldTreeBase s_Tree, _) => (int)(2 * (s_Tree.NodeSamplesPerSide * s_Tree.NodeSamplesPerSide + s_Tree.MinMaxStackSize + s_Tree.OccluderGridStackSize)),
        (TerrainMaskTree s_Tree, TerrainMaskTree.Node s_Node) => (int)(s_Tree.TileSamplesPerSide * s_Tree.TileSamplesPerSide) * s_Node.Subtiles.Count(p_S => !p_S.IsFull),
        (TerrainColorTree s_Tree, _) => s_Tree.TileSize,
        _ => 0,
    };
}
