using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// Reads a streaming tree's heights and layer masks for drawing.
/// </summary>
/// <remarks>
/// A node's data is either in the tree (embedded heights, persistent masks), in the lod0 chunk of the streaming
/// node with the same id, or in the lod1 chunk of its parent's streaming node, which holds the parent's four
/// children, last child first. Measured on MP_001, MP_Subway and one level of each expansion (child heights match
/// the parent's exactly, child masks its coarser ones), a chunk holds, in order: each node's heights (when the
/// heightfield tree has the node and doesn't embed them), each followed by a block of
/// <see cref="c_UnknownBlockSize"/> bytes in some chunks; then each node's masks of subtiles that aren't full,
/// in subtile order; then each node's colour tile (when the colour tree streams one). The unknown block is told
/// apart by the size left over.
/// </remarks>
public class TerrainSurfaceReader : ITerrainSurface
{
    /// <summary>34² bytes between the heights and the masks of some streamed nodes; what they hold isn't known.</summary>
    private const int c_UnknownBlockSize = 1156;

    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>This engine's streaming tree.</summary>
    protected virtual TerrainStreamingTree CreateTree() => new();

    public bool ReadSurface(IResourceObject p_StreamingTree, IEngineMounter p_Mounter, out TerrainSurface? p_Surface)
    {
        p_Surface = null;

        var s_Tree = CreateTree();
        using (var s_Source = p_StreamingTree.GetReader())
            s_Tree.Deserialize(s_Source.ReadBytes((int)s_Source.Length));

        if (s_Tree.HeightfieldTree is not { HeightfieldRootNode: { } s_Root } s_Heightfield)
            return false;

        var s_Reader = new Reader(s_Tree, s_Heightfield, p_Mounter);
        var s_Surface = p_Surface = new TerrainSurface
        {
            SamplesPerSide = (int)s_Heightfield.NodeSamplesPerSide,
            BorderWidth = (int)s_Heightfield.NodeBorderWidth,
            WorldScaleY = s_Heightfield.WorldScaleY,
        };

        foreach (var (s_Node, s_Excluded) in s_Reader.Cover(s_Root))
        {
            s_Surface.Tiles.Add(new TerrainSurfaceTile
            {
                Level = s_Node.ID.Level,
                IndexX = s_Node.ID.IndexX,
                IndexY = s_Node.ID.IndexY,
                MinX = s_Node.BoundingBox.min.x,
                MinZ = s_Node.BoundingBox.min.z,
                MaxX = s_Node.BoundingBox.max.x,
                MaxZ = s_Node.BoundingBox.max.z,
                MinY = s_Node.BoundingBox.min.y,
                MaxY = s_Node.BoundingBox.max.y,
                Heights = s_Reader.Heights(s_Node)!,
                Excluded = s_Excluded,
            });
        }

        s_Reader.ReadMasks(s_Surface);

        s_Surface.MissingChunks = s_Reader.MissingChunks.Count;
        s_Surface.Warnings.InsertRange(0, s_Reader.Warnings);
        return true;
    }

    /// <summary>Where a node's streamed heights and masks are, in a chunk read once.</summary>
    private sealed record Streamed(byte[] Bytes, int Heights, int Masks);

    private sealed class Reader
    {
        private readonly TerrainStreamingTree m_Tree;
        private readonly HeightfieldTreeBase m_Heightfield;
        private readonly TerrainMaskTree? m_Mask;
        private readonly IEngineMounter m_Mounter;
        private readonly Dictionary<(int, int, int), HeightfieldNode> m_StreamNodes = new();
        private readonly Dictionary<(int, int, int), TerrainMaskTree.Node> m_MaskNodes = new();
        private readonly Dictionary<(int, int, int), TerrainColorTree.Node> m_ColourNodes = new();
        private readonly Dictionary<(int, int, int), Streamed?> m_Streamed = new();
        private readonly HashSet<GUID> m_ReadChunks = new();
        private readonly int m_HeightBytes;

        public HashSet<GUID> MissingChunks { get; } = new();

        public List<string> Warnings { get; } = new();

        public Reader(TerrainStreamingTree p_Tree, HeightfieldTreeBase p_Heightfield, IEngineMounter p_Mounter)
        {
            m_Tree = p_Tree;
            m_Heightfield = p_Heightfield;
            m_Mask = p_Tree.TerrainMaskTree as TerrainMaskTree;
            m_Mounter = p_Mounter;
            m_HeightBytes = (int)(p_Heightfield.NodeSamplesPerSide * p_Heightfield.NodeSamplesPerSide * 2);

            AddStream(p_Tree.RootNode);
            if (p_Tree.TerrainColorTree?.RootNode is { } s_Colour)
                AddColour(s_Colour);
            foreach (var s_Node in m_Mask?.Nodes ?? [])
                m_MaskNodes[Key(s_Node.ID)] = s_Node;
        }

        private static (int, int, int) Key(QuadtreeNodeId p_Id) => (p_Id.Level, p_Id.IndexX, p_Id.IndexY);

        private void AddStream(HeightfieldNode p_Node)
        {
            m_StreamNodes[Key(p_Node.ID)] = p_Node;
            foreach (var s_Child in p_Node.Children)
                AddStream(s_Child);
        }

        private void AddColour(RasterTreeNode p_Node)
        {
            if (p_Node is TerrainColorTree.Node s_Node)
                m_ColourNodes[Key(p_Node.ID)] = s_Node;
            foreach (var s_Child in p_Node.Children)
                AddColour(s_Child);
        }

        /// <summary>
        /// The nodes that cover <paramref name="p_Node"/>'s box at the finest level with heights, each with the
        /// parts of it that finer nodes draw instead. The tree is uneven (MP_001's has five nodes at depth 2), so a
        /// node is drawn around those of its children that have heights.
        /// </summary>
        public List<(HeightfieldTreeNode Node, List<float[]> Excluded)> Cover(HeightfieldTreeNode p_Node)
        {
            var s_Result = new List<(HeightfieldTreeNode, List<float[]>)>();
            var s_Excluded = new List<float[]>();
            foreach (var s_Child in p_Node.Children.OfType<HeightfieldTreeNode>())
            {
                var s_Cover = Cover(s_Child);
                if (s_Cover.Count == 0)
                    continue;
                s_Result.AddRange(s_Cover);
                s_Excluded.Add([s_Child.BoundingBox.min.x, s_Child.BoundingBox.min.z, s_Child.BoundingBox.max.x, s_Child.BoundingBox.max.z]);
            }

            if (s_Excluded.Count < 4 && Heights(p_Node) is not null)
                s_Result.Add((p_Node, s_Excluded));
            return s_Result;
        }

        public ushort[]? Heights(HeightfieldTreeNode p_Node)
        {
            byte[] s_Bytes;
            var s_Offset = 0;
            if (p_Node.EmbeddedData.Length == m_HeightBytes)
                s_Bytes = p_Node.EmbeddedData;
            else if (Stream(p_Node.ID) is { Heights: >= 0 } s_Streamed)
                (s_Bytes, s_Offset) = (s_Streamed.Bytes, s_Streamed.Heights);
            else
                return null;

            var s_Heights = new ushort[m_HeightBytes / 2];
            Buffer.BlockCopy(s_Bytes, s_Offset, s_Heights, 0, m_HeightBytes);
            return s_Heights;
        }

        /// <summary>
        /// A node's streamed data: in the lod0 chunk of the streaming node with its id, or else in the lod1 chunk
        /// of its parent's, which holds the parent's four children. Null when neither is mounted or the chunk's
        /// size doesn't fit what the trees say it holds.
        /// </summary>
        private Streamed? Stream(QuadtreeNodeId p_Id)
        {
            var s_Key = Key(p_Id);
            if (m_Streamed.TryGetValue(s_Key, out var s_Known))
                return s_Known;

            m_Streamed[s_Key] = null;
            if (m_StreamNodes.TryGetValue(s_Key, out var s_Own) && s_Own.Lod0ChunkSize > 0)
            {
                Parse(s_Own.Lod0ChunkID, [p_Id]);
            }
            else if (p_Id.Level > 0
                     && m_StreamNodes.TryGetValue((p_Id.Level - 1, p_Id.IndexX / 2, p_Id.IndexY / 2), out var s_Parent)
                     && s_Parent.Lod1ChunkSize > 0)
            {
                // Measured: the children are stored last first.
                Parse(s_Parent.Lod1ChunkID, Enumerable.Range(0, 4).Reverse().Select(p_I => s_Parent.ID.Child(p_I)).ToList());
            }

            return m_Streamed[s_Key];
        }

        /// <summary>
        /// Splits a chunk among the nodes it holds: each node's heights followed by the extra block (when the
        /// chunk has one), then every node's masks, then every node's colour tile.
        /// </summary>
        private void Parse(GUID p_Chunk, IReadOnlyList<QuadtreeNodeId> p_Nodes)
        {
            if (!m_ReadChunks.Add(p_Chunk))
                return;

            if (p_Chunk == GUID.Empty || !m_Mounter.TryGetChunk(p_Chunk, out var s_Chunk))
            {
                if (p_Chunk != GUID.Empty)
                    MissingChunks.Add(p_Chunk);
                return;
            }

            byte[] s_Bytes;
            var s_Variant = s_Chunk.Variants.FirstOrDefault(p_V => p_V.GetLogicalOffset() == 0) ?? s_Chunk.FirstVariant;
            using (var s_Reader = s_Variant.GetReader())
                s_Bytes = s_Reader.ReadBytes((int)s_Reader.Length);

            var s_Heights = p_Nodes.Select(p_Id => m_Heightfield.TryFindNode(p_Id) is { HasData: true, EmbeddedData.Length: 0 } ? m_HeightBytes : 0).ToArray();
            var s_Masks = p_Nodes.Select(p_Id => StreamedMasks(p_Id) * MaskTileBytes).ToArray();
            var s_Colours = p_Nodes.Select(p_Id => m_ColourNodes.TryGetValue(Key(p_Id), out var s_C) && s_C is { HasData: true, HasPersistent: false }
                ? m_Tree.TerrainColorTree!.TileSize
                : 0).ToArray();

            var s_WithHeights = s_Heights.Count(p_H => p_H > 0);
            var s_Left = s_Bytes.Length - s_Heights.Sum() - s_Masks.Sum() - s_Colours.Sum();
            var s_Extra = s_WithHeights == 0 ? s_Left : s_Left / s_WithHeights;
            if (s_Extra is not (0 or c_UnknownBlockSize) || s_Extra * s_WithHeights != s_Left || (s_WithHeights == 0 && s_Left != 0))
            {
                var s_Id = p_Nodes[0];
                Warnings.Add($"The terrain chunk for node {s_Id.Level} ({s_Id.IndexX}, {s_Id.IndexY}){(p_Nodes.Count > 1 ? " and its siblings" : "")} " +
                             $"has {s_Bytes.Length} bytes, which doesn't fit what the trees say it holds.");
                return;
            }

            var s_Offset = 0;
            var s_HeightOffsets = new int[p_Nodes.Count];
            for (var i = 0; i < p_Nodes.Count; ++i)
            {
                s_HeightOffsets[i] = s_Heights[i] > 0 ? s_Offset : -1;
                if (s_Heights[i] > 0)
                    s_Offset += s_Heights[i] + s_Extra;
            }

            for (var i = 0; i < p_Nodes.Count; ++i)
            {
                m_Streamed[Key(p_Nodes[i])] = new Streamed(s_Bytes, s_HeightOffsets[i], s_Masks[i] > 0 ? s_Offset : -1);
                s_Offset += s_Masks[i];
            }
        }

        private int MaskTileBytes => m_Mask is null ? 0 : (int)(m_Mask.TileSamplesPerSide * m_Mask.TileSamplesPerSide);

        /// <summary>How many of a mask node's subtiles are streamed: those not full, of a node kept out of the tree.</summary>
        private int StreamedMasks(QuadtreeNodeId p_Id) =>
            m_MaskNodes.TryGetValue(Key(p_Id), out var s_Node) && !s_Node.Persistent && !s_Node.HasBeenPruned
                ? s_Node.Subtiles.Count(p_S => !p_S.IsFull)
                : 0;

        public void ReadMasks(TerrainSurface p_Surface)
        {
            if (m_Mask is null)
                return;

            var s_TileBytes = MaskTileBytes;
            p_Surface.MaskSamplesPerSide = (int)m_Mask.TileSamplesPerSide;

            var s_Unread = 0;
            foreach (var s_Node in m_Mask.Nodes.OrderBy(p_N => p_N.ID.Level))
            {
                if (s_Node.HasBeenPruned || s_Node.Subtiles.Count == 0)
                    continue;

                byte[]? s_Streamed = null;
                var s_Offset = 0;
                if (StreamedMasks(s_Node.ID) > 0)
                {
                    if (Stream(s_Node.ID) is not { Masks: >= 0 } s_Data)
                    {
                        ++s_Unread;
                        continue;
                    }

                    (s_Streamed, s_Offset) = (s_Data.Bytes, s_Data.Masks);
                }

                var s_Size = (m_Mask.TreeCoverage[2] - m_Mask.TreeCoverage[0]) / (1 << s_Node.ID.Level);
                var s_Out = new TerrainMaskNode
                {
                    Level = s_Node.ID.Level,
                    IndexX = s_Node.ID.IndexX,
                    IndexY = s_Node.ID.IndexY,
                    MinX = m_Mask.TreeCoverage[0] + s_Node.ID.IndexX * s_Size,
                    MinZ = m_Mask.TreeCoverage[1] + s_Node.ID.IndexY * s_Size,
                };
                s_Out.MaxX = s_Out.MinX + s_Size;
                s_Out.MaxZ = s_Out.MinZ + s_Size;

                foreach (var s_Subtile in s_Node.Subtiles)
                {
                    byte[]? s_Samples = null;
                    if (!s_Subtile.IsFull)
                    {
                        if (s_Streamed is not null)
                        {
                            s_Samples = s_Streamed.AsSpan(s_Offset, s_TileBytes).ToArray();
                            s_Offset += s_TileBytes;
                        }
                        else if (s_Subtile.Samples.Length == s_TileBytes)
                        {
                            s_Samples = s_Subtile.Samples;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    s_Out.Layers.Add(new TerrainLayerMask
                    {
                        Layer = s_Subtile.TerrainLayerIndex,
                        MinX = s_Subtile.WorldCoverage[0],
                        MinZ = s_Subtile.WorldCoverage[1],
                        MaxX = s_Subtile.WorldCoverage[2],
                        MaxZ = s_Subtile.WorldCoverage[3],
                        Samples = s_Samples,
                    });
                }

                p_Surface.MaskNodes.Add(s_Out);
            }

            if (s_Unread > 0)
                p_Surface.Warnings.Add($"{s_Unread} terrain mask nodes have no data in the chunks: their layers come from coarser nodes.");
        }
    }
}
