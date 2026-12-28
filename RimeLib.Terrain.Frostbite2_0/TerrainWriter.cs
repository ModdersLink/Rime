using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Math;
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
/// streaming node has a lod0 chunk, shared by the nodes with the same data, and no lod1 chunk. The nodes of the game that an
/// edit does not change keep both of their chunks (<see cref="GameTerrain"/>).
/// </remarks>
public class TerrainWriter : ITerrainWriter
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) Encode(TerrainLayers p_Layers, string p_TreeName) =>
        Encode(p_Layers, p_TreeName, null);

    public (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) EncodeEdited(TerrainLayers p_Layers, string p_TreeName,
        byte[] p_Tree, TerrainHeightmap p_Height, Func<GUID, byte[]?> p_ReadChunk) =>
        Encode(p_Layers, p_TreeName, new GameTerrain(p_Tree, p_Height, p_ReadChunk));

    private static (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) Encode(TerrainLayers p_Layers, string p_TreeName, GameTerrain? p_Game)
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
        var s_Heights = EncodeHeights(p_Layers, p_Game, out var s_Heightfield);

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

        byte[] StreamedData(RasterTreeNode p_Node) => p_Node switch
        {
            HeightfieldTreeNode => s_Heights(p_Node.ID),
            TerrainMaskTree.Node s_Mask => s_Mask.Subtiles.Where(p_S => !p_S.IsFull).SelectMany(p_S => p_S.Samples).ToArray(),
            TerrainColorTree.Node => p_Layers.Color!.Nodes.First(p_N => p_N.Level == p_Node.ID.Level && p_N.IndexX == p_Node.ID.IndexX && p_N.IndexY == p_Node.ID.IndexY).Bc1!,
            _ => [],
        };

        p_Game?.Compare(s_Tree, StreamedData);

        var s_Chunks = new Dictionary<GUID, TerrainChunk>();
        s_Tree.RootNode = StreamingNode(s_Tree, new QuadtreeNodeId(), StreamedData, p_TreeName, s_Chunks, p_Game, p_Game?.Tree.RootNode);
        s_Tree.NodeCount = (uint)StreamingNodes(s_Tree.RootNode).Count();
        if (p_Game is not null)
            SetServerNodes(s_Heightfield, ServerHeightNodes(s_Tree));

        if (!s_Tree.Serialize(out var s_Bytes))
            throw new InvalidDataException("The streaming tree could not be written.");

        return (s_Bytes, s_Chunks.Values.ToList());
    }

    /// <summary>
    /// The heightfield tree, and what gives the data of its streamed nodes. Without the game's terrain it gives a node's
    /// data once and drops it, because the heights of a whole map in both forms take much memory.
    /// </summary>
    private static Func<QuadtreeNodeId, byte[]> EncodeHeights(TerrainLayers p_Layers, GameTerrain? p_Game, out HeightfieldTree p_Tree)
    {
        var s_Settings = p_Layers.Settings;
        var s_Built = BuildHeights(p_Layers, p_Layers.Height, p_Game);

        p_Tree = new HeightfieldTree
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
        s_Built.WriteTo(p_Tree);

        if (p_Game is not null)
        {
            var s_Heights = p_Game.KeepHeights(BuildHeights(p_Layers, p_Game.Height, p_Game), s_Built, p_Tree);
            return p_Id => s_Heights[p_Id];
        }

        var s_Spare = p_Layers.DetailArea is null ? 0 : SpareNodes(s_Built);
        p_Tree.NodeCount += s_Spare;
        p_Tree.PersistentNodeCount += s_Spare;

        // The dedicated server loads every streamed node with heights, so its atlas holds them all.
        SetServerNodes(p_Tree, (uint)s_Built.StreamedNodes.Count);

        var s_Streamed = s_Built.StreamedNodes;
        return p_Id => s_Streamed.Remove(p_Id, out var s_Node) ? s_Node.NodeData : throw new InvalidDataException($"The heights of node {p_Id.Level} ({p_Id.IndexX}, {p_Id.IndexY}) are read twice.");
    }

    /// <summary>
    /// Counts the streamed height nodes that the dedicated server loads and keeps, and makes the atlas large enough for them.
    /// </summary>
    private static void SetServerNodes(HeightfieldTree p_Tree, uint p_Count)
    {
        p_Tree.PersistentNodeCount += p_Count - p_Tree.PersistentDedicatedServerNodeCount;
        p_Tree.PersistentDedicatedServerNodeCount = p_Count;

        var s_StockAtlasSide = System.Math.Max(p_Tree.ResourceAtlasSampleCountX, p_Tree.ResourceAtlasSampleCountY);
        var s_AtlasSide = ServerAtlasSide(s_StockAtlasSide, p_Tree.NodeSamplesPerSide, p_Tree.PersistentNodeCount);
        if (s_AtlasSide != s_StockAtlasSide)
        {
            p_Tree.ResourceAtlasSampleCountX = s_AtlasSide;
            p_Tree.ResourceAtlasSampleCountY = s_AtlasSide;
        }
    }

    /// <summary>How many height nodes are in the chunks that the dedicated server loads.</summary>
    private static uint ServerHeightNodes(TerrainStreamingTree p_Tree)
    {
        var s_Count = 0;
        foreach (var s_Node in StreamingNodes(p_Tree.RootNode).Where(p_N => p_N.PersistentDedicatedServer))
        {
            foreach (var (s_IsLod1, s_Size) in new[] { (false, s_Node.Lod0ChunkSize), (true, s_Node.Lod1ChunkSize) })
            {
                if (s_Size == 0)
                    continue;

                var s_Layout = TerrainChunkLayout.Create(p_Tree, s_Node, s_IsLod1, (int)s_Size, out var s_Error) ?? throw new InvalidDataException(s_Error);
                s_Count += s_Layout.Entries.Count(p_E => p_E.Type == RasterTree.RasterTreeTypes.HeightfieldTreeType);
            }
        }

        return (uint)s_Count;
    }

    private static IEnumerable<HeightfieldNode> StreamingNodes(HeightfieldNode p_Node) =>
        p_Node.Children.SelectMany(StreamingNodes).Prepend(p_Node);

    private const uint c_SpareNodesMax = 4096;
    private const uint c_NodesMax = ushort.MaxValue;

    /// <summary>
    /// How many nodes the tree counts more than it has. The engine takes the finer nodes from them that a crater needs
    /// on ground that <see cref="IsEnough"/> made coarse.
    /// </summary>
    private static uint SpareNodes(HeightfieldBuildResult p_Built)
    {
        var s_FullTree = ((4u << (int)(2 * p_Built.LevelMax)) - 1) / 3;
        var s_Spare = System.Math.Min(c_SpareNodesMax, s_FullTree - p_Built.NodeCount);
        return System.Math.Min(s_Spare, c_NodesMax - p_Built.NodeCount) & ~3u;
    }

    private const uint c_AtlasPagesMax = 18;
    private const uint c_AtlasSideMax = 8192;

    /// <summary>
    /// The atlas side, from the stock one up, whose pages hold every persistent node. The engine has room for 18 atlas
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
    /// The heightfield through the engine's pipeline: one source tile per node, down to the grid's spacing or, with a
    /// detail area, to a node whose samples are enough. The first node of each level always has children, because the
    /// engine takes the spacing of the ground from the deepest node. An edited terrain of the game keeps the game's
    /// leaves where the heights are the game's.
    /// </summary>
    private static HeightfieldBuildResult BuildHeights(TerrainLayers p_Layers, TerrainHeightmap p_Map, GameTerrain? p_Game)
    {
        var s_Settings = p_Layers.Settings;
        var s_Intervals = (int)(s_Settings.NodeSamplesPerSide - 2 * s_Settings.NodeBorderWidth - 1);

        var s_Leaves = (p_Map.Width - 1) / s_Intervals;
        if (p_Map.Width != p_Map.Height || s_Leaves * s_Intervals != p_Map.Width - 1 || !BitOperations.IsPow2(s_Leaves))
            throw new InvalidDataException($"A {p_Map.Width}x{p_Map.Height} heightmap is not {s_Intervals} * 2^L + 1 samples on each side.");

        var s_SourceLevel = p_Layers.Disabled.Count == 0 ? 0 : p_Layers.Disabled.Max(p_D => p_D.Level);
        if (1 << s_SourceLevel > s_Leaves)
            throw new InvalidDataException($"The terrain disables nodes at level {s_SourceLevel}, finer than the heightmap's spacing.");

        HeightfieldSourceNode Source(int p_Level, int p_X, int p_Y)
        {
            var s_NodeIntervals = (p_Map.Width - 1) >> p_Level;
            var s_Step = s_NodeIntervals / s_Intervals;
            var s_First = p_Y * s_NodeIntervals * p_Map.Width + p_X * s_NodeIntervals;
            var s_IsLeaf = s_Step == 1 || p_Game?.IsLeaf(p_Map, p_Level, p_X, p_Y) == true || (p_Level >= s_SourceLevel && (p_X | p_Y) != 0 && IsEnough(p_Map, s_First, s_Intervals, s_Step, p_Layers.DetailArea));
            if (!s_IsLeaf)
            {
                return new HeightfieldSourceNode
                {
                    Children = Enumerable.Range(0, 4)
                        .Select(i => Source(p_Level + 1, 2 * p_X + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], 2 * p_Y + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]))
                        .ToArray(),
                };
            }

            var s_Disabled = p_Layers.Disabled.Any(p_D => p_D.Level <= p_Level && p_D.IndexX == p_X >> (p_Level - p_D.Level) && p_D.IndexY == p_Y >> (p_Level - p_D.Level));
            return new HeightfieldSourceNode { Samples = Tile, Usage = s_Disabled ? NodeUsage.Disabled : NodeUsage.Default };

            ushort[] Tile()
            {
                var s_Tile = new ushort[(s_Intervals + 1) * (s_Intervals + 1)];
                for (var z = 0; z <= s_Intervals; ++z)
                for (var x = 0; x <= s_Intervals; ++x)
                    s_Tile[z * (s_Intervals + 1) + x] = p_Map.Samples[s_First + (z * p_Map.Width + x) * s_Step];

                return s_Tile;
            }
        }

        var s_Root = Source(0, 0, 0);
        s_Root.WorldCoverage = [(float)p_Map.MinX, (float)p_Map.MinZ, (float)p_Map.MaxX, (float)p_Map.MaxZ];

        var s_Raster = new HeightfieldSourceRaster
        {
            DataSamplesPerNodeSide = (uint)s_Intervals + 1,
            TileSamplesPerNodeSide = (uint)s_Intervals + 1,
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

    /// <summary>The most a coarser node may change the ground inside the detail area, in metres.</summary>
    private const float c_HeightError = 0.05f;

    /// <summary>What the height error grows by per metre of distance from the area: about one pixel.</summary>
    private const float c_HeightErrorSlope = 0.001f;

    /// <summary>The coarsest node inside the detail area. A crater on a coarser one needs too many finer nodes.</summary>
    private const int c_DetailStepMax = 8;

    /// <summary>
    /// Whether every <paramref name="p_Step"/>th sample is enough for a node: the other samples lie on the surface between
    /// them as far as one can see from the detail area.
    /// </summary>
    private static bool IsEnough(TerrainHeightmap p_Map, int p_First, int p_Intervals, int p_Step, double[]? p_DetailArea)
    {
        if (p_DetailArea is not [var s_MinX, var s_MinZ, var s_MaxX, var s_MaxZ])
            return false;

        var s_NodeX = p_Map.MinX + p_First % p_Map.Width * p_Map.Spacing;
        var s_NodeZ = p_Map.MinZ + p_First / p_Map.Width * p_Map.Spacing;
        var s_Size = p_Intervals * p_Step * p_Map.Spacing;
        var s_DistanceX = System.Math.Max(0, System.Math.Max(s_NodeX - s_MaxX, s_MinX - s_NodeX - s_Size));
        var s_DistanceZ = System.Math.Max(0, System.Math.Max(s_NodeZ - s_MaxZ, s_MinZ - s_NodeZ - s_Size));
        var s_Distance = (float)double.Hypot(s_DistanceX, s_DistanceZ);
        if (s_Distance == 0 && p_Step > c_DetailStepMax)
            return false;

        var s_Limit = (c_HeightError + c_HeightErrorSlope * s_Distance) / p_Map.HeightScale;

        for (var z = 0; z <= p_Intervals * p_Step; ++z)
        {
            var s_Cell = System.Math.Min(z / p_Step, p_Intervals - 1);
            var s_Above = p_First + s_Cell * p_Step * p_Map.Width;
            var s_Below = s_Above + p_Step * p_Map.Width;
            var s_Row = p_First + z * p_Map.Width;
            var s_Z = (float)z / p_Step - s_Cell;
            var s_Left = Corner(0);

            for (var x = 0; x < p_Intervals * p_Step; x += p_Step)
            {
                var s_Right = Corner(x + p_Step);

                for (var i = 0; i <= p_Step; ++i)
                {
                    var s_Height = s_Left + (s_Right - s_Left) * i / p_Step;
                    if (MathF.Abs(s_Height - p_Map.Samples[s_Row + x + i]) > s_Limit)
                        return false;
                }

                s_Left = s_Right;
            }

            float Corner(int p_X) => StableMath.Lerp(Rounded(s_Above + p_X), Rounded(s_Below + p_X), s_Z);
        }

        return true;

        // As the pipeline rounds the heights of a coarser node.
        ushort Rounded(int p_Index) => (ushort)((p_Map.Samples[p_Index] + p_Step / 2) & -p_Step);
    }

    public TerrainMaskLayers PaintGround(TerrainMaskLayers p_Ground, IReadOnlyDictionary<int, TerrainImage> p_Cover,
        IEnumerable<IReadOnlyList<int>> p_Combinations)
    {
        var s_Lowest = p_Ground.Nodes[0].Layers[0].Layer;
        var s_Combinations = p_Combinations.Select(p_C => p_C.Aggregate(0, (p_Bits, p_Layer) => p_Bits | 1 << p_Layer)).ToArray();
        var s_Side = p_Ground.TileSamplesPerSide - 2;

        TerrainMaskSourceNode Paint(double p_MinX, double p_MinZ, double p_Size, TerrainImage p_Mask)
        {
            var s_Spacing = p_Size / s_Side;
            if (!IsCovered(p_Mask, p_MinX, p_MinZ, p_Size))
                return new TerrainMaskSourceNode();

            if (s_Spacing > p_Mask.Spacing)
            {
                return new TerrainMaskSourceNode
                {
                    Children = Enumerable.Range(0, 4)
                        .Select(i => Paint(p_MinX + p_Size / 2 * QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], p_MinZ + p_Size / 2 * QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i], p_Size / 2, p_Mask))
                        .ToArray(),
                };
            }

            var s_Image = new TerrainImage
            {
                Width = s_Side,
                Height = s_Side,
                MinX = p_MinX + s_Spacing / 2,
                MinZ = p_MinZ + s_Spacing / 2,
                Spacing = s_Spacing,
                Samples = new byte[s_Side * s_Side],
            };
            Sample(p_Mask, s_Image);
            return new TerrainMaskSourceNode { Samples = s_Image.Samples };
        }

        var s_Coverage = p_Ground.Coverage;
        var s_Layers = new List<TerrainMaskLayer>();
        for (var i = 0; i <= BitOperations.Log2((uint)s_Combinations.Max()); ++i)
        {
            var s_Mask = p_Cover.GetValueOrDefault(i);
            s_Layers.Add(new TerrainMaskLayer
            {
                Name = i.ToString(),
                OpaqueMaskEnable = false,
                LayerType = i == s_Lowest ? TerrainMaskTreeBuilder.LayerType.IgnoreMask : TerrainMaskTreeBuilder.LayerType.Masked,
                MaskRaster = i == s_Lowest || s_Mask == null ? null : new TerrainMaskSourceRaster
                {
                    WorldCoverageMinX = s_Coverage[0],
                    WorldCoverageMinZ = s_Coverage[1],
                    WorldCoverageMaxX = s_Coverage[2],
                    WorldCoverageMaxZ = s_Coverage[3],
                    DataSamplesPerNodeSide = (uint)s_Side,
                    TileSamplesPerNodeSide = (uint)s_Side,
                    Root = Paint(s_Coverage[0], s_Coverage[1], s_Coverage[2] - s_Coverage[0], s_Mask),
                },
            });
        }

        var s_Settings = TerrainMaskTreeSettings.FromTemplate(EncodeMasks(p_Ground));
        s_Settings.MaskThreshold = 0;

        var s_Tree = new TerrainMaskTree();
        var s_Built = TerrainMaskTreeBuilder.Build(s_Tree, s_Layers, s_Settings);

        var s_Masks = DecodeMasks(s_Tree, s_Tree.Nodes.Where(p_N => s_Built.StreamedNodeData.ContainsKey(p_N.ID))
            .ToDictionary(p_N => (RasterTreeNode)p_N, p_N => new ArraySegment<byte>(s_Built.StreamedNodeData[p_N.ID])));
        CompleteCombinations(s_Masks, s_Combinations);
        return s_Masks;
    }

    /// <summary>The samples of an image inside a square: the first and the one after the last, by their column and row.</summary>
    private static (int X0, int X1, int Z0, int Z1) Range(TerrainImage p_Image, double p_MinX, double p_MinZ, double p_Size)
    {
        int Index(double p_At, double p_First, int p_Count) => (int)System.Math.Clamp(System.Math.Ceiling((p_At - p_First) / p_Image.Spacing), 0, p_Count);
        return (Index(p_MinX, p_Image.MinX, p_Image.Width), Index(p_MinX + p_Size, p_Image.MinX, p_Image.Width),
            Index(p_MinZ, p_Image.MinZ, p_Image.Height), Index(p_MinZ + p_Size, p_Image.MinZ, p_Image.Height));
    }

    private static bool IsCovered(TerrainImage p_Mask, double p_MinX, double p_MinZ, double p_Size)
    {
        var (s_X0, s_X1, s_Z0, s_Z1) = Range(p_Mask, p_MinX, p_MinZ, p_Size);
        for (var z = s_Z0; z < s_Z1; ++z)
        {
            if (p_Mask.Samples.AsSpan(z * p_Mask.Width + s_X0, System.Math.Max(s_X1 - s_X0, 0)).ContainsAnyExcept((byte)0))
                return true;
        }

        return false;
    }

    /// <summary>Gives the samples of an image those of another one that are nearest to them. It has none outside.</summary>
    private static void Sample(TerrainImage p_From, TerrainImage p_To)
    {
        for (var z = 0; z < p_To.Height; ++z)
        for (var x = 0; x < p_To.Width; ++x)
        {
            var s_X = (int)System.Math.Round((p_To.MinX + x * p_To.Spacing - p_From.MinX) / p_From.Spacing);
            var s_Z = (int)System.Math.Round((p_To.MinZ + z * p_To.Spacing - p_From.MinZ) / p_From.Spacing);
            if (s_X >= 0 && s_X < p_From.Width && s_Z >= 0 && s_Z < p_From.Height)
                p_To.Samples[z * p_To.Width + x] = p_From.Samples[s_Z * p_From.Width + s_X];
        }
    }

    public TerrainColorLayer PaintColor(TerrainColorLayer p_Template, float[] p_Coverage, float[] p_Area, double p_Spacing, Func<double, double, Vector3> p_Color)
    {
        var s_Side = (int)p_Template.NodeSamplesPerSide;
        var s_Border = (int)p_Template.TileBorderWidth;
        var s_Size = p_Coverage[2] - p_Coverage[0];
        var s_Nodes = new List<TerrainColorNode>();

        void Paint(int p_Level, int p_X, int p_Y)
        {
            var s_NodeSize = s_Size / (1 << p_Level);
            var (s_MinX, s_MinZ) = (p_Coverage[0] + p_X * s_NodeSize, p_Coverage[1] + p_Y * s_NodeSize);
            var s_Spacing = s_NodeSize / (s_Side - 2 * s_Border);
            var s_Pixels = new uint[s_Side * s_Side];
            System.Threading.Tasks.Parallel.For(0, s_Side, z =>
            {
                for (var x = 0; x < s_Side; ++x)
                {
                    var s_Color = p_Color(s_MinX + (x - s_Border + 0.5) * s_Spacing, s_MinZ + (z - s_Border + 0.5) * s_Spacing);
                    uint Channel(float p_Value) => (uint)MathF.Round(255 * System.Math.Clamp(p_Value, 0, 1));
                    s_Pixels[z * s_Side + x] = Channel(s_Color.X) << 16 | Channel(s_Color.Y) << 8 | Channel(s_Color.Z);
                }
            });
            s_Nodes.Add(new TerrainColorNode(p_Level, p_X, p_Y, false, p_Level == 0, TerrainColorTiles.EncodeDxt1(s_Pixels, s_Side)));

            if (s_Spacing <= p_Spacing || s_MinX >= p_Area[2] || s_MinZ >= p_Area[3] || s_MinX + s_NodeSize <= p_Area[0] || s_MinZ + s_NodeSize <= p_Area[1])
                return;

            for (var i = 0; i < 4; ++i)
                Paint(p_Level + 1, 2 * p_X + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], 2 * p_Y + (int)QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]);
        }

        Paint(0, 0, 0);
        return new TerrainColorLayer
        {
            NodeSamplesPerSide = p_Template.NodeSamplesPerSide,
            TileBorderWidth = p_Template.TileBorderWidth,
            ResourceAtlasSampleCountX = p_Template.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Template.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Template.BlurrinessFactorExponent,
            Coverage = [..p_Coverage],
            AtlasTextureFormat = p_Template.AtlasTextureFormat,
            SourceTexturesChannelCount = p_Template.SourceTexturesChannelCount,
            Nodes = s_Nodes,
        };
    }

    private static bool IsTouched(TerrainDab p_Dab, double p_MinX, double p_MinZ, double p_Size)
    {
        var s_X = p_Dab.X - System.Math.Clamp(p_Dab.X, p_MinX, p_MinX + p_Size);
        var s_Z = p_Dab.Z - System.Math.Clamp(p_Dab.Z, p_MinZ, p_MinZ + p_Size);
        return p_Dab.IsUsable && s_X * s_X + s_Z * s_Z < p_Dab.Radius * p_Dab.Radius;
    }

    /// <summary>
    /// The engine draws each cell of the ground with one combination of layers and reads a mask for every layer of it.
    /// This gives a cell empty masks for the layers that only its combination has.
    /// </summary>
    private static void CompleteCombinations(TerrainMaskLayers p_Masks, int[] p_Combinations)
    {
        var s_Nodes = p_Masks.Nodes.ToDictionary(p_N => new TerrainNodeId(p_N.Level, p_N.IndexX, p_N.IndexY));

        foreach (var s_Node in p_Masks.Nodes)
        {
            var s_IsLeaf = !s_Nodes.ContainsKey(new TerrainNodeId(s_Node.Level + 1, s_Node.IndexX * 2, s_Node.IndexY * 2));
            var s_Drawn = Enumerable.Range(1, s_Node.Level)
                .SelectMany(i => s_Nodes[new TerrainNodeId(s_Node.Level - i, s_Node.IndexX >> i, s_Node.IndexY >> i)].Layers.Where(p_L => p_L.IsLeaf))
                .Concat(s_Node.Layers)
                .ToList();
            var s_Size = (s_Node.MaxX - s_Node.MinX) / p_Masks.TilesPerNodeSide;

            for (var i = 0; i < p_Masks.TilesPerNodeSide * p_Masks.TilesPerNodeSide; ++i)
            {
                var s_MinX = s_Node.MinX + i % p_Masks.TilesPerNodeSide * s_Size;
                var s_MinZ = s_Node.MinZ + i / p_Masks.TilesPerNodeSide * s_Size;
                var s_Masks = s_Drawn.Where(p_L => p_L.MinX <= s_MinX && s_MinX < p_L.MaxX && p_L.MinZ <= s_MinZ && s_MinZ < p_L.MaxZ).ToList();
                var s_Missing = MissingLayers(s_Masks, s_MinX, s_MinZ, s_Size, p_Combinations);

                foreach (var (s_Layer, s_CoverageGridStack) in s_Missing)
                {
                    s_Node.Layers.Add(new TerrainLayerMask
                    {
                        Layer = s_Layer,
                        MinX = s_MinX,
                        MinZ = s_MinZ,
                        MaxX = s_MinX + s_Size,
                        MaxZ = s_MinZ + s_Size,
                        Samples = new byte[p_Masks.TileSamplesPerSide * p_Masks.TileSamplesPerSide],
                        IsLeaf = s_IsLeaf,
                        CoverageGridStack = s_CoverageGridStack,
                    });
                }

                s_Node.NonTrivialSubtileCount += s_Missing.Count;
                p_Masks.SubtileCount += (uint)s_Missing.Count;
            }

            s_Node.Layers.Sort((p_A, p_B) => (p_A.Layer, p_A.MinZ, p_A.MinX).CompareTo((p_B.Layer, p_B.MinZ, p_B.MinX)));
        }

        var s_Root = p_Masks.Nodes[0];
        s_Root.NonTrivialPersistentSubtileCountRecursive = s_Root.NonTrivialSubtileCount;
        p_Masks.PersistentNonTrivialSubtileCount = (uint)s_Root.NonTrivialSubtileCount;
    }

    /// <summary>
    /// The layers that the combinations of a tile's cells have and its masks do not, each with the coverage grids of the
    /// cells that need it.
    /// </summary>
    private static SortedDictionary<int, byte[]> MissingLayers(List<TerrainLayerMask> p_Masks, float p_MinX, float p_MinZ, float p_Size, int[] p_Combinations)
    {
        var s_Missing = new SortedDictionary<int, byte[]>();

        for (var s_Level = 0; s_Level < TerrainLayerMask.CoverageGridLevels; ++s_Level)
        {
            var s_Side = 1 << s_Level;
            for (var s_Cell = 0; s_Cell < s_Side * s_Side; ++s_Cell)
            {
                var (s_CellX, s_CellZ) = (s_Cell % s_Side, s_Cell / s_Side);
                var s_X = p_MinX + (s_CellX + 0.5f) * p_Size / s_Side;
                var s_Z = p_MinZ + (s_CellZ + 0.5f) * p_Size / s_Side;
                var s_Layers = p_Masks.Where(p_L => Covers(p_L, s_X, s_Z, p_Size / s_Side)).Aggregate(0, (p_Bits, p_L) => p_Bits | 1 << p_L.Layer);
                var s_Bit = TerrainLayerMask.CoverageBit(s_Level, s_CellX, s_CellZ);

                for (var s_Bits = p_Combinations.First(p_C => (p_C & s_Layers) == s_Layers) & ~s_Layers; s_Bits != 0; s_Bits &= s_Bits - 1)
                {
                    var s_Layer = BitOperations.TrailingZeroCount(s_Bits);
                    if (!s_Missing.TryGetValue(s_Layer, out var s_Stack))
                        s_Missing[s_Layer] = s_Stack = new byte[TerrainMaskTreeBuilder.CoverageGridStackSize(TerrainLayerMask.CoverageGridLevels)];

                    s_Stack[s_Bit / 8] |= (byte)(1 << s_Bit % 8);
                }
            }
        }

        return s_Missing;
    }

    private static bool Covers(TerrainLayerMask p_Mask, float p_X, float p_Z, float p_CellSize)
    {
        var s_Size = p_Mask.MaxX - p_Mask.MinX;
        var s_Level = System.Math.Min(BitOperations.Log2((uint)(s_Size / p_CellSize)), TerrainLayerMask.CoverageGridLevels - 1);
        var s_Side = 1 << s_Level;
        var s_Bit = TerrainLayerMask.CoverageBit(s_Level, (int)((p_X - p_Mask.MinX) / s_Size * s_Side), (int)((p_Z - p_Mask.MinZ) / s_Size * s_Side));
        return (p_Mask.CoverageGridStack[s_Bit / 8] & 1 << s_Bit % 8) != 0;
    }

    private static bool IsUniform(byte[] p_Samples, int p_First, int p_Side, int p_Width)
    {
        for (var z = 0; z < p_Side; ++z)
        {
            if (p_Samples.AsSpan(p_First + z * p_Width, p_Side).ContainsAnyExcept(p_Samples[p_First]))
                return false;
        }

        return true;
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
    /// The material tree through the engine's pipeline: one source tile per node, down to the image's spacing where the
    /// ground has more than one material, a tile that no node covered disabled.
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
            var s_Side = p_Image.Width >> p_Level;
            var s_Step = s_Side / s_PerNode;
            var s_First = p_Y * s_Side * p_Image.Width + p_X * s_Side;
            if (s_Step > 1 && !IsUniform(p_Image.Samples, s_First, s_Side, p_Image.Width))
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
                var s_Index = p_Image.Samples[s_First + (z * p_Image.Width + x) * s_Step];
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
    /// <param name="p_GameNode">The game's node with the id, or the game's node whose lod1 chunk holds its data.</param>
    private static HeightfieldNode StreamingNode(TerrainStreamingTree p_Tree, QuadtreeNodeId p_Id, Func<RasterTreeNode, byte[]> p_Data,
        string p_TreeName, Dictionary<GUID, TerrainChunk> p_Chunks, GameTerrain? p_Game, HeightfieldNode? p_GameNode)
    {
        if (p_Game?.IsChanged(p_Id) == false && p_GameNode!.ID == p_Id)
            return p_GameNode;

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
            if (TerrainChunkLayout.IsStreamable(s_Raster, s_RasterNode))
                s_Chunk.Write(p_Data(s_RasterNode));
        }

        if (s_Chunk.Length > 0)
        {
            var s_Bytes = s_Chunk.ToArray();
            if (TerrainChunkLayout.Create(p_Tree, s_Node, false, s_Bytes.Length, out var s_Error) is null)
                throw new InvalidDataException(s_Error);

            s_Node.Lod0ChunkSize = (uint)s_Bytes.Length;
            s_Node.Lod0ChunkID = ChunkId(p_TreeName, s_Bytes);

            // Nodes with equal bytes share a chunk.
            if (!p_Chunks.TryGetValue(s_Node.Lod0ChunkID, out var s_New))
                p_Chunks[s_Node.Lod0ChunkID] = s_New = new TerrainChunk(s_Node.Lod0ChunkID, new SpooledBytes(s_Bytes), []);

            if (p_GameNode is { Lod0ChunkSize: > 0 } && p_GameNode.ID == p_Id)
                s_New.Replaced.Add(p_GameNode.Lod0ChunkID);
            else if (p_GameNode is { Lod1ChunkSize: > 0 } && p_GameNode.ID != p_Id)
                s_New.Replaced.Add(p_GameNode.Lod1ChunkID);
        }

        s_Node.PersistentDedicatedServer = s_Node.TreeNode is { HasData: true, Disabled: false } &&
                                           (p_Game is null || p_GameNode!.PersistentDedicatedServer || p_Game.HasChangedHeights(p_Id));

        if (s_HasChildren)
        {
            s_Node.Children = new HeightfieldNode[4];
            for (var i = 0; i < 4; ++i)
            {
                s_Node.Children[i] = StreamingNode(p_Tree, p_Id.Child(i), p_Data, p_TreeName, p_Chunks, p_Game,
                    p_GameNode is { Children.Length: 4 } ? p_GameNode.Children[i] : p_GameNode);
            }
        }

        return s_Node;
    }

    /// <summary>The same for the same tree and bytes, so rebuilds keep their ids, and apart from every stock id.</summary>
    private static GUID ChunkId(string p_TreeName, byte[] p_Bytes)
    {
        byte[] s_Input = [.. Encoding.UTF8.GetBytes(p_TreeName.ToLowerInvariant()), .. p_Bytes];
        var s_Id = new GUID(new Guid(MD5.HashData(s_Input)));
        s_Id.SetCompressionFlag(true);
        return s_Id;
    }
}
