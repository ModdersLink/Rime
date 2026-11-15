using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using MaskTree = RimeLib.Terrain.Frostbite2013_2.Frostbite.TerrainMaskTree;
using BaseMaskTree = RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask.TerrainMaskTree;

namespace RimeLib.Terrain.Frostbite2013_2;

// A port of the engine's terrain mask tree pipeline: how the engine turns the
// TerrainData's layers into a TerrainMaskTreeAsset (which layers are gathered and which
// are skipped), how each layer's mask raster becomes a layer mask tree
// (raster tree setup, high resolution coverage nodes, single layer optimization,
// refinement and resampling), how those trees are merged into the
// mask tree (mask optimization, skipping the first levels' data, building the merged tree,
// coverage grid stacks, persistent subtile counts), the layer combinations
// and what the engine writes for the asset (the node hierarchy
// and each node's data).

/// <summary>A terrain layer as the mask pipeline reads it (TerrainLayerData / SingleTerrainLayerData; defaults are the game's).</summary>
public sealed class TerrainMaskLayer
{
    public string Name { get; set; } = "";

    /// <summary>TerrainLayerData.Enable, for the platform being built.</summary>
    public bool Enable { get; set; } = true;

    public bool OpaqueMaskEnable { get; set; } = true;
    public bool ShaderSplattingEnable { get; set; } = true;

    /// <summary>SingleTerrainLayerData.CanMaskPreviousMeshScattering: with no splatting and no scattering, a layer is skipped.</summary>
    public bool CanMaskPreviousMeshScattering { get; set; } = true;

    /// <summary>The number of (enabled) SingleTerrainLayerData.MeshScatteringTypes.</summary>
    public int MeshScatteringTypeCount { get; set; }

    /// <summary>
    /// TerrainLayerData.BaseMaterialEnable. Kept for completeness: the mask pipeline never reads it (it is a physics
    /// material setting); what makes a layer "the base" for the mask tree is <see cref="LayerType"/> IgnoreMask, which
    /// the engine requires of the lowest enabled layer.
    /// </summary>
    public bool BaseMaterialEnable { get; set; }

    /// <summary>TerrainLayerData.LayerType, IgnoreMask by default.</summary>
    public TerrainMaskTreeBuilder.LayerType LayerType { get; set; } = TerrainMaskTreeBuilder.LayerType.IgnoreMask;

    /// <summary>The layer's mask raster; null when the layer has none.</summary>
    public TerrainMaskSourceRaster? MaskRaster { get; set; }

    /// <summary>TerrainLayerProceduralMask flags. Altitude and slope masks need the heightfield and are not ported.</summary>
    public bool ProceduralAltitudeMinEnable { get; set; }
    public bool ProceduralAltitudeMaxEnable { get; set; }
    public bool ProceduralSlopeEnable { get; set; }

    /// <summary>The procedural mask's dynamic flag, already and-ed with the terrain's dynamic mask setting.</summary>
    public bool ProceduralDynamicMaskEnable { get; set; }

    /// <summary>Not ported (the signed distance field conversion); must stay false.</summary>
    public bool ConvertMaskToSdfEnable { get; set; }

    /// <summary>Not ported; must stay 0.</summary>
    public int MaskSkipMipCount { get; set; }
}

/// <summary>A layer's mask raster (ByteRasterData, a RasterQuadtreeData). Sample centre is assumed SampleCenter_Center, as the engine asserts.</summary>
public sealed class TerrainMaskSourceRaster
{
    /// <summary>The root node's world coverage (x, z).</summary>
    public float WorldCoverageMinX { get; set; }
    public float WorldCoverageMinZ { get; set; }
    public float WorldCoverageMaxX { get; set; }
    public float WorldCoverageMaxZ { get; set; }

    /// <summary>Samples per side of each raster file, borders included.</summary>
    public uint DataSamplesPerNodeSide { get; set; }

    /// <summary>Samples per side without borders.</summary>
    public uint TileSamplesPerNodeSide { get; set; }

    public TerrainMaskSourceNode Root { get; set; } = new();

    /// <summary>
    /// Reads an editor layer mask raster (a .dbx with a ByteRasterData primary instance, the layer's
    /// mask raster) and the grayscale PNG files of its leaf nodes beside it (one 8-bit grayscale PNG per tile,
    /// DataSamplesPerNodeSide² samples, top row = the node's min z). A leaf whose file is named but missing reads as zeros
    /// (the engine's default mask value); a leaf with no file has no samples.
    /// </summary>
    public static TerrainMaskSourceRaster LoadDbx(string p_DbxPath)
    {
        var s_Doc = System.Xml.Linq.XDocument.Load(p_DbxPath);
        var s_Partition = s_Doc.Root ?? throw new InvalidDataException("empty dbx");
        var s_Instances = s_Partition.Elements("instance").ToDictionary(p_E => (string)p_E.Attribute("guid")!, StringComparer.OrdinalIgnoreCase);
        var s_PrimaryGuid = (string?)s_Partition.Attribute("primaryInstance") ?? throw new InvalidDataException("dbx has no primary instance");
        var s_Primary = s_Instances[s_PrimaryGuid];
        var s_Type = (string?)s_Primary.Attribute("type") ?? "";
        if (!s_Type.EndsWith("ByteRasterData", StringComparison.Ordinal))
            throw new InvalidDataException($"primary instance is {s_Type}, not a ByteRasterData");
        static string? Field(System.Xml.Linq.XElement p_E, string p_Name) =>
            p_E.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == p_Name)?.Value;

        var s_Raster = new TerrainMaskSourceRaster
        {
            DataSamplesPerNodeSide = uint.Parse(Field(s_Primary, "DataSamplesPerNodeSide") ?? "0", System.Globalization.CultureInfo.InvariantCulture),
            TileSamplesPerNodeSide = uint.Parse(Field(s_Primary, "TileSamplesPerNodeSide") ?? "0", System.Globalization.CultureInfo.InvariantCulture),
        };
        var s_Directory = Path.GetDirectoryName(Path.GetFullPath(p_DbxPath))!;
        var s_RootGuid = s_Primary.Elements("field").FirstOrDefault(p_F => (string?)p_F.Attribute("name") == "RootNode")?.Attribute("ref")?.Value
            ?? throw new InvalidDataException("raster has no RootNode");

        float[] Coverage(System.Xml.Linq.XElement p_Node)
        {
            var s_Cov = p_Node.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == "WorldCoverage");
            float C(string p_Corner, string p_Axis)
            {
                var s_Corner = s_Cov?.Elements("complex").FirstOrDefault(p_C => (string?)p_C.Attribute("name") == p_Corner);
                return s_Corner != null && Field(s_Corner, p_Axis) is { } s_V ? float.Parse(s_V, System.Globalization.CultureInfo.InvariantCulture) : 0;
            }
            return [C("Min", "x"), C("Min", "y"), C("Max", "x"), C("Max", "y")];
        }
        TerrainMaskSourceNode Load(string p_Guid)
        {
            var s_Instance = s_Instances[p_Guid];
            var s_Node = new TerrainMaskSourceNode();
            if (Field(s_Instance, "NodeUsage") is { } s_Usage)
                s_Node.Usage = Enum.Parse<TerrainMaskTreeBuilder.NodeUsage>(s_Usage.Replace("RasterNodeUsage_", ""));
            var s_Children = s_Instance.Elements("array").FirstOrDefault(p_A => (string?)p_A.Attribute("name") == "Children")?.Elements("item").ToList();
            if (s_Children is { Count: > 0 })
            {
                if (s_Children.Count != 4) throw new InvalidDataException($"raster node {p_Guid} has {s_Children.Count} children");
                s_Node.Children = s_Children.Select(p_I => Load((string)p_I.Attribute("ref")!)).ToArray();
            }
            else if (Field(s_Instance, "RasterFile") is { Length: > 0 } s_File)
            {
                var s_Path = Path.Combine(s_Directory, s_File);
                var s_N = (int)s_Raster.DataSamplesPerNodeSide;
                if (!File.Exists(s_Path)) s_Node.Samples = new byte[s_N * s_N];
                else
                {
                    var s_Rgba = Png.Read(File.ReadAllBytes(s_Path), out var s_W, out var s_H);
                    if (s_W != s_N || s_H != s_N)
                        throw new InvalidDataException($"Texture \"{s_Path}\" does not have the expected resolution. Is ({s_W}x{s_H}), expected ({s_N}x{s_N}).");
                    s_Node.Samples = new byte[s_N * s_N];
                    for (var i = 0; i < s_Node.Samples.Length; ++i) s_Node.Samples[i] = s_Rgba[i * 4];
                }
            }
            return s_Node;
        }
        var s_RootCov = Coverage(s_Instances[s_RootGuid]);
        (s_Raster.WorldCoverageMinX, s_Raster.WorldCoverageMinZ, s_Raster.WorldCoverageMaxX, s_Raster.WorldCoverageMaxZ) = (s_RootCov[0], s_RootCov[1], s_RootCov[2], s_RootCov[3]);
        s_Raster.Root = Load(s_RootGuid);
        return s_Raster;
    }
}

/// <summary>A RasterQuadtreeNodeData: children in the engine's order (offsets x 0,1,1,0 / z 0,0,1,1).</summary>
public sealed class TerrainMaskSourceNode
{
    /// <summary>
    /// The raster file's samples (DataSamplesPerNodeSide², rows of x), or null for a node without a raster file. A node
    /// whose file is named but missing is all zeros (the engine fills it with the default mask value).
    /// </summary>
    public byte[]? Samples { get; set; }

    public TerrainMaskTreeBuilder.NodeUsage Usage { get; set; } = TerrainMaskTreeBuilder.NodeUsage.Default;

    /// <summary>Four children or none.</summary>
    public TerrainMaskSourceNode[]? Children { get; set; }
}

/// <summary>The TerrainMaskTreeAsset settings the engine derives from the TerrainData.</summary>
public sealed class TerrainMaskTreeSettings
{
    /// <summary>TargetTileSamplesPerSide (the terrain's mask tile samples per side; BF4 ships 66).</summary>
    public uint TileSamplesPerSide { get; set; } = 66;

    /// <summary>SubtileRelativeLevel: how many levels below a mask node its subtiles are (TilesPerNodeSide = 1 &lt;&lt; it).</summary>
    public uint SubtileRelativeLevel { get; set; } = 1;

    public uint AtlasSampleCountX { get; set; } = 2048;
    public uint AtlasSampleCountY { get; set; } = 2048;

    /// <summary>Blurriness: the terrain's mask blurriness + AdditionalBlurriness (the tree stores it as an exponent).</summary>
    public int Blurriness { get; set; } = 1;

    /// <summary>The heightfield root's world coverage (x, z).</summary>
    public float WorldCoverageMinX { get; set; }
    public float WorldCoverageMinZ { get; set; }
    public float WorldCoverageMaxX { get; set; }
    public float WorldCoverageMaxZ { get; set; }

    /// <summary>HighResolutionCoverageGridStackLevelCount (the terrain's mask coverage level count, 4).</summary>
    public uint HighResolutionCoverageGridStackLevelCount { get; set; } = 4;

    /// <summary>TerrainData.MaskThreshold (0.03).</summary>
    public float MaskThreshold { get; set; } = 0.03f;

    /// <summary>The terrain's mask build mode (InlinePersistentStreamRest by default).</summary>
    public TerrainMaskTreeBuilder.BuildMode BuildMode { get; set; } = TerrainMaskTreeBuilder.BuildMode.InlinePersistentStreamRest;

    /// <summary>False only in realtime edit mode.</summary>
    public bool CullSubtilesEnable { get; set; } = true;

    /// <summary>TerrainData.BakedLevels (0; BF4 has no baked virtual texture).</summary>
    public uint BakedLevels { get; set; }

    /// <summary>
    /// The settings of a shipped tree: its tile and atlas sizes, blurriness and coverage, its subtile relative level
    /// (the u32 the 2013.2 model calls FirstValidLevel, which is the pipeline's SubtileRelativeLevel) and the grid stack
    /// level count from its subtiles' coverage grid size.
    /// </summary>
    public static TerrainMaskTreeSettings FromTemplate(MaskTree p_Template)
    {
        if (p_Template.TilesPerNodeSide != 1u << (int)p_Template.FirstValidLevel)
            throw new ArgumentException($"template tree has {p_Template.TilesPerNodeSide} tiles per node side but subtile relative level {p_Template.FirstValidLevel}");

        var s_Settings = new TerrainMaskTreeSettings
        {
            TileSamplesPerSide = p_Template.TileSamplesPerSide,
            SubtileRelativeLevel = p_Template.FirstValidLevel,
            AtlasSampleCountX = p_Template.ResourceAtlasSampleCountX,
            AtlasSampleCountY = p_Template.ResourceAtlasSampleCountY,
            Blurriness = p_Template.BlurrinessFactorExponent,
            WorldCoverageMinX = p_Template.TreeCoverage[0],
            WorldCoverageMinZ = p_Template.TreeCoverage[1],
            WorldCoverageMaxX = p_Template.TreeCoverage[2],
            WorldCoverageMaxZ = p_Template.TreeCoverage[3],
        };

        var s_GridSize = p_Template.Nodes.SelectMany(p_N => p_N.Subtiles).Select(p_S => p_S.HighResolutionCoverageGridStack.Length).FirstOrDefault(-1);
        if (s_GridSize >= 0)
        {
            uint s_Levels = 0;
            while (TerrainMaskTreeBuilder.CoverageGridStackSize(s_Levels) < s_GridSize)
                ++s_Levels;
            if (TerrainMaskTreeBuilder.CoverageGridStackSize(s_Levels) != s_GridSize)
                throw new ArgumentException($"template coverage grid stack of {s_GridSize} bytes fits no level count");
            s_Settings.HighResolutionCoverageGridStackLevelCount = s_Levels;
        }

        return s_Settings;
    }
}

/// <summary>A layer combination found in the tree: layers, levels it occurs on, whether at a leaf.</summary>
public sealed class TerrainMaskLayerCombination
{
    public uint[] TerrainLayerIndices { get; init; } = [];
    public uint[] Levels { get; init; } = [];
    public bool IsLeaf { get; init; }
}

public sealed class TerrainMaskTreeBuildResult
{
    /// <summary>For each input layer, its index in the mask tree (TerrainLayerIndex), or -1 when the engine drops it.</summary>
    public int[] LayerIndices { get; init; } = [];

    /// <summary>
    /// The mask tree's share of a streamed node's chunk, by node id: for every node that is not persistent and has
    /// subtiles, its subtiles' samples in the node's subtile order, TileSamplesPerSide² bytes for each subtile that is
    /// not full, as the engine writes it. Empty for a node whose subtiles are all full: it adds no
    /// bytes to its chunk. In the chunk it follows the heightfield node data and precedes the colour tile
    /// (the engine assembles the streaming buffer tree type by tree type).
    /// </summary>
    public Dictionary<QuadtreeNodeId, byte[]> StreamedNodeData { get; init; } = new();

    /// <summary>The layer combinations, in the engine's order.</summary>
    public List<TerrainMaskLayerCombination> LayerCombinations { get; init; } = new();

    /// <summary>Subtiles with mask samples (not full), persistent or streamed.</summary>
    public uint NonTrivialSubtileCount { get; set; }

    /// <summary>What the engine logs while building (skipped layers, errors it reports but builds through).</summary>
    public List<string> Log { get; init; } = new();
}

public static class TerrainMaskTreeBuilder
{
    public enum LayerType { IgnoreMask = 0, Masked = 1, BinaryMasked = 2 }

    public enum BuildMode { InlinePersistentStreamRest = 0, InlinePersistentRemoveRest = 1, InlineAll = 2 }

    public enum NodeUsage { Default = 0, Disabled = 1, Persistent = 2, PersistentDedicatedServer = 3, Skipped = 4 }

    private static readonly int[] s_ChildOffsetX = { 0, 1, 1, 0 };
    private static readonly int[] s_ChildOffsetY = { 0, 0, 1, 1 };

    /// <summary>A node's high resolution coverage grid stack size: bytes for (4^n - 1)/3 bits.</summary>
    public static int CoverageGridStackSize(uint p_LevelCount) => (int)(((1u << (int)(2 * p_LevelCount)) - 1) / 3 + 7) / 8;

    /// <summary>
    /// Builds the mask tree the engine pipeline builds for <paramref name="p_Layers"/> (the TerrainData's TerrainLayers, in
    /// order) into <paramref name="p_Target"/>: header, root node, counts, persistent samples. Samples of streamed nodes
    /// come back in <see cref="TerrainMaskTreeBuildResult.StreamedNodeData"/>.
    /// </summary>
    public static TerrainMaskTreeBuildResult Build(MaskTree p_Target, IReadOnlyList<TerrainMaskLayer> p_Layers, TerrainMaskTreeSettings p_Settings)
    {
        if (p_Settings.BuildMode == BuildMode.InlinePersistentRemoveRest)
            throw new NotSupportedException("The \"InlinePersistentRemoveRest\" build mode is not supported for the terrain mask resource");

        var s_Result = new TerrainMaskTreeBuildResult { LayerIndices = new int[p_Layers.Count] };

        // Layer gathering: enabled, not skipped layers become TerrainLayerMaskData
        var s_AssetLayers = new List<AssetLayer>();
        for (var i = 0; i < p_Layers.Count; ++i)
        {
            var s_Layer = p_Layers[i];
            s_Result.LayerIndices[i] = -1;
            if (!s_Layer.Enable)
                continue;

            if (s_AssetLayers.Count == 0 && s_Layer.LayerType != LayerType.IgnoreMask)
                s_Result.Log.Add($"The lowest enabled terrain layer {s_Layer.Name} must have layer type \"IgnoreMask\".");

            var s_Skipped = !s_Layer.ShaderSplattingEnable && !s_Layer.CanMaskPreviousMeshScattering && s_Layer.MeshScatteringTypeCount == 0;
            if (s_Skipped)
            {
                s_Result.Log.Add($"Removed unused terrain layer {s_Layer.Name}");
                continue;
            }

            if (s_Layer.ConvertMaskToSdfEnable || s_Layer.MaskSkipMipCount != 0)
                throw new NotSupportedException($"layer {s_Layer.Name}: signed distance field masks and mask skip mips are not ported");

            // Procedurally masked layers should not consider painted white mask as opaque
            var s_Opaque = s_Layer.OpaqueMaskEnable;
            if (s_Layer.ProceduralAltitudeMaxEnable || s_Layer.ProceduralAltitudeMinEnable || s_Layer.ProceduralSlopeEnable || s_Layer.ProceduralDynamicMaskEnable)
                s_Opaque = false;

            s_Result.LayerIndices[i] = s_AssetLayers.Count;
            s_AssetLayers.Add(new AssetLayer(s_Layer, s_Opaque));
        }

        if (s_AssetLayers.Count == 0)
            s_Result.Log.Add("No terrain layers defined or all terrain layers disabled");
        if (s_AssetLayers.Count > 256)
            throw new NotSupportedException("the 2013.2 mask tree stores a subtile's layer index in a byte");

        var s_Builder = new PipelineMaskTree(p_Settings, s_AssetLayers, s_Result);
        s_Builder.Build();
        s_Builder.WriteTo(p_Target);
        return s_Result;
    }

    private sealed record AssetLayer(TerrainMaskLayer Source, bool OpaqueMaskEnable)
    {
        public LayerType LayerType => Source.LayerType;
        public bool ShaderSplattingEnable => Source.ShaderSplattingEnable;
        public bool AnyProceduralProcessing => Source.ProceduralAltitudeMaxEnable || Source.ProceduralAltitudeMinEnable || Source.ProceduralSlopeEnable;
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

        public bool Covers(Box p_Other) =>
            MinX <= p_Other.MinX && MinY <= p_Other.MinY && p_Other.MaxX <= MaxX && p_Other.MaxY <= MaxY;
    }

    private sealed class Raster
    {
        public uint SamplesPerSide;
        public float SamplesPerMeter;
        public Box Coverage;
        public byte[]? Data;
        public int Offset;
        public Raster? Owner;
        private uint m_Pitch;

        public bool HasData => Data != null;
        public uint Pitch => m_Pitch != 0 ? m_Pitch : SamplesPerSide;

        public byte this[long p_Index]
        {
            get => Data![Offset + p_Index];
            set => Data![Offset + p_Index] = value;
        }

        public void SetData(byte[]? p_Data)
        {
            Data = p_Data;
            Offset = 0;
            Owner = null;
        }

        /// <summary>Points at an owner's samples, as the engine does: a window on them, no copy.</summary>
        public void SetView(Raster p_Owner, int p_OffsetX, int p_OffsetY)
        {
            Data = p_Owner.Data;
            Offset = p_Owner.Offset + p_OffsetX + p_OffsetY * (int)p_Owner.Pitch;
            Owner = p_Owner;
            m_Pitch = p_Owner.Pitch;
        }

        public void DeleteData()
        {
            Data = null;
            Offset = 0;
            Owner = null;
        }

        /// <summary>The samples as stored, SamplesPerSide² bytes.</summary>
        public byte[] Copy()
        {
            var s_Out = new byte[SamplesPerSide * SamplesPerSide];
            for (var y = 0; y < SamplesPerSide; ++y)
                Array.Copy(Data!, Offset + y * Pitch, s_Out, y * SamplesPerSide, SamplesPerSide);
            return s_Out;
        }
    }

    // A node of a single layer's mask tree
    private sealed class LayerNode
    {
        public byte Level;
        public ushort IndexX, IndexY;
        public Box NonOverlappingWorldCoverage;
        public NodeUsage Usage = NodeUsage.Default;
        public readonly LayerNode?[] Children = new LayerNode?[4];
        public readonly Raster Raster = new();

        public bool IsMaskDataFull;
        public byte ProceduralMaskMin, ProceduralMaskMax;
        public byte FinalMaskMin, FinalMaskMax;
        public bool IsHighResolutionCoverageNode;
        public byte MaskMin, MaskMax;
        public byte[] CompressedCoverageGridStack = [];

        public bool HasChildren => Children[0] != null;
        public bool HasData => Raster.HasData;
        public bool IsLeaf => Children[0] == null || Children[0]!.IsHighResolutionCoverageNode;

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

        public void ReleaseChildRefsOnData(Raster p_DataOwner)
        {
            if (HasChildren)
            {
                foreach (var s_Child in Children)
                    s_Child?.ReleaseChildRefsOnData(p_DataOwner);
            }

            if (Raster.Owner != null && Raster.Owner == p_DataOwner)
                Raster.DeleteData();
        }
    }

    // A single layer's mask tree (with the raster tree members it uses)
    private sealed class LayerTree
    {
        public LayerNode Root = new();
        public uint TargetNodeSamplesPerSide;
        public uint TargetNodeBorderWidth;
        public uint SourceNodeBorderWidth;
        public uint SourceSamplesPerSidePot;
        public uint TargetSamplesPerSidePot;
        public byte MaskThreshold;

        public void Refine(LayerNode p_Target)
        {
            for (var i = 0; i < 4; ++i)
            {
                var s_Child = new LayerNode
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
                s_Child.Raster.SamplesPerSide = TargetNodeSamplesPerSide;
                s_Child.Raster.SamplesPerMeter = p_Target.Raster.SamplesPerMeter * 2.0f;
                s_Child.Raster.SetData(null);
                s_Child.Raster.Coverage = s_Child.NonOverlappingWorldCoverage;

                if (TargetNodeBorderWidth > 0)
                {
                    var s_MetersPerSample = s_Child.NonOverlappingWorldCoverage.SizeX / TargetSamplesPerSidePot;
                    s_Child.Raster.Coverage.ExpandBorder(s_MetersPerSample * TargetNodeBorderWidth);
                }

                p_Target.Children[i] = s_Child;
            }
        }

        public void RefineAndResample(LayerNode p_Parent, bool p_ChildrenAreHighResolutionCoverageNodes)
        {
            Refine(p_Parent);

            for (var i = 0; i < 4; ++i)
            {
                var s_Child = p_Parent.Children[i]!;
                s_Child.Level = (byte)(p_Parent.Level + 1);
                s_Child.IsMaskDataFull = false;
                s_Child.IsHighResolutionCoverageNode = p_ChildrenAreHighResolutionCoverageNodes;
                s_Child.MaskMin = 0;
                s_Child.MaskMax = 0;

                if (p_Parent.Raster.SamplesPerSide == 0 || !p_ChildrenAreHighResolutionCoverageNodes)
                    continue;

                // Reuse the parent raster without resampling: same sample density, a window on the parent's samples
                s_Child.Raster.SamplesPerMeter = p_Parent.Raster.SamplesPerMeter;
                var s_ChildMetersPerSample = 1 / s_Child.Raster.SamplesPerMeter;
                float s_BorderWidth = TargetNodeBorderWidth;
                s_Child.Raster.SamplesPerSide = (p_Parent.Raster.SamplesPerSide - 2 * TargetNodeBorderWidth) / 2 + 2 * TargetNodeBorderWidth;
                var s_MinX = p_Parent.Raster.Coverage.MinX + s_ChildMetersPerSample * (s_Child.Raster.SamplesPerSide - 2 * s_BorderWidth) * s_ChildOffsetX[i];
                var s_MinY = p_Parent.Raster.Coverage.MinY + s_ChildMetersPerSample * (s_Child.Raster.SamplesPerSide - 2 * s_BorderWidth) * s_ChildOffsetY[i];
                s_Child.Raster.Coverage = new Box(s_MinX, s_MinY,
                    s_MinX + s_ChildMetersPerSample * s_Child.Raster.SamplesPerSide,
                    s_MinY + s_ChildMetersPerSample * s_Child.Raster.SamplesPerSide);

                var s_OffsetX = (int)((s_Child.Raster.Coverage.MinX - p_Parent.Raster.Coverage.MinX) * s_Child.Raster.SamplesPerMeter);
                var s_OffsetY = (int)((s_Child.Raster.Coverage.MinY - p_Parent.Raster.Coverage.MinY) * s_Child.Raster.SamplesPerMeter);
                s_Child.Raster.SetView(p_Parent.Raster, s_OffsetX, s_OffsetY);
            }
        }

        // Raster tree setup (finalized, no default tiles, first level not marked persistent,
        // no low LOD levels skipped) and the rest of the layer mask tree setup, without SDF / skip mips
        public void Initialize(TerrainMaskSourceRaster p_Asset, uint p_TargetNodeSamplesPerSide, uint p_TargetNodeBorderWidth, byte p_MaskThreshold, BuildMode p_BuildMode)
        {
            MaskThreshold = p_MaskThreshold;
            TargetNodeBorderWidth = p_TargetNodeBorderWidth;
            TargetNodeSamplesPerSide = p_TargetNodeSamplesPerSide;
            SourceNodeBorderWidth = (p_Asset.DataSamplesPerNodeSide - p_Asset.TileSamplesPerNodeSide) / 2;
            SourceSamplesPerSidePot = p_Asset.DataSamplesPerNodeSide - 2 * SourceNodeBorderWidth;
            TargetSamplesPerSidePot = TargetNodeSamplesPerSide - 2 * TargetNodeBorderWidth;

            var s_RootCoverage = new Box(p_Asset.WorldCoverageMinX, p_Asset.WorldCoverageMinZ, p_Asset.WorldCoverageMaxX, p_Asset.WorldCoverageMaxZ);
            Root = new LayerNode { NonOverlappingWorldCoverage = s_RootCoverage, Usage = NodeUsage.Default };
            Root.Raster.SamplesPerSide = TargetNodeSamplesPerSide;
            Root.Raster.SetData(null);
            Root.Raster.SamplesPerMeter = TargetSamplesPerSidePot / s_RootCoverage.SizeX;
            var s_RootMetersPerSample = s_RootCoverage.SizeX / TargetSamplesPerSidePot;
            Root.Raster.Coverage = s_RootCoverage;
            Root.Raster.Coverage.ExpandBorder(s_RootMetersPerSample * TargetNodeBorderWidth);

            // Source nodes with their coverages, breadth first
            var s_Sources = new List<(TerrainMaskSourceNode Node, Box Coverage)> { (p_Asset.Root, s_RootCoverage) };
            for (var q = 0; q < s_Sources.Count; ++q)
            {
                var (s_Node, s_Coverage) = s_Sources[q];
                if (s_Node.Children == null || s_Node.Children.Length == 0)
                    continue;
                if (s_Node.Children.Length != 4)
                    throw new ArgumentException("a raster quadtree node has four children or none");
                var s_Half = s_Coverage.SizeX * 0.5f;
                for (var i = 0; i < 4; ++i)
                {
                    var s_MinX = s_Coverage.MinX + s_Half * s_ChildOffsetX[i];
                    var s_MinY = s_Coverage.MinY + s_Half * s_ChildOffsetY[i];
                    s_Sources.Add((s_Node.Children[i], new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half)));
                }
            }

            // Shape the tree: source leaves, depth first
            ShapePipelineTree(p_Asset.Root, s_RootCoverage, p_BuildMode);

            // Copy raster data from source tree into target tree, inverse breadth first (bottom up)
            for (var q = s_Sources.Count - 1; q >= 0; --q)
                GenerateLeafNodeData(s_Sources[q].Node, s_Sources[q].Coverage, p_Asset);

            // Finalize: fill inner nodes bottom up
            var s_Targets = new List<LayerNode> { Root };
            for (var q = 0; q < s_Targets.Count; ++q)
                foreach (var s_Child in s_Targets[q].Children)
                    if (s_Child != null)
                        s_Targets.Add(s_Child);
            for (var q = s_Targets.Count - 1; q >= 0; --q)
                GenerateInnerNodeData(s_Targets[q]);

            ClampToEdge(Root);
        }

        private void ShapePipelineTree(TerrainMaskSourceNode p_Source, Box p_Coverage, BuildMode p_BuildMode)
        {
            if (p_Source.Children is { Length: > 0 })
            {
                var s_Half = p_Coverage.SizeX * 0.5f;
                for (var i = 0; i < 4; ++i)
                {
                    var s_MinX = p_Coverage.MinX + s_Half * s_ChildOffsetX[i];
                    var s_MinY = p_Coverage.MinY + s_Half * s_ChildOffsetY[i];
                    ShapePipelineTree(p_Source.Children[i], new Box(s_MinX, s_MinY, s_MinX + s_Half, s_MinY + s_Half), p_BuildMode);
                }
                return;
            }

            var s_SourceSamplesPerMeter = SourceSamplesPerSidePot / p_Coverage.SizeX;
            var s_DesiredUsage = p_Source.Usage;
            if (p_BuildMode == BuildMode.InlineAll && s_DesiredUsage != NodeUsage.Disabled)
                s_DesiredUsage = NodeUsage.Persistent;
            ShapePipelineTreeToCoverage(Root, p_Coverage, s_SourceSamplesPerMeter, s_DesiredUsage);
        }

        private void ShapePipelineTreeToCoverage(LayerNode p_Target, Box p_SourceCoverage, float p_SourceSamplesPerMeter, NodeUsage p_DesiredUsage)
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
            }

            if (s_AllChildrenDisabled)
            {
                p_Target.Usage = NodeUsage.Disabled;
                Array.Clear(p_Target.Children);
            }
        }

        private void GenerateLeafNodeData(TerrainMaskSourceNode p_Source, Box p_Coverage, TerrainMaskSourceRaster p_Asset)
        {
            // Raster files are only used at leaf level; nodes without one are ignored (no default tiles are created)
            if (p_Source.Samples == null || p_Source.Children is { Length: > 0 })
                return;

            var s_Count = p_Asset.DataSamplesPerNodeSide * p_Asset.DataSamplesPerNodeSide;
            if (p_Source.Samples.Length != s_Count)
                throw new ArgumentException($"a mask raster file has {p_Source.Samples.Length} samples, expected {s_Count}");

            var s_Data = (byte[])p_Source.Samples.Clone();
            // Remove everything below the threshold
            if (MaskThreshold > 0)
            {
                for (var i = 0; i < s_Data.Length; ++i)
                    if (s_Data[i] > 0 && s_Data[i] < MaskThreshold)
                        s_Data[i] = 0;
            }

            var s_SourceRaster = new Raster { SamplesPerSide = p_Asset.DataSamplesPerNodeSide, Coverage = p_Coverage };
            s_SourceRaster.SetData(s_Data);
            s_SourceRaster.SamplesPerMeter = SourceSamplesPerSidePot / p_Coverage.SizeX;
            s_SourceRaster.Coverage.ExpandBorder(SourceNodeBorderWidth / s_SourceRaster.SamplesPerMeter);
            ResampleRasterIntoTree(Root, s_SourceRaster);
        }

        private void ResampleRasterIntoTree(LayerNode p_Target, Raster p_Source)
        {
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

        private void GenerateInnerNodeData(LayerNode p_Node)
        {
            if (p_Node.Usage == NodeUsage.Disabled)
                return;

            var s_Overlapping = new List<Raster>();
            GetOverlappingRastersAtLevel(s_Overlapping, p_Node.Level + 1, p_Node.Raster.Coverage, Root);
            if (s_Overlapping.Count == 0)
                return;

            AllocateRasterDataWithDefaultValue(p_Node.Raster);
            foreach (var s_Raster in s_Overlapping)
                ResampleSubraster(p_Node.Raster, s_Raster);
        }

        private static void GetOverlappingRastersAtLevel(List<Raster> p_Out, int p_Level, Box p_Coverage, LayerNode p_Node)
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

        // The default mask value is 0
        private static void AllocateRasterDataWithDefaultValue(Raster p_Raster)
        {
            if (!p_Raster.HasData)
                p_Raster.SetData(new byte[p_Raster.SamplesPerSide * p_Raster.SamplesPerSide]);
        }

        private void ResampleSubraster(Raster p_Target, Raster p_Source) =>
            ResampleGeoReferencedSubraster(p_Target, p_Source, SourceNodeBorderWidth == 0);

        private void ClampToEdge(LayerNode p_Node)
        {
            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    ClampToEdge(s_Child!);

            if (!p_Node.IsOnQuadtreeBoundary || !p_Node.HasData)
                return;

            var s_Fixup = (int)TargetNodeBorderWidth;
            if (s_Fixup <= 0)
                return;

            var n = (int)TargetNodeSamplesPerSide;
            var s_MaxIndex = (1u << p_Node.Level) - 1;
            var r = p_Node.Raster;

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

        public void GenerateHighResolutionCoverageNodes(uint p_LevelCount) => GenerateHighResolutionCoverageNodesHelper(Root, p_LevelCount);

        private void GenerateHighResolutionCoverageNodesHelper(LayerNode p_Node, uint p_LevelCount)
        {
            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    GenerateHighResolutionCoverageNodesHelper(s_Child!, p_LevelCount);

            // Leaf level only; this adds child levels, hence children first
            if (p_Node.Children[0] == null && p_Node.Raster.HasData)
            {
                var s_TargetLevel = (int)p_Node.Level + (int)p_LevelCount - 1;
                GenerateHighResolutionCoverageNodesFromHere(p_Node, (uint)System.Math.Max(s_TargetLevel, 0));
            }
        }

        private void GenerateHighResolutionCoverageNodesFromHere(LayerNode p_Node, uint p_TargetLevel)
        {
            if (p_Node.Level >= p_TargetLevel)
                return;     // the engine asserts the level is less than the target level (a level count of 1 would break it)

            RefineAndResample(p_Node, true);

            if (p_Node.Level < p_TargetLevel - 1)
                foreach (var s_Child in p_Node.Children)
                    GenerateHighResolutionCoverageNodesFromHere(s_Child!, p_TargetLevel);
        }

        // Single layer mask optimization, the procedural-mask path (procedural mask optimization,
        // on by default) for a layer without altitude/slope masks, which never touches the heightfield
        public void OptimizeSingleLayerMask(byte p_FuzzyWhite, AssetLayer p_Layer)
        {
            if (p_Layer.AnyProceduralProcessing)
                throw new NotSupportedException($"layer {p_Layer.Source.Name}: altitude/slope procedural masks need the heightfield and are not ported");
            OptimizeSingleLayerMaskHelper(Root, p_FuzzyWhite);
        }

        private bool OptimizeSingleLayerMaskHelper(LayerNode p_Node, byte p_FuzzyWhite)
        {
            var s_HasChildren = p_Node.Children[0] != null;
            var s_AnyChildHasData = false;
            if (s_HasChildren)
                foreach (var s_Child in p_Node.Children)
                    if (OptimizeSingleLayerMaskHelper(s_Child!, p_FuzzyWhite))
                        s_AnyChildHasData = true;

            // Prune children if they don't have data
            if (!s_AnyChildHasData)
                Array.Clear(p_Node.Children);

            // Node already pruned?
            if (!p_Node.Raster.HasData)
            {
                p_Node.FinalMaskMin = 0;
                p_Node.FinalMaskMax = 0;
                p_Node.ProceduralMaskMin = 0;
                p_Node.ProceduralMaskMax = 0;
                p_Node.IsMaskDataFull = false;
                return s_AnyChildHasData;
            }

            // Children exist but none has data: the parent has only border pixels lit; drop it
            if (s_HasChildren && !s_AnyChildHasData)
            {
                p_Node.MaskMin = 0;
                p_Node.MaskMax = 0;
                p_Node.FinalMaskMin = 0;
                p_Node.FinalMaskMax = 0;
                p_Node.ProceduralMaskMin = 0;
                p_Node.ProceduralMaskMax = 0;
                p_Node.ReleaseChildRefsOnData(p_Node.Raster);
                p_Node.Raster.DeleteData();
                p_Node.IsMaskDataFull = false;
                return s_AnyChildHasData;
            }

            // All children fully white: so is this node
            if (s_HasChildren)
            {
                var s_AllChildrenFinalFull = p_Node.Children.All(p_C => p_C != null && p_C.FinalMaskMin >= p_FuzzyWhite);
                if (s_AllChildrenFinalFull)
                {
                    p_Node.MaskMin = p_Node.MaskMax = 255;
                    p_Node.FinalMaskMin = p_Node.FinalMaskMax = 255;
                    p_Node.ProceduralMaskMin = p_Node.ProceduralMaskMax = 255;
                    p_Node.IsMaskDataFull = true;
                    return s_AnyChildHasData;
                }
            }

            // No procedural processing: mask data only
            byte s_MaskDataMin = 255, s_MaskDataMax = 0;
            var r = p_Node.Raster;
            for (var y = 0; y < r.SamplesPerSide; ++y)
                for (var x = 0; x < r.SamplesPerSide; ++x)
                {
                    var s_Value = r[x + y * r.Pitch];
                    if (s_Value < s_MaskDataMin) s_MaskDataMin = s_Value;
                    if (s_Value > s_MaskDataMax) s_MaskDataMax = s_Value;
                }
            byte s_ProceduralMin = 255, s_ProceduralMax = 255;
            var s_FinalMin = s_MaskDataMin;
            var s_FinalMax = s_MaskDataMax;

            // Fully black nodes are culled (null raster)
            if (s_FinalMax == 0)
            {
                p_Node.ReleaseChildRefsOnData(p_Node.Raster);
                p_Node.Raster.DeleteData();
                p_Node.IsMaskDataFull = false;
            }
            else
            {
                // Fully masked in nodes all refer to a single white tile in runtime
                p_Node.IsMaskDataFull = s_MaskDataMin >= p_FuzzyWhite;
            }

            p_Node.MaskMin = s_MaskDataMin;
            p_Node.MaskMax = s_MaskDataMax;
            p_Node.FinalMaskMin = s_FinalMin;
            p_Node.FinalMaskMax = s_FinalMax;
            p_Node.ProceduralMaskMin = s_ProceduralMin;
            p_Node.ProceduralMaskMax = s_ProceduralMax;

            return s_AnyChildHasData || p_Node.Raster.HasData;
        }
    }

    // Geo-referenced subraster resampling: u8, 1 channel, box average shrink, bilinear magnify, optional source border
    private static void ResampleGeoReferencedSubraster(Raster p_Target, Raster p_Source, bool p_AddSourceBorder)
    {
        const bool c_TexelRepresentsArea = true;
        static float Fraction(float p_V) => p_V - MathF.Floor(p_V);

        if (p_Source.SamplesPerMeter > p_Target.SamplesPerMeter)
        {
            var s_Ratio = (int)(p_Source.SamplesPerMeter / p_Target.SamplesPerMeter);
            var s_SourceOffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Source.SamplesPerMeter);
            var s_SourceOffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Source.SamplesPerMeter);

            // Box average over the inner part of the source raster
            for (var itY = 0; itY < p_Target.SamplesPerSide; ++itY)
            {
                var s_SourceY = itY * s_Ratio + s_SourceOffsetY;
                if (s_SourceY < 0 || s_SourceY + s_Ratio > p_Source.SamplesPerSide)
                    continue;
                for (var itX = 0; itX < p_Target.SamplesPerSide; ++itX)
                {
                    var s_SourceX = itX * s_Ratio + s_SourceOffsetX;
                    if (s_SourceX < 0 || s_SourceX + s_Ratio > p_Source.SamplesPerSide)
                        continue;
                    var s_Accumulator = 0f;
                    var s_OneOverSupersamples = 1.0f / (s_Ratio * s_Ratio);
                    for (var sy = s_SourceY; sy != s_SourceY + s_Ratio; ++sy)
                        for (var sx = s_SourceX; sx != s_SourceX + s_Ratio; ++sx)
                            s_Accumulator += p_Source[sx + sy * p_Source.Pitch];
                    p_Target[itX + itY * p_Target.Pitch] = (byte)(s_Accumulator * s_OneOverSupersamples + 0.5f);
                }
            }
        }
        else if (p_Target.SamplesPerMeter > p_Source.SamplesPerMeter)
        {
            var s_TargetToSource = (int)(p_Target.SamplesPerMeter / p_Source.SamplesPerMeter);
            var s_SourceToTarget = 1 / (float)s_TargetToSource;
            var s_TargetOffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_TargetOffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            if (c_TexelRepresentsArea)
            {
                s_TargetOffsetX -= s_TargetToSource / 2;
                s_TargetOffsetY -= s_TargetToSource / 2;
            }
            var s_SourceMax = (int)p_Source.SamplesPerSide - 1;
            var s_Half = c_TexelRepresentsArea ? 0.5f : 0;

            if (!p_AddSourceBorder)
            {
                for (var itY = 0; itY < p_Target.SamplesPerSide; ++itY)
                {
                    var s_SourceY = (int)MathF.Floor((itY + s_TargetOffsetY) * s_SourceToTarget);
                    if (s_SourceY < 0 || s_SourceY >= p_Source.SamplesPerSide)
                        continue;
                    for (var itX = 0; itX < p_Target.SamplesPerSide; ++itX)
                    {
                        var s_SourceX = (int)MathF.Floor((itX + s_TargetOffsetX) * s_SourceToTarget);
                        if (s_SourceX < 0 || s_SourceX >= p_Source.SamplesPerSide)
                            continue;
                        var s_Index = s_SourceX + s_SourceY * p_Source.Pitch;
                        if (s_SourceY == s_SourceMax || s_SourceX == s_SourceMax)
                        {
                            p_Target[itX + itY * p_Target.Pitch] = p_Source[s_Index];
                            continue;
                        }
                        float s00 = p_Source[s_Index], s10 = p_Source[s_Index + 1];
                        float s01 = p_Source[s_Index + p_Source.Pitch], s11 = p_Source[s_Index + 1 + p_Source.Pitch];
                        var s_WeightX = Fraction((itX + s_TargetOffsetX + s_Half) * s_SourceToTarget);
                        var s_WeightY = Fraction((itY + s_TargetOffsetY + s_Half) * s_SourceToTarget);
                        var s_0 = s00 * (1 - s_WeightY) + s01 * s_WeightY;
                        var s_1 = s10 * (1 - s_WeightY) + s11 * s_WeightY;
                        p_Target[itX + itY * p_Target.Pitch] = (byte)(s_0 * (1 - s_WeightX) + s_1 * s_WeightX + 0.5f);
                    }
                }
            }
            else
            {
                // A border around the source data, clamp-to-edge
                for (var itY = 0; itY < (int)p_Target.SamplesPerSide; ++itY)
                {
                    var s_SourceY = (int)MathF.Floor((itY + s_TargetOffsetY) * s_SourceToTarget);
                    if (s_SourceY < -1 || s_SourceY > s_SourceMax)
                        continue;
                    for (var itX = 0; itX < (int)p_Target.SamplesPerSide; ++itX)
                    {
                        var s_SourceX = (int)MathF.Floor((itX + s_TargetOffsetX) * s_SourceToTarget);
                        if (s_SourceX < -1 || s_SourceX > s_SourceMax)
                            continue;
                        var x0 = System.Math.Max(s_SourceX, 0);
                        var x1 = System.Math.Min(s_SourceX + 1, s_SourceMax);
                        var y0 = System.Math.Max(s_SourceY, 0);
                        var y1 = System.Math.Min(s_SourceY + 1, s_SourceMax);
                        float s00 = p_Source[x0 + y0 * p_Source.Pitch], s10 = p_Source[x1 + y0 * p_Source.Pitch];
                        float s01 = p_Source[x0 + y1 * p_Source.Pitch], s11 = p_Source[x1 + y1 * p_Source.Pitch];
                        var s_WeightX = Fraction((itX + s_TargetOffsetX + s_Half) * s_SourceToTarget);
                        var s_WeightY = Fraction((itY + s_TargetOffsetY + s_Half) * s_SourceToTarget);
                        var s_0 = s00 * (1 - s_WeightY) + s01 * s_WeightY;
                        var s_1 = s10 * (1 - s_WeightY) + s11 * s_WeightY;
                        p_Target[itX + itY * p_Target.Pitch] = (byte)(s_0 * (1 - s_WeightX) + s_1 * s_WeightX + 0.5f);
                    }
                }
            }
        }
        else
        {
            var s_OffsetX = (int)((p_Target.Coverage.MinX - p_Source.Coverage.MinX) * p_Target.SamplesPerMeter);
            var s_OffsetY = (int)((p_Target.Coverage.MinY - p_Source.Coverage.MinY) * p_Target.SamplesPerMeter);
            for (var itY = 0; itY < p_Target.SamplesPerSide; ++itY)
            {
                var s_SourceY = itY + s_OffsetY;
                if (s_SourceY < 0 || s_SourceY >= p_Source.SamplesPerSide)
                    continue;
                for (var itX = 0; itX < p_Target.SamplesPerSide; ++itX)
                {
                    var s_SourceX = itX + s_OffsetX;
                    if (s_SourceX >= 0 && s_SourceX < p_Source.SamplesPerSide)
                        p_Target[itX + itY * p_Target.Pitch] = p_Source[s_SourceX + s_SourceY * p_Source.Pitch];
                }
            }
        }
    }

    // ---- the merged tree ----

    // A node of the merged mask tree
    private sealed class MaskNode
    {
        public QuadtreeNodeId Id = new();
        public readonly List<(int LayerIndex, List<LayerNode> Nodes)> LayerRasters = new();
        public uint SubtileCount;
        public uint NonTrivialSubtileCount;
        public uint NonTrivialPersistentSubtileCountRecursive;
        public NodeUsage Usage;
        public MaskNode[]? Children;
    }

    private sealed class PipelineMaskTree
    {
        private readonly TerrainMaskTreeSettings m_Settings;
        private readonly List<AssetLayer> m_Layers;
        private readonly TerrainMaskTreeBuildResult m_Result;
        private readonly LayerTree[] m_LayerMaskRasterTrees;
        private MaskNode m_Root = new();
        private uint m_NodeCount;
        private uint m_SubtileCount;

        public PipelineMaskTree(TerrainMaskTreeSettings p_Settings, List<AssetLayer> p_Layers, TerrainMaskTreeBuildResult p_Result)
        {
            m_Settings = p_Settings;
            m_Layers = p_Layers;
            m_Result = p_Result;
            m_LayerMaskRasterTrees = new LayerTree[p_Layers.Count];
        }

        private uint TargetTileBorderWidth => (m_Settings.TileSamplesPerSide - (1u << (int)System.Math.Log2(m_Settings.TileSamplesPerSide))) >> 1;

        // Builds the merged tree as the engine does (non-cached pipeline), then the layer combinations
        public void Build()
        {
            for (var i = 0; i < m_Layers.Count; ++i)
                m_LayerMaskRasterTrees[i] = BuildSingleLayerMask(m_Layers[i]);

            // Optimize the masks, taking into account opaqueness
            var s_Nodes = m_LayerMaskRasterTrees.Select(p_T => (LayerNode?)p_T.Root).ToList();
            var s_LevelMin = m_Settings.SubtileRelativeLevel;
            OptimizeMasks(s_Nodes, m_Settings.CullSubtilesEnable, s_LevelMin, 0);

            // Remove skipped data late, after all optimizations
            foreach (var s_Node in s_Nodes)
                SkipFirstLevelsData(s_Node!, m_Settings.BakedLevels + m_Settings.SubtileRelativeLevel);

            // Build a single tree referring to all layer trees
            var s_MarkTargetAsPersistent = m_Settings.BuildMode == BuildMode.InlineAll;
            m_Root = CreatePipelineTerrainMaskTree(s_Nodes, new QuadtreeNodeId(), s_MarkTargetAsPersistent);
            ComputeAndSetNonTrivialPersistentSubtileCountRecursive(m_Root);

            // The layer combinations present
            var s_Combinations = new SortedDictionary<uint[], (SortedSet<uint> Levels, bool IsLeaf)>(new IndicesComparer());
            GenerateTerrainLayerCombinationsHelper(m_LayerMaskRasterTrees.Select(p_T => (LayerNode?)p_T.Root).ToList(), s_Combinations, 0,
                m_Settings.SubtileRelativeLevel + m_Settings.BakedLevels, m_Settings.CullSubtilesEnable);
            foreach (var (s_Indices, (s_Levels, s_IsLeaf)) in s_Combinations)
                m_Result.LayerCombinations.Add(new TerrainMaskLayerCombination { TerrainLayerIndices = s_Indices, Levels = s_Levels.ToArray(), IsLeaf = s_IsLeaf });
        }

        private LayerTree BuildSingleLayerMask(AssetLayer p_Layer)
        {
            var s_Coverage = new Box(m_Settings.WorldCoverageMinX, m_Settings.WorldCoverageMinZ, m_Settings.WorldCoverageMaxX, m_Settings.WorldCoverageMaxZ);

            if (p_Layer.LayerType == LayerType.IgnoreMask)
            {
                // Present everywhere: a single full root (a tree whose refine makes empty rasters)
                var s_Root = new LayerNode
                {
                    NonOverlappingWorldCoverage = s_Coverage,
                    IsMaskDataFull = true,
                    MaskMin = 0xff, MaskMax = 0xff,
                    FinalMaskMin = 0xff, FinalMaskMax = 0xff,
                    ProceduralMaskMin = 0xff, ProceduralMaskMax = 0xff,
                };
                return new LayerTree { Root = s_Root };
            }

            if (p_Layer.Source.MaskRaster == null)
            {
                m_Result.Log.Add($"Skipping mask build for terrain layer {p_Layer.Source.Name}");
                // The layer is present nowhere: a default root keeps the one-to-one relation with the layer list
                return new LayerTree { Root = new LayerNode { NonOverlappingWorldCoverage = new Box() } };
            }

            var s_Tree = new LayerTree();
            s_Tree.Initialize(p_Layer.Source.MaskRaster, m_Settings.TileSamplesPerSide, TargetTileBorderWidth,
                (byte)(255 * m_Settings.MaskThreshold), m_Settings.BuildMode);

            if (m_Settings.CullSubtilesEnable)
            {
                if (m_Settings.HighResolutionCoverageGridStackLevelCount > 0)
                    s_Tree.GenerateHighResolutionCoverageNodes(m_Settings.HighResolutionCoverageGridStackLevelCount);

                var s_FuzzyWhite = (byte)(p_Layer.LayerType == LayerType.BinaryMasked ? 0x01 : 0xfe);
                s_Tree.OptimizeSingleLayerMask(s_FuzzyWhite, p_Layer);
            }

            return s_Tree;
        }

        private void OptimizeMasks(List<LayerNode?> p_Nodes, bool p_CullSubtilesEnable, uint p_LevelMin, uint p_Level)
        {
            var s_HasChildData = false;
            var s_FullCoverage = false;
            for (var s_LayerIndex = p_Nodes.Count - 1; s_LayerIndex >= 0; --s_LayerIndex)
            {
                var s_Node = p_Nodes[s_LayerIndex];
                if (s_Node == null)
                    continue;

                if (p_CullSubtilesEnable)
                {
                    // Covered by fully covering opaque layers above: cull. Nodes reused from a parent level cannot be culled
                    if (s_FullCoverage && s_Node.Level == p_Level)
                    {
                        Array.Clear(s_Node.Children);
                        s_Node.ReleaseChildRefsOnData(s_Node.Raster);
                        s_Node.Raster.DeleteData();
                        s_Node.IsMaskDataFull = false;
                        s_Node.MaskMin = s_Node.MaskMax = 0;
                        s_Node.FinalMaskMin = s_Node.FinalMaskMax = 0;
                        s_Node.ProceduralMaskMin = s_Node.ProceduralMaskMax = 0;
                    }

                    var s_TerrainLayer = m_Layers[s_LayerIndex];
                    var s_FuzzyWhite = (byte)(s_TerrainLayer.LayerType == LayerType.BinaryMasked ? 0x01 : 0xfe);
                    var s_FullMaskCoverage = s_Node.IsMaskDataFull || s_Node.MaskMin >= s_FuzzyWhite;

                    // Only splatting layers can cover what is below
                    if (s_FullMaskCoverage && s_TerrainLayer.OpaqueMaskEnable && s_TerrainLayer.ShaderSplattingEnable)
                        s_FullCoverage = true;
                }

                if (s_Node.Children[0] != null)
                    s_HasChildData = true;
            }

            // Traverse downwards, at least SubtileRelativeLevel levels
            if (!s_HasChildData && p_Level >= p_LevelMin)
                return;

            for (var s_ChildIt = 0; s_ChildIt < 4; ++s_ChildIt)
            {
                var s_ChildNodes = new List<LayerNode?>(p_Nodes.Count);
                for (var i = 0; i < p_Nodes.Count; ++i)
                {
                    var s_Node = p_Nodes[i];
                    if (s_Node == null)
                    {
                        s_ChildNodes.Add(null);
                        continue;
                    }

                    var s_TerrainLayer = m_Layers[i];
                    if (s_TerrainLayer.LayerType == LayerType.IgnoreMask)
                    {
                        // Create children if they are not there
                        if (s_Node.Children[0] == null && s_Node.IsMaskDataFull)
                        {
                            m_LayerMaskRasterTrees[i].RefineAndResample(s_Node, false);
                            foreach (var s_New in s_Node.Children)
                            {
                                s_New!.IsMaskDataFull = true;
                                s_New.MaskMin = 0xff;
                                s_New.MaskMax = 0xff;
                            }
                        }
                    }
                    else if (s_TerrainLayer.LayerType == LayerType.BinaryMasked)
                    {
                        if (s_Node.Children[0] == null && s_Node.Raster.HasData)
                            m_LayerMaskRasterTrees[i].RefineAndResample(s_Node, false);
                    }

                    var s_NodeIsLeaf = s_Node.Children[0] == null;
                    if (s_NodeIsLeaf && s_Node.Raster.HasData)
                        s_ChildNodes.Add(s_Node);     // reuse a leaf with data
                    else
                        s_ChildNodes.Add(s_Node.Children[s_ChildIt]);   // may be null
                }

                // If no masked layer goes on below, the IgnoreMask/BinaryMasked ones become coverage-only nodes too
                var s_OneMaskedLayerIsNotHighResolutionCoverage = false;
                for (var i = 0; i < s_ChildNodes.Count; ++i)
                    if (m_Layers[i].LayerType == LayerType.Masked && s_ChildNodes[i] != null && !s_ChildNodes[i]!.IsHighResolutionCoverageNode)
                        s_OneMaskedLayerIsNotHighResolutionCoverage = true;

                if (!s_OneMaskedLayerIsNotHighResolutionCoverage && p_Level >= p_LevelMin)
                    for (var i = 0; i < s_ChildNodes.Count; ++i)
                        if (m_Layers[i].LayerType != LayerType.Masked && s_ChildNodes[i] != null)
                            s_ChildNodes[i]!.IsHighResolutionCoverageNode = true;

                OptimizeMasks(s_ChildNodes, p_CullSubtilesEnable, p_LevelMin, p_Level + 1);
            }
        }

        private static void SkipFirstLevelsData(LayerNode p_Node, uint p_FirstLevelWithData)
        {
            if (p_Node.Level >= p_FirstLevelWithData)
                return;

            if (p_Node.HasData)
            {
                var s_RuntimeDataInChildren = false;
                if (p_Node.HasChildren)
                    foreach (var s_Child in p_Node.Children)
                        s_RuntimeDataInChildren |= s_Child!.HasData && !s_Child.IsHighResolutionCoverageNode;

                if (s_RuntimeDataInChildren)
                {
                    p_Node.ReleaseChildRefsOnData(p_Node.Raster);
                    p_Node.Raster.DeleteData();
                    p_Node.Usage = NodeUsage.Skipped;
                }
            }

            if (p_Node.HasChildren)
                foreach (var s_Child in p_Node.Children)
                    SkipFirstLevelsData(s_Child!, p_FirstLevelWithData);
        }

        private static void GetNodesWithPositiveMask(LayerNode p_Node, uint p_Depth, List<LayerNode> p_Out)
        {
            if (p_Depth == 0)
            {
                // High resolution coverage nodes are not serialized directly
                if (!p_Node.IsHighResolutionCoverageNode && (p_Node.Raster.HasData || p_Node.IsMaskDataFull))
                    p_Out.Add(p_Node);
                return;
            }

            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    if (s_Child != null)
                        GetNodesWithPositiveMask(s_Child, p_Depth - 1, p_Out);
        }

        private MaskNode CreatePipelineTerrainMaskTree(List<LayerNode?> p_LayerNodes, QuadtreeNodeId p_NodeId, bool p_MarkTargetAsPersistent)
        {
            var s_Node = new MaskNode { Id = p_NodeId };
            var s_HasChildData = false;
            var s_GridLevels = (int)m_Settings.HighResolutionCoverageGridStackLevelCount;

            for (var s_LayerIndex = 0; s_LayerIndex < p_LayerNodes.Count; ++s_LayerIndex)
            {
                var s_LayerNode = p_LayerNodes[s_LayerIndex];
                if (s_LayerNode == null)
                    continue;

                // Fetch the layer's nodes SubtileRelativeLevel levels down (bigger streaming chunks)
                var s_Nodes = new List<LayerNode>();
                GetNodesWithPositiveMask(s_LayerNode, m_Settings.SubtileRelativeLevel, s_Nodes);
                if (s_Nodes.Count == 0)
                    continue;
                s_Node.LayerRasters.Add((s_LayerIndex, s_Nodes));

                foreach (var s_Subtile in s_Nodes)
                {
                    var s_IsLeaf = s_Subtile.IsLeaf;

                    var s_Grid = new bool[s_GridLevels][];
                    for (var l = 0; l < s_GridLevels; ++l)
                    {
                        s_Grid[l] = new bool[1 << (2 * l)];
                        if (!m_Settings.CullSubtilesEnable)
                            Array.Fill(s_Grid[l], true);
                    }
                    if (m_Settings.CullSubtilesEnable)
                        GetHighResolutionCoverageGridStack(s_Subtile, s_Subtile, m_LayerMaskRasterTrees[s_LayerIndex], s_Grid);

                    // Pack the bools as bits
                    var s_Packed = new byte[CoverageGridStackSize((uint)s_GridLevels)];
                    var s_Bit = 0;
                    foreach (var s_Level in s_Grid)
                        foreach (var s_Cell in s_Level)
                        {
                            if (s_Cell)
                                s_Packed[s_Bit / 8] |= (byte)(1 << (s_Bit & 7));
                            ++s_Bit;
                        }
                    s_Subtile.CompressedCoverageGridStack = s_Packed;

                    if (!s_Subtile.IsMaskDataFull)
                        ++s_Node.NonTrivialSubtileCount;
                    if (!s_IsLeaf)
                        s_HasChildData = true;
                }
                s_Node.SubtileCount += (uint)s_Nodes.Count;
            }

            ++m_NodeCount;
            m_SubtileCount += s_Node.SubtileCount;
            s_Node.Usage = p_MarkTargetAsPersistent ? NodeUsage.Persistent : NodeUsage.Default;

            if (s_HasChildData)
            {
                s_Node.Children = new MaskNode[4];
                for (var s_ChildIt = 0; s_ChildIt < 4; ++s_ChildIt)
                {
                    var s_ChildLayerNodes = p_LayerNodes.Select(p_N => p_N?.Children[s_ChildIt]).ToList();
                    s_Node.Children[s_ChildIt] = CreatePipelineTerrainMaskTree(s_ChildLayerNodes, p_NodeId.Child(s_ChildIt), p_MarkTargetAsPersistent);

                    // Persistent children require persistent parents
                    if (s_Node.Children[s_ChildIt].Usage == NodeUsage.Persistent)
                        s_Node.Usage = NodeUsage.Persistent;
                }
            }

            return s_Node;
        }

        private static void GetHighResolutionCoverageGridStack(LayerNode p_Node, LayerNode p_GridStackRoot, LayerTree p_LayerTree, bool[][] p_Grid)
        {
            if (p_Grid.Length == 0)
                return;

            // Flag the cell iff this node has non-zero mask contribution
            var s_RelativeLevel = p_Node.Level - p_GridStackRoot.Level;
            var s_SamplesPerSide = 1 << s_RelativeLevel;
            var s_X = p_Node.IndexX - p_GridStackRoot.IndexX * s_SamplesPerSide;
            var s_Y = p_Node.IndexY - p_GridStackRoot.IndexY * s_SamplesPerSide;
            p_Grid[s_RelativeLevel][s_X + s_Y * s_SamplesPerSide] = p_Node.Raster.HasData || p_Node.IsMaskDataFull;

            if (s_RelativeLevel >= p_Grid.Length - 1)
                return;

            // Unmasked nodes may not reach full coverage depth: fill in the subtree
            if (p_Node.Children[0] == null && p_Node.IsMaskDataFull)
            {
                p_LayerTree.RefineAndResample(p_Node, true);
                foreach (var s_Child in p_Node.Children)
                {
                    s_Child!.IsMaskDataFull = true;
                    s_Child.MaskMin = 0xff;
                    s_Child.MaskMax = 0xff;
                    s_Child.FinalMaskMin = 0;
                    s_Child.FinalMaskMax = 0xff;
                    s_Child.ProceduralMaskMin = 0;
                    s_Child.ProceduralMaskMax = 0xff;
                }
            }

            if (p_Node.Children[0] != null)
                foreach (var s_Child in p_Node.Children)
                    GetHighResolutionCoverageGridStack(s_Child!, p_GridStackRoot, p_LayerTree, p_Grid);
        }

        private static uint ComputeAndSetNonTrivialPersistentSubtileCountRecursive(MaskNode p_Node)
        {
            var s_Count = p_Node.Usage == NodeUsage.Persistent ? p_Node.NonTrivialSubtileCount : 0;
            if (p_Node.Children != null)
                foreach (var s_Child in p_Node.Children)
                    s_Count += ComputeAndSetNonTrivialPersistentSubtileCountRecursive(s_Child);
            p_Node.NonTrivialPersistentSubtileCountRecursive = s_Count;
            return s_Count;
        }

        private static void GenerateTerrainLayerCombinationsHelper(List<LayerNode?> p_Nodes, SortedDictionary<uint[], (SortedSet<uint> Levels, bool IsLeaf)> p_Out,
            uint p_CurrentLevel, uint p_LevelMin, bool p_CullSubtiles)
        {
            // Data above the minimum level is not available to the runtime
            var s_HasChildData = true;
            if (p_CurrentLevel >= p_LevelMin)
            {
                var s_Indices = new SortedSet<uint>();
                s_HasChildData = false;
                var s_Level = -1;
                for (var i = 0; i < p_Nodes.Count; ++i)
                {
                    var s_Node = p_Nodes[i];
                    if (s_Node == null)
                        continue;
                    if (s_Node.Raster.HasData || s_Node.IsMaskDataFull)
                        s_Indices.Add((uint)i);
                    s_Level = System.Math.Max(s_Level, s_Node.Level);
                    if (s_Node.Children[0] != null)
                        s_HasChildData = true;
                }

                var s_Key = s_Indices.ToArray();
                if (s_Level >= 0)
                {
                    if (p_Out.TryGetValue(s_Key, out var s_Existing))
                    {
                        s_Existing.Levels.Add((uint)s_Level);
                        p_Out[s_Key] = (s_Existing.Levels, s_Existing.IsLeaf || !s_HasChildData);
                    }
                    else
                    {
                        p_Out[s_Key] = (new SortedSet<uint> { (uint)s_Level }, !s_HasChildData);
                    }
                }
            }

            if (!s_HasChildData)
                return;

            for (var s_ChildIt = 0; s_ChildIt < 4; ++s_ChildIt)
            {
                var s_ChildNodes = new List<LayerNode?>(p_Nodes.Count);
                foreach (var s_Node in p_Nodes)
                {
                    if (s_Node == null)
                        s_ChildNodes.Add(null);
                    else if (s_Node.Children[0] == null && (s_Node.Raster.HasData || s_Node.IsMaskDataFull))
                        s_ChildNodes.Add(s_Node);       // reuse a leaf with data
                    else
                        s_ChildNodes.Add(s_Node.Children[s_ChildIt]);
                }
                GenerateTerrainLayerCombinationsHelper(s_ChildNodes, p_Out, p_CurrentLevel + 1, p_LevelMin, p_CullSubtiles);
            }
        }

        // Writes the nodes and their data as the engine does, into the 2013.2 model
        public void WriteTo(MaskTree p_Target)
        {
            if (m_NodeCount > 0xffff)
                throw new InvalidOperationException($"The mask data can only contain 65535 nodes, there is currently {m_NodeCount}.");

            p_Target.TileSamplesPerSide = m_Settings.TileSamplesPerSide;
            p_Target.TilesPerNodeSide = 1u << (int)m_Settings.SubtileRelativeLevel;
            p_Target.FirstValidLevel = m_Settings.SubtileRelativeLevel;
            p_Target.ResourceAtlasSampleCountX = m_Settings.AtlasSampleCountX;
            p_Target.ResourceAtlasSampleCountY = m_Settings.AtlasSampleCountY;
            p_Target.BlurrinessFactorExponent = m_Settings.Blurriness;
            p_Target.TreeCoverage = [m_Settings.WorldCoverageMinX, m_Settings.WorldCoverageMinZ, m_Settings.WorldCoverageMaxX, m_Settings.WorldCoverageMaxZ];

            p_Target.Nodes.Clear();
            uint s_NodeCount = 0, s_SubtileCount = 0, s_NonTrivial = 0, s_PersistentNonTrivial = 0;
            p_Target.RootNode = WriteNode(m_Root);

            p_Target.NodeCount = s_NodeCount;
            p_Target.SubtileCount = s_SubtileCount;
            p_Target.PersistentNonTrivialSubtileCount = s_PersistentNonTrivial;
            m_Result.NonTrivialSubtileCount = s_NonTrivial;

            BaseMaskTree.Node WriteNode(MaskNode p_Node)
            {
                if (p_Node.SubtileCount > 0xffff)
                    throw new InvalidOperationException($"mask node L{p_Node.Id.Level} X{p_Node.Id.IndexX} Y{p_Node.Id.IndexY} has {p_Node.SubtileCount} subtiles");

                var s_Out = new BaseMaskTree.Node
                {
                    ID = p_Node.Id,
                    HasBeenPruned = p_Node.Usage == NodeUsage.Skipped,
                    NonTrivialSubtileCount = (ushort)p_Node.NonTrivialSubtileCount,
                    NonTrivialPersistentSubtileCountRecursive = (ushort)System.Math.Min(p_Node.NonTrivialPersistentSubtileCountRecursive, 0xffff),
                };
                p_Target.Nodes.Add(s_Out);

                var s_Persistent = p_Node.Usage == NodeUsage.Persistent;
                foreach (var (s_LayerIndex, s_Nodes) in p_Node.LayerRasters)
                    foreach (var s_LayerNode in s_Nodes)
                    {
                        var c = s_LayerNode.NonOverlappingWorldCoverage;
                        s_Out.Subtiles.Add(new BaseMaskTree.Subtile
                        {
                            TerrainLayerIndex = (byte)s_LayerIndex,
                            WorldCoverage = [c.MinX, c.MinY, c.MaxX, c.MaxY],
                            IsLeaf = s_LayerNode.IsLeaf,
                            IsFull = s_LayerNode.IsMaskDataFull,
                            HighResolutionCoverageGridStack = s_LayerNode.CompressedCoverageGridStack,
                            Samples = s_Persistent && !s_LayerNode.IsMaskDataFull ? s_LayerNode.Raster.Copy() : [],
                        });
                    }

                ++s_NodeCount;
                s_SubtileCount += p_Node.SubtileCount;
                s_NonTrivial += p_Node.NonTrivialSubtileCount;

                // No data for this node: none for its children either
                if (p_Node.SubtileCount == 0 && p_Node.Usage != NodeUsage.Skipped)
                    return s_Out;

                s_Out.Persistent = s_Persistent;
                if (s_Persistent)
                    s_PersistentNonTrivial += p_Node.NonTrivialSubtileCount;
                else if (p_Node.Usage == NodeUsage.Default)
                    m_Result.StreamedNodeData[p_Node.Id] = s_Out.Subtiles
                        .Zip(p_Node.LayerRasters.SelectMany(p_L => p_L.Nodes))
                        .Where(p_P => !p_P.First.IsFull)
                        .SelectMany(p_P => p_P.Second.Raster.Copy())
                        .ToArray();

                if (p_Node.Children != null)
                {
                    s_Out.Children = new RasterTreeNode[4];
                    for (var i = 0; i < 4; ++i)
                        s_Out.Children[i] = WriteNode(p_Node.Children[i]);
                }

                return s_Out;
            }
        }
    }

    private sealed class IndicesComparer : IComparer<uint[]>
    {
        // Lexicographic, like the engine's fixed set ordering
        public int Compare(uint[]? p_A, uint[]? p_B)
        {
            for (var i = 0; i < System.Math.Min(p_A!.Length, p_B!.Length); ++i)
                if (p_A[i] != p_B[i])
                    return p_A[i].CompareTo(p_B[i]);
            return p_A.Length.CompareTo(p_B.Length);
        }
    }
}
