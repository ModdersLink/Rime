using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// Reads a streaming tree's heights and layer masks for drawing.
/// </summary>
/// <remarks>
/// A node's data is either in the tree (embedded heights, persistent masks) or in the streamed chunks, laid out as
/// <see cref="TerrainChunkLayout"/> says.
/// </remarks>
public class TerrainSurfaceReader : ITerrainSurface
{
    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>This engine's streaming tree.</summary>
    protected virtual TerrainStreamingTree CreateTree() => new();

    public bool ReadSurface(IResourceObject p_StreamingTree, IEngineMounter p_Mounter, out TerrainSurface? p_Surface)
    {
        return ReadSurface(p_StreamingTree.ReadAll(), p_Id => p_Mounter.ReadChunk(p_Id), out p_Surface);
    }

    public bool ReadSurface(byte[] p_StreamingTree, Func<GUID, byte[]?> p_ReadChunk, out TerrainSurface? p_Surface)
    {
        p_Surface = null;

        var s_Tree = CreateTree();
        s_Tree.Deserialize(p_StreamingTree);

        if (s_Tree.HeightfieldTree is not { HeightfieldRootNode: { } s_Root } s_Heightfield)
            return false;

        var s_Reader = new Reader(s_Tree, s_Heightfield, p_ReadChunk);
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

        s_Surface.MissingChunks = s_Reader.MissingChunks;
        s_Surface.Warnings.InsertRange(0, s_Reader.Warnings);
        return true;
    }

    private sealed class Reader
    {
        private readonly TerrainMaskTree? m_Mask;
        private readonly Dictionary<RasterTreeNode, ArraySegment<byte>> m_Streamed;
        private readonly List<GUID> m_Missing = new();
        private readonly int m_HeightBytes;

        public int MissingChunks => m_Missing.Count;

        public List<string> Warnings { get; } = new();

        public Reader(TerrainStreamingTree p_Tree, HeightfieldTreeBase p_Heightfield, Func<GUID, byte[]?> p_ReadChunk)
        {
            m_Mask = p_Tree.TerrainMaskTree as TerrainMaskTree;
            m_HeightBytes = (int)(p_Heightfield.NodeSamplesPerSide * p_Heightfield.NodeSamplesPerSide * 2);
            m_Streamed = TerrainChunkLayout.ReadStreamed(p_Tree, p_ReadChunk, m_Missing, Warnings);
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
            ReadOnlySpan<byte> s_Bytes;
            if (p_Node.EmbeddedData.Length == m_HeightBytes)
                s_Bytes = p_Node.EmbeddedData;
            else if (m_Streamed.TryGetValue(p_Node, out var s_Streamed))
                s_Bytes = s_Streamed.AsSpan(0, m_HeightBytes);
            else
                return null;

            var s_Heights = new ushort[m_HeightBytes / 2];
            s_Bytes.CopyTo(System.Runtime.InteropServices.MemoryMarshal.AsBytes(s_Heights.AsSpan()));
            return s_Heights;
        }

        public void ReadMasks(TerrainSurface p_Surface)
        {
            if (m_Mask is null)
                return;

            var s_TileBytes = (int)(m_Mask.TileSamplesPerSide * m_Mask.TileSamplesPerSide);
            p_Surface.MaskSamplesPerSide = (int)m_Mask.TileSamplesPerSide;

            var s_Unread = 0;
            foreach (var s_Node in m_Mask.Nodes.OrderBy(p_N => p_N.ID.Level))
            {
                if (s_Node.HasBeenPruned || s_Node.Subtiles.Count == 0)
                    continue;

                ArraySegment<byte> s_Streamed = default;
                if (!s_Node.Persistent && s_Node.Subtiles.Any(p_S => !p_S.IsFull) && !m_Streamed.TryGetValue(s_Node, out s_Streamed))
                {
                    ++s_Unread;
                    continue;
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

                var s_Offset = 0;
                foreach (var s_Subtile in s_Node.Subtiles)
                {
                    byte[]? s_Samples = null;
                    if (!s_Subtile.IsFull)
                    {
                        s_Samples = s_Node.Persistent ? s_Subtile.Samples : s_Streamed.AsSpan(s_Offset, s_TileBytes).ToArray();
                        s_Offset += s_TileBytes;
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
