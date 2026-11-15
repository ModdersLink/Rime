using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using BuildMode = RimeLib.Terrain.Frostbite2013_2.TerrainMaskTreeBuilder.BuildMode;
using NodeUsage = RimeLib.Terrain.Frostbite2013_2.TerrainMaskTreeBuilder.NodeUsage;
using ColorTree = RimeLib.Terrain.Frostbite2013_2.Frostbite.TerrainColorTree;

namespace RimeLib.Terrain.Frostbite2013_2;

// A port of the engine's terrain colour tree pipeline: how the terrain pipeline turns the TerrainData's
// colour raster into a TerrainColorTreeAsset (its settings: tile size from StreamingTileSamplesPerSide >>
// colour blurriness plus 2 * the tile border width, atlas aligned to 128, coverage from the elevation raster's root, skip
// levels), how the engine builds the tree (colour tree setup ->
// the raster tree set up without a forced persistent first level, without default tiles, and finalized:
// shape the tree, read the leaf tiles, fill the inner nodes from their children,
// skip the first levels' data; then clamp borders to edge, prune non-persistent nodes; BC1, or BC3 when any tile has alpha;
// then each tile compressed to DXT) and what it writes
// (the tree data with its nodes written depth first and their tiles; the streaming payload for the
// streamed tiles). The runtime reader (tree load and init,
// node loading): a node's tile is NodeSamplesPerSide² samples, border included, as one BC1 image of 4x4 blocks
// in rows, copied into a NodeSamplesPerSide-square atlas slot.
//
// The BC1 compressor: the ISPC texture compressor is off, so the engine runs NVTT's production-quality DXT1
// compressor (squish's weighted cluster fit; a single-colour block goes to optimal single-colour tables). Neither NVTT nor
// its squish fork is in the engine source tree, so that part is a port of libsquish's ClusterFit (one iteration, uniform
// metric, as NVTT's default colour weights) and of the single-colour table method; see BlockCompressor.

/// <summary>A RasterQuadtreeNodeData of the colour raster. Children in the engine's order (offsets x 0,1,1,0 / z 0,0,1,1).</summary>
public sealed class ColorSourceNode
{
    public NodeUsage Usage { get; set; } = NodeUsage.Default;

    /// <summary>RasterQuadtreeNodeData.RasterFile, relative to the raster's directory (empty when the node has none).</summary>
    public string RasterFile { get; set; } = "";

    /// <summary>
    /// The raster file's samples: DataSamplesPerNodeSide², rows of x from the node's min z (the PNG's top row), 4 bytes
    /// each in R, G, B, A order (a 3-channel file gets alpha 255). Null when the node has no file, or its file is missing:
    /// a named but missing file reads as 128 in every channel (the engine's default tile value); a
    /// node without a file is ignored (colour gets no default tiles). Files on nodes with children are ignored.
    /// </summary>
    public byte[]? Samples { get; set; }

    /// <summary>RasterQuadtreeNodeData.WorldCoverage (min x, min z, max x, max z); null for the parent's quadrant.</summary>
    public float[]? WorldCoverage { get; set; }

    /// <summary>Four children or none.</summary>
    public ColorSourceNode[]? Children { get; set; }
}

/// <summary>An RGBRasterData (the TerrainData's colour raster), as the editor saves it.</summary>
public sealed class ColorSourceRaster
{
    /// <summary>The engine asserts SampleCenter_Center.</summary>
    public bool SampleCenterTopLeft { get; set; }

    /// <summary>Samples per side of each raster file, borders included (editor: 256).</summary>
    public uint DataSamplesPerNodeSide { get; set; } = 256;

    /// <summary>Samples per side without borders (editor: 256, no border).</summary>
    public uint TileSamplesPerNodeSide { get; set; } = 256;

    public ColorSourceNode Root { get; set; } = new();

    /// <summary>
    /// Reads an editor colour raster partition (a .dbx with an RGBRasterData primary instance) and the PNG files
    /// of its leaf nodes, which sit next to the .dbx (the engine's tile path: the partition's directory +
    /// RasterFile). Fields the .dbx leaves out take their type default (zero for coverages, SampleCenter_Center).
    /// </summary>
    public static ColorSourceRaster LoadDbx(string p_DbxPath)
    {
        var s_Doc = XDocument.Load(p_DbxPath);
        var s_Partition = s_Doc.Root ?? throw new InvalidDataException("empty dbx");
        var s_Instances = s_Partition.Elements("instance").ToDictionary(p_E => (string)p_E.Attribute("guid")!, StringComparer.OrdinalIgnoreCase);
        var s_PrimaryGuid = (string?)s_Partition.Attribute("primaryInstance") ?? throw new InvalidDataException("dbx has no primary instance");
        var s_Primary = s_Instances[s_PrimaryGuid];
        var s_Type = (string?)s_Primary.Attribute("type") ?? "";
        if (!s_Type.EndsWith("RGBRasterData", StringComparison.Ordinal))
            throw new InvalidDataException($"primary instance is {s_Type}, not an RGBRasterData");

        var s_Raster = new ColorSourceRaster
        {
            SampleCenterTopLeft = Field(s_Primary, "SampleCenter") == "SampleCenter_TopLeft",
            DataSamplesPerNodeSide = uint.Parse(Field(s_Primary, "DataSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
            TileSamplesPerNodeSide = uint.Parse(Field(s_Primary, "TileSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
        };

        var s_Directory = Path.GetDirectoryName(Path.GetFullPath(p_DbxPath))!;
        var s_RootGuid = s_Primary.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "RootNode")?.Attribute("ref")?.Value
            ?? throw new InvalidDataException("raster has no RootNode");
        s_Raster.Root = LoadNode(s_Instances, s_RootGuid, s_Directory, s_Raster.DataSamplesPerNodeSide);
        return s_Raster;
    }

    private static ColorSourceNode LoadNode(Dictionary<string, XElement> p_Instances, string p_Guid, string p_Directory, uint p_DataSamplesPerNodeSide)
    {
        var s_Instance = p_Instances[p_Guid];
        var s_Node = new ColorSourceNode { RasterFile = Field(s_Instance, "RasterFile") ?? "" };
        if (Field(s_Instance, "NodeUsage") is { } s_Usage)
            s_Node.Usage = Enum.Parse<NodeUsage>(s_Usage.Replace("RasterNodeUsage_", ""));

        var s_Coverage = s_Instance.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == "WorldCoverage");
        float Coord(string p_Corner, string p_Axis)
        {
            var s_Corner = s_Coverage?.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == p_Corner);
            return s_Corner == null ? 0 : Field(s_Corner, p_Axis) is { } s_V ? float.Parse(s_V, CultureInfo.InvariantCulture) : 0;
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
            var s_Path = Path.Combine(p_Directory, s_Node.RasterFile);
            if (File.Exists(s_Path))
                s_Node.Samples = ReadTile(s_Path, p_DataSamplesPerNodeSide);
        }

        return s_Node;
    }

    private static string? Field(XElement p_Element, string p_Name) =>
        p_Element.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == p_Name)?.Value;

    /// <summary>The editor's tile name for a node (its base tile name + ".png").</summary>
    public static string TileFileName(int p_Level, int p_X, int p_Y) => $"Tile_L{p_Level}_X{p_X}_Y{p_Y}.png";

    /// <summary>
    /// An editor colormap tile (saved as RGBA; the global colormap keeps alpha):
    /// an 8-bit RGBA PNG of samplesPerSide², top row = the node's min z. The engine reads it with DevIL
    /// (top row first) and asserts the size; 3-channel files get alpha 255 (as the engine's tile loader
    /// does). Returns R, G, B, A per sample.
    /// </summary>
    public static byte[] ReadTile(string p_Path, uint p_SamplesPerSide)
    {
        var s_Rgba = Png.Read(File.ReadAllBytes(p_Path), out var s_Width, out var s_Height);
        if (s_Width != p_SamplesPerSide || s_Height != p_SamplesPerSide)
            throw new InvalidDataException($"Texture \"{p_Path}\" does not have the expected resolution. Is ({s_Width}x{s_Height}), expected ({p_SamplesPerSide}x{p_SamplesPerSide}).");
        return s_Rgba;
    }

    /// <summary>Writes a tile the way the editor does (an 8-bit RGBA PNG; see <see cref="ReadTile"/>).</summary>
    public static void WriteTile(string p_Path, byte[] p_Rgba, int p_SamplesPerSide) =>
        File.WriteAllBytes(p_Path, Png.WriteRgba(p_Rgba, p_SamplesPerSide, p_SamplesPerSide));
}

/// <summary>The TerrainColorTreeAsset settings the engine derives from the TerrainData. Defaults are the TerrainData type's.</summary>
public sealed class TerrainColorTreeSettings
{
    /// <summary>TargetTileSamplesPerSide: 2 * border width + (StreamingTileSamplesPerSide >> colour blurriness) (260).</summary>
    public uint TargetTileSamplesPerSide { get; set; } = 260;

    /// <summary>The colour tile border width (2).</summary>
    public uint TargetTileBorderWidth { get; set; } = 2;

    /// <summary>The colour atlas sample count X/Y, truncated to multiples of 128 (2048).</summary>
    public uint AtlasSampleCountX { get; set; } = 2048;
    public uint AtlasSampleCountY { get; set; } = 2048;

    /// <summary>The colour blurriness + AdditionalBlurriness, stored as the header's exponent.</summary>
    public int Blurriness { get; set; }

    /// <summary>The elevation raster root's world coverage (x, z): what the tree header carries and the runtime splits.</summary>
    public float WorldCoverageMinX { get; set; } = -1024;
    public float WorldCoverageMinZ { get; set; } = -1024;
    public float WorldCoverageMaxX { get; set; } = 1024;
    public float WorldCoverageMaxZ { get; set; } = 1024;

    /// <summary>TerrainData.SkipLevels (2; 0 in realtime edit mode): levels above it lose their data where children have some.</summary>
    public uint SkipLevels { get; set; } = 2;

    /// <summary>The TerrainData's colour build mode (the enum's first value).</summary>
    public BuildMode BuildMode { get; set; } = BuildMode.InlinePersistentStreamRest;

    /// <summary>
    /// The header's texture format code for BC1 tiles: the value of the engine's RenderFormat_BC1_UNORM in the target
    /// runtime, which the source does not give for BF4; taken from a shipped tree (rime reads it as 0).
    /// </summary>
    public uint Bc1FormatCode { get; set; } = ColorTree.Dxt1Format;

    /// <summary>
    /// The frame of a shipped tree: tile size, border, atlas, blurriness exponent, coverage, texture format and the skip
    /// levels it was built with, as far as the tree shows them (the build marks nodes above SkipLevels skipped).
    /// Build mode is not recorded and stays InlinePersistentStreamRest.
    /// </summary>
    public static TerrainColorTreeSettings FromTemplate(ColorTree p_Template)
    {
        var s_Settings = new TerrainColorTreeSettings
        {
            TargetTileSamplesPerSide = p_Template.NodeSamplesPerSide,
            TargetTileBorderWidth = p_Template.TileBorderWidth,
            AtlasSampleCountX = p_Template.ResourceAtlasSampleCountX,
            AtlasSampleCountY = p_Template.ResourceAtlasSampleCountY,
            Blurriness = p_Template.BlurrinessFactorExponent,
            WorldCoverageMinX = p_Template.TreeCoverage[0],
            WorldCoverageMinZ = p_Template.TreeCoverage[1],
            WorldCoverageMaxX = p_Template.TreeCoverage[2],
            WorldCoverageMaxZ = p_Template.TreeCoverage[3],
            Bc1FormatCode = p_Template.AtlasTextureFormat,
            SkipLevels = 0,
        };

        // skipped nodes only occur above SkipLevels: one below the deepest skipped node (a lower bound: a level whose
        // nodes all lack data in their children keeps its data and leaves no trace)
        void Walk(ColorTree.Node p_Node)
        {
            if (p_Node.HasBeenPruned)
                s_Settings.SkipLevels = System.Math.Max(s_Settings.SkipLevels, (uint)p_Node.ID.Level + 1);
            foreach (var s_Child in p_Node.Children.OfType<ColorTree.Node>())
                Walk(s_Child);
        }
        if (p_Template.RootNode is ColorTree.Node s_Root)
            Walk(s_Root);

        return s_Settings;
    }
}

/// <summary>A node of the built tree as the engine pipeline writes it.</summary>
public sealed class ColorBuiltNode
{
    public QuadtreeNodeId ID { get; init; } = new();

    /// <summary>The non-overlapping world coverage (min x, min z, max x, max z) in the colour raster's frame.</summary>
    public float[] WorldCoverage { get; init; } = [];

    public NodeUsage Usage { get; init; }
    public bool Skipped => Usage == NodeUsage.Skipped;
    public bool Persistent => Usage == NodeUsage.Persistent;

    /// <summary>The raster has data and the node is not disabled: the node has a tile.</summary>
    public bool HasData { get; init; }

    /// <summary>The uncompressed tile before compression, NodeSamplesPerSide² samples of R, G, B, A (null without data).</summary>
    public byte[]? Rgba { get; init; }

    /// <summary>The compressed tile as written: BC1 blocks in rows, TileSize bytes. Empty without data.</summary>
    public byte[] Tile { get; init; } = [];

    /// <summary>
    /// Children in the engine's order. Empty for a leaf and for a node neither with data nor skipped: the writer stops
    /// there (runtime: a disabled node), although the pipeline tree may have children below it.
    /// </summary>
    public ColorBuiltNode[] Children { get; set; } = [];
}

public sealed class TerrainColorTreeBuildResult
{
    /// <summary>The root, or null when the tree has no data at all: the engine then builds no colour tree.</summary>
    public ColorBuiltNode? Root { get; init; }

    public bool IsEmpty => Root == null;

    /// <summary>The tiles' alpha flag: true would make the engine pick BC3, which this port does not write.</summary>
    public bool HasAlpha { get; init; }

    // node count (over the whole pipeline tree, also below nodes the writer stops at)
    public uint NodeCount { get; init; }
    public uint NonTrivialNodeCount { get; init; }
    public uint PersistentNodeCount { get; init; }
    public uint PersistentDedicatedServerNodeCount { get; init; }
    public uint SkippedNodeCount { get; init; }
    public uint LevelMax { get; init; }

    /// <summary>
    /// The colour tree's share of a streamed node's chunk, by node id: the tile of every node with data that is not
    /// persistent, as the engine writes the streamed payload. In the chunk it follows the heightfield and mask data
    /// (the engine writes the trees one type after another).
    /// </summary>
    public Dictionary<QuadtreeNodeId, byte[]> StreamedNodeData { get; init; } = new();

    public TerrainColorTreeSettings Settings { get; init; } = new();

    /// <summary>What the engine logs while building.</summary>
    public List<string> Log { get; init; } = new();

    /// <summary>Every written node, depth first in write order.</summary>
    public IEnumerable<ColorBuiltNode> Nodes()
    {
        if (Root == null)
            yield break;
        var s_Stack = new Stack<ColorBuiltNode>();
        s_Stack.Push(Root);
        while (s_Stack.Count > 0)
        {
            var s_Node = s_Stack.Pop();
            yield return s_Node;
            for (var i = s_Node.Children.Length - 1; i >= 0; --i)
                s_Stack.Push(s_Node.Children[i]);
        }
    }

    public ColorBuiltNode? Find(int p_Level, int p_X, int p_Y) =>
        Nodes().FirstOrDefault(p_N => p_N.ID.Level == p_Level && p_N.ID.IndexX == p_X && p_N.ID.IndexY == p_Y);

    /// <summary>
    /// Writes the tree as the engine pipeline does into <paramref name="p_Target"/>: tile
    /// size, border, atlas, blurriness, coverage, format, channel count (4), node counts and the nodes (persistent tiles
    /// inline). Throws when the tree is empty: the engine writes no colour tree then.
    /// </summary>
    public void WriteTo(ColorTree p_Target)
    {
        if (Root == null)
            throw new InvalidOperationException("the colour raster has no painted tiles: the engine builds no colour tree");

        p_Target.NodeSamplesPerSide = Settings.TargetTileSamplesPerSide;
        p_Target.TileBorderWidth = Settings.TargetTileBorderWidth;
        p_Target.ResourceAtlasSampleCountX = Settings.AtlasSampleCountX;
        p_Target.ResourceAtlasSampleCountY = Settings.AtlasSampleCountY;
        p_Target.BlurrinessFactorExponent = Settings.Blurriness;
        p_Target.TreeCoverage = [Settings.WorldCoverageMinX, Settings.WorldCoverageMinZ, Settings.WorldCoverageMaxX, Settings.WorldCoverageMaxZ];
        p_Target.AtlasTextureFormat = Settings.Bc1FormatCode;
        p_Target.SourceTexturesChannelCount = 4;
        p_Target.NodeCount = NodeCount;
        p_Target.PersistentNodeCount = PersistentNodeCount;
        p_Target.RootNode = ToNode(Root);
    }

    private static ColorTree.Node ToNode(ColorBuiltNode p_Node)
    {
        var s_Node = new ColorTree.Node
        {
            ID = new QuadtreeNodeId(p_Node.ID),
            HasBeenPruned = p_Node.Skipped,
            HasData = p_Node.HasData,
            HasPersistent = p_Node.Persistent,
        };
        if (p_Node.HasData && p_Node.Persistent)
            s_Node.Samples = (byte[])p_Node.Tile.Clone();
        if (p_Node.Children.Length > 0)
            s_Node.Children = p_Node.Children.Select(p_C => (RasterTreeNode)ToNode(p_C)).ToArray();
        return s_Node;
    }
}

public static class TerrainColorTreeBuilder
{
    private static readonly int[] s_ChildOffsetX = { 0, 1, 1, 0 };
    private static readonly int[] s_ChildOffsetY = { 0, 0, 1, 1 };

    /// <summary>The bytes of a BC1 tile of <paramref name="p_SamplesPerSide"/>² samples.</summary>
    public static int TileSize(uint p_SamplesPerSide) => (int)((p_SamplesPerSide + 3) / 4 * ((p_SamplesPerSide + 3) / 4) * 8);

    /// <summary>
    /// Builds the colour tree the engine pipeline builds from <paramref name="p_Raster"/> (the TerrainData's colour raster) with
    /// <paramref name="p_Settings"/>. An empty result (no painted tiles) is what the engine makes of an unpainted colormap.
    /// </summary>
    public static TerrainColorTreeBuildResult Build(ColorSourceRaster p_Raster, TerrainColorTreeSettings p_Settings)
    {
        var s_Tree = new PipelineColorTree(p_Raster, p_Settings);
        s_Tree.Initialize();
        return s_Tree.Write();
    }

    // ---- geometry and rasters ----

    private struct Box
    {
        public float MinX, MinY, MaxX, MaxY;

        public Box(float p_MinX, float p_MinY, float p_MaxX, float p_MaxY)
        {
            MinX = p_MinX; MinY = p_MinY; MaxX = p_MaxX; MaxY = p_MaxY;
        }

        public float SizeX => MaxX - MinX;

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
    }

    /// <summary>A geo-referenced raster of 4-byte samples, kept as the pipeline keeps them: B, G, R, A.</summary>
    private sealed class Raster
    {
        public uint SamplesPerSide;
        public float SamplesPerMeter;
        public Box Coverage;
        public byte[]? Data;
        public bool HasAlpha;

        public bool HasData => Data != null;
    }

    // a node of the colour tree being built
    private sealed class Node
    {
        public byte Level;
        public ushort IndexX, IndexY;
        public Box NonOverlappingWorldCoverage;
        public NodeUsage Usage = NodeUsage.Default;
        public readonly Node?[] Children = new Node?[4];
        public readonly Raster Raster = new();
        public byte[]? Compressed;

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

        // whether the node's raster has alpha
        public bool HasAlphaRecursive()
        {
            if (!HasChildren)
                return Raster.HasAlpha;
            foreach (var s_Child in Children)
                if (s_Child!.HasAlphaRecursive())
                    return true;
            return false;
        }
    }

    // the colour tree being built
    private sealed class PipelineColorTree
    {
        private readonly ColorSourceRaster m_Asset;
        private readonly TerrainColorTreeSettings m_Settings;
        private readonly List<string> m_Log = new();
        private Node m_Root = new();
        private uint m_TargetNodeSamplesPerSide, m_TargetNodeBorderWidth, m_SourceNodeBorderWidth;
        private uint m_SourceSamplesPerSidePot, m_TargetSamplesPerSidePot;
        private bool m_HasAlpha;

        public PipelineColorTree(ColorSourceRaster p_Asset, TerrainColorTreeSettings p_Settings)
        {
            m_Asset = p_Asset;
            m_Settings = p_Settings;
        }

        public void Initialize()
        {
            if (m_Asset.SampleCenterTopLeft)
                throw new NotSupportedException("the colour pipeline asserts SampleCenter_Center");
            if (m_Settings.TargetTileSamplesPerSide <= 2 * m_Settings.TargetTileBorderWidth)
                throw new ArgumentException("the tile is no larger than its borders");
            if (!System.Numerics.BitOperations.IsPow2(m_Settings.TargetTileSamplesPerSide - 2 * m_Settings.TargetTileBorderWidth))
                throw new ArgumentException("the runtime asserts a power-of-two tile without borders");

            InitializeRasterTree();
            ClampToEdge(m_Root);
            if (m_Settings.BuildMode == BuildMode.InlinePersistentRemoveRest)
                PruneNonPersistent(m_Root);

            // format = BC3 if the root has alpha, else BC1; compress unless in realtime edit mode
            m_HasAlpha = m_Root.HasAlphaRecursive();
            if (m_HasAlpha)
                throw new NotSupportedException("a colormap tile has alpha other than 255: the engine would build BC3 tiles, which rime's colour tree cannot hold");
            CompressRecursive(m_Root);
        }

        private static Box SourceCoverage(ColorSourceNode p_Node, Box? p_Parent, int p_ChildIndex)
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

        // tree setup (first level not forced persistent, no default tiles, finalized)
        private void InitializeRasterTree()
        {
            m_TargetNodeBorderWidth = m_Settings.TargetTileBorderWidth;
            m_TargetNodeSamplesPerSide = m_Settings.TargetTileSamplesPerSide;
            m_SourceNodeBorderWidth = (m_Asset.DataSamplesPerNodeSide - m_Asset.TileSamplesPerNodeSide) / 2;
            m_SourceSamplesPerSidePot = m_Asset.DataSamplesPerNodeSide - 2 * m_SourceNodeBorderWidth;    // SampleCenter_Center
            m_TargetSamplesPerSidePot = m_TargetNodeSamplesPerSide - 2 * m_TargetNodeBorderWidth;

            var s_RootCoverage = SourceCoverage(m_Asset.Root, null, 0);
            m_Root = new Node { NonOverlappingWorldCoverage = s_RootCoverage, Usage = NodeUsage.Default };
            m_Root.Raster.SamplesPerSide = m_TargetNodeSamplesPerSide;
            m_Root.Raster.SamplesPerMeter = m_TargetSamplesPerSidePot / s_RootCoverage.SizeX;
            var s_RootMetersPerSample = s_RootCoverage.SizeX / m_TargetSamplesPerSidePot;
            m_Root.Raster.Coverage = s_RootCoverage;
            m_Root.Raster.Coverage.ExpandBorder(s_RootMetersPerSample * m_TargetNodeBorderWidth);

            // Source nodes with their coverages, breadth first
            var s_Sources = new List<(ColorSourceNode Node, Box Coverage)> { (m_Asset.Root, s_RootCoverage) };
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

            // Create an internal representation of the color raster tree
            ShapePipelineTree(m_Asset.Root, s_RootCoverage);

            // Copy raster data from source tree into target tree, inverse breadth first (bottom up): high res data is
            // overwritten with resampled low-res borders
            for (var q = s_Sources.Count - 1; q >= 0; --q)
                GenerateLeafNodeData(s_Sources[q].Node, s_Sources[q].Coverage);

            // finalize: fill inner nodes bottom up, then skip the first levels
            var s_Targets = BreadthFirst();
            for (var q = s_Targets.Count - 1; q >= 0; --q)
                GenerateInnerNodeData(s_Targets[q]);
            if (m_Settings.SkipLevels > 0)
                SkipFirstLevelsData(m_Root, m_Settings.SkipLevels);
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
                var s_Half = p_Target.NonOverlappingWorldCoverage.SizeX * 0.5f;
                var s_MinX = p_Target.NonOverlappingWorldCoverage.MinX + s_Half * s_ChildOffsetX[i];
                var s_MinY = p_Target.NonOverlappingWorldCoverage.MinY + s_Half * s_ChildOffsetY[i];
                var s_Child = new Node
                {
                    Level = (byte)(p_Target.Level + 1),
                    IndexX = (ushort)(p_Target.IndexX * 2 + s_ChildOffsetX[i]),
                    IndexY = (ushort)(p_Target.IndexY * 2 + s_ChildOffsetY[i]),
                    NonOverlappingWorldCoverage = new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half),
                    Usage = NodeUsage.Default,
                };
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

        // shape the tree: source leaves, depth first
        private void ShapePipelineTree(ColorSourceNode p_Source, Box p_Coverage)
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
                m_Log.Add("All tiles in the color raster are disabled. This leads to a performance penalty in runtime even though the feature has no data.");
        }

        private void ShapePipelineTreeToCoverage(Node p_Target, Box p_SourceCoverage, float p_SourceSamplesPerMeter, NodeUsage p_DesiredUsage)
        {
            if (!Box.InnerOverlap(p_SourceCoverage, p_Target.NonOverlappingWorldCoverage))
                return;

            if (p_DesiredUsage is NodeUsage.Persistent or NodeUsage.PersistentDedicatedServer)
            {
                // the first data nodes in the tree are forced persistent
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
            }

            // If all children are disabled, we disable the parent as well
            if (s_AllChildrenDisabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                Array.Clear(p_Target.Children);
            }
        }

        // leaf node data, read from the source tiles as the engine reads them
        private void GenerateLeafNodeData(ColorSourceNode p_Source, Box p_Coverage)
        {
            var s_IsLeaf = p_Source.Children is not { Length: > 0 };
            if (p_Source.RasterFile.Length > 0 && !s_IsLeaf)
            {
                m_Log.Add($"Ignoring raster data file \"{p_Source.RasterFile}\" since it is not on leaf level in the source tree. The data will be overwritten by a MIP generated from the leaf level");
                return;
            }
            // Nodes without raster files are ignored (no default tiles are created)
            if (p_Source.RasterFile.Length == 0)
                return;

            var s_Side = m_Asset.DataSamplesPerNodeSide;
            var s_SourceRaster = new Raster { SamplesPerSide = s_Side, Coverage = p_Coverage };
            if (p_Source.Samples == null)
            {
                // a missing file falls back on the default value
                s_SourceRaster.Data = DefaultData(s_Side);
            }
            else
            {
                if (p_Source.Samples.Length != s_Side * s_Side * 4)
                    throw new ArgumentException($"raster file \"{p_Source.RasterFile}\" has {p_Source.Samples.Length / 4} samples, expected {s_Side * s_Side}");
                // as the engine loads a tile: alpha detection, then "BGRA" swap (the pipeline keeps B, G, R, A)
                var s_Data = new byte[p_Source.Samples.Length];
                for (var i = 0; i < s_Data.Length; i += 4)
                {
                    s_SourceRaster.HasAlpha |= p_Source.Samples[i + 3] != 0xff;
                    s_Data[i] = p_Source.Samples[i + 2];
                    s_Data[i + 1] = p_Source.Samples[i + 1];
                    s_Data[i + 2] = p_Source.Samples[i];
                    s_Data[i + 3] = p_Source.Samples[i + 3];
                }
                s_SourceRaster.Data = s_Data;
            }

            // The raster quadtree node does not include borders in its coverage. Add them!
            s_SourceRaster.SamplesPerMeter = m_SourceSamplesPerSidePot / p_Coverage.SizeX;
            s_SourceRaster.Coverage.ExpandBorder(m_SourceNodeBorderWidth / s_SourceRaster.SamplesPerMeter);
            ResampleRasterIntoTree(m_Root, s_SourceRaster);
        }

        // the engine's default tile value: 128 in every channel
        private static byte[] DefaultData(uint p_SamplesPerSide)
        {
            var s_Data = new byte[p_SamplesPerSide * p_SamplesPerSide * 4];
            Array.Fill(s_Data, (byte)128);
            return s_Data;
        }

        private static void AllocateRasterDataWithDefaultValue(Raster p_Raster)
        {
            if (!p_Raster.HasData)
                p_Raster.Data = DefaultData(p_Raster.SamplesPerSide);
        }

        private void ResampleRasterIntoTree(Node p_Target, Raster p_Source)
        {
            // coverage check including borders
            if (!Box.Overlap(p_Source.Coverage, p_Target.Raster.Coverage))
                return;

            if (p_Target.Usage != NodeUsage.Disabled && (p_Target.Raster.SamplesPerMeter >= p_Source.SamplesPerMeter || !p_Target.HasChildren))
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

            var s_Overlapping = new List<Raster>();
            GetOverlappingRastersAtLevel(s_Overlapping, p_Node.Level + 1, p_Node.Raster.Coverage, m_Root);
            if (s_Overlapping.Count == 0)
                return;

            AllocateRasterDataWithDefaultValue(p_Node.Raster);
            foreach (var s_Raster in s_Overlapping)
                ResampleSubraster(p_Node.Raster, s_Raster);
        }

        private static void GetOverlappingRastersAtLevel(List<Raster> p_Out, int p_Level, Box p_Coverage, Node p_Node)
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

        // resample a subraster: box average / bilinear, 4 channels, a clamp-to-edge border around
        // source tiles that have none; keeps the alpha flag
        private void ResampleSubraster(Raster p_Target, Raster p_Source)
        {
            ResampleGeoReferencedSubraster(p_Target, p_Source, m_SourceNodeBorderWidth == 0);
            p_Target.HasAlpha = p_Target.HasAlpha || p_Source.HasAlpha;
        }

        private static void SkipFirstLevelsData(Node p_Node, uint p_FirstLevelWithData)
        {
            if (p_Node.Level >= p_FirstLevelWithData)
                return;

            if (p_Node.HasData)
            {
                var s_DataInChildren = false;
                if (p_Node.HasChildren)
                    foreach (var s_Child in p_Node.Children)
                        s_DataInChildren |= s_Child!.Raster.HasData;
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

        private static void PruneNonPersistent(Node p_Node)
        {
            if (p_Node.Usage == NodeUsage.Default)
            {
                Array.Clear(p_Node.Children);
                p_Node.Raster.Data = null;
            }
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    PruneNonPersistent(s_Child!);
        }

        // clamp to edge: the border of nodes on the terrain's edge repeats the edge sample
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
            var s_Data = p_Node.Raster.Data!;
            void Copy(int p_To, int p_From) => Buffer.BlockCopy(s_Data, p_From * 4, s_Data, p_To * 4, 4);

            if (p_Node.IndexX == 0)
                for (var y = 0; y < n; ++y)
                    for (var x = 0; x < s_Fixup; ++x) Copy(x + n * y, s_Fixup + n * y);

            if (p_Node.IndexY == 0)
                for (var x = 0; x < n; ++x)
                    for (var y = 0; y < s_Fixup; ++y) Copy(x + n * y, x + n * s_Fixup);

            if (p_Node.IndexX == s_MaxIndex)
                for (var y = 0; y < n; ++y)
                    for (var x = n - s_Fixup; x < n; ++x) Copy(x + n * y, n - s_Fixup - 1 + n * y);

            if (p_Node.IndexY == s_MaxIndex)
                for (var x = 0; x < n; ++x)
                    for (var y = n - s_Fixup; y < n; ++y) Copy(x + n * y, x + n * (n - s_Fixup - 1));
        }

        // compress recursively: every node with data
        private void CompressRecursive(Node p_Node)
        {
            if (p_Node.Raster.HasData)
                p_Node.Compressed = BlockCompressor.CompressBc1Bgra(p_Node.Raster.Data!, (int)p_Node.Raster.SamplesPerSide, (int)p_Node.Raster.SamplesPerSide);
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    CompressRecursive(s_Child!);
        }

        private static bool IsEmptyHelper(Node p_Node)
        {
            if (p_Node.HasData)
                return false;
            if (p_Node.Usage != NodeUsage.Skipped)
                return true;
            var s_ChildrenEmpty = true;
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    s_ChildrenEmpty = s_ChildrenEmpty && IsEmptyHelper(s_Child!);
            return s_ChildrenEmpty;
        }

        // writes the tree (node counts, nodes depth first) and the streamed data
        public TerrainColorTreeBuildResult Write()
        {
            uint s_NodeCount = 0, s_NonTrivial = 0, s_Persistent = 0, s_PersistentDs = 0, s_Skipped = 0, s_LevelMax = 0;
            void Count(Node p_Node)
            {
                s_LevelMax = System.Math.Max(s_LevelMax, p_Node.Level);
                ++s_NodeCount;
                if (p_Node.HasData && p_Node.Usage != NodeUsage.Skipped && p_Node.Usage != NodeUsage.Disabled)
                {
                    ++s_NonTrivial;
                    if (p_Node.Usage == NodeUsage.Persistent)
                        ++s_Persistent;
                    else if (p_Node.Usage == NodeUsage.PersistentDedicatedServer)
                        ++s_PersistentDs;
                }
                if (p_Node.Usage == NodeUsage.Skipped)
                    ++s_Skipped;
                if (p_Node.HasChildren)
                    foreach (var s_Child in p_Node.Children)
                        Count(s_Child!);
            }

            var s_Streamed = new Dictionary<QuadtreeNodeId, byte[]>();
            ColorBuiltNode WriteNodesRecursive(Node p_Node)
            {
                var s_HasData = p_Node.HasData && p_Node.Usage != NodeUsage.Disabled;
                var s_Id = new QuadtreeNodeId { Level = p_Node.Level, IndexX = p_Node.IndexX, IndexY = p_Node.IndexY };
                var s_Built = new ColorBuiltNode
                {
                    ID = s_Id,
                    WorldCoverage = [p_Node.NonOverlappingWorldCoverage.MinX, p_Node.NonOverlappingWorldCoverage.MinY, p_Node.NonOverlappingWorldCoverage.MaxX, p_Node.NonOverlappingWorldCoverage.MaxY],
                    Usage = p_Node.Usage,
                    HasData = s_HasData,
                    Rgba = s_HasData ? ToRgba(p_Node.Raster.Data!) : null,
                    Tile = s_HasData ? p_Node.Compressed! : [],
                };

                // a node without data that is not skipped ends here (the runtime disables it)
                if (!s_HasData && p_Node.Usage != NodeUsage.Skipped)
                    return s_Built;

                if (s_HasData && p_Node.Usage != NodeUsage.Persistent)
                    s_Streamed[s_Id] = s_Built.Tile;

                if (p_Node.HasChildren)
                    s_Built.Children = p_Node.Children.Select(p_C => WriteNodesRecursive(p_C!)).ToArray();
                return s_Built;
            }

            if (IsEmptyHelper(m_Root))
            {
                m_Log.Add("The colour raster has no data: no terrain colour tree is built");
                return new TerrainColorTreeBuildResult { Settings = m_Settings, Log = m_Log };
            }

            Count(m_Root);
            if (s_PersistentDs > 0)
                m_Log.Add($"Terrain color has \"{s_PersistentDs}\" nodes marked as persistent on dedicated servers. This will be ignored, as color is not loaded on dedicated servers.");
            var s_Root = WriteNodesRecursive(m_Root);
            return new TerrainColorTreeBuildResult
            {
                Root = s_Root,
                HasAlpha = m_HasAlpha,
                NodeCount = s_NodeCount,
                NonTrivialNodeCount = s_NonTrivial,
                PersistentNodeCount = s_Persistent,
                PersistentDedicatedServerNodeCount = s_PersistentDs,
                SkippedNodeCount = s_Skipped,
                LevelMax = s_LevelMax,
                StreamedNodeData = s_Streamed,
                Settings = m_Settings,
                Log = m_Log,
            };
        }

        private static byte[] ToRgba(byte[] p_Bgra)
        {
            var s_Out = new byte[p_Bgra.Length];
            for (var i = 0; i < s_Out.Length; i += 4)
            {
                s_Out[i] = p_Bgra[i + 2];
                s_Out[i + 1] = p_Bgra[i + 1];
                s_Out[i + 2] = p_Bgra[i];
                s_Out[i + 3] = p_Bgra[i + 3];
            }
            return s_Out;
        }
    }

    // resample a geo-referenced subraster: u8, 4 channels, box average shrink, bilinear magnify, source border added
    private static void ResampleGeoReferencedSubraster(Raster p_Target, Raster p_Source, bool p_AddSourceBorder)
    {
        const int c = 4;
        static float Fraction(float p_V) => p_V - MathF.Floor(p_V);
        var s_T = p_Target.Data!;
        var s_S = p_Source.Data!;
        var s_SP = (int)p_Source.SamplesPerSide;
        var s_TP = (int)p_Target.SamplesPerSide;

        if (p_Source.SamplesPerMeter > p_Target.SamplesPerMeter)
        {
            var s_Ratio = (int)(p_Source.SamplesPerMeter / p_Target.SamplesPerMeter);
            var s_SourceOffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Source.SamplesPerMeter);
            var s_SourceOffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Source.SamplesPerMeter);
            var s_OneOverSupersamples = 1.0f / (s_Ratio * s_Ratio);
            Span<float> s_Acc = stackalloc float[4];

            // Only resample the inner part of the source raster (to always get full coverage of the box filter)
            for (var itY = 0; itY < s_TP; ++itY)
            {
                var s_SourceY = itY * s_Ratio + s_SourceOffsetY;
                if (s_SourceY < 0 || s_SourceY + s_Ratio > s_SP)
                    continue;
                for (var itX = 0; itX < s_TP; ++itX)
                {
                    var s_SourceX = itX * s_Ratio + s_SourceOffsetX;
                    if (s_SourceX < 0 || s_SourceX + s_Ratio > s_SP)
                        continue;
                    s_Acc.Clear();
                    for (var sy = s_SourceY; sy != s_SourceY + s_Ratio; ++sy)
                        for (var sx = s_SourceX; sx != s_SourceX + s_Ratio; ++sx)
                            for (var ch = 0; ch < c; ++ch)
                                s_Acc[ch] += s_S[(sx + sy * s_SP) * c + ch];
                    for (var ch = 0; ch < c; ++ch)
                        s_T[(itX + itY * s_TP) * c + ch] = (byte)(s_Acc[ch] * s_OneOverSupersamples + 0.5f);
                }
            }
        }
        else if (p_Target.SamplesPerMeter > p_Source.SamplesPerMeter)
        {
            var s_TargetToSource = (int)(p_Target.SamplesPerMeter / p_Source.SamplesPerMeter);
            var s_SourceToTarget = 1 / (float)s_TargetToSource;
            var s_TargetOffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_TargetOffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            // bilinear, texel represents area
            s_TargetOffsetX -= s_TargetToSource / 2;
            s_TargetOffsetY -= s_TargetToSource / 2;
            var s_SourceMax = s_SP - 1;

            for (var itY = 0; itY < s_TP; ++itY)
            {
                var s_SourceY = (int)MathF.Floor((itY + s_TargetOffsetY) * s_SourceToTarget);
                if (p_AddSourceBorder ? s_SourceY < -1 || s_SourceY > s_SourceMax : s_SourceY < 0 || s_SourceY >= s_SP)
                    continue;
                for (var itX = 0; itX < s_TP; ++itX)
                {
                    var s_SourceX = (int)MathF.Floor((itX + s_TargetOffsetX) * s_SourceToTarget);
                    if (p_AddSourceBorder ? s_SourceX < -1 || s_SourceX > s_SourceMax : s_SourceX < 0 || s_SourceX >= s_SP)
                        continue;
                    var s_WeightX = Fraction((itX + s_TargetOffsetX + 0.5f) * s_SourceToTarget);
                    var s_WeightY = Fraction((itY + s_TargetOffsetY + 0.5f) * s_SourceToTarget);
                    int x0, x1, y0, y1;
                    var s_Point = false;
                    if (p_AddSourceBorder)
                    {
                        // Special case: a border around source data is added, using clamp-to-edge
                        x0 = System.Math.Max(s_SourceX, 0); x1 = System.Math.Min(s_SourceX + 1, s_SourceMax);
                        y0 = System.Math.Max(s_SourceY, 0); y1 = System.Math.Min(s_SourceY + 1, s_SourceMax);
                    }
                    else
                    {
                        x0 = s_SourceX; x1 = s_SourceX + 1; y0 = s_SourceY; y1 = s_SourceY + 1;
                        s_Point = s_SourceY == s_SourceMax || s_SourceX == s_SourceMax;
                    }
                    for (var ch = 0; ch < c; ++ch)
                    {
                        var s_TargetIndex = (itX + itY * s_TP) * c + ch;
                        if (s_Point)
                        {
                            s_T[s_TargetIndex] = s_S[(x0 + y0 * s_SP) * c + ch];
                            continue;
                        }
                        float s00 = s_S[(x0 + y0 * s_SP) * c + ch], s10 = s_S[(x1 + y0 * s_SP) * c + ch];
                        float s01 = s_S[(x0 + y1 * s_SP) * c + ch], s11 = s_S[(x1 + y1 * s_SP) * c + ch];
                        var s_0 = s00 * (1 - s_WeightY) + s01 * s_WeightY;
                        var s_1 = s10 * (1 - s_WeightY) + s11 * s_WeightY;
                        s_T[s_TargetIndex] = (byte)(s_0 * (1 - s_WeightX) + s_1 * s_WeightX + 0.5f);
                    }
                }
            }
        }
        else
        {
            var s_OffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_OffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            for (var itY = 0; itY < s_TP; ++itY)
            {
                var s_SourceY = itY + s_OffsetY;
                if (s_SourceY < 0 || s_SourceY >= s_SP)
                    continue;
                for (var itX = 0; itX < s_TP; ++itX)
                {
                    var s_SourceX = itX + s_OffsetX;
                    if (s_SourceX >= 0 && s_SourceX < s_SP)
                        Buffer.BlockCopy(s_S, (s_SourceX + s_SourceY * s_SP) * c, s_T, (itX + itY * s_TP) * c, c);
                }
            }
        }
    }
}

/// <summary>
/// The BC1 compression the engine uses for colour tree tiles: with
/// the ISPC texture compressor off it is NVTT's DXT1 compressor (Quality_Production; NVTT's default
/// colour weights 1, 1, 1). NVTT's source is not in the engine tree; this follows its structure from memory: 4x4 blocks in
/// rows (partial blocks repeat edge texels); a block of one colour (alpha ignored) goes to
/// NVTT's single-colour path (endpoints from per-channel optimal tables, all indices 2, swapped into 4-colour order); any
/// other block to squish's cluster fit over the block's distinct colours, 3-colour mode tried first and 4-colour kept if
/// strictly better (libsquish ClusterFit with a single ordering, power-iteration principal axis, uniform metric).
/// </summary>
public static class BlockCompressor
{
    private static readonly byte[] s_Expand5 = Enumerable.Range(0, 32).Select(i => (byte)((i << 3) | (i >> 2))).ToArray();
    private static readonly byte[] s_Expand6 = Enumerable.Range(0, 64).Select(i => (byte)((i << 2) | (i >> 4))).ToArray();
    private static readonly byte[] s_OMatch5 = PrepareOptTable(s_Expand5);
    private static readonly byte[] s_OMatch6 = PrepareOptTable(s_Expand6);

    private static int Mul8Bit(int a, int b)
    {
        var t = a * b + 128;
        return (t + (t >> 8)) >> 8;
    }

    // the single-colour tables (Fabian Giesen's method, as in stb_dxt's stb__PrepareOptTable): for each 8-bit value the
    // endpoint pair (max, min) whose 2/3-1/3 interpolation is nearest
    private static byte[] PrepareOptTable(byte[] p_Expand)
    {
        var s_Table = new byte[512];
        for (var i = 0; i < 256; ++i)
        {
            var s_BestErr = 256;
            for (var mn = 0; mn < p_Expand.Length; ++mn)
            {
                for (var mx = 0; mx < p_Expand.Length; ++mx)
                {
                    int s_Mine = p_Expand[mn], s_Maxe = p_Expand[mx];
                    var s_Err = System.Math.Abs(s_Maxe + Mul8Bit(s_Mine - s_Maxe, 0x55) - i);
                    if (s_Err < s_BestErr)
                    {
                        s_Table[i * 2] = (byte)mx;
                        s_Table[i * 2 + 1] = (byte)mn;
                        s_BestErr = s_Err;
                    }
                }
            }
        }
        return s_Table;
    }

    /// <summary>Compresses an image of B, G, R, A samples (the colour pipeline's layout) into BC1 blocks in rows.</summary>
    public static byte[] CompressBc1Bgra(byte[] p_Bgra, int p_Width, int p_Height)
    {
        var s_BlocksX = (p_Width + 3) / 4;
        var s_BlocksY = (p_Height + 3) / 4;
        var s_Out = new byte[s_BlocksX * s_BlocksY * 8];
        var s_Rgb = new byte[16 * 3];
        // partial blocks repeat texels
        int[] s_Remainder = { 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 1, 2, 0, 1, 2, 3 };
        for (var by = 0; by < s_BlocksY; ++by)
        {
            for (var bx = 0; bx < s_BlocksX; ++bx)
            {
                var x = bx * 4;
                var y = by * 4;
                var s_Bw = System.Math.Min(p_Width - x, 4);
                var s_Bh = System.Math.Min(p_Height - y, 4);
                for (var i = 0; i < 4; ++i)
                {
                    var s_Y = y + s_Remainder[(s_Bh - 1) * 4 + i];
                    for (var e = 0; e < 4; ++e)
                    {
                        var s_X = x + s_Remainder[(s_Bw - 1) * 4 + e];
                        var s_Src = (s_X + s_Y * p_Width) * 4;
                        var s_Dst = (e + i * 4) * 3;
                        s_Rgb[s_Dst] = p_Bgra[s_Src + 2];
                        s_Rgb[s_Dst + 1] = p_Bgra[s_Src + 1];
                        s_Rgb[s_Dst + 2] = p_Bgra[s_Src];
                    }
                }
                CompressBlock(s_Rgb, s_Out.AsSpan((bx + by * s_BlocksX) * 8, 8));
            }
        }
        return s_Out;
    }

    /// <summary>Compresses an image of R, G, B, A samples into BC1 blocks in rows.</summary>
    public static byte[] CompressBc1Rgba(byte[] p_Rgba, int p_Width, int p_Height)
    {
        var s_Bgra = (byte[])p_Rgba.Clone();
        for (var i = 0; i < s_Bgra.Length; i += 4)
            (s_Bgra[i], s_Bgra[i + 2]) = (s_Bgra[i + 2], s_Bgra[i]);
        return CompressBc1Bgra(s_Bgra, p_Width, p_Height);
    }

    /// <summary>One block: 16 samples of R, G, B in rows.</summary>
    public static void CompressBlock(ReadOnlySpan<byte> p_Rgb, Span<byte> p_Block)
    {
        var s_Single = true;
        for (var i = 1; i < 16 && s_Single; ++i)
            s_Single = p_Rgb[i * 3] == p_Rgb[0] && p_Rgb[i * 3 + 1] == p_Rgb[1] && p_Rgb[i * 3 + 2] == p_Rgb[2];
        if (s_Single)
            CompressSingleColor(p_Rgb[0], p_Rgb[1], p_Rgb[2], p_Block);
        else
            new ClusterFit(p_Rgb).Compress(p_Block);
    }

    // single-colour block: optimal endpoints from tables
    private static void CompressSingleColor(byte r, byte g, byte b, Span<byte> p_Block)
    {
        var s_Col0 = (ushort)((s_OMatch5[r * 2] << 11) | (s_OMatch6[g * 2] << 5) | s_OMatch5[b * 2]);
        var s_Col1 = (ushort)((s_OMatch5[r * 2 + 1] << 11) | (s_OMatch6[g * 2 + 1] << 5) | s_OMatch5[b * 2 + 1]);
        var s_Indices = 0xaaaaaaaau;
        if (s_Col0 < s_Col1)
        {
            (s_Col0, s_Col1) = (s_Col1, s_Col0);
            s_Indices ^= 0x55555555;
        }
        WriteBlock(s_Col0, s_Col1, s_Indices, p_Block);
    }

    private static void WriteBlock(int p_A, int p_B, uint p_Indices, Span<byte> p_Block)
    {
        p_Block[0] = (byte)p_A; p_Block[1] = (byte)(p_A >> 8);
        p_Block[2] = (byte)p_B; p_Block[3] = (byte)(p_B >> 8);
        p_Block[4] = (byte)p_Indices; p_Block[5] = (byte)(p_Indices >> 8);
        p_Block[6] = (byte)(p_Indices >> 16); p_Block[7] = (byte)(p_Indices >> 24);
    }

    /// <summary>Decodes one BC1 block to 16 samples of R, G, B, A (D3D rules).</summary>
    public static void DecodeBlock(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        int c0 = p_Block[0] | (p_Block[1] << 8), c1 = p_Block[2] | (p_Block[3] << 8);
        var s_Pal = new int[16];
        void Expand(int p_C, int p_I)
        {
            s_Pal[p_I * 4] = s_Expand5[(p_C >> 11) & 31];
            s_Pal[p_I * 4 + 1] = s_Expand6[(p_C >> 5) & 63];
            s_Pal[p_I * 4 + 2] = s_Expand5[p_C & 31];
            s_Pal[p_I * 4 + 3] = 255;
        }
        Expand(c0, 0);
        Expand(c1, 1);
        for (var ch = 0; ch < 3; ++ch)
        {
            if (c0 > c1)
            {
                s_Pal[8 + ch] = (2 * s_Pal[ch] + s_Pal[4 + ch]) / 3;
                s_Pal[12 + ch] = (s_Pal[ch] + 2 * s_Pal[4 + ch]) / 3;
            }
            else
            {
                s_Pal[8 + ch] = (s_Pal[ch] + s_Pal[4 + ch]) / 2;
                s_Pal[12 + ch] = 0;
            }
        }
        s_Pal[11] = 255;
        s_Pal[15] = c0 > c1 ? 255 : 0;
        var s_Indices = (uint)(p_Block[4] | (p_Block[5] << 8) | (p_Block[6] << 16) | (p_Block[7] << 24));
        for (var i = 0; i < 16; ++i)
        {
            var s_I = (int)((s_Indices >> (2 * i)) & 3);
            for (var ch = 0; ch < 4; ++ch)
                p_Rgba[i * 4 + ch] = (byte)s_Pal[s_I * 4 + ch];
        }
    }

    /// <summary>Decodes a BC1 image of blocks in rows to R, G, B, A samples.</summary>
    public static byte[] DecodeBc1(byte[] p_Data, int p_Width, int p_Height)
    {
        var s_Out = new byte[p_Width * p_Height * 4];
        var s_BlocksX = (p_Width + 3) / 4;
        Span<byte> s_Block = stackalloc byte[64];
        for (var by = 0; by < (p_Height + 3) / 4; ++by)
            for (var bx = 0; bx < s_BlocksX; ++bx)
            {
                DecodeBlock(p_Data.AsSpan((bx + by * s_BlocksX) * 8, 8), s_Block);
                for (var i = 0; i < 16; ++i)
                {
                    int x = bx * 4 + (i & 3), y = by * 4 + (i >> 2);
                    if (x < p_Width && y < p_Height)
                        s_Block.Slice(i * 4, 4).CopyTo(s_Out.AsSpan((x + y * p_Width) * 4));
                }
            }
        return s_Out;
    }

    // squish's colour set (distinct colours weighted by count) + ClusterFit
    private sealed class ClusterFit
    {
        private readonly int m_Count;
        private readonly float[] m_Points = new float[16 * 3];
        private readonly float[] m_Weights = new float[16];
        private readonly int[] m_Remap = new int[16];
        private readonly int[] m_Order = new int[16];
        private readonly float[] m_PointsWeights = new float[16 * 4];
        private readonly float[] m_XSumWSum = new float[4];
        private float m_BestError = float.MaxValue;
        private readonly float[] m_Principle = new float[3];

        public ClusterFit(ReadOnlySpan<byte> p_Rgb)
        {
            for (var i = 0; i < 16; ++i)
            {
                var s_Match = -1;
                for (var j = 0; j < i; ++j)
                {
                    if (p_Rgb[i * 3] == p_Rgb[j * 3] && p_Rgb[i * 3 + 1] == p_Rgb[j * 3 + 1] && p_Rgb[i * 3 + 2] == p_Rgb[j * 3 + 2])
                    {
                        s_Match = m_Remap[j];
                        break;
                    }
                }
                if (s_Match >= 0)
                {
                    m_Weights[s_Match] += 1;
                    m_Remap[i] = s_Match;
                    continue;
                }
                for (var ch = 0; ch < 3; ++ch)
                    m_Points[m_Count * 3 + ch] = p_Rgb[i * 3 + ch] / 255.0f;
                m_Weights[m_Count] = 1;
                m_Remap[i] = m_Count++;
            }

            // weighted covariance of the colours
            float s_Total = 0, cx = 0, cy = 0, cz = 0;
            for (var i = 0; i < m_Count; ++i)
            {
                s_Total += m_Weights[i];
                cx += m_Weights[i] * m_Points[i * 3];
                cy += m_Weights[i] * m_Points[i * 3 + 1];
                cz += m_Weights[i] * m_Points[i * 3 + 2];
            }
            if (s_Total > float.Epsilon)
            {
                cx /= s_Total; cy /= s_Total; cz /= s_Total;
            }
            var s_Cov = new float[6];
            for (var i = 0; i < m_Count; ++i)
            {
                float ax = m_Points[i * 3] - cx, ay = m_Points[i * 3 + 1] - cy, az = m_Points[i * 3 + 2] - cz;
                float bx = m_Weights[i] * ax, by = m_Weights[i] * ay, bz = m_Weights[i] * az;
                s_Cov[0] += ax * bx; s_Cov[1] += ax * by; s_Cov[2] += ax * bz;
                s_Cov[3] += ay * by; s_Cov[4] += ay * bz; s_Cov[5] += az * bz;
            }

            // principal component: power iteration
            float vx = 1, vy = 1, vz = 1;
            for (var i = 0; i < 8; ++i)
            {
                var wx = s_Cov[0] * vx + s_Cov[1] * vy + s_Cov[2] * vz;
                var wy = s_Cov[1] * vx + s_Cov[3] * vy + s_Cov[4] * vz;
                var wz = s_Cov[2] * vx + s_Cov[4] * vy + s_Cov[5] * vz;
                var a = System.Math.Max(wx, System.Math.Max(wy, wz));
                if (a == 0)
                    break;
                var s_Rcp = 1 / a;
                vx = wx * s_Rcp; vy = wy * s_Rcp; vz = wz * s_Rcp;
            }
            m_Principle[0] = vx; m_Principle[1] = vy; m_Principle[2] = vz;
        }

        private void ConstructOrdering()
        {
            var s_Dps = new float[16];
            for (var i = 0; i < m_Count; ++i)
            {
                s_Dps[i] = m_Points[i * 3] * m_Principle[0] + m_Points[i * 3 + 1] * m_Principle[1] + m_Points[i * 3 + 2] * m_Principle[2];
                m_Order[i] = i;
            }
            // stable sort
            for (var i = 0; i < m_Count; ++i)
                for (var j = i; j > 0 && s_Dps[j] < s_Dps[j - 1]; --j)
                {
                    (s_Dps[j], s_Dps[j - 1]) = (s_Dps[j - 1], s_Dps[j]);
                    (m_Order[j], m_Order[j - 1]) = (m_Order[j - 1], m_Order[j]);
                }

            Array.Clear(m_XSumWSum);
            for (var i = 0; i < m_Count; ++i)
            {
                var p = m_Order[i];
                var w = m_Weights[p];
                for (var ch = 0; ch < 3; ++ch)
                    m_XSumWSum[ch] += m_PointsWeights[i * 4 + ch] = m_Points[p * 3 + ch] * w;
                m_XSumWSum[3] += m_PointsWeights[i * 4 + 3] = w;
            }
        }

        // DXT1 fit: 3-colour, then 4-colour (the colours are never transparent: alpha is ignored)
        public void Compress(Span<byte> p_Block)
        {
            ConstructOrdering();
            Compress3(p_Block);
            Compress4(p_Block);
        }

        private static readonly float[] s_Grid = { 31, 63, 31 };
        private static readonly float[] s_GridRcp = { 1.0f / 31.0f, 1.0f / 63.0f, 1.0f / 31.0f };

        // the least-squares endpoints for the sums, clamped and snapped to the 565 grid; returns the error (without xxsum)
        private static float Solve(ReadOnlySpan<float> p_AlphaX, float p_Alpha2, ReadOnlySpan<float> p_BetaX, float p_Beta2, float p_AlphaBeta, Span<float> p_A, Span<float> p_B)
        {
            var s_Factor = 1 / (p_Alpha2 * p_Beta2 - p_AlphaBeta * p_AlphaBeta);
            var s_Error = 0f;
            for (var ch = 0; ch < 3; ++ch)
            {
                var a = (p_AlphaX[ch] * p_Beta2 - p_BetaX[ch] * p_AlphaBeta) * s_Factor;
                var b = (p_BetaX[ch] * p_Alpha2 - p_AlphaX[ch] * p_AlphaBeta) * s_Factor;
                // Min(one, Max(zero, x)) as the scalar Vec4 does it: NaN goes to zero
                a = 0 < a ? a : 0; a = a < 1 ? a : 1;
                b = 0 < b ? b : 0; b = b < 1 ? b : 1;
                a = MathF.Truncate(s_Grid[ch] * a + 0.5f) * s_GridRcp[ch];
                b = MathF.Truncate(s_Grid[ch] * b + 0.5f) * s_GridRcp[ch];
                p_A[ch] = a;
                p_B[ch] = b;
                var e1 = a * a * p_Alpha2 + b * b * p_Beta2;
                var e2 = a * b * p_AlphaBeta - a * p_AlphaX[ch];
                var e3 = e2 - b * p_BetaX[ch];
                s_Error += 2 * e3 + e1;
            }
            return s_Error;
        }

        private void Compress3(Span<byte> p_Block)
        {
            Span<float> part0 = stackalloc float[4], part1 = stackalloc float[4], part2 = stackalloc float[4];
            Span<float> ax = stackalloc float[3], bx = stackalloc float[3], a = stackalloc float[3], b = stackalloc float[3];
            Span<float> s_BestStart = stackalloc float[3], s_BestEnd = stackalloc float[3];
            var s_BestError = m_BestError;
            int s_BestI = 0, s_BestJ = 0;

            part0.Clear();
            for (var i = 0; i < m_Count; ++i)
            {
                part1.Clear();
                if (i == 0)
                    m_PointsWeights.AsSpan(0, 4).CopyTo(part1);
                for (var j = i == 0 ? 1 : i; ;)
                {
                    for (var ch = 0; ch < 4; ++ch)
                        part2[ch] = m_XSumWSum[ch] - part1[ch] - part0[ch];
                    for (var ch = 0; ch < 3; ++ch)
                    {
                        ax[ch] = part1[ch] * 0.5f + part0[ch];
                        bx[ch] = part1[ch] * 0.5f + part2[ch];
                    }
                    var s_Alpha2 = part1[3] * 0.25f + part0[3];
                    var s_Beta2 = part1[3] * 0.25f + part2[3];
                    var s_AlphaBeta = part1[3] * 0.25f;
                    var s_Error = Solve(ax, s_Alpha2, bx, s_Beta2, s_AlphaBeta, a, b);
                    if (s_Error < s_BestError)
                    {
                        a.CopyTo(s_BestStart); b.CopyTo(s_BestEnd);
                        s_BestI = i; s_BestJ = j;
                        s_BestError = s_Error;
                    }
                    if (j == m_Count)
                        break;
                    for (var ch = 0; ch < 4; ++ch)
                        part1[ch] += m_PointsWeights[j * 4 + ch];
                    ++j;
                }
                for (var ch = 0; ch < 4; ++ch)
                    part0[ch] += m_PointsWeights[i * 4 + ch];
            }

            if (s_BestError < m_BestError)
            {
                var s_Unordered = new byte[16];
                for (var m = 0; m < s_BestI; ++m) s_Unordered[m_Order[m]] = 0;
                for (var m = s_BestI; m < s_BestJ; ++m) s_Unordered[m_Order[m]] = 2;
                for (var m = s_BestJ; m < m_Count; ++m) s_Unordered[m_Order[m]] = 1;
                WriteColourBlock3(s_BestStart, s_BestEnd, RemapIndices(s_Unordered), p_Block);
                m_BestError = s_BestError;
            }
        }

        private void Compress4(Span<byte> p_Block)
        {
            Span<float> part0 = stackalloc float[4], part1 = stackalloc float[4], part2 = stackalloc float[4], part3 = stackalloc float[4];
            Span<float> ax = stackalloc float[3], bx = stackalloc float[3], a = stackalloc float[3], b = stackalloc float[3];
            Span<float> s_BestStart = stackalloc float[3], s_BestEnd = stackalloc float[3];
            var s_BestError = m_BestError;
            int s_BestI = 0, s_BestJ = 0, s_BestK = 0;
            const float c_Third = 1.0f / 3.0f, c_TwoThirds = 2.0f / 3.0f, c_Ninth = 1.0f / 9.0f, c_FourNinths = 4.0f / 9.0f, c_TwoNinths = 2.0f / 9.0f;

            part0.Clear();
            for (var i = 0; i < m_Count; ++i)
            {
                part1.Clear();
                for (var j = i; ;)
                {
                    part2.Clear();
                    if (j == 0)
                        m_PointsWeights.AsSpan(0, 4).CopyTo(part2);
                    for (var k = j == 0 ? 1 : j; ;)
                    {
                        for (var ch = 0; ch < 4; ++ch)
                            part3[ch] = m_XSumWSum[ch] - part2[ch] - part1[ch] - part0[ch];
                        for (var ch = 0; ch < 3; ++ch)
                        {
                            ax[ch] = part2[ch] * c_Third + (part1[ch] * c_TwoThirds + part0[ch]);
                            bx[ch] = part1[ch] * c_Third + (part2[ch] * c_TwoThirds + part3[ch]);
                        }
                        var s_Alpha2 = part2[3] * c_Ninth + (part1[3] * c_FourNinths + part0[3]);
                        var s_Beta2 = part1[3] * c_Ninth + (part2[3] * c_FourNinths + part3[3]);
                        var s_AlphaBeta = c_TwoNinths * (part1[3] + part2[3]);
                        var s_Error = Solve(ax, s_Alpha2, bx, s_Beta2, s_AlphaBeta, a, b);
                        if (s_Error < s_BestError)
                        {
                            a.CopyTo(s_BestStart); b.CopyTo(s_BestEnd);
                            s_BestI = i; s_BestJ = j; s_BestK = k;
                            s_BestError = s_Error;
                        }
                        if (k == m_Count)
                            break;
                        for (var ch = 0; ch < 4; ++ch)
                            part2[ch] += m_PointsWeights[k * 4 + ch];
                        ++k;
                    }
                    if (j == m_Count)
                        break;
                    for (var ch = 0; ch < 4; ++ch)
                        part1[ch] += m_PointsWeights[j * 4 + ch];
                    ++j;
                }
                for (var ch = 0; ch < 4; ++ch)
                    part0[ch] += m_PointsWeights[i * 4 + ch];
            }

            if (s_BestError < m_BestError)
            {
                var s_Unordered = new byte[16];
                for (var m = 0; m < s_BestI; ++m) s_Unordered[m_Order[m]] = 0;
                for (var m = s_BestI; m < s_BestJ; ++m) s_Unordered[m_Order[m]] = 2;
                for (var m = s_BestJ; m < s_BestK; ++m) s_Unordered[m_Order[m]] = 3;
                for (var m = s_BestK; m < m_Count; ++m) s_Unordered[m_Order[m]] = 1;
                WriteColourBlock4(s_BestStart, s_BestEnd, RemapIndices(s_Unordered), p_Block);
                m_BestError = s_BestError;
            }
        }

        private byte[] RemapIndices(byte[] p_Source)
        {
            var s_Out = new byte[16];
            for (var i = 0; i < 16; ++i)
                s_Out[i] = p_Source[m_Remap[i]];
            return s_Out;
        }

        private static int FloatTo565(ReadOnlySpan<float> p_C)
        {
            static int ToInt(float a, int limit) => System.Math.Clamp((int)(a + 0.5f), 0, limit);
            return (ToInt(31.0f * p_C[0], 31) << 11) | (ToInt(63.0f * p_C[1], 63) << 5) | ToInt(31.0f * p_C[2], 31);
        }

        private static void WriteColourBlock(int a, int b, byte[] p_Indices, Span<byte> p_Block)
        {
            uint s_Packed = 0;
            for (var i = 0; i < 16; ++i)
                s_Packed |= (uint)p_Indices[i] << (2 * i);
            WriteBlock(a, b, s_Packed, p_Block);
        }

        private static void WriteColourBlock3(ReadOnlySpan<float> p_Start, ReadOnlySpan<float> p_End, byte[] p_Indices, Span<byte> p_Block)
        {
            int a = FloatTo565(p_Start), b = FloatTo565(p_End);
            var s_Remapped = new byte[16];
            if (a <= b)
            {
                Array.Copy(p_Indices, s_Remapped, 16);
            }
            else
            {
                (a, b) = (b, a);
                for (var i = 0; i < 16; ++i)
                    s_Remapped[i] = p_Indices[i] switch { 0 => 1, 1 => 0, var v => v };
            }
            WriteColourBlock(a, b, s_Remapped, p_Block);
        }

        private static void WriteColourBlock4(ReadOnlySpan<float> p_Start, ReadOnlySpan<float> p_End, byte[] p_Indices, Span<byte> p_Block)
        {
            int a = FloatTo565(p_Start), b = FloatTo565(p_End);
            var s_Remapped = new byte[16];
            if (a < b)
            {
                (a, b) = (b, a);
                for (var i = 0; i < 16; ++i)
                    s_Remapped[i] = (byte)((p_Indices[i] ^ 1) & 3);
            }
            else if (a > b)
            {
                Array.Copy(p_Indices, s_Remapped, 16);
            }
            WriteColourBlock(a, b, s_Remapped, p_Block);
        }
    }
}

/// <summary>A minimal PNG codec for colormap tiles: 8-bit RGB / RGBA, non-interlaced.</summary>
public static class Png
{
    private static readonly byte[] s_Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    /// <summary>Decodes to R, G, B, A samples, top row first (3-channel images get alpha 255; grayscale - the editor's byte
    /// rasters, saved as grayscale - the gray in R, G and B).</summary>
    public static byte[] Read(byte[] p_File, out int p_Width, out int p_Height)
    {
        if (p_File.Length < 8 || !p_File.AsSpan(0, 8).SequenceEqual(s_Signature))
            throw new InvalidDataException("not a PNG");
        p_Width = p_Height = 0;
        int s_BitDepth = 0, s_ColorType = 0, s_Interlace = 0;
        var s_Idat = new MemoryStream();
        for (var s_Pos = 8; s_Pos + 8 <= p_File.Length;)
        {
            var s_Length = (p_File[s_Pos] << 24) | (p_File[s_Pos + 1] << 16) | (p_File[s_Pos + 2] << 8) | p_File[s_Pos + 3];
            var s_Type = System.Text.Encoding.ASCII.GetString(p_File, s_Pos + 4, 4);
            var s_Data = s_Pos + 8;
            if (s_Type == "IHDR")
            {
                p_Width = (p_File[s_Data] << 24) | (p_File[s_Data + 1] << 16) | (p_File[s_Data + 2] << 8) | p_File[s_Data + 3];
                p_Height = (p_File[s_Data + 4] << 24) | (p_File[s_Data + 5] << 16) | (p_File[s_Data + 6] << 8) | p_File[s_Data + 7];
                s_BitDepth = p_File[s_Data + 8];
                s_ColorType = p_File[s_Data + 9];
                s_Interlace = p_File[s_Data + 12];
            }
            else if (s_Type == "IDAT")
            {
                s_Idat.Write(p_File, s_Data, s_Length);
            }
            else if (s_Type == "IEND")
            {
                break;
            }
            s_Pos = s_Data + s_Length + 4;
        }

        // the engine needs 8 bits per channel and 3 or 4 channels
        if (s_BitDepth != 8 || (s_ColorType != 0 && s_ColorType != 2 && s_ColorType != 6) || s_Interlace != 0)
            throw new NotSupportedException($"PNG with bit depth {s_BitDepth}, colour type {s_ColorType}, interlace {s_Interlace}: raster tiles are 8-bit gray, RGB or RGBA");

        var s_Channels = s_ColorType == 6 ? 4 : s_ColorType == 2 ? 3 : 1;
        var s_Stride = p_Width * s_Channels;
        var s_Raw = new byte[(s_Stride + 1) * p_Height];
        s_Idat.Position = 0;
        using (var s_Z = new ZLibStream(s_Idat, CompressionMode.Decompress))
        {
            var s_Read = 0;
            while (s_Read < s_Raw.Length)
            {
                var n = s_Z.Read(s_Raw, s_Read, s_Raw.Length - s_Read);
                if (n == 0)
                    throw new InvalidDataException("truncated PNG image data");
                s_Read += n;
            }
        }

        var s_Pixels = new byte[s_Stride * p_Height];
        for (var y = 0; y < p_Height; ++y)
        {
            var s_Filter = s_Raw[y * (s_Stride + 1)];
            var s_In = y * (s_Stride + 1) + 1;
            var s_Row = y * s_Stride;
            for (var x = 0; x < s_Stride; ++x)
            {
                int s_A = x >= s_Channels ? s_Pixels[s_Row + x - s_Channels] : 0;
                int s_B = y > 0 ? s_Pixels[s_Row - s_Stride + x] : 0;
                int s_C = x >= s_Channels && y > 0 ? s_Pixels[s_Row - s_Stride + x - s_Channels] : 0;
                int s_Pred = s_Filter switch
                {
                    0 => 0,
                    1 => s_A,
                    2 => s_B,
                    3 => (s_A + s_B) / 2,
                    4 => Paeth(s_A, s_B, s_C),
                    _ => throw new InvalidDataException($"PNG filter {s_Filter}"),
                };
                s_Pixels[s_Row + x] = (byte)(s_Raw[s_In + x] + s_Pred);
            }
        }

        if (s_Channels == 4)
            return s_Pixels;
        var s_Rgba = new byte[p_Width * p_Height * 4];
        if (s_Channels == 1)
        {
            for (int i = 0, j = 0; i < s_Pixels.Length; i++, j += 4)
            {
                s_Rgba[j] = s_Rgba[j + 1] = s_Rgba[j + 2] = s_Pixels[i]; s_Rgba[j + 3] = 255;
            }
            return s_Rgba;
        }
        for (int i = 0, j = 0; i < s_Pixels.Length; i += 3, j += 4)
        {
            s_Rgba[j] = s_Pixels[i]; s_Rgba[j + 1] = s_Pixels[i + 1]; s_Rgba[j + 2] = s_Pixels[i + 2]; s_Rgba[j + 3] = 255;
        }
        return s_Rgba;
    }

    private static int Paeth(int a, int b, int c)
    {
        var p = a + b - c;
        int pa = System.Math.Abs(p - a), pb = System.Math.Abs(p - b), pc = System.Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }

    /// <summary>Encodes R, G, B, A samples (top row first) as an 8-bit RGBA PNG.</summary>
    public static byte[] WriteRgba(byte[] p_Rgba, int p_Width, int p_Height)
    {
        var s_Raw = new byte[(p_Width * 4 + 1) * p_Height];
        for (var y = 0; y < p_Height; ++y)
            Buffer.BlockCopy(p_Rgba, y * p_Width * 4, s_Raw, y * (p_Width * 4 + 1) + 1, p_Width * 4);
        var s_Compressed = new MemoryStream();
        using (var s_Z = new ZLibStream(s_Compressed, CompressionLevel.Optimal, true))
            s_Z.Write(s_Raw);

        var s_Out = new MemoryStream();
        s_Out.Write(s_Signature);
        var s_Header = new byte[13];
        BigEndian(s_Header, 0, p_Width);
        BigEndian(s_Header, 4, p_Height);
        s_Header[8] = 8;
        s_Header[9] = 6;
        Chunk(s_Out, "IHDR", s_Header);
        Chunk(s_Out, "IDAT", s_Compressed.ToArray());
        Chunk(s_Out, "IEND", []);
        return s_Out.ToArray();
    }

    private static void BigEndian(byte[] p_Buffer, int p_Offset, int p_Value)
    {
        p_Buffer[p_Offset] = (byte)(p_Value >> 24); p_Buffer[p_Offset + 1] = (byte)(p_Value >> 16);
        p_Buffer[p_Offset + 2] = (byte)(p_Value >> 8); p_Buffer[p_Offset + 3] = (byte)p_Value;
    }

    private static readonly uint[] s_CrcTable = Enumerable.Range(0, 256).Select(n =>
    {
        var c = (uint)n;
        for (var k = 0; k < 8; ++k)
            c = (c & 1) != 0 ? 0xedb88320u ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    private static void Chunk(Stream p_Out, string p_Type, byte[] p_Data)
    {
        var s_Head = new byte[8];
        BigEndian(s_Head, 0, p_Data.Length);
        System.Text.Encoding.ASCII.GetBytes(p_Type, 0, 4, s_Head, 4);
        p_Out.Write(s_Head);
        p_Out.Write(p_Data);
        var s_Crc = 0xffffffffu;
        foreach (var s_B in s_Head.AsSpan(4).ToArray().Concat(p_Data))
            s_Crc = s_CrcTable[(s_Crc ^ s_B) & 0xff] ^ (s_Crc >> 8);
        s_Crc ^= 0xffffffffu;
        var s_Tail = new byte[4];
        BigEndian(s_Tail, 0, (int)s_Crc);
        p_Out.Write(s_Tail);
    }
}
