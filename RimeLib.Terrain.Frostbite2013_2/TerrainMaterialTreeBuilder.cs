using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMaterial;
using NodeUsage = RimeLib.Terrain.Frostbite2013_2.TerrainMaskTreeBuilder.NodeUsage;
using MatTree = RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMaterial.TerrainMaterialTree;

namespace RimeLib.Terrain.Frostbite2013_2;

// A port of the engine's terrain material tree pipeline (the non-tile "old path"): how
// the terrain build sets up the TerrainMaterialTreeAsset from the terrain's physics materials raster
// (InlineAll, target tile = the raster's DataSamplesPerNodeSide, border 0, blurriness 0, SkipLevels 10000, Materials =
// the raster's Materials, background = the terrain's background material), how the material tree
// builds the pipeline tree (shape the tree, generate leaf node data with
// the material tile loader, then inner node data and skipped levels; then disabled nodes cleared),
// the engine's build checks (the highest index used against the material count) and what
// the engine's material tree build writes for the tree, its nodes and their data
// (4-bit indices, RLE-compressed). The layout is the one the runtime reads when it loads the tree.
//
// The material tree is never streamed (the runtime reports no streaming support and asserts every node
// with data is persistent; the pipeline asserts RasterTreeBuildMode_InlineAll): all node data is inline in the tree's
// block of the streaming tree resource and nothing goes into the per-node chunks.
//
// Shipped BF4 trees (MP_Playground terrain4k: 29 nodes, 4 persistent leaves with data, every other node without data and
// not persistent) match this with the unpainted tiles' NodeUsage set to Disabled in the source raster (the editor's raster
// tile tool); a non-disabled tile without data is written persistent here, as the engine's InlineAll shaping makes it.

/// <summary>
/// A MaterialDecl as the source data holds it: a reference to a material container pair (BasePair, editor only) and/or an
/// already packed value. The engine resolves the pair through the material container's build result
/// at build time; BF4 ships no container, so the caller resolves it.
/// </summary>
public sealed class TerrainMaterialRef
{
    /// <summary>The BasePair reference as the DBX writes it ("path/guid"), or null for an empty decl.</summary>
    public string? BasePair { get; init; }

    /// <summary>The partition guid the BasePair reference carries, if any.</summary>
    public string? PartitionGuid { get; init; }

    /// <summary>A packed value, where the source had one (a runtime EBX or a caller-made decl).</summary>
    public uint? Packed { get; init; }

    /// <summary>A decl with no pair: the engine writes 0 for it.</summary>
    public bool IsEmpty => BasePair == null && Packed == null;

    public static TerrainMaterialRef FromPacked(uint p_Packed) => new() { Packed = p_Packed };

    public override string ToString() => Packed is { } s_P ? $"0x{s_P:X8}" : BasePair ?? "(empty)";

    /// <summary>A MaterialDecl struct element (&lt;complex&gt;) of a DBX: field BasePair (a ref) and/or Packed.</summary>
    public static TerrainMaterialRef Read(XElement? p_Decl)
    {
        if (p_Decl == null)
            return new TerrainMaterialRef();
        var s_Pair = p_Decl.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "BasePair");
        var s_PackedText = p_Decl.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "Packed")?.Value;
        var s_Ref = (string?)s_Pair?.Attribute("ref");
        if (string.IsNullOrEmpty(s_Ref) || s_Ref.Equals("null", StringComparison.OrdinalIgnoreCase))
            s_Ref = null;
        return new TerrainMaterialRef
        {
            BasePair = s_Ref,
            PartitionGuid = (string?)s_Pair?.Attribute("partitionGuid"),
            Packed = s_PackedText != null ? uint.Parse(s_PackedText, CultureInfo.InvariantCulture) : null,
        };
    }

    /// <summary>The background material of a terrain DBX (the TerrainData primary instance); empty when absent.</summary>
    public static TerrainMaterialRef LoadTerrainBackground(string p_TerrainDbxPath)
    {
        var s_Partition = XDocument.Load(p_TerrainDbxPath).Root ?? throw new InvalidDataException("empty dbx");
        var s_PrimaryGuid = (string?)s_Partition.Attribute("primaryInstance") ?? throw new InvalidDataException("dbx has no primary instance");
        var s_Primary = s_Partition.Elements("instance").First(p_E => string.Equals((string?)p_E.Attribute("guid"), s_PrimaryGuid, StringComparison.OrdinalIgnoreCase));
        return Read(s_Primary.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == "BackgroundMaterial"));
    }
}

/// <summary>A RasterQuadtreeNodeData of a physics materials raster: children in the engine's order (offsets x 0,1,1,0 / z 0,0,1,1).</summary>
public sealed class PhysicsMaterialsSourceNode
{
    /// <summary>The node's WorldCoverage (min x, min z, max x, max z), as the source data gives it.</summary>
    public float[] WorldCoverage { get; set; } = new float[4];

    /// <summary>The RasterFile field; empty for a node without one (only leaf files are read).</summary>
    public string RasterFile { get; set; } = "";

    /// <summary>
    /// The tile as the editor saves it: DataSamplesPerNodeSide² u16, rows of x; the
    /// low byte is the slot in the raster's Materials, the high byte is the editor's (an unpainted sample is 255 &lt;&lt; 8).
    /// Null where the node names no file or the file is missing (the engine then fills index 0).
    /// </summary>
    public ushort[]? Samples { get; set; }

    public NodeUsage Usage { get; set; } = NodeUsage.Default;

    /// <summary>Four children or none.</summary>
    public PhysicsMaterialsSourceNode[]? Children { get; set; }

    /// <summary>Whether the pipeline reads a tile for this node (RasterFile non-empty; a synthesized node with samples counts).</summary>
    public bool HasRasterFile => RasterFile.Length > 0 || Samples != null;

    /// <summary>Gives the node four children covering its quadrants (as the editor splits them) and returns them.</summary>
    public PhysicsMaterialsSourceNode[] Split()
    {
        var s_Half = (WorldCoverage[2] - WorldCoverage[0]) * 0.5f;
        Children = new PhysicsMaterialsSourceNode[4];
        for (var i = 0; i < 4; ++i)
        {
            var s_MinX = WorldCoverage[0] + s_Half * QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i];
            var s_MinZ = WorldCoverage[1] + s_Half * QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i];
            Children[i] = new PhysicsMaterialsSourceNode { WorldCoverage = [s_MinX, s_MinZ, s_MinX + s_Half, s_MinZ + s_Half] };
        }
        return Children;
    }
}

/// <summary>A PhysicsMaterialsRasterData (a RasterQuadtreeData with a Materials list).</summary>
public sealed class PhysicsMaterialsSourceRaster
{
    /// <summary>Samples per side of each raster file, borders included.</summary>
    public uint DataSamplesPerNodeSide { get; set; } = 256;

    /// <summary>Samples per side without borders.</summary>
    public uint TileSamplesPerNodeSide { get; set; } = 256;

    /// <summary>SampleCenter_TopLeft; the engine asserts SampleCenter_Center for material rasters.</summary>
    public bool SampleCenterTopLeft { get; set; }

    /// <summary>The raster's Materials: a tile sample's low byte is an index into this list.</summary>
    public List<TerrainMaterialRef> Materials { get; set; } = new();

    public PhysicsMaterialsSourceNode Root { get; set; } = new();

    /// <summary>
    /// The raster the engine's terrain build makes when the TerrainData has none ("__default created by
    /// pipeline__"): 256 samples, one root node with no file covering the elevation raster's root, no materials.
    /// </summary>
    public static PhysicsMaterialsSourceRaster CreateDefault(float p_MinX, float p_MinZ, float p_MaxX, float p_MaxZ) => new()
    {
        DataSamplesPerNodeSide = 256,
        TileSamplesPerNodeSide = 256,    // not set by the engine (0); unused: the engine reads no file for it
        Root = new PhysicsMaterialsSourceNode { WorldCoverage = [p_MinX, p_MinZ, p_MaxX, p_MaxZ] },
    };

    /// <summary>
    /// Reads an editor physics materials raster (a .dbx with a PhysicsMaterialsRasterData primary instance,
    /// the terrain's physics materials raster) and the .raw tiles its leaf nodes name, beside it.
    /// </summary>
    public static PhysicsMaterialsSourceRaster LoadDbx(string p_DbxPath)
    {
        var s_Partition = XDocument.Load(p_DbxPath).Root ?? throw new InvalidDataException("empty dbx");
        var s_Instances = s_Partition.Elements("instance").ToDictionary(p_E => (string)p_E.Attribute("guid")!, StringComparer.OrdinalIgnoreCase);
        var s_PrimaryGuid = (string?)s_Partition.Attribute("primaryInstance") ?? throw new InvalidDataException("dbx has no primary instance");
        var s_Primary = s_Instances[s_PrimaryGuid];
        if (!((string?)s_Primary.Attribute("type") ?? "").EndsWith("PhysicsMaterialsRasterData", StringComparison.Ordinal))
            throw new InvalidDataException($"primary instance is {(string?)s_Primary.Attribute("type")}, not a PhysicsMaterialsRasterData");

        var s_Raster = new PhysicsMaterialsSourceRaster
        {
            SampleCenterTopLeft = Field(s_Primary, "SampleCenter") == "SampleCenter_TopLeft",
            DataSamplesPerNodeSide = uint.Parse(Field(s_Primary, "DataSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
            TileSamplesPerNodeSide = uint.Parse(Field(s_Primary, "TileSamplesPerNodeSide") ?? "0", CultureInfo.InvariantCulture),
        };
        var s_Materials = s_Primary.Elements("array").FirstOrDefault(p_A => (string?)p_A.Attribute("name") == "Materials");
        if (s_Materials != null)
            s_Raster.Materials = s_Materials.Elements().Select(TerrainMaterialRef.Read).ToList();

        var s_Directory = Path.GetDirectoryName(Path.GetFullPath(p_DbxPath))!;
        var s_RootGuid = s_Primary.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "RootNode")?.Attribute("ref")?.Value
            ?? throw new InvalidDataException("raster has no RootNode");
        s_Raster.Root = LoadNode(s_Instances, s_RootGuid, s_Directory, s_Raster.DataSamplesPerNodeSide);
        return s_Raster;
    }

    private static PhysicsMaterialsSourceNode LoadNode(Dictionary<string, XElement> p_Instances, string p_Guid, string p_Directory, uint p_DataSamplesPerNodeSide)
    {
        var s_Instance = p_Instances[p_Guid];
        var s_Node = new PhysicsMaterialsSourceNode { RasterFile = Field(s_Instance, "RasterFile") ?? "" };
        if (Field(s_Instance, "NodeUsage") is { } s_Usage)
            s_Node.Usage = Enum.Parse<NodeUsage>(s_Usage.Replace("RasterNodeUsage_", ""));

        // absent fields are the default 0
        var s_Coverage = s_Instance.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == "WorldCoverage");
        float Coord(string p_Corner, string p_Axis)
        {
            var s_Corner = s_Coverage?.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == p_Corner);
            return s_Corner != null && Field(s_Corner, p_Axis) is { } s_V ? float.Parse(s_V, CultureInfo.InvariantCulture) : 0;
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
            // Only leaf files are read (as the engine does); a missing file reads as the default
            var s_Path = Path.Combine(p_Directory, s_Node.RasterFile);
            if (File.Exists(s_Path))
                s_Node.Samples = ReadTile(s_Path, p_DataSamplesPerNodeSide);
        }

        return s_Node;
    }

    /// <summary>A .raw tile: samplesPerSide² little-endian u16. The engine asserts the size.</summary>
    public static ushort[] ReadTile(string p_Path, uint p_SamplesPerSide)
    {
        var s_Bytes = File.ReadAllBytes(p_Path);
        if (s_Bytes.Length != p_SamplesPerSide * p_SamplesPerSide * 2)
            throw new InvalidDataException($"Terrain material raster tile file \"{p_Path}\" is of incorrect size {s_Bytes.Length}; expected {p_SamplesPerSide * p_SamplesPerSide * 2}");
        var s_Samples = new ushort[p_SamplesPerSide * p_SamplesPerSide];
        Buffer.BlockCopy(s_Bytes, 0, s_Samples, 0, s_Bytes.Length);
        return s_Samples;
    }

    private static string? Field(XElement p_Element, string p_Name) =>
        p_Element.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == p_Name)?.Value;
}

/// <summary>
/// The TerrainMaterialTreeAsset's build rules. The defaults are what the engine's terrain build sets; the
/// engine takes none of them from settings - the samples per node side come from the raster, the coverage is always the
/// raster root's WorldCoverage.
/// </summary>
public sealed class TerrainMaterialTreeSettings
{
    /// <summary>TargetTileSamplesPerSide; null = the raster's DataSamplesPerNodeSide (the engine's choice). A power of 2, at most 512.</summary>
    public uint? TargetTileSamplesPerSide { get; set; }

    /// <summary>Blurriness (the exponent written; the runtime asserts 1 &lt;&lt; it == 1).</summary>
    public int Blurriness { get; set; }

    /// <summary>SkipLevels: 10000, "High skip level to make sure only leaf level remain".</summary>
    public uint SkipLevels { get; set; } = 10000;

    /// <summary>A shipped tree's samples per node side and blurriness.</summary>
    public static TerrainMaterialTreeSettings FromTemplate(MatTree p_Template) => new()
    {
        TargetTileSamplesPerSide = p_Template.NodeSamplesPerSide,
        Blurriness = p_Template.BlurrinessFactorExponent,
    };
}

/// <summary>What the pipeline wrote, ready to put on a rime <see cref="MatTree"/>.</summary>
public sealed class TerrainMaterialTreeBuildResult
{
    public uint NodeSamplesPerSide { get; init; }
    public int BlurrinessFactorExponent { get; init; }

    /// <summary>The root's non-overlapping world coverage (x, z): min x, min z, max x, max z.</summary>
    public float[] TreeCoverage { get; init; } = new float[4];

    /// <summary>The node count: every node of the tree.</summary>
    public uint NodeCount { get; init; }

    /// <summary>The persistent node count: persistent nodes with data.</summary>
    public uint PersistentNodeCount { get; init; }

    /// <summary>The deepest level of any node.</summary>
    public uint LevelMax { get; init; }

    /// <summary>One packed MaterialDecl per raster material slot (0 for an empty slot).</summary>
    public List<uint> MaterialPairIndices { get; init; } = new();

    /// <summary>The packed background MaterialDecl.</summary>
    public uint BackgroundMaterialIndex { get; init; }

    /// <summary>The node tree as the file has it.</summary>
    public MatTree.MaterialTreeEntry Root { get; init; } = new();

    /// <summary>The highest slot index any sample uses.</summary>
    public uint IndexMax { get; init; }

    public List<string> Log { get; init; } = new();

    /// <summary>The tree's material data streamed in node chunks: none, the engine never streams the material tree.</summary>
    public IReadOnlyDictionary<QuadtreeNodeId, byte[]> StreamedNodeData { get; } = new Dictionary<QuadtreeNodeId, byte[]>();

    /// <summary>Puts the tree on <paramref name="p_Tree"/> (the streaming tree's TerrainMaterialTree), replacing what it held.</summary>
    public void WriteTo(MatTree p_Tree)
    {
        p_Tree.NodeSamplesPerSide = NodeSamplesPerSide;
        p_Tree.BlurrinessFactorExponent = BlurrinessFactorExponent;
        p_Tree.BlurrinessFactor = 1u << BlurrinessFactorExponent;
        var s_Coverage = new fb.AxisAlignedBox();
        s_Coverage.min.x = TreeCoverage[0];
        s_Coverage.min.y = TreeCoverage[1];
        s_Coverage.max.x = TreeCoverage[2];
        s_Coverage.max.y = TreeCoverage[3];
        p_Tree.TreeCoverage = s_Coverage;
        p_Tree.NodeCount = NodeCount;
        p_Tree.PersistentNodeCount = PersistentNodeCount;
        p_Tree.LevelMax = LevelMax;
        p_Tree.Root = Root;
        p_Tree.MaterialPairIndices = new List<uint>(MaterialPairIndices);
        p_Tree.BackgroundMaterialIndex = BackgroundMaterialIndex;
        p_Tree.Nodes.Clear();
        void Collect(MatTree.MaterialTreeEntry p_Entry)
        {
            if (p_Entry.Node != null)
                p_Tree.Nodes.Add(p_Entry.Node);
            if (p_Entry.Children != null)
                foreach (var s_Child in p_Entry.Children)
                    Collect(s_Child);
        }
        Collect(Root);
    }
}

public static class TerrainMaterialTreeBuilder
{
    /// <summary>The runtime keeps at most 16 materials (TerrainMaterialTree's fixed_vector&lt;MaterialDecl, 16&gt;, 4-bit indices).</summary>
    public const int MaxMaterials = 16;

    /// <summary>Resolves a source MaterialDecl to its packed runtime value (via the material container).</summary>
    public delegate uint MaterialResolver(TerrainMaterialRef p_Material);

    /// <summary>
    /// Builds the material tree from a physics materials raster, as the engine's pipeline does.
    /// </summary>
    /// <param name="p_Raster">The terrain's physics materials raster (or <see cref="PhysicsMaterialsSourceRaster.CreateDefault"/> when it has none).</param>
    /// <param name="p_Resolve">Packs a non-empty source decl (a raster slot or the background). Empty slots are written as 0 without asking.</param>
    /// <param name="p_BackgroundMaterial">The terrain's background material; null or empty means the default pair.</param>
    /// <param name="p_DefaultMaterial">The packed "Default||Default" pair (the engine's default material pair), used when the background is empty.</param>
    public static TerrainMaterialTreeBuildResult Build(PhysicsMaterialsSourceRaster p_Raster, MaterialResolver p_Resolve,
        TerrainMaterialRef? p_BackgroundMaterial, uint p_DefaultMaterial, TerrainMaterialTreeSettings? p_Settings = null)
    {
        p_Settings ??= new TerrainMaterialTreeSettings();
        var s_Log = new List<string>();

        // the engine's build-time asserts
        if (p_Raster.SampleCenterTopLeft)
            throw new ArgumentException("the material raster's SampleCenter must be SampleCenter_Center");
        if (!IsPowerOf2(p_Raster.TileSamplesPerNodeSide))
            throw new ArgumentException($"Terrain material tile resolution can't be {p_Raster.DataSamplesPerNodeSide}, it must be a power of 2");
        var s_Target = p_Settings.TargetTileSamplesPerSide ?? p_Raster.DataSamplesPerNodeSide;
        // the runtime asserts a power of 2; the RLE step allows at most 256 sample pairs per line
        if (!IsPowerOf2(s_Target) || s_Target > 512)
            throw new ArgumentException($"material tree tiles of {s_Target} samples: must be a power of 2 up to 512");
        if (p_Settings.Blurriness != 0)
            throw new ArgumentException("the runtime asserts a blurriness factor of 1 (exponent 0)");

        var s_Tree = new PipelineTree();
        s_Tree.Initialize(p_Raster, s_Target, p_Settings.SkipLevels, s_Log);
        PipelineTree.NukeDisabled(s_Tree.Root);

        // the engine's build-time index checks
        var s_IndexMax = PipelineTree.GetIndexMax(s_Tree.Root);
        if (p_Raster.Materials.Count == 0)
            s_Log.Add("The terrain physics material map has not been generated. Terrain will otherwise be dressed with default material.");
        else if (s_IndexMax >= p_Raster.Materials.Count)
            throw new InvalidDataException($"The terrain physics material map needs to be generated. The map contains indices up to {s_IndexMax}, but the highest available value is {p_Raster.Materials.Count - 1}");
        // the runtime asserts at most 16 materials when it loads the tree
        if (p_Raster.Materials.Count > MaxMaterials)
            throw new InvalidDataException($"Terrain material count is too high ({p_Raster.Materials.Count}). The maximum limit is {MaxMaterials}.");

        var (s_NodeCount, s_Persistent, s_LevelMax) = PipelineTree.GetNodeCount(s_Tree.Root);
        var s_Root = WriteNodesRecursive(s_Tree.Root);

        var s_Pairs = p_Raster.Materials.Select(p_M => p_M.IsEmpty ? 0u : p_Resolve(p_M)).ToList();
        var s_Background = p_BackgroundMaterial is { IsEmpty: false } ? p_Resolve(p_BackgroundMaterial) : p_DefaultMaterial;

        s_Log.Add($"Built material tree. Nodes: {s_NodeCount}, persistent nodes with data: {s_Persistent}, level max {s_LevelMax}");
        var r = s_Tree.Root.NonOverlappingWorldCoverage;
        return new TerrainMaterialTreeBuildResult
        {
            NodeSamplesPerSide = s_Target,
            BlurrinessFactorExponent = p_Settings.Blurriness,
            TreeCoverage = [r.MinX, r.MinY, r.MaxX, r.MaxY],
            NodeCount = s_NodeCount,
            PersistentNodeCount = s_Persistent,
            LevelMax = s_LevelMax,
            MaterialPairIndices = s_Pairs,
            BackgroundMaterialIndex = s_Background,
            Root = s_Root,
            IndexMax = s_IndexMax,
            Log = s_Log,
        };
    }

    /// <summary><see cref="Build"/> then <see cref="TerrainMaterialTreeBuildResult.WriteTo"/> on <paramref name="p_Target"/>.</summary>
    public static TerrainMaterialTreeBuildResult BuildInto(MatTree p_Target, PhysicsMaterialsSourceRaster p_Raster, MaterialResolver p_Resolve,
        TerrainMaterialRef? p_BackgroundMaterial, uint p_DefaultMaterial, TerrainMaterialTreeSettings? p_Settings = null)
    {
        var s_Result = Build(p_Raster, p_Resolve, p_BackgroundMaterial, p_DefaultMaterial, p_Settings);
        s_Result.WriteTo(p_Target);
        return s_Result;
    }

    private static MatTree.MaterialTreeEntry WriteNodesRecursive(PipelineNode p_Node)
    {
        var s_HasData = p_Node.Data != null;
        // The material tree is a bit special in that a node w/o data can still have children with data.
        var s_Persistent = p_Node.Usage == NodeUsage.Persistent;
        if (s_HasData && !s_Persistent)
            throw new InvalidOperationException("a material tree node with data must be persistent");

        var s_Entry = new MatTree.MaterialTreeEntry { HasData = s_HasData, HasPersistent = s_Persistent };
        if (s_HasData)
        {
            var (s_Rle, s_LineSizes) = WriteNodeData(p_Node.Data!, (int)p_Node.SamplesPerSide);
            var r = p_Node.NonOverlappingWorldCoverage;
            s_Entry.Node = new TerrainMaterialNode
            {
                Level = p_Node.Level,
                IndexX = p_Node.IndexX,
                IndexY = p_Node.IndexY,
                MinX = r.MinX, MinY = r.MinY, MaxX = r.MaxX, MaxY = r.MaxY,
                RleData = s_Rle,
                LineSizes = s_LineSizes,
            };
        }

        if (p_Node.Children[0] != null)
            s_Entry.Children = p_Node.Children.Select(p_C => WriteNodesRecursive(p_C!)).ToList();
        return s_Entry;
    }

    /// <summary>A node's data as the engine writes it: 4-bit indices, RLE-compressed per line.</summary>
    public static (byte[] Rle, ushort[] LineSizes) WriteNodeData(byte[] p_Samples, int p_SamplesPerSide)
    {
        var s_Pairs = ConvertTo4Bit(p_Samples, p_SamplesPerSide, p_SamplesPerSide, p_SamplesPerSide, 0);
        var s_Lines = RleCompress(s_Pairs, p_SamplesPerSide / 2, p_SamplesPerSide);
        var s_Rle = s_Lines.SelectMany(p_L => p_L).ToArray();
        return (s_Rle, s_Lines.Select(p_L => (ushort)p_L.Length).ToArray());
    }

    /// <summary>Packs to 4 bits: sample pairs, the even sample in the low nibble.</summary>
    public static byte[] ConvertTo4Bit(byte[] p_Data, int p_DataWidth, int p_TargetWidth, int p_Height, int p_Shifts)
    {
        if ((p_TargetWidth & 1) != 0) throw new ArgumentException("Assumes an even width");
        var s_Out = new byte[p_TargetWidth / 2 * p_Height];
        var s_Offset = 0;
        var s_Clamp = p_DataWidth - 1;
        for (var y = 0; y < p_Height; ++y)
            for (var x = 0; x < p_TargetWidth - 1; x += 2, ++s_Offset)
            {
                var s_P0 = (uint)p_Data[y * p_DataWidth + System.Math.Min(x, s_Clamp)] >> p_Shifts;
                var s_P1 = (uint)p_Data[y * p_DataWidth + System.Math.Min(x + 1, s_Clamp)] >> p_Shifts;
                s_Out[s_Offset] = (byte)(s_P0 | (s_P1 << 4));
            }
        return s_Out;
    }

    /// <summary>
    /// The engine's RLE, one line per row: values are written as they come; two equal values in a row
    /// are followed by how many more samples (beyond the first) the run reaches.
    /// </summary>
    public static List<byte[]> RleCompress(byte[] p_Data, int p_Width, int p_Height)
    {
        if (p_Width > 256) throw new ArgumentException($"Width: {p_Width}");
        const uint c_None = ~0u;
        var s_Lines = new List<byte[]>(p_Height);
        for (var y = 0; y < p_Height; ++y)
        {
            var s_Line = new List<byte>(p_Width * 2);
            uint s_P0 = c_None, s_P1 = c_None;
            byte s_Count = 0;
            for (var x = 0; x < p_Width; ++x)
            {
                uint s_V = p_Data[y * p_Width + x];
                if (s_P0 == c_None)
                    s_P0 = s_V;
                else if (s_P1 == c_None)
                    s_P1 = s_V;
                else if (s_P0 == s_P1)
                {
                    if (s_Count == 0)
                    {
                        s_Line.Add((byte)s_P0);
                        s_Line.Add((byte)s_P1);
                        s_Count++;
                    }

                    if (s_P1 == s_V)
                        s_Count++;
                    else
                    {
                        s_Line.Add(s_Count);
                        s_P0 = s_V;
                        s_P1 = c_None;
                        s_Count = 0;
                    }
                }
                else
                {
                    s_Line.Add((byte)s_P0);
                    s_P0 = s_P1;
                    s_P1 = s_V;
                }
            }

            // final entry on line
            if (s_Count == 0)
            {
                s_Line.Add((byte)s_P0);
                if (s_P1 != c_None)
                    s_Line.Add((byte)s_P1);
                if (s_P0 == s_P1)
                    s_Line.Add(1);   // special case for two equal values last on line
            }
            else
            {
                s_Line.Add(s_Count);
            }

            s_Lines.Add(s_Line.ToArray());
        }
        return s_Lines;
    }

    /// <summary>The node's sample pair plus the runtime's nibble select: the 4-bit slot at (x, y).</summary>
    public static int GetMaterialSlot(TerrainMaterialNode p_Node, int p_X, int p_Y)
    {
        var s_LineOffset = 0;
        for (var i = 0; i < p_Y; ++i)
            s_LineOffset += p_Node.LineSizes[i];
        var s_Rle = p_Node.RleData;
        var s_Pos = s_LineOffset;
        var s_PairX = p_X / 2;
        int s_Pair;
        if (s_PairX == 0)
            s_Pair = s_Rle[s_Pos];
        else
        {
            var s_Offset = 0;
            int s_Last = s_Rle[s_Pos++];
            while (true)
            {
                int s_Curr = s_Rle[s_Pos++];
                if (s_Curr == s_Last)
                    s_Offset = System.Math.Min(s_Offset + s_Rle[s_Pos++], s_PairX);
                else
                {
                    s_Last = s_Curr;
                    s_Offset++;
                }
                if (s_Offset == s_PairX)
                {
                    s_Pair = s_Curr;
                    break;
                }
            }
        }
        return (s_Pair >> ((p_X & 1) << 2)) & 0xF;
    }

    /// <summary>
    /// The material lookup on a tree as the runtime loads it (its node grid: the finest node with data
    /// covering the position; none = the background material).
    /// </summary>
    public static uint GetMaterial(MatTree p_Tree, float p_X, float p_Z)
    {
        var s_CellsPerSide = 1u << (int)p_Tree.LevelMax;
        var s_VirtualSamplesPerSide = s_CellsPerSide * p_Tree.NodeSamplesPerSide;
        var s_SamplesPerMeter = s_VirtualSamplesPerSide / (p_Tree.TreeCoverage.max.x - p_Tree.TreeCoverage.min.x);
        var s_X = System.Math.Min((uint)((p_X - p_Tree.TreeCoverage.min.x) * s_SamplesPerMeter), s_VirtualSamplesPerSide - 1);
        var s_Y = System.Math.Min((uint)((p_Z - p_Tree.TreeCoverage.min.y) * s_SamplesPerMeter), s_VirtualSamplesPerSide - 1);
        var s_Log2 = 0;
        while ((1u << s_Log2) < p_Tree.NodeSamplesPerSide) ++s_Log2;
        var (s_GridX, s_GridY) = (s_X >> s_Log2, s_Y >> s_Log2);

        // parents first, children overwrite (as the runtime builds its node grid)
        TerrainMaterialNode? s_Found = null;
        void Find(MatTree.MaterialTreeEntry p_Entry, uint p_Level, uint p_IndexX, uint p_IndexY)
        {
            var s_Side = 1u << (int)(p_Tree.LevelMax - p_Level);
            if (s_GridX < p_IndexX * s_Side || s_GridX >= (p_IndexX + 1) * s_Side || s_GridY < p_IndexY * s_Side || s_GridY >= (p_IndexY + 1) * s_Side)
                return;
            if (p_Entry.HasData && p_Entry.Node != null)
                s_Found = p_Entry.Node;
            if (p_Entry.Children != null)
                for (var i = 0; i < 4; ++i)
                    Find(p_Entry.Children[i], p_Level + 1, p_IndexX * 2 + QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i], p_IndexY * 2 + QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]);
        }
        if (p_Tree.Root != null)
            Find(p_Tree.Root, 0, 0, 0);
        if (s_Found == null)
            return p_Tree.BackgroundMaterialIndex;

        var s_MinX = (uint)((s_Found.MinX - p_Tree.TreeCoverage.min.x) * s_SamplesPerMeter);
        var s_MinY = (uint)((s_Found.MinY - p_Tree.TreeCoverage.min.y) * s_SamplesPerMeter);
        var s_Shift = (int)p_Tree.LevelMax - s_Found.Level;
        var s_Slot = GetMaterialSlot(s_Found, (int)((s_X - s_MinX) >> s_Shift), (int)((s_Y - s_MinY) >> s_Shift));
        return p_Tree.MaterialPairIndices[s_Slot];
    }

    private static bool IsPowerOf2(uint p_V) => p_V != 0 && (p_V & (p_V - 1)) == 0;

    // ---- the pipeline tree (a material raster quadtree, u8 samples) ----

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

        // Overlap is taken as inclusive (touching boxes overlap), InnerOverlap as strict, as in the mask tree port; the
        // engine's Engine.Math definitions are not in the source tree. With inclusive overlap a non-disabled leaf without a
        // tile that touches a painted tile gets an all-zero raster (slot 0) instead of staying empty (background).
        public static bool Overlap(Box p_A, Box p_B) =>
            p_A.MinX <= p_B.MaxX && p_B.MinX <= p_A.MaxX && p_A.MinY <= p_B.MaxY && p_B.MinY <= p_A.MaxY;

        public static bool InnerOverlap(Box p_A, Box p_B) =>
            p_A.MinX < p_B.MaxX && p_B.MinX < p_A.MaxX && p_A.MinY < p_B.MaxY && p_B.MinY < p_A.MaxY;

        public readonly bool Covers(Box p_Other) =>
            MinX <= p_Other.MinX && MinY <= p_Other.MinY && p_Other.MaxX <= MaxX && p_Other.MaxY <= MaxY;
    }

    // A geo-referenced raster of u8
    private sealed class SourceRaster
    {
        public uint SamplesPerSide;
        public float SamplesPerMeter;
        public Box Coverage;
        public byte[] Data = [];
    }

    private sealed class PipelineNode
    {
        public byte Level;
        public ushort IndexX, IndexY;
        public Box NonOverlappingWorldCoverage;
        public NodeUsage Usage = NodeUsage.Default;
        public readonly PipelineNode?[] Children = new PipelineNode?[4];

        // raster
        public uint SamplesPerSide;
        public float SamplesPerMeter;
        public Box Coverage;
        public byte[]? Data;

        public bool HasChildren => Children[0] != null;
    }

    private sealed class PipelineTree
    {
        public PipelineNode Root = new();
        private uint m_TargetNodeSamplesPerSide;
        private uint m_SourceNodeBorderWidth;
        private uint m_SourceSamplesPerSidePot;
        private uint m_TargetSamplesPerSidePot;

        // Builds the tree from the raster (target samples per node side, target border 0, low LOD levels to skip,
        // InlineAll, first level not forced persistent, no default tiles, finalized)
        public void Initialize(PhysicsMaterialsSourceRaster p_Asset, uint p_TargetNodeSamplesPerSide, uint p_LowLodLevelSkipCount, List<string> p_Log)
        {
            m_TargetNodeSamplesPerSide = p_TargetNodeSamplesPerSide;
            m_SourceNodeBorderWidth = (p_Asset.DataSamplesPerNodeSide - p_Asset.TileSamplesPerNodeSide) / 2;
            m_SourceSamplesPerSidePot = p_Asset.DataSamplesPerNodeSide - 2 * m_SourceNodeBorderWidth;
            m_TargetSamplesPerSidePot = m_TargetNodeSamplesPerSide;   // no target border, SampleCenter_Center

            var c = p_Asset.Root.WorldCoverage;
            var s_RootCoverage = new Box(c[0], c[1], c[2], c[3]);
            Root = new PipelineNode
            {
                NonOverlappingWorldCoverage = s_RootCoverage,
                Usage = NodeUsage.Default,
                SamplesPerSide = m_TargetNodeSamplesPerSide,
                SamplesPerMeter = m_TargetSamplesPerSidePot / s_RootCoverage.SizeX,
                Coverage = s_RootCoverage,   // a border of 0
            };

            ShapePipelineTree(p_Asset.Root);
            if (Root.Usage == NodeUsage.Disabled)
                p_Log.Add("All tiles in Physics raster are disabled. This leads to a performance penalty in runtime even though the feature has no data.");

            // Copy raster data from source tree into target tree, inverse breadth first (bottom up)
            var s_Sources = new List<PhysicsMaterialsSourceNode> { p_Asset.Root };
            for (var q = 0; q < s_Sources.Count; ++q)
                if (s_Sources[q].Children is { Length: > 0 } s_Children)
                {
                    if (s_Children.Length != 4)
                        throw new ArgumentException("a raster quadtree node has four children or none");
                    s_Sources.AddRange(s_Children);
                }
            for (var q = s_Sources.Count - 1; q >= 0; --q)
                GenerateLeafNodeData(s_Sources[q], p_Asset, p_Log);

            // finalize: fill inner nodes bottom up, then drop the low levels
            var s_Targets = new List<PipelineNode> { Root };
            for (var q = 0; q < s_Targets.Count; ++q)
                if (s_Targets[q].HasChildren)
                    s_Targets.AddRange(s_Targets[q].Children.Select(p_C => p_C!));
            for (var q = s_Targets.Count - 1; q >= 0; --q)
                GenerateInnerNodeData(s_Targets[q]);

            if (p_LowLodLevelSkipCount > 0)
                SkipFirstLevelsData(Root, p_LowLodLevelSkipCount);
        }

        private void ShapePipelineTree(PhysicsMaterialsSourceNode p_Source)
        {
            if (p_Source.Children is { Length: > 0 })
            {
                foreach (var s_Child in p_Source.Children)
                    ShapePipelineTree(s_Child);
                return;
            }

            var c = p_Source.WorldCoverage;
            var s_Coverage = new Box(c[0], c[1], c[2], c[3]);
            var s_SourceSamplesPerMeter = m_SourceSamplesPerSidePot / s_Coverage.SizeX;
            // RasterTreeBuildMode_InlineAll
            var s_DesiredUsage = p_Source.Usage != NodeUsage.Disabled ? NodeUsage.Persistent : NodeUsage.Disabled;
            ShapePipelineTreeToCoverage(Root, s_Coverage, s_SourceSamplesPerMeter, s_DesiredUsage);
        }

        private void ShapePipelineTreeToCoverage(PipelineNode p_Target, Box p_SourceCoverage, float p_SourceSamplesPerMeter, NodeUsage p_DesiredUsage)
        {
            if (!Box.InnerOverlap(p_SourceCoverage, p_Target.NonOverlappingWorldCoverage))
                return;

            if (p_DesiredUsage is NodeUsage.Persistent or NodeUsage.PersistentDedicatedServer)
                p_Target.Usage = p_DesiredUsage;
            else if (p_SourceCoverage.Covers(p_Target.NonOverlappingWorldCoverage) && p_DesiredUsage == NodeUsage.Disabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                return;
            }

            if (p_Target.SamplesPerMeter < p_SourceSamplesPerMeter && !p_Target.HasChildren)
                Refine(p_Target);

            if (!p_Target.HasChildren)
                return;

            var s_AllChildrenDisabled = true;
            foreach (var s_Child in p_Target.Children)
            {
                ShapePipelineTreeToCoverage(s_Child!, p_SourceCoverage, p_SourceSamplesPerMeter, p_DesiredUsage);
                if (s_Child!.Usage != NodeUsage.Disabled)
                    s_AllChildrenDisabled = false;
            }

            // If all children are disabled, we disable the parent as well (unrefine)
            if (s_AllChildrenDisabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                Array.Clear(p_Target.Children);
            }
        }

        // Splits a node into four children (no target border)
        private void Refine(PipelineNode p_Target)
        {
            var s_Half = p_Target.NonOverlappingWorldCoverage.SizeX * 0.5f;
            for (var i = 0; i < 4; ++i)
            {
                var s_MinX = p_Target.NonOverlappingWorldCoverage.MinX + s_Half * QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i];
                var s_MinY = p_Target.NonOverlappingWorldCoverage.MinY + s_Half * QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i];
                var s_Coverage = new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half);
                p_Target.Children[i] = new PipelineNode
                {
                    Level = (byte)(p_Target.Level + 1),
                    IndexX = (ushort)(p_Target.IndexX * 2 + QuadtreeNodeId.m_QuadtreeNodeChildOffsetX[i]),
                    IndexY = (ushort)(p_Target.IndexY * 2 + QuadtreeNodeId.m_QuadtreeNodeChildOffsetY[i]),
                    NonOverlappingWorldCoverage = s_Coverage,
                    Usage = NodeUsage.Default,
                    SamplesPerSide = m_TargetNodeSamplesPerSide,
                    SamplesPerMeter = p_Target.SamplesPerMeter * 2.0f,
                    Coverage = s_Coverage,
                };
            }
        }

        // Leaf node data: reads each leaf's physics material tile and resamples it into the tree
        private void GenerateLeafNodeData(PhysicsMaterialsSourceNode p_Source, PhysicsMaterialsSourceRaster p_Asset, List<string> p_Log)
        {
            var s_IsLeaf = p_Source.Children is not { Length: > 0 };
            if (p_Source.HasRasterFile && !s_IsLeaf)
            {
                p_Log.Add($"Ignoring raster data file \"{p_Source.RasterFile}\" since it is not on leaf level in the source tree.");
                return;
            }
            // Nodes without raster files are ignored (no default tiles are created)
            if (!p_Source.HasRasterFile)
                return;

            var s_N = p_Asset.DataSamplesPerNodeSide;
            var s_Data = new byte[s_N * s_N];   // the default value: 0
            if (p_Source.Samples != null)
            {
                if (p_Source.Samples.Length != s_Data.Length)
                    throw new ArgumentException($"Terrain material raster tile \"{p_Source.RasterFile}\" has {p_Source.Samples.Length} samples; expected {s_Data.Length}");
                // copy the low byte into the raster (the "user channel" high byte is not used)
                for (var i = 0; i < s_Data.Length; ++i)
                    s_Data[i] = (byte)p_Source.Samples[i];
            }

            var c = p_Source.WorldCoverage;
            var s_Raster = new SourceRaster { SamplesPerSide = s_N, Coverage = new Box(c[0], c[1], c[2], c[3]), Data = s_Data };
            s_Raster.SamplesPerMeter = m_SourceSamplesPerSidePot / s_Raster.Coverage.SizeX;
            s_Raster.Coverage.ExpandBorder(m_SourceNodeBorderWidth / s_Raster.SamplesPerMeter);
            ResampleRasterIntoTree(Root, s_Raster);
        }

        // Resamples a source raster into every overlapping target node, recursively
        private static void ResampleRasterIntoTree(PipelineNode p_Target, SourceRaster p_Source)
        {
            if (!Box.Overlap(p_Source.Coverage, p_Target.Coverage))
                return;

            if (p_Target.Usage != NodeUsage.Disabled && (p_Target.SamplesPerMeter >= p_Source.SamplesPerMeter || !p_Target.HasChildren))
            {
                p_Target.Data ??= new byte[p_Target.SamplesPerSide * p_Target.SamplesPerSide];
                Resample(p_Target, p_Source.Data, p_Source.SamplesPerSide, p_Source.SamplesPerMeter, p_Source.Coverage);
            }

            if (p_Target.HasChildren)
                foreach (var s_Child in p_Target.Children)
                    ResampleRasterIntoTree(s_Child!, p_Source);
        }

        private void GenerateInnerNodeData(PipelineNode p_Node)
        {
            if (p_Node.Usage == NodeUsage.Disabled)
                return;

            var s_Overlapping = new List<PipelineNode>();
            GetOverlappingRastersAtLevel(s_Overlapping, p_Node.Level + 1, p_Node.Coverage, Root);
            if (s_Overlapping.Count == 0)
                return;

            p_Node.Data ??= new byte[p_Node.SamplesPerSide * p_Node.SamplesPerSide];
            foreach (var s_Raster in s_Overlapping)
                Resample(p_Node, s_Raster.Data!, s_Raster.SamplesPerSide, s_Raster.SamplesPerMeter, s_Raster.Coverage);
        }

        private static void GetOverlappingRastersAtLevel(List<PipelineNode> p_Out, int p_Level, Box p_Coverage, PipelineNode p_Node)
        {
            if (!Box.Overlap(p_Coverage, p_Node.Coverage))
                return;

            if (p_Node.Level == p_Level)
            {
                if (p_Node.Data != null)
                    p_Out.Add(p_Node);
                return;
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    GetOverlappingRastersAtLevel(p_Out, p_Level, p_Coverage, s_Child!);
        }

        private static void SkipFirstLevelsData(PipelineNode p_Node, uint p_FirstLevelWithData)
        {
            if (p_Node.Level >= p_FirstLevelWithData)
                return;

            if (p_Node.Data != null && p_Node.HasChildren && p_Node.Children.Any(p_C => p_C!.Data != null))
            {
                p_Node.Data = null;
                p_Node.Usage = NodeUsage.Skipped;
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    SkipFirstLevelsData(s_Child!, p_FirstLevelWithData);
        }

        public static void NukeDisabled(PipelineNode p_Node)
        {
            if (p_Node.Usage == NodeUsage.Disabled && p_Node.Data != null)
            {
                Array.Clear(p_Node.Data);
                p_Node.Usage = NodeUsage.Persistent;
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    NukeDisabled(s_Child!);
        }

        public static uint GetIndexMax(PipelineNode p_Node)
        {
            uint s_Max = 0;
            if (p_Node.Data != null)
                foreach (var s_V in p_Node.Data)
                    s_Max = System.Math.Max(s_Max, s_V);
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    s_Max = System.Math.Max(s_Max, GetIndexMax(s_Child!));
            return s_Max;
        }

        // (all nodes, persistent nodes with data, deepest level)
        public static (uint Nodes, uint Persistent, uint LevelMax) GetNodeCount(PipelineNode p_Node)
        {
            uint s_Nodes = 1, s_Persistent = 0, s_LevelMax = p_Node.Level;
            if (p_Node.Data != null && p_Node.Usage == NodeUsage.Persistent)
                s_Persistent = 1;
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                {
                    var (n, p, l) = GetNodeCount(s_Child!);
                    s_Nodes += n; s_Persistent += p; s_LevelMax = System.Math.Max(s_LevelMax, l);
                }
            return (s_Nodes, s_Persistent, s_LevelMax);
        }

        // Resamples a u8 raster with one channel, point filtering for both shrinking and magnifying
        private static void Resample(PipelineNode p_Target, byte[] p_Source, uint p_SourceSamplesPerSide, float p_SourceSamplesPerMeter, Box p_SourceCoverage)
        {
            var s_Target = p_Target.Data!;
            var s_TargetN = (int)p_Target.SamplesPerSide;
            var s_SourceN = (int)p_SourceSamplesPerSide;
            if (p_SourceSamplesPerMeter > p_Target.SamplesPerMeter)
            {
                var s_Ratio = (int)(p_SourceSamplesPerMeter / p_Target.SamplesPerMeter);
                var s_OffsetX = (int)((p_Target.Coverage.MinX - p_SourceCoverage.MinX) * p_SourceSamplesPerMeter);
                var s_OffsetY = (int)((p_Target.Coverage.MinY - p_SourceCoverage.MinY) * p_SourceSamplesPerMeter);
                for (var itY = 0; itY < s_TargetN; ++itY)
                {
                    var s_SourceY = itY * s_Ratio + s_OffsetY;
                    if (s_SourceY < 0 || s_SourceY >= s_SourceN)
                        continue;
                    for (var itX = 0; itX < s_TargetN; ++itX)
                    {
                        var s_SourceX = itX * s_Ratio + s_OffsetX;
                        if (s_SourceX >= 0 && s_SourceX < s_SourceN)
                            s_Target[itX + itY * s_TargetN] = p_Source[s_SourceX + s_SourceY * s_SourceN];
                    }
                }
            }
            else if (p_Target.SamplesPerMeter > p_SourceSamplesPerMeter)
            {
                var s_TargetToSource = (int)(p_Target.SamplesPerMeter / p_SourceSamplesPerMeter);
                var s_SourceToTarget = 1 / (float)s_TargetToSource;
                // point magnification: no half-texel shift (that is the bilinear filter's)
                var s_OffsetX = (int)((p_Target.Coverage.MinX - p_SourceCoverage.MinX) * p_Target.SamplesPerMeter);
                var s_OffsetY = (int)((p_Target.Coverage.MinY - p_SourceCoverage.MinY) * p_Target.SamplesPerMeter);
                for (var itY = 0; itY < s_TargetN; ++itY)
                {
                    var s_SourceY = (int)MathF.Floor((itY + s_OffsetY) * s_SourceToTarget);
                    if (s_SourceY < 0 || s_SourceY >= s_SourceN)
                        continue;
                    for (var itX = 0; itX < s_TargetN; ++itX)
                    {
                        var s_SourceX = (int)MathF.Floor((itX + s_OffsetX) * s_SourceToTarget);
                        if (s_SourceX >= 0 && s_SourceX < s_SourceN)
                            s_Target[itX + itY * s_TargetN] = p_Source[s_SourceX + s_SourceY * s_SourceN];
                    }
                }
            }
            else
            {
                var s_OffsetX = (int)((p_Target.Coverage.MinX - p_SourceCoverage.MinX) * p_Target.SamplesPerMeter);
                var s_OffsetY = (int)((p_Target.Coverage.MinY - p_SourceCoverage.MinY) * p_Target.SamplesPerMeter);
                for (var itY = 0; itY < s_TargetN; ++itY)
                {
                    var s_SourceY = itY + s_OffsetY;
                    if (s_SourceY < 0 || s_SourceY >= s_SourceN)
                        continue;
                    for (var itX = 0; itX < s_TargetN; ++itX)
                    {
                        var s_SourceX = itX + s_OffsetX;
                        if (s_SourceX >= 0 && s_SourceX < s_SourceN)
                            s_Target[itX + itY * s_TargetN] = p_Source[s_SourceX + s_SourceY * s_SourceN];
                    }
                }
            }
        }
    }
}
