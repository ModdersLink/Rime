using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Xml.Linq;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;

namespace RimeLib.Terrain.Frostbite2_0;

// A port of Frostbite's heightfield tree build: how the terrain build turns the TerrainData into
// a HeightfieldTreeAsset, how the heightfield tree is built from the
// elevation raster (setup:
// shape the tree to the source nodes, read the leaf tiles, fill inner nodes bottom up;
// then post-processing: default data, edge clamping, max filtering, min/max stacks,
// occluder grids + edge matching, density maps, pruning, skipping low levels) and what
// the engine writes (header, nodes depth first, each node's data block and min/max stack).
// This is the "old path" (the tiled heightfield tree pipeline switched off), which does the whole
// build in one tree.
//
// Not ported, because the 2013.2 node format has no place for them or the inputs are absent in the converted levels:
//  - the patch's highest shadow angle cosine: the 2013.2 node has no such float.
//  - holes from the non-physics layer: the converted levels have no such raster; ContainsHoles stays false.
//  - the user density map: the converted levels' TerrainData has none.

/// <summary>A RasterQuadtreeNodeData of the elevation raster. Children in the engine's order (offsets x 0,1,1,0 / z 0,0,1,1).</summary>
public sealed class HeightfieldSourceNode
{
    public NodeUsage Usage { get; set; } = NodeUsage.Default;

    /// <summary>RasterQuadtreeNodeData.RasterFile, relative to the raster's directory (empty when the node has none).</summary>
    public string RasterFile { get; set; } = "";

    /// <summary>
    /// The raster file's samples (DataSamplesPerNodeSide², rows of x, u16 = height / MaxHeight * 65535), or null when the
    /// node has no file or its file is missing: both read as DefaultHeight (when loading tiles,
    /// the engine fills such tiles with the default, also for file-less leaves). Files on
    /// nodes with children are ignored by the engine.
    /// </summary>
    public ushort[]? Samples { get; set; }

    /// <summary>RasterQuadtreeNodeData.WorldCoverage (min x, min z, max x, max z); null for the parent's quadrant.</summary>
    public float[]? WorldCoverage { get; set; }

    /// <summary>Four children or none.</summary>
    public HeightfieldSourceNode[]? Children { get; set; }
}

/// <summary>The engine's DensityMap_FilterType.</summary>
public enum HeightfieldDensityMapFilter
{
    SecondOrderDifference = 0,
    GaussianCurvature = 1,
    MeanCurvature = 2,
    LaplaceBeltrami = 3,
    LaplaceBeltramiNoVoronoi = 4,
}

/// <summary>A HeightfieldRasterData (the terrain's elevation raster). Defaults are the type's.</summary>
public sealed class HeightfieldSourceRaster
{
    /// <summary>SampleCenter_TopLeft; the heightfield pipeline asserts it.</summary>
    public bool SampleCenterTopLeft { get; set; } = true;

    /// <summary>Samples per side of each raster file, borders included (the editor's: 259).</summary>
    public uint DataSamplesPerNodeSide { get; set; }

    /// <summary>Samples per side without borders (the editor's: 257).</summary>
    public uint TileSamplesPerNodeSide { get; set; }

    public float MaxHeight { get; set; }
    public float DefaultHeight { get; set; }

    public HeightfieldDensityMapFilter DensityMapFilterType { get; set; } = HeightfieldDensityMapFilter.MeanCurvature;
    public bool PreprocessDensityMap { get; set; } = true;
    public float DensityMapFilterSize { get; set; } = 4;
    public float DensityMapCurvatureExponent { get; set; } = 2.0f;
    public float DensityMapCurvatureGain { get; set; } = 1.0f;

    public HeightfieldSourceNode Root { get; set; } = new();

    /// <summary>
    /// Reads an editor heightfield raster partition (a .dbx with a HeightfieldRasterData primary instance) and
    /// the raster files of its leaf nodes, which sit next to the .dbx (the engine's raster file path is the
    /// partition's directory + RasterFile). Fields the .dbx leaves out take their type default (zero for coverages).
    /// </summary>
    public static HeightfieldSourceRaster LoadDbx(string p_DbxPath)
    {
        var s_Doc = XDocument.Load(p_DbxPath);
        var s_Partition = s_Doc.Root ?? throw new InvalidDataException("empty dbx");
        var s_Instances = s_Partition.Elements("instance").ToDictionary(p_E => (string)p_E.Attribute("guid")!, StringComparer.OrdinalIgnoreCase);
        var s_PrimaryGuid = (string?)s_Partition.Attribute("primaryInstance") ?? throw new InvalidDataException("dbx has no primary instance");
        var s_Primary = s_Instances[s_PrimaryGuid];
        if (!((string?)s_Primary.Attribute("type") ?? "").EndsWith("HeightfieldRasterData", StringComparison.Ordinal))
            throw new InvalidDataException($"primary instance is {(string?)s_Primary.Attribute("type")}, not a HeightfieldRasterData");

        var s_Raster = new HeightfieldSourceRaster
        {
            // absent = the enum's first value, SampleCenter_Center
            SampleCenterTopLeft = Field(s_Primary, "SampleCenter") == "SampleCenter_TopLeft",
            DataSamplesPerNodeSide = uint.Parse(Field(s_Primary, "DataSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
            TileSamplesPerNodeSide = uint.Parse(Field(s_Primary, "TileSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
            MaxHeight = FloatField(s_Primary, "MaxHeight", 0),
            DefaultHeight = FloatField(s_Primary, "DefaultHeight", 0),
            PreprocessDensityMap = (Field(s_Primary, "PreprocessDensityMap") ?? "True").Equals("True", StringComparison.OrdinalIgnoreCase),
            DensityMapFilterSize = FloatField(s_Primary, "DensityMapFilterSize", 4),
            DensityMapCurvatureExponent = FloatField(s_Primary, "DensityMapCurvatureExponent", 2),
            DensityMapCurvatureGain = FloatField(s_Primary, "DensityMapCurvatureGain", 1),
        };
        if (Field(s_Primary, "DensityMapFilterType") is { } s_Filter)
            s_Raster.DensityMapFilterType = Enum.Parse<HeightfieldDensityMapFilter>(s_Filter.Replace("DensityMapFilter_", ""));

        var s_Directory = Path.GetDirectoryName(Path.GetFullPath(p_DbxPath))!;
        var s_RootGuid = s_Primary.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "RootNode")?.Attribute("ref")?.Value
            ?? throw new InvalidDataException("raster has no RootNode");
        s_Raster.Root = LoadNode(s_Instances, s_RootGuid, s_Directory, s_Raster.DataSamplesPerNodeSide);
        return s_Raster;
    }

    private static HeightfieldSourceNode LoadNode(Dictionary<string, XElement> p_Instances, string p_Guid, string p_Directory, uint p_DataSamplesPerNodeSide)
    {
        var s_Instance = p_Instances[p_Guid];
        var s_Node = new HeightfieldSourceNode
        {
            RasterFile = Field(s_Instance, "RasterFile") ?? "",
        };
        if (Field(s_Instance, "NodeUsage") is { } s_Usage)
            s_Node.Usage = Enum.Parse<NodeUsage>(s_Usage.Replace("RasterNodeUsage_", ""));

        var s_Coverage = s_Instance.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == "WorldCoverage");
        float Coord(string p_Corner, string p_Axis)
        {
            var s_Corner = s_Coverage?.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == p_Corner);
            return s_Corner == null ? 0 : FloatField(s_Corner, p_Axis, 0);
        }
        s_Node.WorldCoverage = [Coord("Min", "x"), Coord("Min", "y"), Coord("Max", "x"), Coord("Max", "y")];

        var s_Children = s_Instance.Elements("array").FirstOrDefault(p_A => (string?)p_A.Attribute("name") == "Children")?.Elements("item").ToList();
        if (s_Children is { Count: > 0 })
        {
            if (s_Children.Count != 4)
                throw new InvalidDataException($"raster node {p_Guid} has {s_Children.Count} children");
            s_Node.Children = s_Children.Select(p_I => LoadNode(p_Instances, (string)p_I.Attribute("ref")!, p_Directory, p_DataSamplesPerNodeSide)).ToArray();
        }
        else if (s_Node.RasterFile.Length > 0)
        {
            // Only leaf files are read; a missing file reads as default
            var s_Path = Path.Combine(p_Directory, s_Node.RasterFile);
            if (File.Exists(s_Path))
                s_Node.Samples = ReadTile(s_Path, p_DataSamplesPerNodeSide);
        }

        return s_Node;
    }

    private static string? Field(XElement p_Element, string p_Name) =>
        p_Element.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == p_Name)?.Value;

    private static float FloatField(XElement p_Element, string p_Name, float p_Default) =>
        Field(p_Element, p_Name) is { } s_Value ? float.Parse(s_Value, CultureInfo.InvariantCulture) : p_Default;

    /// <summary>
    /// A heightfield tile as the editor writes it: samplesPerSide² little-endian u16, rows of
    /// x, covering the node's WorldCoverage grown by the border on each side. The engine reads it as is
    /// and asserts its size.
    /// </summary>
    public static ushort[] ReadTile(string p_Path, uint p_SamplesPerSide)
    {
        var s_Bytes = File.ReadAllBytes(p_Path);
        if (s_Bytes.Length != p_SamplesPerSide * p_SamplesPerSide * 2)
            throw new InvalidDataException($"Heightfield raster tile file \"{p_Path}\" is of incorrect size {s_Bytes.Length}; expected {p_SamplesPerSide * p_SamplesPerSide * 2}");
        var s_Samples = new ushort[p_SamplesPerSide * p_SamplesPerSide];
        for (var i = 0; i < s_Samples.Length; ++i)
            s_Samples[i] = (ushort)(s_Bytes[i * 2] | (s_Bytes[i * 2 + 1] << 8));
        return s_Samples;
    }

    /// <summary>Writes a tile the way the editor does (see <see cref="ReadTile"/>).</summary>
    public static void WriteTile(string p_Path, ushort[] p_Samples)
    {
        var s_Bytes = new byte[p_Samples.Length * 2];
        for (var i = 0; i < p_Samples.Length; ++i)
        {
            s_Bytes[i * 2] = (byte)p_Samples[i];
            s_Bytes[i * 2 + 1] = (byte)(p_Samples[i] >> 8);
        }
        File.WriteAllBytes(p_Path, s_Bytes);
    }

    /// <summary>The editor's tile file name for a node (tile base name + ".raw").</summary>
    public static string TileFileName(int p_Level, int p_X, int p_Y) => $"Tile_L{p_Level}_X{p_X}_Y{p_Y}.raw";
}

/// <summary>The TerrainData settings the terrain build feeds the heightfield tree. Defaults are TerrainData's.</summary>
public sealed class HeightfieldTreeSettings
{
    public uint StreamingTileSamplesPerSide { get; set; } = 256;
    public uint HeightfieldBlurriness { get; set; } = 1;
    public uint AdditionalBlurriness { get; set; }
    public uint HeightfieldTileBorderWidth { get; set; } = 4;

    /// <summary>TerrainData.SkipLevels (0 in realtime edit mode).</summary>
    public uint SkipLevels { get; set; } = 2;

    /// <summary>The terrain's heightfield build mode.</summary>
    public BuildMode BuildMode { get; set; } = BuildMode.InlinePersistentStreamRest;

    /// <summary>HeightfieldTreeAsset.DummyDensityMapEnable: the terrain build sets it false. True fills every density map with 128.</summary>
    public bool DummyDensityMapEnable { get; set; }

    /// <summary>Whether nodes carry density maps. Frostbite 2013.2 trees do, Frostbite 2 trees have no place for them.</summary>
    public bool DensityMapEnable { get; set; } = true;

    /// <summary>
    /// Whether nodes carry occluder grids computed from their samples; otherwise the grids lie flat at the bottom of
    /// the world and hide nothing. A terrain with holes needs that: Frostbite 2 draws every occluder cell, so a cell
    /// between ground and a hole becomes a wall down to zero that hides what is inside or behind the hole.
    /// </summary>
    public bool OccluderGridsEnable { get; set; } = true;

    /// <summary>
    /// Whether samples below about 0.1 m are raised, so that Havok does not read the ground there as a hole. Frostbite 2
    /// has no terrain holes, and its trees keep samples at zero.
    /// </summary>
    public bool HeightfieldMaxFilterEnable { get; set; } = true;

    /// <summary>
    /// Whether disabled nodes still take their source samples, so that their parents and the borders of their
    /// neighbours are made from them. Frostbite 2 trees are built this way. The disabled nodes themselves are never
    /// written.
    /// </summary>
    public bool DisabledNodesKeepData { get; set; }

    /// <summary>
    /// Not what the engine does: it applies skip levels but never marks the first valid level persistent,
    /// so with skip levels and the streaming build mode no node is persistent. Set to also run that engine function after
    /// skipping (what the other raster trees do when they finish setting up).
    /// </summary>
    public bool MarkFirstValidLevelPersistent { get; set; }

    /// <summary>TargetTileSamplesPerSide: 2·border + (StreamingTileSamplesPerSide >> HeightfieldBlurriness) + 1.</summary>
    public uint TargetTileSamplesPerSide => 2 * HeightfieldTileBorderWidth + (StreamingTileSamplesPerSide >> (int)HeightfieldBlurriness) + 1;

    /// <summary>The tree's Blurriness (HeightfieldBlurriness + AdditionalBlurriness), stored as the header's exponent.</summary>
    public int Blurriness => (int)(HeightfieldBlurriness + AdditionalBlurriness);

    /// <summary>
    /// Settings matching a shipped tree's frame: its node samples, border and blurriness exponent (the split between
    /// HeightfieldBlurriness and AdditionalBlurriness is not recorded; it is taken as all HeightfieldBlurriness, which
    /// gives the same tree). Skip levels and build mode are not recorded either and keep their defaults.
    /// </summary>
    public static HeightfieldTreeSettings FromTemplate(HeightfieldTreeBase p_Template)
    {
        var s_Pot = p_Template.NodeSamplesPerSide - 2 * p_Template.NodeBorderWidth - 1;
        return new HeightfieldTreeSettings
        {
            HeightfieldTileBorderWidth = p_Template.NodeBorderWidth,
            HeightfieldBlurriness = (uint)p_Template.ResourceBlurrinessFactorExponent,
            AdditionalBlurriness = 0,
            StreamingTileSamplesPerSide = s_Pot << p_Template.ResourceBlurrinessFactorExponent,
            DensityMapEnable = p_Template.DensityMapNodeSamplesPerSide > 0,
        };
    }
}

/// <summary>A node of the built tree as the engine writes it.</summary>
public sealed class HeightfieldBuiltNode
{
    public QuadtreeNodeId ID { get; init; } = new();

    /// <summary>The node's non-overlapping world coverage (min x, min z, max x, max z).</summary>
    public float[] WorldCoverage { get; init; } = [];

    /// <summary>The bounding box written: x/z from the coverage, y from the coarsest min/max pair (or the parent's).</summary>
    public float[] BoundingBoxMin { get; init; } = [];
    public float[] BoundingBoxMax { get; init; } = [];

    public NodeUsage Usage { get; init; }
    public bool Disabled => Usage == NodeUsage.Disabled;
    public bool Skipped => Usage == NodeUsage.Skipped;
    public bool Persistent => Usage == NodeUsage.Persistent;
    public bool HasData { get; init; }
    public bool ContainsHoles { get; init; }

    /// <summary>Elevation samples, NodeSamplesPerSide² with the border, or null when the node has none (disabled, skipped).</summary>
    public ushort[]? Samples { get; init; }

    /// <summary>The min/max levels as the pipeline keeps them: level 0 (finest, MinMaxLevelZeroSize² pairs) first.</summary>
    public List<ushort[]> MinMaxLevels { get; init; } = new();

    /// <summary>The min/max stack as written: coarsest level first.</summary>
    public ushort[] MinMaxStack => MinMaxLevels.AsEnumerable().Reverse().SelectMany(p_L => p_L).ToArray();

    /// <summary>The occluder grids, level 0 (2x2) first, as written.</summary>
    public List<ushort[]> OccluderGrids { get; init; } = new();

    /// <summary>The density map, DensityMapNodeSamplesPerSide² bytes.</summary>
    public byte[] DensityMap { get; init; } = [];

    /// <summary>Children in the engine's order, or empty.</summary>
    public HeightfieldBuiltNode[] Children { get; set; } = [];

    /// <summary>The node's data block: samples, min/max stack, occluder grids, density map. Empty without data.</summary>
    public byte[] NodeData { get; init; } = [];
}

public sealed class HeightfieldBuildResult
{
    public HeightfieldBuiltNode Root { get; init; } = new();

    // Header values the build derives
    public uint NodeSamplesPerSide { get; init; }
    public uint NodeBorderWidth { get; init; }
    public int Blurriness { get; init; }
    public float WorldSizeY { get; init; }
    public float WorldScaleY { get; init; }
    public uint MinMaxStackDepth { get; init; }
    public uint OccluderGridStackDepth { get; init; }
    public uint DensityMapNodeSamplesPerSide { get; init; }
    public uint DensityMapBorderWidth { get; init; }
    public uint DensityMapNodeSamplesPerSidePot { get; init; }
    public float DensityMapResolutionRatio { get; init; }

    public uint NodeCount { get; init; }
    public uint NonTrivialNodeCount { get; init; }
    public uint PersistentNodeCount { get; init; }
    public uint PersistentDedicatedServerNodeCount { get; init; }
    public uint SkippedNodeCount { get; init; }
    public uint LevelMax { get; init; }

    /// <summary>
    /// The heightfield's share of a streamed node's chunk, by node id: for every node with data that is not persistent, its
    /// <see cref="HeightfieldBuiltNode.NodeData"/>.
    /// </summary>
    public Dictionary<QuadtreeNodeId, byte[]> StreamedNodeData { get; init; } = new();

    /// <summary>What the engine logs while building.</summary>
    public List<string> Log { get; init; } = new();

    /// <summary>Every node, depth first in write order.</summary>
    public IEnumerable<HeightfieldBuiltNode> Nodes()
    {
        var s_Stack = new Stack<HeightfieldBuiltNode>();
        s_Stack.Push(Root);
        while (s_Stack.Count > 0)
        {
            var s_Node = s_Stack.Pop();
            yield return s_Node;
            for (var i = s_Node.Children.Length - 1; i >= 0; --i)
                s_Stack.Push(s_Node.Children[i]);
        }
    }

    public HeightfieldBuiltNode? Find(int p_Level, int p_X, int p_Y) =>
        Nodes().FirstOrDefault(p_N => p_N.ID.Level == p_Level && p_N.ID.IndexX == p_X && p_N.ID.IndexY == p_Y);

    /// <summary>
    /// Writes the header fields the pipeline derives and the node tree into <paramref name="p_Target"/>, a Frostbite 2
    /// tree: no density maps, no skipped node count, and no flags or children after a node with neither data nor a skip.
    /// Fields the pipeline takes straight from the TerrainData (atlas sample counts, physics settings, the PS3 RSX
    /// settings) are left as the target has them.
    /// </summary>
    public void WriteTo(HeightfieldTree p_Target)
    {
        p_Target.NodeSamplesPerSide = NodeSamplesPerSide;
        p_Target.NodeBorderWidth = NodeBorderWidth;
        p_Target.ResourceBlurrinessFactorExponent = Blurriness;
        p_Target.ResourceBlurrinessFactor = 1u << Blurriness;
        p_Target.WorldSizeY = WorldSizeY;
        p_Target.WorldScaleY = WorldSizeY / 65535.0f;
        p_Target.MinMaxStackDepth = MinMaxStackDepth;
        p_Target.OccluderGridStackDepth = OccluderGridStackDepth;
        p_Target.NodeCount = NodeCount;
        p_Target.PersistentNodeCount = PersistentNodeCount + PersistentDedicatedServerNodeCount;
        p_Target.PersistentDedicatedServerNodeCount = PersistentDedicatedServerNodeCount;
        p_Target.LevelMax = LevelMax;
        p_Target.ComputeStackSizes();

        uint s_FirstFree = 1;
        p_Target.RootNode = ToNode(Root, ref s_FirstFree);
    }

    private static HeightfieldTreeNode ToNode(HeightfieldBuiltNode p_Node, ref uint p_FirstFree)
    {
        var s_Node = new HeightfieldTreeNode
        {
            ID = new QuadtreeNodeId(p_Node.ID),
            Disabled = p_Node.Disabled,
            HasBeenPruned = p_Node.Skipped,
            HasData = p_Node.HasData,
            HasPersistent = p_Node.Persistent,
        };
        s_Node.BoundingBox.min.x = p_Node.BoundingBoxMin[0];
        s_Node.BoundingBox.min.y = p_Node.BoundingBoxMin[1];
        s_Node.BoundingBox.min.z = p_Node.BoundingBoxMin[2];
        s_Node.BoundingBox.max.x = p_Node.BoundingBoxMax[0];
        s_Node.BoundingBox.max.y = p_Node.BoundingBoxMax[1];
        s_Node.BoundingBox.max.z = p_Node.BoundingBoxMax[2];

        // the flags the reader derives (HeightfieldTree.LoadNodes)
        if (s_Node.Disabled)
        {
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.Disabled;
            return s_Node;
        }
        if (s_Node.HasData)
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.CanBeStreamedIn;
        else if (s_Node.HasBeenPruned)
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.Pruned;
        else
            return s_Node;

        if (s_Node.HasData && s_Node.HasPersistent)
        {
            s_Node.EmbeddedData = TerrainHeightfieldBuilder.ToBytes(p_Node.Samples!);
            s_Node.MinMaxData = TerrainHeightfieldBuilder.ToBytes(p_Node.MinMaxStack);
            s_Node.OccluderGridData = TerrainHeightfieldBuilder.ToBytes(p_Node.OccluderGrids.SelectMany(p_G => p_G).ToArray());
        }

        if (p_Node.Children.Length > 0)
        {
            s_Node.FirstChildIndex = (ushort)p_FirstFree;
            p_FirstFree += 4;
            var s_Children = new RasterTreeNode[4];
            for (var i = 0; i < 4; ++i)
                s_Children[i] = ToNode(p_Node.Children[i], ref p_FirstFree);
            s_Node.Children = s_Children;
        }

        return s_Node;
    }
}

public static class TerrainHeightfieldBuilder
{
    private static readonly int[] s_ChildOffsetX = { 0, 1, 1, 0 };
    private static readonly int[] s_ChildOffsetY = { 0, 0, 1, 1 };

    /// <summary>
    /// Builds the heightfield tree the engine pipeline builds from <paramref name="p_Raster"/> (the terrain's elevation raster)
    /// with the TerrainData settings <paramref name="p_Settings"/>.
    /// </summary>
    public static HeightfieldBuildResult Build(HeightfieldSourceRaster p_Raster, HeightfieldTreeSettings p_Settings)
    {
        var s_Tree = new PipelineHeightfieldTree(p_Raster, p_Settings);
        s_Tree.Initialize();
        return s_Tree.Write();
    }

    public static byte[] ToBytes(ushort[] p_Values)
    {
        var s_Bytes = new byte[p_Values.Length * 2];
        for (var i = 0; i < p_Values.Length; ++i)
        {
            s_Bytes[i * 2] = (byte)p_Values[i];
            s_Bytes[i * 2 + 1] = (byte)(p_Values[i] >> 8);
        }
        return s_Bytes;
    }

    private static uint IntLog2(uint p_Value) => (uint)BitOperations.Log2(p_Value);

    /// <summary>MSVC x64 float to int (cvttss2si): truncation, 0x80000000 when out of range or NaN.</summary>
    private static int FloatToInt(float p_Value) =>
        float.IsNaN(p_Value) || p_Value >= 2147483648.0f || p_Value < -2147483648.0f ? int.MinValue : (int)p_Value;

    /// <summary>static_cast&lt;u16&gt;(float) as MSVC compiles it: through a 32-bit int, keeping the low 16 bits.</summary>
    private static ushort FloatToU16(float p_Value) => unchecked((ushort)FloatToInt(p_Value));

    /// <summary>(u32) of a float on x64: through a 64-bit int (cvttss2si r64), keeping the low 32 bits.</summary>
    private static uint FloatToU32(float p_Value) =>
        float.IsNaN(p_Value) || p_Value >= 9.2233720368547758e18f || p_Value < -9.2233720368547758e18f ? 0u : unchecked((uint)(long)p_Value);

    private static float Fraction(float p_Value) => p_Value - MathF.Floor(p_Value);

    // ---- geometry and rasters (2D boxes, georeferenced rasters, 3D vectors) ----

    private struct Box
    {
        public float MinX, MinY, MaxX, MaxY;

        public Box(float p_MinX, float p_MinY, float p_MaxX, float p_MaxY)
        {
            MinX = p_MinX; MinY = p_MinY; MaxX = p_MaxX; MaxY = p_MaxY;
        }

        public readonly float SizeX => MaxX - MinX;

        public void ExpandBorder(float p_Width)
        {
            MinX -= p_Width; MinY -= p_Width; MaxX += p_Width; MaxY += p_Width;
        }

        public static bool Overlap(Box p_A, Box p_B) =>
            p_A.MinX <= p_B.MaxX && p_B.MinX <= p_A.MaxX && p_A.MinY <= p_B.MaxY && p_B.MinY <= p_A.MaxY;

        public static bool InnerOverlap(Box p_A, Box p_B) =>
            p_A.MinX < p_B.MaxX && p_B.MinX < p_A.MaxX && p_A.MinY < p_B.MaxY && p_B.MinY < p_A.MaxY;

        public readonly bool Covers(Box p_Other) =>
            MinX <= p_Other.MinX && MinY <= p_Other.MinY && p_Other.MaxX <= MaxX && p_Other.MaxY <= MaxY;

        public readonly bool Covers(float p_X, float p_Y) => MinX <= p_X && p_X <= MaxX && MinY <= p_Y && p_Y <= MaxY;
    }

    private readonly struct Vec3
    {
        public readonly float X, Y, Z;
        public Vec3(float p_X, float p_Y, float p_Z) { X = p_X; Y = p_Y; Z = p_Z; }
        public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vec3 operator *(float s, Vec3 a) => new(s * a.X, s * a.Y, s * a.Z);
        public static float Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static Vec3 Cross(Vec3 a, Vec3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        public float Norm() => MathF.Sqrt(Dot(this, this));
        public Vec3 Normal() { var n = Norm(); return new(X / n, Y / n, Z / n); }
    }

    private sealed class Raster<T> where T : unmanaged, IBinaryInteger<T>
    {
        public uint SamplesPerSide;
        public float SamplesPerMeter;
        public Box Coverage;
        public T[]? Data;
        public bool HasData => Data != null;
    }

    /// <summary>
    /// The engine's georeferenced subraster resample with one channel, point shrink filter, the given magnify, no source border,
    /// and texels treated as points rather than areas.
    /// </summary>
    private static void Resample<T>(Raster<T> p_Target, Raster<T> p_Source, bool p_BilinearMagnify) where T : unmanaged, IBinaryInteger<T>
    {
        var t = p_Target.Data!;
        var s = p_Source.Data!;
        var s_TargetSide = (int)p_Target.SamplesPerSide;
        var s_SourceSide = (int)p_Source.SamplesPerSide;

        if (p_Source.SamplesPerMeter > p_Target.SamplesPerMeter)
        {
            var s_Ratio = (int)(p_Source.SamplesPerMeter / p_Target.SamplesPerMeter);
            var s_OffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Source.SamplesPerMeter);
            var s_OffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Source.SamplesPerMeter);
            for (var y = 0; y < s_TargetSide; ++y)
            {
                var sy = y * s_Ratio + s_OffsetY;
                if (sy < 0 || sy >= s_SourceSide)
                    continue;
                for (var x = 0; x < s_TargetSide; ++x)
                {
                    var sx = x * s_Ratio + s_OffsetX;
                    if (sx >= 0 && sx < s_SourceSide)
                        t[x + y * s_TargetSide] = s[sx + sy * s_SourceSide];
                }
            }
        }
        else if (p_Target.SamplesPerMeter > p_Source.SamplesPerMeter)
        {
            var s_TargetToSource = (int)(p_Target.SamplesPerMeter / p_Source.SamplesPerMeter);
            var s_Ratio = 1 / (float)s_TargetToSource;
            var s_OffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_OffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            var s_Max = s_SourceSide - 1;
            for (var y = 0; y < s_TargetSide; ++y)
            {
                var sy = (int)MathF.Floor((y + s_OffsetY) * s_Ratio);
                if (sy < 0 || sy >= s_SourceSide)
                    continue;
                for (var x = 0; x < s_TargetSide; ++x)
                {
                    var sx = (int)MathF.Floor((x + s_OffsetX) * s_Ratio);
                    if (sx < 0 || sx >= s_SourceSide)
                        continue;
                    var i = sx + sy * s_SourceSide;
                    if (!p_BilinearMagnify || sy == s_Max || sx == s_Max)
                    {
                        t[x + y * s_TargetSide] = s[i];
                    }
                    else
                    {
                        var s00 = float.CreateTruncating(s[i]);
                        var s10 = float.CreateTruncating(s[i + 1]);
                        var s01 = float.CreateTruncating(s[i + s_SourceSide]);
                        var s11 = float.CreateTruncating(s[i + 1 + s_SourceSide]);
                        var wx = Fraction((x + s_OffsetX) * s_Ratio);
                        var wy = Fraction((y + s_OffsetY) * s_Ratio);
                        var s0 = s00 * (1 - wy) + s01 * wy;
                        var s1 = s10 * (1 - wy) + s11 * wy;
                        t[x + y * s_TargetSide] = T.CreateTruncating(FloatToInt(s0 * (1 - wx) + s1 * wx + 0.5f));
                    }
                }
            }
        }
        else
        {
            var s_OffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_OffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            for (var y = 0; y < s_TargetSide; ++y)
            {
                var sy = y + s_OffsetY;
                if (sy < 0 || sy >= s_SourceSide)
                    continue;
                for (var x = 0; x < s_TargetSide; ++x)
                {
                    var sx = x + s_OffsetX;
                    if (sx >= 0 && sx < s_SourceSide)
                        t[x + y * s_TargetSide] = s[sx + sy * s_SourceSide];
                }
            }
        }
    }

    // A heightfield tree node
    private sealed class Node
    {
        public byte Level;
        public ushort IndexX, IndexY;
        public Box NonOverlappingWorldCoverage;
        public NodeUsage Usage = NodeUsage.Default;
        public Node?[] Children = new Node?[4];
        public readonly Raster<ushort> Raster = new();

        public List<ushort[]> MinMaxDatas = new();
        public uint MinMaxLevelZeroSize;
        public List<ushort[]> OccluderGrids = new();
        public bool ContainsHoles = false;    // hole generation is not ported (no non-physics layer)
        public readonly Raster<byte> DensityMapData = new();

        public bool HasChildren => Children[0] != null;
        public bool HasData => Raster.HasData;

        public bool IsOnQuadtreeBoundary
        {
            get
            {
                if (IndexX == 0 || IndexY == 0)
                    return true;
                var s_Max = (1u << Level) - 1;
                return IndexX == s_Max || IndexY == s_Max;
            }
        }

        public bool SameId(Node p_Other) => Level == p_Other.Level && IndexX == p_Other.IndexX && IndexY == p_Other.IndexY;
    }

    // The heightfield tree (with the generic raster tree parts it uses)
    private sealed class PipelineHeightfieldTree
    {
        private readonly HeightfieldSourceRaster m_Asset;
        private readonly HeightfieldTreeSettings m_Settings;
        private readonly List<string> m_Log = new();
        private Node m_Root = new();

        private float m_ScaleFactorY;
        private float m_DefaultHeight;
        private float m_WorldCoverageSide;
        private uint m_NodeLevelMax;
        private uint m_HeightfieldSamplesPerMinMaxSampleSide;
        private uint m_MinMaxLevelZeroSize;
        private uint m_MinMaxLevelCount;
        private uint m_HeightfieldSamplesPerOccluderGridSampleSide;
        private uint m_OccluderGridLevelCount;
        private uint m_DensityMapNodeSamplesPerSide;
        private uint m_DensityMapNodeBorderWidth;
        private uint m_DensityMapNodeSamplesPerSidePot;
        private float m_DensityMapResolutionRatio;

        private uint m_TargetNodeBorderWidth;
        private uint m_TargetNodeSamplesPerSide;
        private uint m_SourceNodeBorderWidth;
        private uint m_SourceSamplesPerSidePot;
        private uint m_TargetSamplesPerSidePot;

        public PipelineHeightfieldTree(HeightfieldSourceRaster p_Asset, HeightfieldTreeSettings p_Settings)
        {
            m_Asset = p_Asset;
            m_Settings = p_Settings;
        }

        private ushort DefaultSample => (ushort)(m_DefaultHeight / m_ScaleFactorY + 0.5f);

        public void Initialize()
        {
            // What the engine's heightfield build asserts
            if (!m_Asset.SampleCenterTopLeft)
                throw new NotSupportedException("the heightfield pipeline requires SampleCenter_TopLeft");
            if (!BitOperations.IsPow2(m_Asset.TileSamplesPerNodeSide - 1))
                throw new NotSupportedException($"Terrain heightfield resolution can't be {m_Asset.DataSamplesPerNodeSide}, it must be (1 + a power of 2)");
            if (m_Asset.MaxHeight <= 0)
                throw new ArgumentException("MaxHeight must be positive");

            var s_TargetTileSamplesPerSide = m_Settings.TargetTileSamplesPerSide;
            var s_TargetTileBorderWidth = m_Settings.HeightfieldTileBorderWidth;

            m_ScaleFactorY = m_Asset.MaxHeight / 0xffff;
            m_DefaultHeight = m_Asset.DefaultHeight;
            var s_RootCoverage = SourceCoverage(m_Asset.Root, null, 0);
            m_WorldCoverageSide = s_RootCoverage.MaxX - s_RootCoverage.MinX;
            m_NodeLevelMax = GetLevelMax(m_Asset.Root, 0);
            m_HeightfieldSamplesPerMinMaxSampleSide = 16;
            var s_SamplesPerSidePot = s_TargetTileSamplesPerSide - 2 * s_TargetTileBorderWidth - 1;
            m_MinMaxLevelZeroSize = s_SamplesPerSidePot / m_HeightfieldSamplesPerMinMaxSampleSide;
            if (m_MinMaxLevelZeroSize == 0 || s_SamplesPerSidePot / 8 == 0)
                throw new NotSupportedException($"a node of {s_SamplesPerSidePot} samples is too small for the min/max and occluder grids");
            m_MinMaxLevelCount = IntLog2(m_MinMaxLevelZeroSize) + 1;
            m_HeightfieldSamplesPerOccluderGridSampleSide = 8;
            m_OccluderGridLevelCount = IntLog2(s_SamplesPerSidePot / m_HeightfieldSamplesPerOccluderGridSampleSide) + 1;
            if (m_OccluderGridLevelCount < 2)
                throw new NotSupportedException("the occluder grid calculation needs at least two occluder grid levels");

            InitializeRasterTree(s_TargetTileSamplesPerSide, s_TargetTileBorderWidth, s_RootCoverage);
            PostInitialize();
        }

        private static Box SourceCoverage(HeightfieldSourceNode p_Node, Box? p_Parent, int p_ChildIndex)
        {
            if (p_Node.WorldCoverage is { Length: 4 } c)
                return new Box(c[0], c[1], c[2], c[3]);
            if (p_Parent is not { } s_Parent)
                throw new ArgumentException("the root raster node needs a WorldCoverage");
            var s_Half = s_Parent.SizeX * 0.5f;
            var s_MinX = s_Parent.MinX + s_Half * s_ChildOffsetX[p_ChildIndex];
            var s_MinY = s_Parent.MinY + s_Half * s_ChildOffsetY[p_ChildIndex];
            return new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half);
        }

        private static uint GetLevelMax(HeightfieldSourceNode p_Node, uint p_Level)
        {
            if (p_Node.Children is not { Length: > 0 })
                return p_Level;
            uint s_Max = 0;
            foreach (var s_Child in p_Node.Children)
                s_Max = System.Math.Max(s_Max, GetLevelMax(s_Child, p_Level + 1));
            return s_Max;
        }

        // Tree setup as the engine does it for the heightfield (no low-LOD skip, first level not persistent, default tiles
        // true, finalize true)
        private void InitializeRasterTree(uint p_TargetNodeSamplesPerSide, uint p_TargetNodeBorderWidth, Box p_RootCoverage)
        {
            m_TargetNodeBorderWidth = p_TargetNodeBorderWidth;
            m_TargetNodeSamplesPerSide = p_TargetNodeSamplesPerSide;
            m_SourceNodeBorderWidth = (m_Asset.DataSamplesPerNodeSide - m_Asset.TileSamplesPerNodeSide) / 2;
            m_SourceSamplesPerSidePot = m_Asset.DataSamplesPerNodeSide - 2 * m_SourceNodeBorderWidth - 1;     // SampleCenter_TopLeft
            m_TargetSamplesPerSidePot = m_TargetNodeSamplesPerSide - 2 * m_TargetNodeBorderWidth - 1;

            m_Root = new Node { NonOverlappingWorldCoverage = p_RootCoverage, Usage = NodeUsage.Default };
            m_Root.Raster.SamplesPerSide = m_TargetNodeSamplesPerSide;
            m_Root.Raster.SamplesPerMeter = m_TargetSamplesPerSidePot / p_RootCoverage.SizeX;
            var s_RootMetersPerSample = p_RootCoverage.SizeX / m_TargetSamplesPerSidePot;
            m_Root.Raster.Coverage = p_RootCoverage;
            m_Root.Raster.Coverage.ExpandBorder(s_RootMetersPerSample * m_TargetNodeBorderWidth);

            // Source nodes with their coverages, breadth first
            var s_Sources = new List<(HeightfieldSourceNode Node, Box Coverage)> { (m_Asset.Root, p_RootCoverage) };
            for (var q = 0; q < s_Sources.Count; ++q)
            {
                var (s_Node, s_Coverage) = s_Sources[q];
                if (s_Node.Children is not { Length: > 0 })
                    continue;
                if (s_Node.Children.Length != 4)
                    throw new ArgumentException("a raster quadtree node has four children or none");
                for (var i = 0; i < 4; ++i)
                    s_Sources.Add((s_Node.Children[i], SourceCoverage(s_Node.Children[i], s_Coverage, i)));
            }

            ShapePipelineTree(m_Asset.Root, p_RootCoverage);

            // Copy raster data from source tree into target tree, inverse breadth first (bottom up)
            for (var q = s_Sources.Count - 1; q >= 0; --q)
                GenerateLeafNodeData(s_Sources[q].Node, s_Sources[q].Coverage);

            // Finalize: fill inner nodes bottom up
            var s_Targets = BreadthFirst();
            for (var q = s_Targets.Count - 1; q >= 0; --q)
                GenerateInnerNodeData(s_Targets[q]);
        }

        private List<Node> BreadthFirst()
        {
            var s_Queue = new List<Node> { m_Root };
            for (var q = 0; q < s_Queue.Count; ++q)
                foreach (var s_Child in s_Queue[q].Children)
                    if (s_Child != null)
                        s_Queue.Add(s_Child);
            return s_Queue;
        }

        private void Refine(Node p_Target)
        {
            for (var i = 0; i < 4; ++i)
            {
                var s_Child = new Node
                {
                    Level = (byte)(p_Target.Level + 1),
                    IndexX = (ushort)(p_Target.IndexX * 2 + s_ChildOffsetX[i]),
                    IndexY = (ushort)(p_Target.IndexY * 2 + s_ChildOffsetY[i]),
                    Usage = NodeUsage.Default,
                };
                var s_Half = p_Target.NonOverlappingWorldCoverage.SizeX * 0.5f;
                var s_MinX = p_Target.NonOverlappingWorldCoverage.MinX + s_Half * s_ChildOffsetX[i];
                var s_MinY = p_Target.NonOverlappingWorldCoverage.MinY + s_Half * s_ChildOffsetY[i];
                s_Child.NonOverlappingWorldCoverage = new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half);
                s_Child.Raster.SamplesPerSide = m_TargetNodeSamplesPerSide;
                s_Child.Raster.SamplesPerMeter = p_Target.Raster.SamplesPerMeter * 2.0f;
                s_Child.Raster.Coverage = s_Child.NonOverlappingWorldCoverage;
                if (m_TargetNodeBorderWidth > 0)
                {
                    var s_MetersPerSample = s_Child.NonOverlappingWorldCoverage.SizeX / m_TargetSamplesPerSidePot;
                    s_Child.Raster.Coverage.ExpandBorder(s_MetersPerSample * m_TargetNodeBorderWidth);
                }
                p_Target.Children[i] = s_Child;
            }
        }

        private void ShapePipelineTree(HeightfieldSourceNode p_Source, Box p_Coverage)
        {
            if (p_Source.Children is { Length: > 0 })
            {
                for (var i = 0; i < 4; ++i)
                    ShapePipelineTree(p_Source.Children[i], SourceCoverage(p_Source.Children[i], p_Coverage, i));
                if (p_Source.RasterFile.Length > 0)
                    m_Log.Add($"Ignoring raster data file \"{p_Source.RasterFile}\" since it is not on leaf level in the source tree. The data will be overwritten by a MIP generated from the leaf level");
                return;
            }

            var s_SourceSamplesPerMeter = m_SourceSamplesPerSidePot / p_Coverage.SizeX;
            var s_DesiredUsage = p_Source.Usage;
            if (m_Settings.BuildMode == BuildMode.InlineAll && s_DesiredUsage != NodeUsage.Disabled)
                s_DesiredUsage = NodeUsage.Persistent;
            ShapePipelineTreeToCoverage(m_Root, p_Coverage, s_SourceSamplesPerMeter, s_DesiredUsage);
            if (m_Root.Usage == NodeUsage.Disabled)
                m_Log.Add("All tiles in Heightfield raster are disabled. This leads to a performance penalty in runtime even though the feature has no data.");
        }

        private void ShapePipelineTreeToCoverage(Node p_Target, Box p_SourceCoverage, float p_SourceSamplesPerMeter, NodeUsage p_DesiredUsage)
        {
            if (!Box.InnerOverlap(p_SourceCoverage, p_Target.NonOverlappingWorldCoverage))
                return;

            if (p_DesiredUsage is NodeUsage.Persistent or NodeUsage.PersistentDedicatedServer)
            {
                p_Target.Usage = p_DesiredUsage;
            }
            else if (p_SourceCoverage.Covers(p_Target.NonOverlappingWorldCoverage) && p_DesiredUsage == NodeUsage.Disabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                return;
            }

            if (p_Target.Raster.SamplesPerMeter < p_SourceSamplesPerMeter && p_Target.Children[0] == null)
                Refine(p_Target);

            if (p_Target.Children[0] == null)
                return;

            var s_AllChildrenDisabled = true;
            foreach (var s_Child in p_Target.Children)
            {
                ShapePipelineTreeToCoverage(s_Child!, p_SourceCoverage, p_SourceSamplesPerMeter, p_DesiredUsage);
                if (s_Child!.Usage != NodeUsage.Disabled)
                    s_AllChildrenDisabled = false;
                if ((p_Target.Usage == NodeUsage.Persistent && s_Child.Usage == NodeUsage.PersistentDedicatedServer) ||
                    (p_Target.Usage == NodeUsage.PersistentDedicatedServer && s_Child.Usage == NodeUsage.Persistent))
                    m_Log.Add("Mixing 'Persistent' and 'Persistent Dedicated Server' tile usages is not supported.");
            }

            if (s_AllChildrenDisabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                p_Target.Children = new Node?[4];     // unrefine
            }
        }

        // Reads a leaf node's raster file into the tree
        private void GenerateLeafNodeData(HeightfieldSourceNode p_Source, Box p_Coverage)
        {
            // Files above leaf level are ignored; file-less leaves get a default tile
            if (p_Source.Children is { Length: > 0 })
                return;

            var s_Count = m_Asset.DataSamplesPerNodeSide * m_Asset.DataSamplesPerNodeSide;
            ushort[] s_Data;
            if (p_Source.Samples != null)
            {
                if (p_Source.Samples.Length != s_Count)
                    throw new ArgumentException($"Heightfield raster tile file \"{p_Source.RasterFile}\" has {p_Source.Samples.Length} samples; expected {s_Count}");
                s_Data = (ushort[])p_Source.Samples.Clone();
            }
            else
            {
                s_Data = new ushort[s_Count];
                Array.Fill(s_Data, DefaultSample);
            }

            // As the engine's tile loader does: snap lower-res tiles to power-of-two steps
            var s_NodeWidth = p_Coverage.MaxX - p_Coverage.MinX;
            var s_NodeLevel = (uint)(MathF.Log2(m_WorldCoverageSide / s_NodeWidth) + 0.5f);
            var s_Snap = (ushort)(1 << (int)(m_NodeLevelMax - s_NodeLevel));
            if (s_Snap > 1)
            {
                var s_HalfSnap = s_Snap / 2;
                var s_SnapMask = (int)(ushort)(-s_Snap);
                for (var i = 0; i < s_Data.Length; ++i)
                    s_Data[i] = unchecked((ushort)((s_Data[i] + s_HalfSnap) & s_SnapMask));
            }

            var s_SourceRaster = new Raster<ushort>
            {
                SamplesPerSide = m_Asset.DataSamplesPerNodeSide,
                Coverage = p_Coverage,
                Data = s_Data,
            };
            s_SourceRaster.SamplesPerMeter = m_SourceSamplesPerSidePot / p_Coverage.SizeX;
            s_SourceRaster.Coverage.ExpandBorder(m_SourceNodeBorderWidth / s_SourceRaster.SamplesPerMeter);
            ResampleRasterIntoTree(m_Root, s_SourceRaster);
        }

        private void AllocateRasterDataWithDefaultValue(Raster<ushort> p_Raster)
        {
            if (p_Raster.HasData)
                return;
            p_Raster.Data = new ushort[p_Raster.SamplesPerSide * p_Raster.SamplesPerSide];
            Array.Fill(p_Raster.Data, DefaultSample);
        }

        // u16, one channel, point shrink, bilinear magnify, no source border, texels are points
        private static void ResampleSubraster(Raster<ushort> p_Target, Raster<ushort> p_Source) => Resample(p_Target, p_Source, true);

        private void ResampleRasterIntoTree(Node p_Target, Raster<ushort> p_Source)
        {
            if (!Box.Overlap(p_Source.Coverage, p_Target.Raster.Coverage))
                return;

            if ((p_Target.Usage != NodeUsage.Disabled || m_Settings.DisabledNodesKeepData) && (p_Target.Raster.SamplesPerMeter >= p_Source.SamplesPerMeter || !p_Target.HasChildren))
            {
                AllocateRasterDataWithDefaultValue(p_Target.Raster);
                ResampleSubraster(p_Target.Raster, p_Source);
            }

            if (p_Target.HasChildren)
                foreach (var s_Child in p_Target.Children)
                    ResampleRasterIntoTree(s_Child!, p_Source);
        }

        private void GenerateInnerNodeData(Node p_Node)
        {
            if (p_Node.Usage == NodeUsage.Disabled)
                return;

            var s_Overlapping = new List<Raster<ushort>>();
            GetOverlappingRastersAtLevel(s_Overlapping, p_Node.Level + 1, p_Node.Raster.Coverage, m_Root);
            if (s_Overlapping.Count == 0)
                return;

            AllocateRasterDataWithDefaultValue(p_Node.Raster);
            foreach (var s_Raster in s_Overlapping)
                ResampleSubraster(p_Node.Raster, s_Raster);
        }

        private static void GetOverlappingRastersAtLevel(List<Raster<ushort>> p_Out, int p_Level, Box p_Coverage, Node p_Node)
        {
            if (!Box.Overlap(p_Coverage, p_Node.Raster.Coverage))
                return;
            if (p_Node.Level == p_Level)
            {
                if (p_Node.Raster.HasData)
                    p_Out.Add(p_Node.Raster);
                return;
            }
            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    GetOverlappingRastersAtLevel(p_Out, p_Level, p_Coverage, s_Child!);
        }

        private void PostInitialize()
        {
            // The first valid level needs data
            EnsureDefaultData(m_Root);

            ClampToEdge(m_Root);

            if (!m_Root.HasData && m_Root.Usage != NodeUsage.Skipped)
                m_Log.Add("Heightfield has no data attached. Creating default low-resolution raster.");

            // Heights below the hole marker would read as holes in Havok; snap them up
            if (m_Settings.HeightfieldMaxFilterEnable)
            {
                var s_Epsilon = (ushort)(FloatToU16(0.1f * 0xffff / m_Asset.MaxHeight) + 2);
                HeightfieldMaxFilter(m_Root, s_Epsilon);
            }

            GenerateMinMaxData(m_Root);

            // Patch shadow angle: no place in the 2013.2 node; holes: no non-physics layer

            GenerateOccluderGrid(m_Root);

            if (m_Settings.DensityMapEnable)
            {
                m_DensityMapNodeBorderWidth = 1;
                m_DensityMapResolutionRatio = 0.25f;
                m_DensityMapNodeSamplesPerSidePot = (uint)(m_TargetSamplesPerSidePot * m_DensityMapResolutionRatio);
                m_DensityMapNodeSamplesPerSide = m_DensityMapNodeSamplesPerSidePot + 2 * m_DensityMapNodeBorderWidth + 1;
                GenerateDensityMapData(m_Root);
                // User density map: not applied (the converted levels have none)
            }

            if (m_Settings.BuildMode == BuildMode.InlinePersistentRemoveRest)
                PruneNonPersistent(m_Root);

            if (m_Settings.SkipLevels > 0)
            {
                SkipFirstLevelsData(m_Root, m_Settings.SkipLevels);
                if (m_Settings.MarkFirstValidLevelPersistent)
                    MarkFirstValidLevelPersistent(m_Root);
            }
            else
            {
                m_Root.Usage = NodeUsage.Persistent;
            }
        }

        private void EnsureDefaultData(Node p_Node)
        {
            if (p_Node.Usage != NodeUsage.Skipped)
            {
                if (p_Node.Usage != NodeUsage.Disabled && !p_Node.HasData)
                {
                    AllocateRasterDataWithDefaultValue(p_Node.Raster);
                    p_Node.Children = new Node?[4];     // unrefine
                }
                return;
            }
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    EnsureDefaultData(s_Child!);
        }

        private void ClampToEdge(Node p_Node)
        {
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    ClampToEdge(s_Child!);

            if (!p_Node.IsOnQuadtreeBoundary || !p_Node.HasData)
                return;

            var s_Fixup = (int)m_TargetNodeBorderWidth;
            if (s_Fixup <= 0)
                return;

            var n = (int)m_TargetNodeSamplesPerSide;
            var s_MaxIndex = (1u << p_Node.Level) - 1;
            var r = p_Node.Raster.Data!;

            if (p_Node.IndexX == 0)
                for (var y = 0; y < n; ++y)
                {
                    var s_Sample = r[s_Fixup + n * y];
                    for (var x = 0; x < s_Fixup; ++x) r[x + n * y] = s_Sample;
                }

            if (p_Node.IndexY == 0)
                for (var x = 0; x < n; ++x)
                {
                    var s_Sample = r[x + n * s_Fixup];
                    for (var y = 0; y < s_Fixup; ++y) r[x + n * y] = s_Sample;
                }

            if (p_Node.IndexX == s_MaxIndex)
                for (var y = 0; y < n; ++y)
                {
                    var s_Sample = r[n - s_Fixup - 1 + n * y];
                    for (var x = n - s_Fixup; x < n; ++x) r[x + n * y] = s_Sample;
                }

            if (p_Node.IndexY == s_MaxIndex)
                for (var x = 0; x < n; ++x)
                {
                    var s_Sample = r[x + n * (n - s_Fixup - 1)];
                    for (var y = n - s_Fixup; y < n; ++y) r[x + n * y] = s_Sample;
                }
        }

        private static void HeightfieldMaxFilter(Node p_Node, ushort p_MinHeight)
        {
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    HeightfieldMaxFilter(s_Child!, p_MinHeight);

            if (!p_Node.HasData)
                return;
            var s_Data = p_Node.Raster.Data!;
            for (var i = 0; i < s_Data.Length; ++i)
                if (s_Data[i] < p_MinHeight)
                    s_Data[i] = p_MinHeight;
        }

        // Min/max data, children first
        private void GenerateMinMaxData(Node p_Node)
        {
            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    GenerateMinMaxData(s_Child!);
            InternalCalculateMinMaxData(p_Node);
        }

        private void InternalCalculateMinMaxData(Node p_Node)
        {
            if (!p_Node.HasData)
                return;

            var z = (int)m_MinMaxLevelZeroSize;
            var s_Mask = (int)m_HeightfieldSamplesPerMinMaxSampleSide - 1;
            var s_Per = (int)m_HeightfieldSamplesPerMinMaxSampleSide;
            p_Node.MinMaxLevelZeroSize = m_MinMaxLevelZeroSize;
            p_Node.MinMaxDatas = new List<ushort[]>();
            for (var i = 0; i < m_MinMaxLevelCount; ++i)
            {
                var s_Size = (z >> i) * (z >> i);
                var s_Level = new ushort[s_Size * 2];
                for (var j = 0; j < s_Size; ++j)
                {
                    s_Level[j * 2] = 65535;
                    s_Level[j * 2 + 1] = 0;
                }
                p_Node.MinMaxDatas.Add(s_Level);
            }

            var s_Dest = p_Node.MinMaxDatas[0];
            void Accumulate(int p_Offset, ushort p_Min, ushort p_Max)
            {
                s_Dest[p_Offset] = System.Math.Min(s_Dest[p_Offset], p_Min);
                s_Dest[p_Offset + 1] = System.Math.Max(s_Dest[p_Offset + 1], p_Max);
            }

            // From the heightfield, skipping the border; each min/max cell includes its far edge
            var n = (int)m_TargetNodeSamplesPerSide;
            var b = (int)m_TargetNodeBorderWidth;
            var s_Raster = p_Node.Raster.Data!;
            var s_XyEnd = n - b;
            for (var y = b; y < s_XyEnd; ++y)
            {
                for (var x = b; x < s_XyEnd; ++x)
                {
                    var s_Sample = s_Raster[n * y + x];
                    var y2 = (y - b) / s_Per;
                    var x2 = (x - b) / s_Per;
                    if (x2 < z && y2 < z)
                        Accumulate((y2 * z + x2) * 2, s_Sample, s_Sample);

                    var s_EdgeX = ((x - b) & s_Mask) == 0 && x2 > 0;
                    if (s_EdgeX && y2 < z)
                        Accumulate((y2 * z + x2 - 1) * 2, s_Sample, s_Sample);
                    var s_EdgeY = ((y - b) & s_Mask) == 0 && y2 > 0;
                    if (s_EdgeY && x2 < z)
                        Accumulate(((y2 - 1) * z + x2) * 2, s_Sample, s_Sample);
                    if (s_EdgeX && s_EdgeY)
                        Accumulate(((y2 - 1) * z + x2 - 1) * 2, s_Sample, s_Sample);
                }
            }

            // From the children's min/max, for sharp features the coarser heightfield misses
            if (p_Node.HasChildren)
            {
                var s_Quadrant = z / 2;
                for (var c = 0; c < 4; ++c)
                {
                    var s_Child = p_Node.Children[c]!;
                    if (!s_Child.HasData)
                        continue;
                    var s_Source = s_Child.MinMaxDatas[0];
                    var s_OffsetX = s_ChildOffsetX[c] * s_Quadrant;
                    var s_OffsetY = s_ChildOffsetY[c] * s_Quadrant;
                    var s = 0;
                    for (var y = 0; y < z; ++y)
                        for (var x = 0; x < z; ++x, s += 2)
                            Accumulate((((y >> 1) + s_OffsetY) * z + (x >> 1) + s_OffsetX) * 2, s_Source[s], s_Source[s + 1]);
                }
            }

            // Pass level 0 down to the coarser levels
            for (var l = 1; l < m_MinMaxLevelCount; ++l)
            {
                var s_Source = p_Node.MinMaxDatas[l - 1];
                var s_Target = p_Node.MinMaxDatas[l];
                var s_SourceSide = z >> (l - 1);
                var s_TargetSide = s_SourceSide / 2;
                var s = 0;
                for (var y = 0; y < s_SourceSide; ++y)
                {
                    for (var x = 0; x < s_SourceSide; ++x, s += 2)
                    {
                        var o = ((y >> 1) * s_TargetSide + (x >> 1)) * 2;
                        s_Target[o] = System.Math.Min(s_Target[o], s_Source[s]);
                        s_Target[o + 1] = System.Math.Max(s_Target[o + 1], s_Source[s + 1]);
                    }
                }
            }
        }

        private void GenerateOccluderGrid(Node p_Root)
        {
            GenerateOccluderGridHelper(p_Root);
            MatchNodeEdges(p_Root, p_Root);
        }

        private void GenerateOccluderGridHelper(Node p_Node)
        {
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    GenerateOccluderGridHelper(s_Child!);
            InternalCalculateOccluderGrid(p_Node);
        }

        private void InternalCalculateOccluderGrid(Node p_Node)
        {
            if (!p_Node.HasData)
                return;

            var s_LevelCount = (int)m_OccluderGridLevelCount;
            if (!m_Settings.OccluderGridsEnable)
            {
                p_Node.OccluderGrids = Enumerable.Range(0, s_LevelCount).Select(l => new ushort[((1 << l) + 1) * ((1 << l) + 1)]).ToList();
                return;
            }

            p_Node.OccluderGrids = Enumerable.Range(0, s_LevelCount).Select(_ => Array.Empty<ushort>()).ToList();
            var s_SizeX = p_Node.NonOverlappingWorldCoverage.SizeX;
            var s_WorldScaleY = m_ScaleFactorY;

            for (var l = s_LevelCount - 1; l >= 0; --l)
            {
                var s_TargetSide = (1 << l) + 1;
                var s_TargetGrid = new ushort[s_TargetSide * s_TargetSide];
                Array.Fill(s_TargetGrid, (ushort)0xffff);
                p_Node.OccluderGrids[l] = s_TargetGrid;

                ushort[]? s_SourceGrid = null;
                var s_Stride = 0;
                var s_Border = 0;
                var s_PixelsPerTarget = 0;
                var s_SourceMpp = 0.0f;
                var s_TargetMpp = s_SizeX / (s_TargetSide - 1);

                if (l == s_LevelCount - 1)
                {
                    // The node's first level: from the children's grids, or the elevation raster
                    var s_ChildSourceCount = 0;
                    if (p_Node.HasChildren)
                    {
                        for (var c = 0; c < 4; ++c)
                        {
                            var s_Child = p_Node.Children[c]!;
                            if (!s_Child.HasData)
                                continue;
                            ++s_ChildSourceCount;

                            var s_ChildLevel = l - 1;
                            var s_ChildGrid = s_Child.OccluderGrids[s_ChildLevel];
                            var s_ChildSide = (1 << s_ChildLevel) + 1;
                            var s_OffsetX = s_ChildOffsetX[c] * (s_ChildSide - 1);
                            var s_OffsetY = s_ChildOffsetY[c] * (s_ChildSide - 1);
                            for (var sy = 0; sy < s_ChildSide; ++sy)
                                for (var sx = 0; sx < s_ChildSide; ++sx)
                                    s_TargetGrid[sx + s_OffsetX + (sy + s_OffsetY) * s_TargetSide] = s_ChildGrid[sx + sy * s_ChildSide];
                        }
                    }

                    // The raw heightfield only if some child data was missing
                    if (s_ChildSourceCount < 4)
                    {
                        s_SourceGrid = p_Node.Raster.Data!;
                        s_Stride = (int)m_TargetNodeSamplesPerSide;
                        s_Border = 1;
                        s_PixelsPerTarget = (s_Stride - 3) / (s_TargetSide - 1);
                        s_SourceMpp = s_SizeX / (s_Stride - 3);
                    }
                }
                else
                {
                    // Consecutive level: from the previous level
                    s_SourceGrid = p_Node.OccluderGrids[l + 1];
                    s_Stride = (1 << (l + 1)) + 1;
                    s_Border = 0;
                    s_PixelsPerTarget = (s_Stride - 1) / (s_TargetSide - 1);
                    s_SourceMpp = s_SizeX / (s_Stride - 1);
                }

                if (s_SourceGrid == null)
                    continue;

                for (var ty = 0; ty < s_TargetSide - 1; ++ty)
                {
                    for (var tx = 0; tx < s_TargetSide - 1; ++tx)
                    {
                        // Lock a plane through the four cell corners (clamped to edge on the source)
                        var s_Offset00 = (ty * s_PixelsPerTarget + s_Border) * s_Stride + tx * s_PixelsPerTarget + s_Border;
                        var s_Offset01 = System.Math.Min((ty + 1) * s_PixelsPerTarget + s_Border, s_Stride - 1 - 2 * s_Border) * s_Stride + tx * s_PixelsPerTarget + s_Border;
                        var s_Offset10 = (ty * s_PixelsPerTarget + s_Border) * s_Stride + System.Math.Min((tx + 1) * s_PixelsPerTarget + s_Border, s_Stride - 1 - 2 * s_Border);
                        var s_Offset11 = System.Math.Min((ty + 1) * s_PixelsPerTarget + s_Border, s_Stride - 1 - s_Border) * s_Stride + System.Math.Min((tx + 1) * s_PixelsPerTarget + s_Border, s_Stride - 1 - 2 * s_Border);
                        var c00 = new Vec3(tx * s_TargetMpp, s_SourceGrid[s_Offset00] * s_WorldScaleY, ty * s_TargetMpp);
                        var c01 = new Vec3(tx * s_TargetMpp, s_SourceGrid[s_Offset01] * s_WorldScaleY, (ty + 1) * s_TargetMpp);
                        var c10 = new Vec3((tx + 1) * s_TargetMpp, s_SourceGrid[s_Offset10] * s_WorldScaleY, ty * s_TargetMpp);
                        var c11 = new Vec3((tx + 1) * s_TargetMpp, s_SourceGrid[s_Offset11] * s_WorldScaleY, (ty + 1) * s_TargetMpp);
                        var s_Normal = Vec3.Cross(c11 - c00, c10 - c01).Normal();

                        // The largest plane elevation that keeps every sample above it
                        var s_PlaneConstantMin = float.MaxValue;
                        var s_IncludesHole = false;
                        for (int sy = ty * s_PixelsPerTarget, s_SyEnd = (ty + 1) * s_PixelsPerTarget; sy <= s_SyEnd; ++sy)
                        {
                            for (int sx = tx * s_PixelsPerTarget, s_SxEnd = (tx + 1) * s_PixelsPerTarget; sx <= s_SxEnd; ++sx)
                            {
                                var s_Raw = s_SourceGrid[System.Math.Min(sx + s_Border, s_Stride - 1 - 2 * s_Border) + System.Math.Min(sy + s_Border, s_Stride - 1 - 2 * s_Border) * s_Stride];
                                if (s_Raw == 0)
                                {
                                    s_IncludesHole = true;
                                    continue;
                                }
                                var s_Elevation = s_Raw * s_WorldScaleY;
                                var s_Point = new Vec3(sx * s_SourceMpp, s_Elevation, sy * s_SourceMpp);
                                s_PlaneConstantMin = System.Math.Min(Vec3.Dot(s_Normal, s_Point), s_PlaneConstantMin);
                            }
                        }

                        var s_MinValue = s_IncludesHole ? 0.0f : 0.0f + 1.0f;
                        var s_MaxValue = s_IncludesHole ? 0.0f : 1e16f;
                        ushort Corner(Vec3 p_C) => FloatToU16(System.Math.Clamp((s_PlaneConstantMin - (s_Normal.X * p_C.X + s_Normal.Z * p_C.Z)) / (s_Normal.Y * s_WorldScaleY), s_MinValue, s_MaxValue));
                        void Write(int p_Index, Vec3 p_C) => s_TargetGrid[p_Index] = System.Math.Min(s_TargetGrid[p_Index], Corner(p_C));
                        Write(tx + ty * s_TargetSide, c00);
                        Write(tx + (ty + 1) * s_TargetSide, c01);
                        Write((tx + 1) + (ty + 1) * s_TargetSide, c11);
                        Write((tx + 1) + ty * s_TargetSide, c10);
                    }
                }
            }
        }

        private static void GetEdgeData(Node p_Node, int p_Edge, int p_SamplesPerEdge, out int p_Dx, out int p_Dy, out int p_StartX, out int p_StartY, out int p_Child0, out int p_Child1, out Box p_EdgeCoverage)
        {
            var c = p_Node.NonOverlappingWorldCoverage;
            switch (p_Edge)
            {
                case 0:     // Upper
                    p_Dx = 1; p_Dy = 0; p_StartX = 0; p_StartY = 0;
                    p_EdgeCoverage = new Box(c.MinX, c.MinY, c.MaxX, c.MinY);
                    p_Child0 = 0; p_Child1 = 1;
                    break;
                case 1:     // Right
                    p_Dx = 0; p_Dy = 1; p_StartX = p_SamplesPerEdge - 1; p_StartY = 0;
                    p_EdgeCoverage = new Box(c.MaxX, c.MinY, c.MaxX, c.MaxY);
                    p_Child0 = 1; p_Child1 = 2;
                    break;
                case 2:     // Bottom
                    p_Dx = 1; p_Dy = 0; p_StartX = 0; p_StartY = p_SamplesPerEdge - 1;
                    p_EdgeCoverage = new Box(c.MinX, c.MaxY, c.MaxX, c.MaxY);
                    p_Child0 = 2; p_Child1 = 3;
                    break;
                default:    // Left
                    p_Dx = 0; p_Dy = 1; p_StartX = 0; p_StartY = 0;
                    p_EdgeCoverage = new Box(c.MinX, c.MinY, c.MinX, c.MaxY);
                    p_Child0 = 3; p_Child1 = 0;
                    break;
            }
        }

        private void MatchNodeEdges(Node p_Node, Node p_Root)
        {
            for (var l = p_Node.OccluderGrids.Count - 1; l >= 0; --l)
            {
                var s_Grid = p_Node.OccluderGrids[l];
                for (var e = 0; e < 4; ++e)
                {
                    var s_SamplesPerEdge = (1 << l) + 1;
                    var s_MetersPerSample = p_Node.NonOverlappingWorldCoverage.SizeX / (s_SamplesPerEdge - 1);
                    GetEdgeData(p_Node, e, s_SamplesPerEdge, out var s_Dx, out var s_Dy, out var s_StartX, out var s_StartY, out var s_Child0, out var s_Child1, out var s_EdgeCoverage);

                    const int c_MaxEdgeOctaveSpan = 0;
                    var s_LevelBegin = p_Node.Level + l;
                    var s_LevelEnd = s_LevelBegin + c_MaxEdgeOctaveSpan + 1;
                    var s_NodeLevelBegin = (int)p_Node.Level;
                    var s_NodeLevelEnd = p_Node.Level + c_MaxEdgeOctaveSpan + 1;
                    var s_HasChildData = p_Node.HasChildren && p_Node.Children[s_Child0]!.HasData && p_Node.Children[s_Child1]!.HasData;
                    if (l == p_Node.OccluderGrids.Count - 1 && !s_HasChildData)
                    {
                        s_LevelEnd = 10000;
                        s_NodeLevelEnd = 10000;
                    }

                    var s_Samples = new List<Vec3>();
                    GetEdgeOccluderGridSamples(s_Samples, p_Root, p_Node, s_EdgeCoverage, s_LevelBegin, s_LevelEnd, s_NodeLevelBegin, s_NodeLevelEnd);

                    // Lower our edge until it is below all samples
                    var s_EdgeVectorX = s_Dx / s_MetersPerSample;
                    var s_EdgeVectorY = s_Dy / s_MetersPerSample;
                    foreach (var s_Sample in s_Samples)
                    {
                        var s_EdgeOffset = (s_Sample.X - s_EdgeCoverage.MinX) * s_EdgeVectorX + (s_Sample.Z - s_EdgeCoverage.MinY) * s_EdgeVectorY;
                        var s_Integer = MathF.Floor(s_EdgeOffset);
                        var s_Index = unchecked((uint)FloatToInt(s_Integer));
                        if (s_Index >= s_SamplesPerEdge)
                            throw new InvalidOperationException("occluder grid edge sample outside the edge");
                        var s_Weight = s_EdgeOffset - s_Index;
                        var g0 = (int)(s_StartX + s_Dx * s_Index + (s_StartY + s_Dy * s_Index) * s_SamplesPerEdge);
                        if (s_Weight == 0)
                        {
                            var s_Difference = System.Math.Min(0.0f, s_Sample.Y - s_Grid[g0]);
                            s_Grid[g0] = unchecked((ushort)(s_Grid[g0] + FloatToU16(s_Difference)));
                        }
                        else
                        {
                            var g1 = (int)(s_StartX + s_Dx * (s_Index + 1) + (s_StartY + s_Dy * (s_Index + 1)) * s_SamplesPerEdge);
                            var s_Interpolated = s_Grid[g0] * (1 - s_Weight) + s_Grid[g1] * s_Weight;
                            var s_Difference = System.Math.Min(0.0f, s_Sample.Y - s_Interpolated);
                            s_Grid[g1] = unchecked((ushort)(s_Grid[g1] + FloatToU16(s_Difference)));
                        }
                    }
                }
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    MatchNodeEdges(s_Child!, p_Root);
        }

        private static void GetEdgeOccluderGridSamples(List<Vec3> p_Out, Node p_Node, Node p_Excluded, Box p_EdgeCoverage, int p_LevelBegin, int p_LevelEnd, int p_NodeLevelBegin, int p_NodeLevelEnd)
        {
            if (!Box.Overlap(p_Node.NonOverlappingWorldCoverage, p_EdgeCoverage) || p_Node.SameId(p_Excluded) || p_Node.Level >= p_NodeLevelEnd || !p_Node.HasData)
                return;

            if (p_Node.Level >= p_NodeLevelBegin)
            {
                var s_Begin = p_LevelBegin >= p_Node.Level ? p_LevelBegin - p_Node.Level : 0;
                var s_End = System.Math.Min(p_Node.OccluderGrids.Count, p_LevelEnd - p_Node.Level);
                for (var r = s_Begin; r < s_End; ++r)
                {
                    int s_EdgeIndex;
                    if (p_EdgeCoverage.MinX == p_EdgeCoverage.MaxX)
                        s_EdgeIndex = p_EdgeCoverage.MinX == p_Node.NonOverlappingWorldCoverage.MinX ? 3 : 1;
                    else
                        s_EdgeIndex = p_EdgeCoverage.MinY == p_Node.NonOverlappingWorldCoverage.MinY ? 0 : 2;

                    var s_SamplesPerEdge = (1 << r) + 1;
                    var s_MetersPerSample = p_Node.NonOverlappingWorldCoverage.SizeX / (s_SamplesPerEdge - 1);
                    GetEdgeData(p_Node, s_EdgeIndex, s_SamplesPerEdge, out var s_Dx, out var s_Dy, out var s_StartX, out var s_StartY, out _, out _, out _);

                    var s_Grid = p_Node.OccluderGrids[r];
                    for (var i = 0; i < s_SamplesPerEdge; ++i)
                    {
                        var x = s_Dx * i + s_StartX;
                        var y = s_Dy * i + s_StartY;
                        var s_PositionX = x * s_MetersPerSample + p_Node.NonOverlappingWorldCoverage.MinX;
                        var s_PositionY = y * s_MetersPerSample + p_Node.NonOverlappingWorldCoverage.MinY;
                        if (p_EdgeCoverage.Covers(s_PositionX, s_PositionY))
                            p_Out.Add(new Vec3(s_PositionX, s_Grid[x + y * s_SamplesPerEdge], s_PositionY));
                    }
                }
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    GetEdgeOccluderGridSamples(p_Out, s_Child!, p_Excluded, p_EdgeCoverage, p_LevelBegin, p_LevelEnd, p_NodeLevelBegin, p_NodeLevelEnd);
        }

        // ---- density map generation and helpers ----

        private Node GetLeafNode(Node p_Node, float p_X, float p_Y)
        {
            while (p_Node.HasChildren)
            {
                var c = p_Node.NonOverlappingWorldCoverage;
                var s_OffsetX = (uint)(((double)p_X - c.MinX) / ((double)c.SizeX * 0.5f));
                var s_OffsetZ = (uint)(((double)p_Y - c.MinY) / ((double)(c.MaxY - c.MinY) * 0.5f));
                var s_Index = s_OffsetX == 0 ? (s_OffsetZ == 0 ? 0 : 3) : (s_OffsetZ == 0 ? 1 : 2);
                p_Node = p_Node.Children[s_Index]!;
            }
            return p_Node;
        }

        private ushort GetHeightSampleClamped(float p_X, float p_Y, ref Node? p_Cache)
        {
            var r = m_Root.NonOverlappingWorldCoverage;
            var x = System.Math.Clamp(p_X, r.MinX, r.MaxX);
            var y = System.Math.Clamp(p_Y, r.MinY, r.MaxY);

            if (p_Cache == null || !p_Cache.NonOverlappingWorldCoverage.Covers(x, y))
                p_Cache = GetLeafNode(m_Root, x, y);

            if (!p_Cache.HasData)
                return (ushort)MathF.Floor(m_DefaultHeight / m_ScaleFactorY);

            var c = p_Cache.NonOverlappingWorldCoverage;
            var s_RasterX = (uint)((x - c.MinX) * p_Cache.Raster.SamplesPerMeter + 0.5f) + m_TargetNodeBorderWidth;
            var s_RasterY = (uint)((y - c.MinY) * p_Cache.Raster.SamplesPerMeter + 0.5f) + m_TargetNodeBorderWidth;
            return p_Cache.Raster.Data![s_RasterX + s_RasterY * m_TargetNodeSamplesPerSide];
        }

        private delegate float DensityFilter(ushort[] p_Data, int p_Index, int p_SampleCount, float p_MetersPerSample);

        private void GenerateDensityMapData(Node p_Root)
        {
            var s_Factor = (int)m_TargetSamplesPerSidePot / (int)m_DensityMapNodeSamplesPerSidePot;
            var s_FilterSize = s_Factor;
            var s_Preprocess = m_Asset.PreprocessDensityMap;

            DensityFilter s_FilterFunction = m_Asset.DensityMapFilterType switch
            {
                HeightfieldDensityMapFilter.SecondOrderDifference => DensityMapFilters.SecondOrderDifference,
                HeightfieldDensityMapFilter.GaussianCurvature => DensityMapFilters.GaussianCurvature,
                HeightfieldDensityMapFilter.LaplaceBeltrami => DensityMapFilters.LaplaceBeltrami,
                HeightfieldDensityMapFilter.LaplaceBeltramiNoVoronoi => DensityMapFilters.LaplaceBeltramiNoVoronoi,
                _ => DensityMapFilters.MeanCurvature,
            };

            var s_ExtraBorder = 8 * s_FilterSize;
            var s_XSize = (int)m_TargetSamplesPerSidePot + s_ExtraBorder;
            var s_DxSize = s_XSize / 4;
            var s_DySize = s_DxSize;
            s_XSize += 4;
            var s_YSize = s_XSize;

            // Breadth first; leaves collected in order
            var s_NodeQueue = new List<Node> { p_Root };
            var s_LeafQueue = new List<Node>();
            for (var q = 0; q < s_NodeQueue.Count; ++q)
            {
                if (!s_NodeQueue[q].HasChildren)
                    s_LeafQueue.Add(s_NodeQueue[q]);
                else
                    foreach (var s_Child in s_NodeQueue[q].Children)
                        if (s_Child != null)
                            s_NodeQueue.Add(s_Child);
            }

            // Set up all nodes (128 everywhere: the engine's default density)
            for (var q = s_NodeQueue.Count - 1; q >= 0; --q)
            {
                var s_Node = s_NodeQueue[q];
                var s_TargetSamplesPerMeter = s_Node.Raster.SamplesPerMeter * m_DensityMapResolutionRatio;
                s_Node.DensityMapData.Coverage = s_Node.NonOverlappingWorldCoverage;
                s_Node.DensityMapData.Coverage.ExpandBorder(m_DensityMapNodeBorderWidth / s_TargetSamplesPerMeter);
                s_Node.DensityMapData.SamplesPerSide = m_DensityMapNodeSamplesPerSide;
                s_Node.DensityMapData.SamplesPerMeter = s_TargetSamplesPerMeter;
                if (!s_Node.DensityMapData.HasData)
                {
                    s_Node.DensityMapData.Data = new byte[m_DensityMapNodeSamplesPerSide * m_DensityMapNodeSamplesPerSide];
                    Array.Fill(s_Node.DensityMapData.Data, (byte)128);
                }
            }

            if (m_Settings.DummyDensityMapEnable)
                return;

            s_LeafQueue.Reverse();

            var s_Exponent = m_Asset.DensityMapCurvatureExponent;
            var s_Gain = m_Asset.DensityMapCurvatureGain;
            var s_DensityFilterSize = m_Asset.DensityMapFilterSize;

            var s_DensityMaps = new Raster<byte>[s_LeafQueue.Count];
            for (var i = 0; i < s_LeafQueue.Count; ++i)
            {
                var s_Node = s_LeafQueue[i];
                var s_DensityData = new byte[s_DxSize * s_DySize];
                var s_Heights = new ushort[s_XSize * s_YSize];
                var s_Filtered = new byte[s_DxSize * s_DySize];
                Node? s_Cache = null;

                var s_DataCoverage = s_Node.NonOverlappingWorldCoverage;
                var s_NodeWorldSize = s_DataCoverage.MaxX - s_DataCoverage.MinX;
                var s_NodeUnitSize = s_NodeWorldSize / (float)m_TargetSamplesPerSidePot;

                // Expand the source so features on splatting edges are not missed
                var s_Offset = s_NodeUnitSize * (s_ExtraBorder / 2 + 2);
                var s_ResampleOffset = s_NodeUnitSize * (s_ExtraBorder / 2);
                var s_ResampleCoverage = s_DataCoverage;
                s_DataCoverage.ExpandBorder(s_Offset);
                s_ResampleCoverage.ExpandBorder(s_ResampleOffset);

                s_NodeWorldSize = s_DataCoverage.MaxX - s_DataCoverage.MinX;
                var s_RoughnessWorldSize = s_ResampleCoverage.MaxX - s_ResampleCoverage.MinX;
                s_NodeUnitSize = s_NodeWorldSize / s_XSize;
                var s_DensityNodeUnitSize = s_RoughnessWorldSize / s_DxSize;

                for (var y = 0; y < s_YSize; ++y)
                    for (var x = 0; x < s_XSize; ++x)
                        s_Heights[x + y * s_XSize] = GetHeightSampleClamped(s_DataCoverage.MinX + x * s_NodeUnitSize, s_DataCoverage.MinY + y * s_NodeUnitSize, ref s_Cache);

                // Downsample: the filter once per heightfield sample (plus overlap), max filtered
                var s_ScaleFactor = (s_XSize - 4) / (float)s_DxSize;
                for (var y = 0; y < s_DySize; ++y)
                {
                    for (var x = 0; x < s_DxSize; ++x)
                    {
                        var s_Index = x + y * s_DxSize;
                        s_DensityData[s_Index] = 0;
                        var s_SourceX = (int)MathF.Floor(x * s_ScaleFactor) + 2;
                        var s_SourceY = (int)MathF.Floor(y * s_ScaleFactor) + 2;
                        for (var fy = -1; fy <= s_FilterSize; ++fy)
                        {
                            for (var fx = -1; fx <= s_FilterSize; ++fx)
                            {
                                var s_OffsetIndex = s_SourceX + fx + (s_SourceY + fy) * s_XSize;
                                var s_Value = s_FilterFunction(s_Heights, s_OffsetIndex, s_XSize, s_NodeUnitSize);
                                var s_Abs = MathF.Abs(s_Value);
                                s_Abs = MathF.Pow(s_Abs, s_Exponent) * 0xff * s_Gain;
                                var s_U8 = (byte)System.Math.Min(FloatToU32(s_Abs), 0xffu);
                                s_DensityData[s_Index] = System.Math.Max(s_DensityData[s_Index], s_U8);
                            }
                        }
                    }
                }

                // Optional preprocessing: max filter of the editor's size (in meters)
                const int c_LodLevelsToSkipInBorderFiltering = 1;
                if (s_Preprocess)
                {
                    var s_Smooth = (int)System.Math.Max((uint)(s_DensityFilterSize * s_Node.DensityMapData.SamplesPerMeter), 1u);
                    var s_Edge = s_Smooth << c_LodLevelsToSkipInBorderFiltering;

                    for (var y = 0; y < s_DySize; ++y)
                    {
                        for (var x = 0; x < s_DxSize; ++x)
                        {
                            var s_Index = x + y * s_DxSize;
                            for (var fy = -s_Smooth; fy < s_Smooth + 1; ++fy)
                            {
                                for (var fx = -s_Smooth; fx < s_Smooth + 1; ++fx)
                                {
                                    var s_X = System.Math.Min(s_DxSize - 1, System.Math.Max(0, x + fx));
                                    var s_Y = System.Math.Min(s_DySize - 1, System.Math.Max(0, y + fy));
                                    s_Filtered[s_Index] = System.Math.Max(s_Filtered[s_Index], s_DensityData[s_X + s_Y * s_DxSize]);
                                }
                            }
                        }
                    }

                    // Border processing (borders are point sampled into inner nodes, so max filter them to a lower LOD)
                    var s_PotSide = (int)m_TargetSamplesPerSidePot / 4;
                    var s_Offset1 = (s_DxSize - s_PotSide) / 2;
                    var s_Offset2 = s_DxSize - s_Offset1;
                    for (var y = 0; y < s_DySize; ++y)
                        s_Filtered[s_Offset1 + y * s_DxSize] = FilterDensityMapEdges(s_DensityData, s_Offset1, y, s_DxSize, s_Edge);
                    for (var y = 0; y < s_DySize; ++y)
                        s_Filtered[s_Offset2 + y * s_DxSize] = FilterDensityMapEdges(s_DensityData, s_Offset2, y, s_DxSize, s_Edge);
                    for (var x = 0; x < s_DxSize; ++x)
                        s_Filtered[x + s_Offset1 * s_DxSize] = FilterDensityMapEdges(s_DensityData, x, s_Offset1, s_DxSize, s_Edge);
                    for (var x = 0; x < s_DxSize; ++x)
                        s_Filtered[x + s_Offset2 * s_DxSize] = FilterDensityMapEdges(s_DensityData, x, s_Offset2, s_DxSize, s_Edge);

                    Array.Copy(s_Filtered, s_DensityData, s_DensityData.Length);
                }

                s_DensityMaps[i] = new Raster<byte>
                {
                    Data = s_DensityData,
                    Coverage = s_ResampleCoverage,
                    SamplesPerSide = (uint)s_DxSize,
                    SamplesPerMeter = 1.0f / s_DensityNodeUnitSize,
                };
            }

            // Splat into the tree, sequentially in (reversed) leaf order
            foreach (var s_Map in s_DensityMaps)
                ResampleDensityRaster(p_Root, s_Map);

            // Inner nodes by point sampling the children (keeps edges continuous)
            GenerateInnerDensityNodeData(s_NodeQueue);

            // Then a max resampling of the inner area of inner nodes
            MaxResampleInnerDensityNodes(s_NodeQueue);
        }

        private void ResampleDensityRaster(Node p_Target, Raster<byte> p_Source)
        {
            if (!Box.Overlap(p_Source.Coverage, p_Target.DensityMapData.Coverage))
                return;

            var s_TargetSamplesPerMeter = p_Target.Raster.SamplesPerMeter * m_DensityMapResolutionRatio;
            if (s_TargetSamplesPerMeter >= p_Source.SamplesPerMeter || !p_Target.HasChildren)
                Resample(p_Target.DensityMapData, p_Source, false);

            if (p_Target.HasChildren)
                foreach (var s_Child in p_Target.Children)
                    ResampleDensityRaster(s_Child!, p_Source);
        }

        private static byte FilterDensityMapEdges(byte[] p_Source, int p_X, int p_Y, int p_SamplesPerSide, int p_FilterSize)
        {
            byte s_Result = 0;
            for (var fy = -p_FilterSize; fy < p_FilterSize + 1; ++fy)
            {
                for (var fx = -p_FilterSize; fx < p_FilterSize + 1; ++fx)
                {
                    var x = System.Math.Min(p_SamplesPerSide - 1, System.Math.Max(0, p_X + fx));
                    var y = System.Math.Min(p_SamplesPerSide - 1, System.Math.Max(0, p_Y + fy));
                    s_Result = System.Math.Max(s_Result, p_Source[x + y * p_SamplesPerSide]);
                }
            }
            return s_Result;
        }

        private static void GetOverlappingDensityRastersAtLevel(List<Raster<byte>> p_Out, int p_Level, Box p_Coverage, Node p_Node)
        {
            if (!Box.Overlap(p_Coverage, p_Node.DensityMapData.Coverage))
                return;
            if (p_Node.Level == p_Level)
            {
                if (p_Node.DensityMapData.HasData)
                    p_Out.Add(p_Node.DensityMapData);
                return;
            }
            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    GetOverlappingDensityRastersAtLevel(p_Out, p_Level, p_Coverage, s_Child!);
        }

        private void GenerateInnerDensityNodeData(List<Node> p_NodeQueue)
        {
            for (var q = p_NodeQueue.Count - 1; q >= 0; --q)
            {
                var s_Node = p_NodeQueue[q];
                if (!s_Node.HasChildren)
                    continue;
                var s_Overlapping = new List<Raster<byte>>();
                GetOverlappingDensityRastersAtLevel(s_Overlapping, s_Node.Level + 1, s_Node.DensityMapData.Coverage, m_Root);
                foreach (var s_Raster in s_Overlapping)
                    Resample(s_Node.DensityMapData, s_Raster, false);
            }
        }

        private void MaxResampleInnerDensityNodes(List<Node> p_NodeQueue)
        {
            var n = (int)m_DensityMapNodeSamplesPerSide;
            var b = (int)m_DensityMapNodeBorderWidth;
            for (var q = p_NodeQueue.Count - 1; q >= 0; --q)
            {
                var s_Node = p_NodeQueue[q];
                if (!s_Node.HasChildren)
                    continue;
                var c = s_Node.NonOverlappingWorldCoverage;
                var s_CenterX = c.MinX + (c.MaxX - c.MinX) / 2.0f;
                var s_CenterY = c.MinY + (c.MaxY - c.MinY) / 2.0f;
                var s_Data = s_Node.DensityMapData.Data!;

                foreach (var s_Child in s_Node.Children)
                {
                    var s_ChildData = s_Child!.DensityMapData.Data!;
                    var cc = s_Child.NonOverlappingWorldCoverage;
                    var s_ChildCenterX = cc.MinX + (cc.MaxX - cc.MinX) / 2.0f;
                    var s_ChildCenterY = cc.MinY + (cc.MaxY - cc.MinY) / 2.0f;

                    // Offset and size (top left first)
                    var s_OffsetX = b + 1;
                    var s_OffsetY = b + 1;
                    var s_SizeX = ((n - 2 * b - 1) / 2) - 1;
                    var s_SizeY = ((n - 2 * b - 1) / 2) - 1;
                    if (s_ChildCenterX < s_CenterX && s_ChildCenterY > s_CenterY)
                    {
                        s_OffsetY += s_SizeY; ++s_SizeY;                    // bottom left
                    }
                    else if (s_ChildCenterX > s_CenterX && s_ChildCenterY < s_CenterY)
                    {
                        s_OffsetX += s_SizeX; ++s_SizeX;                    // top right
                    }
                    else if (s_ChildCenterX > s_CenterX && s_ChildCenterY > s_CenterY)
                    {
                        s_OffsetX += s_SizeX; s_OffsetY += s_SizeY;         // bottom right
                        ++s_SizeX; ++s_SizeY;
                    }

                    for (var x = 0; x < s_SizeX; ++x)
                    {
                        for (var y = 0; y < s_SizeY; ++y)
                        {
                            var s_ParentIndex = (x + s_OffsetX) + (y + s_OffsetY) * n;
                            var s_ChildX = x * 2 + b + 1;
                            var s_ChildY = y * 2 + b + 1;
                            s_Data[s_ParentIndex] = 0;
                            for (var fx = 0; fx < 3; ++fx)
                            {
                                for (var fy = 0; fy < 3; ++fy)
                                {
                                    var s_X = System.Math.Min(n - 2, System.Math.Max(0, s_ChildX + fx));
                                    var s_Y = System.Math.Min(n - 2, System.Math.Max(0, s_ChildY + fy));
                                    s_Data[s_ParentIndex] = System.Math.Max(s_ChildData[s_X + s_Y * n], s_Data[s_ParentIndex]);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void PruneNonPersistent(Node p_Node)
        {
            if (p_Node.Usage == NodeUsage.Default)
            {
                p_Node.Children = new Node?[4];
                p_Node.Raster.Data = null;
            }
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    PruneNonPersistent(s_Child!);
        }

        private static void SkipFirstLevelsData(Node p_Node, uint p_FirstLevelWithData)
        {
            if (p_Node.Level >= p_FirstLevelWithData)
                return;

            if (p_Node.HasData)
            {
                var s_DataInChildren = p_Node.HasChildren && p_Node.Children.Any(p_C => p_C!.Raster.HasData);
                if (s_DataInChildren)
                {
                    p_Node.Raster.Data = null;
                    p_Node.Usage = NodeUsage.Skipped;
                }
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    SkipFirstLevelsData(s_Child!, p_FirstLevelWithData);
        }

        private static void MarkFirstValidLevelPersistent(Node p_Node)
        {
            if (p_Node.Usage == NodeUsage.Skipped)
            {
                foreach (var s_Child in p_Node.Children)
                    MarkFirstValidLevelPersistent(s_Child!);
            }
            else if (p_Node.Usage is NodeUsage.Default or NodeUsage.PersistentDedicatedServer)
            {
                p_Node.Usage = NodeUsage.Persistent;
            }
        }

        // ---- writing the built tree ----

        public HeightfieldBuildResult Write()
        {
            uint s_NodeCount = 0, s_NonTrivial = 0, s_Persistent = 0, s_PersistentDs = 0, s_Skipped = 0, s_LevelMax = 0;
            foreach (var s_Node in BreadthFirst())
            {
                // Node count and deepest level
                s_LevelMax = System.Math.Max(s_LevelMax, s_Node.Level);
                ++s_NodeCount;
                if (s_Node.HasData && s_Node.Usage != NodeUsage.Skipped && s_Node.Usage != NodeUsage.Disabled)
                {
                    ++s_NonTrivial;
                    if (s_Node.Usage == NodeUsage.Persistent)
                        ++s_Persistent;
                    else if (s_Node.Usage == NodeUsage.PersistentDedicatedServer)
                        ++s_PersistentDs;
                }
                if (s_Node.Usage == NodeUsage.Skipped)
                    ++s_Skipped;
            }

            var s_Streamed = new Dictionary<QuadtreeNodeId, byte[]>();
            var s_Root = WriteNodesRecursive(m_Root, 0, 0, s_Streamed);

            return new HeightfieldBuildResult
            {
                Root = s_Root,
                NodeSamplesPerSide = m_TargetNodeSamplesPerSide,
                NodeBorderWidth = m_TargetNodeBorderWidth,
                Blurriness = m_Settings.Blurriness,
                WorldSizeY = m_Asset.MaxHeight,
                WorldScaleY = m_ScaleFactorY,
                MinMaxStackDepth = m_MinMaxLevelCount,
                OccluderGridStackDepth = m_OccluderGridLevelCount,
                DensityMapNodeSamplesPerSide = m_DensityMapNodeSamplesPerSide,
                DensityMapBorderWidth = m_DensityMapNodeBorderWidth,
                DensityMapNodeSamplesPerSidePot = m_DensityMapNodeSamplesPerSidePot,
                DensityMapResolutionRatio = m_DensityMapResolutionRatio,
                NodeCount = s_NodeCount,
                NonTrivialNodeCount = s_NonTrivial,
                PersistentNodeCount = s_Persistent,
                PersistentDedicatedServerNodeCount = s_PersistentDs,
                SkippedNodeCount = s_Skipped,
                LevelMax = s_LevelMax,
                StreamedNodeData = s_Streamed,
                Log = m_Log,
            };
        }

        // Writes a node and its children, depth first
        private HeightfieldBuiltNode WriteNodesRecursive(Node p_Node, float p_ParentMin, float p_ParentMax, Dictionary<QuadtreeNodeId, byte[]> p_Streamed)
        {
            // Nodes without min/max take the parent's elevation range
            float s_Min = p_ParentMin, s_Max = p_ParentMax;
            if (p_Node.MinMaxDatas.Count > 0)
            {
                var s_Coarsest = p_Node.MinMaxDatas[^1];
                s_Min = s_Coarsest[0] * m_ScaleFactorY;
                s_Max = s_Coarsest[1] * m_ScaleFactorY;
            }

            var c = p_Node.NonOverlappingWorldCoverage;
            var s_Id = new QuadtreeNodeId { Level = p_Node.Level, IndexX = p_Node.IndexX, IndexY = p_Node.IndexY };
            var s_Disabled = p_Node.Usage == NodeUsage.Disabled;
            var s_Skipped = p_Node.Usage == NodeUsage.Skipped;
            var s_HasData = p_Node.Raster.HasData && !s_Disabled;
            var s_Persistent = p_Node.Usage == NodeUsage.Persistent;

            byte[] s_NodeData = [];
            if (s_HasData)
            {
                // Node data block: samples, min/max (coarsest first), occluder grids, density map
                using var s_Stream = new MemoryStream();
                s_Stream.Write(ToBytes(p_Node.Raster.Data!));
                for (var i = p_Node.MinMaxDatas.Count - 1; i >= 0; --i)
                    s_Stream.Write(ToBytes(p_Node.MinMaxDatas[i]));
                foreach (var s_Grid in p_Node.OccluderGrids)
                    s_Stream.Write(ToBytes(s_Grid));
                if (m_Settings.DensityMapEnable)
                    s_Stream.Write(p_Node.DensityMapData.Data!);
                s_NodeData = s_Stream.ToArray();
                if (!s_Persistent)
                    p_Streamed[s_Id] = s_NodeData;
            }

            var s_Out = new HeightfieldBuiltNode
            {
                ID = s_Id,
                WorldCoverage = [c.MinX, c.MinY, c.MaxX, c.MaxY],
                BoundingBoxMin = [c.MinX, s_Min, c.MinY],
                BoundingBoxMax = [c.MaxX, s_Max, c.MaxY],
                Usage = p_Node.Usage,
                HasData = s_HasData,
                ContainsHoles = p_Node.ContainsHoles,
                Samples = s_HasData ? (ushort[])p_Node.Raster.Data!.Clone() : null,
                MinMaxLevels = p_Node.MinMaxDatas.Select(p_L => (ushort[])p_L.Clone()).ToList(),
                OccluderGrids = p_Node.OccluderGrids.Select(p_G => (ushort[])p_G.Clone()).ToList(),
                DensityMap = p_Node.DensityMapData.Data is { } d ? (byte[])d.Clone() : [],
                NodeData = s_NodeData,
            };

            if (s_Disabled)
                return s_Out;

            // The engine stops here (no children byte) for a node with neither data nor a skip; the 2013.2 format
            // always has the four flags and the children byte, so this cannot be written faithfully.
            if (!s_HasData && !s_Skipped)
                m_Log.Add($"node L{p_Node.Level} X{p_Node.IndexX} Y{p_Node.IndexY} has no data and is not skipped (InlinePersistentRemoveRest?); the engine writes no children for it");

            if (p_Node.HasChildren && (s_HasData || s_Skipped))
                s_Out.Children = p_Node.Children.Select(p_C => WriteNodesRecursive(p_C!, s_Min, s_Max, p_Streamed)).ToArray();

            return s_Out;
        }
    }

    // Density map filters
    private static class DensityMapFilters
    {
        public static float SecondOrderDifference(ushort[] p_Data, int i, int n, float p_Mpp)
        {
            var s_MaxHeight = p_Mpp / 0xffff;
            var c = p_Data[i] * s_MaxHeight;
            var xp = p_Data[i + 1] * s_MaxHeight;
            var xm = p_Data[i - 1] * s_MaxHeight;
            var yp = p_Data[i + n] * s_MaxHeight;
            var ym = p_Data[i - n] * s_MaxHeight;
            var d = (xm - 2.0f * c + xp) / (p_Mpp * p_Mpp) + (ym - 2.0f * c + yp) / (p_Mpp * p_Mpp);
            return d * 1047.0f;
        }

        public static float MeanCurvature(ushort[] p_Data, int i, int n, float p_Mpp)
        {
            var s_MaxHeight = p_Mpp / 0xffff;
            var c = p_Data[i] * s_MaxHeight;
            var xp = p_Data[i + 1] * s_MaxHeight;
            var xm = p_Data[i - 1] * s_MaxHeight;
            var yp = p_Data[i + n] * s_MaxHeight;
            var ym = p_Data[i - n] * s_MaxHeight;
            var xmym = p_Data[i - 1 - n] * s_MaxHeight;
            var xpym = p_Data[i + 1 - n] * s_MaxHeight;
            var xmyp = p_Data[i - 1 + n] * s_MaxHeight;
            var xpyp = p_Data[i + 1 + n] * s_MaxHeight;

            var ix = (xp - xm) / (2.0f * p_Mpp);
            var iy = (yp - ym) / (2.0f * p_Mpp);
            var ixx = (xp - 2.0f * c + xm) / (p_Mpp * p_Mpp);
            var iyy = (yp - 2.0f * c + ym) / (p_Mpp * p_Mpp);
            var ixy = (xpyp - xpym - xmyp + xmym) / (4.0f * p_Mpp * p_Mpp);
            var s_Curvature = (ixx * (1.0f + iy * iy) - 2.0f * ix * iy * ixy + iyy * (1.0f + ix * ix)) / MathF.Pow(2.0f * (1.0f + ix * ix + iy * iy), 1.5f);
            return s_Curvature * 2947.0f;
        }

        public static float GaussianCurvature(ushort[] p_Data, int i, int n, float p_Mpp)
        {
            var s_MaxHeight = p_Mpp / 0xffff;
            var c = p_Data[i] * s_MaxHeight;
            var xp = p_Data[i + 1] * s_MaxHeight;
            var xm = p_Data[i - 1] * s_MaxHeight;
            var yp = p_Data[i + n] * s_MaxHeight;
            var ym = p_Data[i - n] * s_MaxHeight;
            var xmym = p_Data[i - 1 - n] * s_MaxHeight;
            var xpym = p_Data[i + 1 - n] * s_MaxHeight;
            var xmyp = p_Data[i - 1 + n] * s_MaxHeight;
            var xpyp = p_Data[i + 1 + n] * s_MaxHeight;

            var ix = (xp - xm) / (2.0f * p_Mpp);
            var iy = (yp - ym) / (2.0f * p_Mpp);
            var ixx = (xp - 2.0f * c + xm) / (p_Mpp * p_Mpp);
            var iyy = (yp - 2.0f * c + ym) / (p_Mpp * p_Mpp);
            var ixy = (xpyp - xpym - xmyp + xmym) / (4.0f * p_Mpp * p_Mpp);
            var s_Den = 1.0f + ix * ix + iy * iy;
            var s_Curvature = (ixx * iyy - ixy * ixy) / (s_Den * s_Den);
            return s_Curvature * 9771269.0f;
        }

        private static float Cotangent(Vec3 a, Vec3 b) => Vec3.Dot(a, b) / Vec3.Cross(a, b).Norm();

        private static Vec3[] OneRing(ushort[] p_Data, int i, int n, float p_Mpp, out Vec3 p_Xi)
        {
            var y = i / n;
            var x = i - y * n;
            var s_MaxHeight = 0xffff / p_Mpp;
            float H(int p_X, int p_Y) => p_Data[p_X + p_Y * n] / s_MaxHeight;
            p_Xi = new Vec3(x, y, p_Data[i] / s_MaxHeight);
            return
            [
                new Vec3(x + p_Mpp, y + p_Mpp, H(x + 1, y + 1)),
                new Vec3(x + p_Mpp, y, H(x + 1, y)),
                new Vec3(x + p_Mpp, y - p_Mpp, H(x + 1, y - 1)),
                new Vec3(x, y - p_Mpp, H(x, y - 1)),
                new Vec3(x - p_Mpp, y - p_Mpp, H(x - 1, y - 1)),
                new Vec3(x - p_Mpp, y, H(x - 1, y)),
                new Vec3(x - p_Mpp, y + p_Mpp, H(x - 1, y + 1)),
                new Vec3(x, y + p_Mpp, H(x, y + 1)),
            ];
        }

        public static float LaplaceBeltrami(ushort[] p_Data, int i, int n, float p_Mpp)
        {
            var s_Ring = OneRing(p_Data, i, n, p_Mpp, out var xi);
            var s_Cot = new float[8];
            var s_Voronoi = 0.0f;
            for (var j = 0; j < 8; ++j)
            {
                var s_Minus = j - 1 < 0 ? 8 - System.Math.Abs(j - 1) : j - 1;
                var s_Plus = (j + 1) % 8;
                var d = xi - s_Ring[j];
                var s_SquareNorm = Vec3.Dot(d, d);
                s_Cot[j] = Cotangent(s_Ring[j] - s_Ring[s_Plus], xi - s_Ring[s_Plus]) + Cotangent(s_Ring[j] - s_Ring[s_Minus], xi - s_Ring[s_Minus]);
                s_Cot[j] = System.Math.Max(s_Cot[j], 0.0f);
                s_Voronoi += s_Cot[j] * s_SquareNorm;
            }
            s_Voronoi /= 8.0f;
            var s_Normal = new Vec3(0, 0, 0);
            for (var j = 0; j < 8; ++j)
                s_Normal = s_Normal + s_Cot[j] * (xi - s_Ring[j]);
            s_Normal = (1.0f / (4.0f * s_Voronoi)) * s_Normal;
            return s_Normal.Norm() * 2087.0f;
        }

        public static float LaplaceBeltramiNoVoronoi(ushort[] p_Data, int i, int n, float p_Mpp)
        {
            var s_Ring = OneRing(p_Data, i, n, p_Mpp, out var xi);
            var s_Cot = new float[8];
            var s_Area = 0.0f;
            for (var j = 0; j < 8; ++j)
            {
                var s_Minus = j - 1 < 0 ? 8 - System.Math.Abs(j - 1) : j - 1;
                var s_Plus = (j + 1) % 8;
                var a1 = s_Ring[j] - s_Ring[s_Plus];
                var a2 = xi - s_Ring[s_Plus];
                s_Cot[j] = Cotangent(a1, a2) + Cotangent(s_Ring[j] - s_Ring[s_Minus], xi - s_Ring[s_Minus]);
                s_Area += 0.5f * Vec3.Cross(a1, a2).Norm();
            }
            var s_Normal = new Vec3(0, 0, 0);
            for (var j = 0; j < 8; ++j)
                s_Normal = s_Normal + s_Cot[j] * (xi - s_Ring[j]);
            s_Normal = (1.0f / (4.0f * s_Area)) * s_Normal;
            return s_Normal.Norm() * 8387.0f;
        }
    }
}
