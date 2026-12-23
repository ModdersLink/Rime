using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Destruction;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMaterial;
using RimeLib.Terrain.Resources;
using static RimeLib.Terrain.Frostbite2_0.TerrainCodec;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// <see cref="TerrainLayers"/> as a Frostbite 2 terrain streaming tree and its chunks.
/// </summary>
/// <remarks>
/// Encode builds the heightfield and the material tree with the engine's own pipelines
/// (<see cref="TerrainHeightfieldBuilder"/>, <see cref="TerrainMaterialTreeBuilder"/>) and writes the mask, colour and
/// destruction trees as decoded. The streaming tree is the union of the heightfield, mask and colour trees. Every
/// streaming node has its own lod0 chunk and no lod1 chunk.
/// </remarks>
public class TerrainWriter : ITerrainWriter
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public (byte[] Tree, IReadOnlyList<(GUID Id, byte[] Data)> Chunks) Encode(TerrainLayers p_Layers, string p_TreeName)
    {
        // Frostbite 2 has no holes. A hole's samples go to zero and the occluder grids flat, so the terrain sinks
        // there and hides nothing behind it.
        if (p_Layers.Holes is { } s_Holes)
        {
            for (var i = 0; i < s_Holes.Length; ++i)
            {
                if (s_Holes[i])
                    p_Layers.Height.Samples[i] = 0;
            }
        }

        var s_Settings = p_Layers.Settings;
        var s_Built = BuildHeights(p_Layers);

        var s_Heightfield = new HeightfieldTree
        {
            ResourceAtlasSampleCountX = s_Settings.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = s_Settings.ResourceAtlasSampleCountY,
            PhysicsMetersPerSample = s_Settings.PhysicsMetersPerSample > 0
                ? (float)System.Math.Min(s_Settings.PhysicsMetersPerSample, p_Layers.Height.Spacing)
                : s_Settings.PhysicsMetersPerSample,
            PhysicsCropWidth = BitConverter.Int32BitsToSingle(s_Settings.PhysicsCropWidth),
            Ps3RsxHeightfieldEnable = s_Settings.Ps3RsxHeightfieldEnable,
            Ps3RsxHeightfieldCacheFraction = s_Settings.Ps3RsxHeightfieldCacheFraction,
        };
        s_Built.WriteTo(s_Heightfield);

        // The dedicated server loads every streamed node with heights, so its atlas holds them all.
        var s_Streamed = s_Built.StreamedNodeData.Count;
        s_Heightfield.PersistentDedicatedServerNodeCount = (uint)s_Streamed;
        s_Heightfield.PersistentNodeCount = s_Built.PersistentNodeCount + (uint)s_Streamed;

        var s_StockAtlasSide = System.Math.Max(s_Heightfield.ResourceAtlasSampleCountX, s_Heightfield.ResourceAtlasSampleCountY);
        var s_AtlasSide = ServerAtlasSide(s_StockAtlasSide, s_Heightfield.NodeSamplesPerSide, s_Heightfield.PersistentNodeCount);
        if (s_AtlasSide != s_StockAtlasSide)
        {
            s_Heightfield.ResourceAtlasSampleCountX = s_AtlasSide;
            s_Heightfield.ResourceAtlasSampleCountY = s_AtlasSide;
        }

        var s_Tree = new TerrainStreamingTree
        {
            UnblurredSamplesPerNodeSidePot = s_Settings.UnblurredSamplesPerNodeSidePot,
            TrackTextureDetailFalloff = s_Settings.TrackTextureDetailFalloff,
            InvisibleDetailReductionFactor = s_Settings.InvisibleDetailReductionFactor,
            OccludedDetailReductionFactor = s_Settings.OccludedDetailReductionFactor,
            ResourceBlurriness = s_Settings.ResourceBlurriness,
            FreeStreamingEnabled = s_Settings.FreeStreamingEnabled,
            RasterTrees = [s_Heightfield, null!, null!, null!, null!],
        };

        if (p_Layers.Masks is { } s_Masks)
            s_Tree.RasterTrees[(int)RasterTree.RasterTreeTypes.TerrainMaskTreeType] = EncodeMasks(s_Masks);
        if (p_Layers.Color is { } s_Color)
            s_Tree.RasterTrees[(int)RasterTree.RasterTreeTypes.TerrainColorTreeType] = EncodeColor(s_Color);
        if (p_Layers.Material is { } s_Material)
            s_Tree.RasterTrees[(int)RasterTree.RasterTreeTypes.TerrainMaterialTreeType] = EncodeMaterial(s_Material, s_Settings.MaterialNodeSamplesPerSide);
        if (p_Layers.Destruction is { } s_Destruction)
            s_Tree.RasterTrees[(int)RasterTree.RasterTreeTypes.DestructionDepthTreeType] = EncodeDestruction(s_Destruction);

        for (var s_Type = 0; s_Type < (int)RasterTree.RasterTreeTypes.RasterTreeTypeCount; ++s_Type)
        {
            if (s_Tree.RasterTrees[s_Type] is not null)
                s_Tree.RasterTreeOrder.Add((s_Type, null));
        }

        var s_Chunks = new List<(GUID, byte[])>();
        var s_Count = 0u;
        s_Tree.RootNode = StreamingNode(s_Tree, new QuadtreeNodeId(), s_Built.StreamedNodeData, p_Layers, p_TreeName, s_Chunks, ref s_Count);
        s_Tree.NodeCount = s_Count;

        if (!s_Tree.Serialize(out var s_Bytes))
            throw new InvalidDataException("The streaming tree could not be written.");

        return (s_Bytes, s_Chunks);
    }

    private const uint c_AtlasPagesMax = 16;
    private const uint c_AtlasSideMax = 8192;

    /// <summary>
    /// The atlas side, from the stock one up, whose pages hold every persistent node. The engine has room for 16 atlas
    /// pages (HeightfieldTreeAtlasData) and caps the side at 8192 samples. The dedicated server counts every streamed
    /// node as persistent, and a page holds (side / node samples)^2 nodes.
    /// </summary>
    private static uint ServerAtlasSide(uint p_StockSide, uint p_NodeSamplesPerSide, uint p_Persistent)
    {
        for (var s_Side = p_StockSide; s_Side <= c_AtlasSideMax; s_Side *= 2)
        {
            var s_Tiles = s_Side / p_NodeSamplesPerSide;
            var s_Rows = (p_Persistent + s_Tiles - 1) / s_Tiles;
            if ((s_Rows + s_Tiles - 1) / s_Tiles <= c_AtlasPagesMax)
                return s_Side;
        }

        throw new InvalidDataException($"{p_Persistent} nodes with heights do not fit the dedicated server's {c_AtlasPagesMax} atlas pages.");
    }

    /// <summary>
    /// The heightfield through the engine's pipeline: one source tile per node at the deepest disabled level (or the
    /// root), so that disabled nodes stay disabled, refined to the grid's spacing.
    /// </summary>
    private static HeightfieldBuildResult BuildHeights(TerrainLayers p_Layers)
    {
        var s_Map = p_Layers.Height;
        var s_Settings = p_Layers.Settings;
        var s_Intervals = (int)(s_Settings.NodeSamplesPerSide - 2 * s_Settings.NodeBorderWidth - 1);

        var s_Leaves = (s_Map.Width - 1) / s_Intervals;
        if (s_Map.Width != s_Map.Height || s_Leaves * s_Intervals != s_Map.Width - 1 || !BitOperations.IsPow2(s_Leaves))
            throw new InvalidDataException($"A {s_Map.Width}x{s_Map.Height} heightmap is not {s_Intervals} * 2^L + 1 samples on each side.");

        var s_SourceLevel = p_Layers.Disabled.Count == 0 ? 0 : p_Layers.Disabled.Max(p_D => p_D.Level);
        if (1 << s_SourceLevel > s_Leaves)
            throw new InvalidDataException($"The terrain disables nodes at level {s_SourceLevel}, finer than the heightmap's spacing.");

        var s_TileIntervals = (s_Map.Width - 1) >> s_SourceLevel;
        HeightfieldSourceNode Source(int p_Level, int p_X, int p_Y)
        {
            var s_Disabled = p_Layers.Disabled.Any(p_D => p_D.Level <= p_Level && p_D.IndexX == p_X >> (p_Level - p_D.Level) && p_D.IndexY == p_Y >> (p_Level - p_D.Level));
            if (p_Level < s_SourceLevel)
            {
                return new HeightfieldSourceNode
                {
                    Children = Enumerable.Range(0, 4)
                        .Select(i => Source(p_Level + 1, 2 * p_X + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], 2 * p_Y + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]))
                        .ToArray(),
                };
            }

            var s_Tile = new ushort[(s_TileIntervals + 1) * (s_TileIntervals + 1)];
            for (var z = 0; z <= s_TileIntervals; ++z)
                Array.Copy(s_Map.Samples, (p_Y * s_TileIntervals + z) * s_Map.Width + p_X * s_TileIntervals, s_Tile, z * (s_TileIntervals + 1), s_TileIntervals + 1);
            return new HeightfieldSourceNode { Samples = s_Tile, Usage = s_Disabled ? NodeUsage.Disabled : NodeUsage.Default };
        }

        var s_Root = Source(0, 0, 0);
        s_Root.WorldCoverage = [(float)s_Map.MinX, (float)s_Map.MinZ, (float)s_Map.MaxX, (float)s_Map.MaxZ];

        var s_Raster = new HeightfieldSourceRaster
        {
            DataSamplesPerNodeSide = (uint)s_TileIntervals + 1,
            TileSamplesPerNodeSide = (uint)s_TileIntervals + 1,
            MaxHeight = s_Settings.WorldSizeY,
            Root = s_Root,
        };

        return TerrainHeightfieldBuilder.Build(s_Raster, new HeightfieldTreeSettings
        {
            HeightfieldTileBorderWidth = s_Settings.NodeBorderWidth,
            HeightfieldBlurriness = (uint)s_Settings.ResourceBlurrinessFactorExponent,
            StreamingTileSamplesPerSide = (uint)s_Intervals << s_Settings.ResourceBlurrinessFactorExponent,
            SkipLevels = 0,
            BuildMode = BuildMode.InlinePersistentStreamRest,
            DensityMapEnable = false,
            DisabledNodesKeepData = true,
            HeightfieldMaxFilterEnable = false,
            OccluderGridsEnable = p_Layers.Holes is null,
        });
    }

    private static TerrainMaskTree EncodeMasks(TerrainMaskLayers p_Masks)
    {
        var s_Tree = new TerrainMaskTree
        {
            TileSamplesPerSide = (uint)p_Masks.TileSamplesPerSide,
            TilesPerNodeSide = (uint)p_Masks.TilesPerNodeSide,
            ResourceAtlasSampleCountX = p_Masks.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Masks.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Masks.BlurrinessFactorExponent,
            TreeCoverage = (float[])p_Masks.Coverage.Clone(),
            NodeCount = (uint)p_Masks.Nodes.Count,
            SubtileCount = p_Masks.SubtileCount,
            PersistentNonTrivialSubtileCount = p_Masks.PersistentNonTrivialSubtileCount,
        };

        var s_Nodes = p_Masks.Nodes.ToDictionary(p_N => new TerrainNodeId(p_N.Level, p_N.IndexX, p_N.IndexY));
        s_Tree.RootNode = Build<TerrainMaskTree.Node>(new QuadtreeNodeId(), p_Id => s_Nodes.TryGetValue(Id(p_Id), out var s_In)
            ? new TerrainMaskTree.Node
            {
                HasBeenPruned = s_In.Pruned,
                Persistent = s_In.Persistent,
                NonTrivialSubtileCount = (ushort)s_In.NonTrivialSubtileCount,
                NonTrivialPersistentSubtileCountRecursive = (ushort)s_In.NonTrivialPersistentSubtileCountRecursive,
                Subtiles = s_In.Layers.Select(p_L => new TerrainMaskTree.Subtile
                {
                    TerrainLayerIndex = (byte)p_L.Layer,
                    WorldCoverage = [p_L.MinX, p_L.MinZ, p_L.MaxX, p_L.MaxZ],
                    IsLeaf = p_L.IsLeaf,
                    IsFull = p_L.Samples is null,
                    HighResolutionCoverageGridStack = p_L.CoverageGridStack,
                    Samples = p_L.Samples ?? [],
                }).ToList(),
            }
            : null);
        s_Tree.Nodes.AddRange(Walk<TerrainMaskTree.Node>(s_Tree.RootNode));
        return s_Tree;
    }

    private static TerrainColorTree EncodeColor(TerrainColorLayer p_Color)
    {
        var s_Nodes = p_Color.Nodes.ToDictionary(p_N => new TerrainNodeId(p_N.Level, p_N.IndexX, p_N.IndexY));
        return new TerrainColorTree
        {
            NodeSamplesPerSide = p_Color.NodeSamplesPerSide,
            TileBorderWidth = p_Color.TileBorderWidth,
            ResourceAtlasSampleCountX = p_Color.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Color.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Color.BlurrinessFactorExponent,
            TreeCoverage = (float[])p_Color.Coverage.Clone(),
            AtlasTextureFormat = p_Color.AtlasTextureFormat,
            SourceTexturesChannelCount = p_Color.SourceTexturesChannelCount,
            NodeCount = (uint)p_Color.Nodes.Count,
            PersistentNodeCount = (uint)p_Color.Nodes.Count(p_N => p_N.Persistent && p_N.Bc1 is not null),
            RootNode = Build<TerrainColorTree.Node>(new QuadtreeNodeId(), p_Id => s_Nodes.TryGetValue(Id(p_Id), out var s_In)
                ? new TerrainColorTree.Node
                {
                    HasBeenPruned = s_In.Pruned,
                    HasData = s_In.Bc1 is not null,
                    HasPersistent = s_In.Persistent,
                    Samples = s_In.Persistent ? s_In.Bc1 ?? [] : [],
                }
                : null),
        };
    }

    private static DestructionDepthTree EncodeDestruction(TerrainDestructionLayer p_Destruction)
    {
        var s_Nodes = p_Destruction.Nodes.ToDictionary(p_N => new TerrainNodeId(p_N.Level, p_N.IndexX, p_N.IndexY));
        var s_Tree = new DestructionDepthTree
        {
            NodeSamplesPerSide = p_Destruction.NodeSamplesPerSide,
            BlurrinessFactorExponent = p_Destruction.BlurrinessFactorExponent,
            BlurrinessFactor = 1u << p_Destruction.BlurrinessFactorExponent,
            NodeCount = (uint)p_Destruction.Nodes.Count,
            PersistentNodeCount = (uint)p_Destruction.Nodes.Count(p_N => p_N.HasData && p_N.Persistent),
            LevelMax = p_Destruction.LevelMax,
            NodeBorderWidth = p_Destruction.NodeBorderWidth,
            RootNode = Build<DestructionDepthTreeNode>(new QuadtreeNodeId(), p_Id => s_Nodes.TryGetValue(Id(p_Id), out var s_In)
                ? new DestructionDepthTreeNode { HasData = s_In.HasData, HasPersistent = s_In.Persistent, RleData = s_In.Rle, LineSizes = s_In.LineSizes }
                : null),
        };
        s_Tree.TreeCoverage.min.x = p_Destruction.Coverage[0];
        s_Tree.TreeCoverage.min.y = p_Destruction.Coverage[1];
        s_Tree.TreeCoverage.max.x = p_Destruction.Coverage[2];
        s_Tree.TreeCoverage.max.y = p_Destruction.Coverage[3];
        s_Tree.Nodes.AddRange(Walk<DestructionDepthTreeNode>(s_Tree.RootNode).Where(p_N => p_N.HasData && p_N.HasPersistent));
        return s_Tree;
    }

    /// <summary>
    /// The material tree through the engine's pipeline: one source tile per node at the image's level, a tile that no
    /// node covered disabled.
    /// </summary>
    private static TerrainMaterialTree EncodeMaterial(TerrainImage p_Image, int p_PerNode)
    {
        var s_PerNode = p_PerNode;
        var s_Tiles = p_Image.Width / s_PerNode;
        if (p_Image.Height != p_Image.Width || s_Tiles * s_PerNode != p_Image.Width || !BitOperations.IsPow2(s_Tiles))
            throw new InvalidDataException($"A {p_Image.Width}x{p_Image.Height} material image is not {s_PerNode} * 2^L samples on each side.");

        var s_Palette = new List<uint>(p_Image.Palette ?? []);
        var s_Background = p_Image.BackgroundMaterial ?? 0;
        byte? s_BackgroundIndex = null;

        var s_MinX = p_Image.MinX - p_Image.Spacing / 2;
        var s_MinZ = p_Image.MinZ - p_Image.Spacing / 2;
        var s_Root = new PhysicsMaterialsSourceNode
        {
            WorldCoverage = [(float)s_MinX, (float)s_MinZ, (float)(s_MinX + p_Image.Width * p_Image.Spacing), (float)(s_MinZ + p_Image.Width * p_Image.Spacing)],
        };

        void Fill(PhysicsMaterialsSourceNode p_Node, int p_Level, int p_X, int p_Y)
        {
            if (1 << p_Level < s_Tiles)
            {
                var s_Children = p_Node.Split();
                for (var i = 0; i < 4; ++i)
                    Fill(s_Children[i], p_Level + 1, 2 * p_X + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], 2 * p_Y + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]);
                return;
            }

            var s_Samples = new ushort[s_PerNode * s_PerNode];
            var s_Any = false;
            for (var z = 0; z < s_PerNode; ++z)
            for (var x = 0; x < s_PerNode; ++x)
            {
                var s_Index = p_Image.Samples[(p_Y * s_PerNode + z) * p_Image.Width + p_X * s_PerNode + x];
                if (s_Index == TerrainImage.Background)
                {
                    // Inside a node every sample needs a material; the background takes a palette entry.
                    s_BackgroundIndex ??= PaletteIndex(s_Palette, s_Background);
                    s_Index = s_BackgroundIndex.Value;
                }
                else
                {
                    s_Any = true;
                }

                s_Samples[z * s_PerNode + x] = s_Index;
            }

            if (s_Any)
                p_Node.Samples = s_Samples;
            else
                p_Node.Usage = NodeUsage.Disabled;
        }

        Fill(s_Root, 0, 0, 0);

        var s_Raster = new PhysicsMaterialsSourceRaster
        {
            DataSamplesPerNodeSide = (uint)s_PerNode,
            TileSamplesPerNodeSide = (uint)s_PerNode,
            Materials = s_Palette.Select(TerrainMaterialRef.FromPacked).ToList(),
            Root = s_Root,
        };

        var s_Result = TerrainMaterialTreeBuilder.Build(s_Raster, p_M => p_M.Packed!.Value, TerrainMaterialRef.FromPacked(s_Background),
            s_Background, new TerrainMaterialTreeSettings { TargetTileSamplesPerSide = (uint)s_PerNode });

        var s_Tree = new TerrainMaterialTree();
        s_Result.WriteTo(s_Tree);
        return s_Tree;
    }

    private static byte PaletteIndex(List<uint> p_Palette, uint p_Material)
    {
        var s_Index = p_Palette.IndexOf(p_Material);
        if (s_Index >= 0)
            return (byte)s_Index;

        if (p_Palette.Count >= TerrainMaterialTreeBuilder.MaxMaterials)
            throw new InvalidDataException($"The terrain holds at most {TerrainMaterialTreeBuilder.MaxMaterials} physical materials.");

        p_Palette.Add(p_Material);
        return (byte)(p_Palette.Count - 1);
    }

    /// <summary>A raster tree from the nodes <paramref name="p_Make"/> gives by id; a node has children when its first child exists.</summary>
    private static T Build<T>(QuadtreeNodeId p_Id, Func<QuadtreeNodeId, T?> p_Make) where T : RasterTreeNode
    {
        var s_Node = p_Make(p_Id) ?? throw new InvalidDataException($"The raster tree has no node {p_Id.Level} ({p_Id.IndexX}, {p_Id.IndexY}).");
        s_Node.ID = p_Id;
        if (p_Make(p_Id.Child(0)) is not null)
            s_Node.Children = Enumerable.Range(0, 4).Select(i => (RasterTreeNode)Build(p_Id.Child(i), p_Make)).ToArray();
        return s_Node;
    }

    /// <summary>
    /// The streaming node with <paramref name="p_Id"/> and its children: a node wherever a streamed tree has one. Its
    /// lod0 chunk holds each streamed tree's data of the node, in type order.
    /// </summary>
    private static HeightfieldNode StreamingNode(TerrainStreamingTree p_Tree, QuadtreeNodeId p_Id, Dictionary<QuadtreeNodeId, byte[]> p_Heights,
        TerrainLayers p_Layers, string p_TreeName, List<(GUID, byte[])> p_Chunks, ref uint p_Count)
    {
        ++p_Count;
        var s_Node = new HeightfieldNode { ID = p_Id };
        if (p_Tree.HeightfieldTree!.TryFindNode(p_Id) is { } s_Height)
            s_Node.TreeNode = s_Height;

        using var s_Chunk = new MemoryStream();
        var s_HasChildren = false;
        for (var s_Type = RasterTree.RasterTreeTypes.HeightfieldTreeType; s_Type < RasterTree.RasterTreeTypes.StreamableRasterTreeTypeCount; ++s_Type)
        {
            if (p_Tree.RasterTrees[(int)s_Type] is not { } s_Raster || TerrainChunkLayout.Find(s_Raster.RootNode, p_Id) is not { } s_RasterNode)
                continue;

            s_HasChildren |= s_RasterNode.Children.Length > 0;
            if (!TerrainChunkLayout.IsStreamable(s_Raster, s_RasterNode))
                continue;

            switch (s_RasterNode)
            {
                case HeightfieldTreeNode:
                    s_Chunk.Write(p_Heights[p_Id]);
                    break;
                case TerrainMaskTree.Node s_Mask:
                    foreach (var s_Subtile in s_Mask.Subtiles.Where(p_S => !p_S.IsFull))
                        s_Chunk.Write(s_Subtile.Samples);
                    break;
                case TerrainColorTree.Node:
                    s_Chunk.Write(p_Layers.Color!.Nodes.First(p_N => p_N.Level == p_Id.Level && p_N.IndexX == p_Id.IndexX && p_N.IndexY == p_Id.IndexY).Bc1);
                    break;
            }
        }

        if (s_Chunk.Length > 0)
        {
            var s_Bytes = s_Chunk.ToArray();
            if (TerrainChunkLayout.Create(p_Tree, s_Node, false, s_Bytes.Length, out var s_Error) is null)
                throw new InvalidDataException(s_Error);

            s_Node.Lod0ChunkSize = (uint)s_Bytes.Length;
            s_Node.Lod0ChunkID = ChunkId(p_TreeName, p_Id, s_Bytes);
            p_Chunks.Add((s_Node.Lod0ChunkID, s_Bytes));
        }

        s_Node.PersistentDedicatedServer = s_Node.TreeNode is { HasData: true, Disabled: false };

        if (s_HasChildren)
        {
            s_Node.Children = new HeightfieldNode[4];
            for (var i = 0; i < 4; ++i)
                s_Node.Children[i] = StreamingNode(p_Tree, p_Id.Child(i), p_Heights, p_Layers, p_TreeName, p_Chunks, ref p_Count);
        }

        return s_Node;
    }

    /// <summary>The same for the same tree, node and bytes, so rebuilds keep their ids, and apart from every stock id.</summary>
    private static GUID ChunkId(string p_TreeName, QuadtreeNodeId p_Id, byte[] p_Bytes)
    {
        byte[] s_Input = [.. Encoding.UTF8.GetBytes(p_TreeName.ToLowerInvariant()), p_Id.Level, .. BitConverter.GetBytes(p_Id.IndexX), .. BitConverter.GetBytes(p_Id.IndexY), .. p_Bytes];
        return new GUID(new Guid(MD5.HashData(s_Input)));
    }
}
