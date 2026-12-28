using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Destruction;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMask;
using RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainMaterial;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>
/// Frostbite 2 terrain streaming trees as <see cref="TerrainLayers"/>. <see cref="TerrainWriter"/> writes them back.
/// </summary>
public class TerrainCodec : ITerrainCodec
{
    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public virtual TerrainLayers Decode(byte[] p_Tree, Func<GUID, byte[]?> p_ReadChunk, bool p_WithHeights = true)
    {
        var s_Tree = new TerrainStreamingTree();
        s_Tree.Deserialize(p_Tree);
        if (s_Tree.HeightfieldTree is not { HeightfieldRootNode: { } s_Root } s_Heightfield)
            throw new InvalidDataException("The streaming tree has no heightfield.");

        var s_Missing = new List<GUID>();
        var s_Errors = new List<string>();
        var s_Streamed = TerrainChunkLayout.ReadStreamed(s_Tree, p_ReadChunk, s_Missing, s_Errors);
        if (s_Missing.Count > 0)
            throw new InvalidDataException($"{s_Missing.Count} chunks of the terrain are not mounted.");
        if (s_Errors.Count > 0)
            throw new InvalidDataException(s_Errors[0]);

        var s_Layers = new TerrainLayers { Settings = DecodeSettings(s_Tree, s_Heightfield) };

        if (p_WithHeights)
        {
            if (!new TerrainSurfaceReader().ReadSurface(p_Tree, p_ReadChunk, out var s_Surface) || s_Surface is null)
                throw new InvalidDataException("The streaming tree has no heightfield.");

            var s_Box = s_Root.BoundingBox;
            var s_Intervals = (int)(s_Heightfield.NodeSamplesPerSide - 2 * s_Heightfield.NodeBorderWidth - 1);
            var s_Finest = s_Surface.Tiles.Max(p_T => p_T.Level);
            var s_Spacing = (double)(s_Box.max.x - s_Box.min.x) / s_Intervals / (1 << s_Finest);
            s_Layers.Height = TerrainHeightmap.FromSurface(s_Surface, null, [s_Box.min.x, s_Box.min.z, s_Box.max.x, s_Box.max.z], s_Spacing);
        }

        foreach (var s_Node in Walk<HeightfieldTreeNode>(s_Root).Where(p_N => p_N.Disabled))
            s_Layers.Disabled.Add(Id(s_Node.ID));

        if (s_Tree.TerrainMaterialTree is { } s_Material)
            s_Layers.Material = DecodeMaterial(s_Material);
        if (s_Tree.TerrainMaskTree is TerrainMaskTree s_Mask)
            s_Layers.Masks = DecodeMasks(s_Mask, s_Streamed);
        if (s_Tree.TerrainColorTree is { } s_Color)
            s_Layers.Color = DecodeColor(s_Color, s_Streamed);
        if (s_Tree.DestructionTree is { } s_Destruction)
            s_Layers.Destruction = DecodeDestruction(s_Destruction);

        return s_Layers;
    }

    protected static TerrainSettings DecodeSettings(TerrainStreamingTree p_Tree, HeightfieldTreeBase p_Heightfield) => new()
    {
        UnblurredSamplesPerNodeSidePot = p_Tree.UnblurredSamplesPerNodeSidePot,
        TrackTextureDetailFalloff = p_Tree.TrackTextureDetailFalloff,
        InvisibleDetailReductionFactor = p_Tree.InvisibleDetailReductionFactor,
        OccludedDetailReductionFactor = p_Tree.OccludedDetailReductionFactor,
        ResourceBlurriness = p_Tree.ResourceBlurriness,
        FreeStreamingEnabled = p_Tree.FreeStreamingEnabled,
        NodeSamplesPerSide = p_Heightfield.NodeSamplesPerSide,
        NodeBorderWidth = p_Heightfield.NodeBorderWidth,
        WorldSizeY = p_Heightfield.WorldSizeY,
        ResourceAtlasSampleCountX = p_Heightfield.ResourceAtlasSampleCountX,
        ResourceAtlasSampleCountY = p_Heightfield.ResourceAtlasSampleCountY,
        ResourceBlurrinessFactorExponent = p_Heightfield.ResourceBlurrinessFactorExponent,
        PhysicsMetersPerSample = p_Heightfield.PhysicsMetersPerSample,
        PhysicsCropWidth = BitConverter.SingleToInt32Bits(p_Heightfield.PhysicsCropWidth),
        Ps3RsxHeightfieldEnable = p_Heightfield.Ps3RsxHeightfieldEnable,
        Ps3RsxHeightfieldCacheFraction = p_Heightfield.Ps3RsxHeightfieldCacheFraction,
        MaterialNodeSamplesPerSide = (int)(p_Tree.TerrainMaterialTree?.NodeSamplesPerSide ?? 0),
    };

    protected internal static TerrainNodeId Id(QuadtreeNodeId p_Id) => new(p_Id.Level, p_Id.IndexX, p_Id.IndexY);

    private static QuadtreeNodeId QuadtreeId(TerrainNodeId p_Id) => new() { Level = (byte)p_Id.Level, IndexX = (ushort)p_Id.IndexX, IndexY = (ushort)p_Id.IndexY };

    /// <summary>A raster tree's nodes, depth first.</summary>
    protected internal static IEnumerable<T> Walk<T>(RasterTreeNode p_Node) where T : RasterTreeNode
    {
        yield return (T)p_Node;
        foreach (var s_Child in p_Node.Children)
        foreach (var s_Node in Walk<T>(s_Child))
            yield return s_Node;
    }

    /// <summary>Every node's samples on one grid at the finest level, coarser nodes repeating each sample.</summary>
    protected static TerrainImage DecodeMaterial(TerrainMaterialTree p_Tree)
    {
        var s_PerNode = (int)p_Tree.NodeSamplesPerSide;
        var s_Width = s_PerNode << (int)p_Tree.LevelMax;
        var s_Spacing = (double)(p_Tree.TreeCoverage.max.x - p_Tree.TreeCoverage.min.x) / s_Width;
        var s_Image = new TerrainImage
        {
            Width = s_Width,
            Height = s_Width,
            MinX = p_Tree.TreeCoverage.min.x + s_Spacing / 2,
            MinZ = p_Tree.TreeCoverage.min.y + s_Spacing / 2,
            Spacing = s_Spacing,
            Samples = new byte[s_Width * s_Width],
            Palette = new List<uint>(p_Tree.MaterialPairIndices),
            BackgroundMaterial = p_Tree.BackgroundMaterialIndex,
        };
        Array.Fill(s_Image.Samples, TerrainImage.Background);

        foreach (var s_Node in p_Tree.Nodes.OrderBy(p_N => p_N.Level))
        {
            var s_Packed = TerrainRle.Decode(s_Node.RleData, s_Node.LineSizes, TerrainRle.BytesPerLine(s_PerNode))
                           ?? throw new InvalidDataException($"Material node {s_Node.Level} ({s_Node.IndexX}, {s_Node.IndexY}) does not decode.");
            var s_Samples = TerrainRle.UnpackRows(s_Packed, s_PerNode, s_PerNode);

            var s_Repeat = 1 << ((int)p_Tree.LevelMax - s_Node.Level);
            var s_X0 = s_Node.IndexX * s_PerNode * s_Repeat;
            var s_Z0 = s_Node.IndexY * s_PerNode * s_Repeat;
            for (var z = 0; z < s_PerNode * s_Repeat; ++z)
            for (var x = 0; x < s_PerNode * s_Repeat; ++x)
                s_Image.Samples[(s_Z0 + z) * s_Width + s_X0 + x] = s_Samples[z / s_Repeat * s_PerNode + x / s_Repeat];
        }

        return s_Image;
    }

    protected internal static TerrainMaskLayers DecodeMasks(TerrainMaskTree p_Tree, Dictionary<RasterTreeNode, ArraySegment<byte>> p_Streamed)
    {
        var s_TileBytes = (int)(p_Tree.TileSamplesPerSide * p_Tree.TileSamplesPerSide);
        var s_Masks = new TerrainMaskLayers
        {
            TileSamplesPerSide = (int)p_Tree.TileSamplesPerSide,
            TilesPerNodeSide = (int)p_Tree.TilesPerNodeSide,
            ResourceAtlasSampleCountX = p_Tree.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Tree.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Tree.BlurrinessFactorExponent,
            Coverage = (float[])p_Tree.TreeCoverage.Clone(),
            SubtileCount = p_Tree.SubtileCount,
            PersistentNonTrivialSubtileCount = p_Tree.PersistentNonTrivialSubtileCount,
        };

        foreach (var s_Node in Walk<TerrainMaskTree.Node>(p_Tree.RootNode!))
        {
            var s_Size = (p_Tree.TreeCoverage[2] - p_Tree.TreeCoverage[0]) / (1 << s_Node.ID.Level);
            var s_Out = new TerrainMaskNode
            {
                Level = s_Node.ID.Level,
                IndexX = s_Node.ID.IndexX,
                IndexY = s_Node.ID.IndexY,
                MinX = p_Tree.TreeCoverage[0] + s_Node.ID.IndexX * s_Size,
                MinZ = p_Tree.TreeCoverage[1] + s_Node.ID.IndexY * s_Size,
                Pruned = s_Node.HasBeenPruned,
                Persistent = s_Node.Persistent,
                NonTrivialSubtileCount = s_Node.NonTrivialSubtileCount,
                NonTrivialPersistentSubtileCountRecursive = s_Node.NonTrivialPersistentSubtileCountRecursive,
            };
            s_Out.MaxX = s_Out.MinX + s_Size;
            s_Out.MaxZ = s_Out.MinZ + s_Size;

            var s_Partial = s_Node.Subtiles.Count(p_S => !p_S.IsFull);
            ArraySegment<byte> s_Data = default;
            if (!s_Node.Persistent && s_Partial > 0 && !p_Streamed.TryGetValue(s_Node, out s_Data))
                throw new InvalidDataException($"No terrain chunk holds the masks of node {s_Node.ID.Level} ({s_Node.ID.IndexX}, {s_Node.ID.IndexY}).");

            var s_Offset = 0;
            foreach (var s_Subtile in s_Node.Subtiles)
            {
                byte[]? s_Samples = null;
                if (!s_Subtile.IsFull)
                {
                    s_Samples = s_Node.Persistent ? s_Subtile.Samples : s_Data.AsSpan(s_Offset, s_TileBytes).ToArray();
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
                    IsLeaf = s_Subtile.IsLeaf,
                    CoverageGridStack = s_Subtile.HighResolutionCoverageGridStack,
                });
            }

            s_Masks.Nodes.Add(s_Out);
        }

        return s_Masks;
    }

    protected static TerrainColorLayer DecodeColor(TerrainColorTree p_Tree, Dictionary<RasterTreeNode, ArraySegment<byte>> p_Streamed)
    {
        var s_Color = new TerrainColorLayer
        {
            NodeSamplesPerSide = p_Tree.NodeSamplesPerSide,
            TileBorderWidth = p_Tree.TileBorderWidth,
            ResourceAtlasSampleCountX = p_Tree.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Tree.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Tree.BlurrinessFactorExponent,
            Coverage = (float[])p_Tree.TreeCoverage.Clone(),
            AtlasTextureFormat = p_Tree.AtlasTextureFormat,
            SourceTexturesChannelCount = p_Tree.SourceTexturesChannelCount,
        };

        foreach (var s_Node in Walk<TerrainColorTree.Node>(p_Tree.RootNode!))
        {
            byte[]? s_Tile = null;
            if (s_Node.HasData && s_Node.HasPersistent)
                s_Tile = s_Node.Samples;
            else if (s_Node.HasData)
                s_Tile = p_Streamed.TryGetValue(s_Node, out var s_Data)
                    ? s_Data.ToArray()
                    : throw new InvalidDataException($"No terrain chunk holds the colour of node {s_Node.ID.Level} ({s_Node.ID.IndexX}, {s_Node.ID.IndexY}).");

            s_Color.Nodes.Add(new TerrainColorNode(s_Node.ID.Level, s_Node.ID.IndexX, s_Node.ID.IndexY, s_Node.HasBeenPruned, s_Node.HasPersistent, s_Tile));
        }

        return s_Color;
    }

    protected static TerrainDestructionLayer DecodeDestruction(DestructionDepthTree p_Tree) => new()
    {
        NodeSamplesPerSide = p_Tree.NodeSamplesPerSide,
        BlurrinessFactorExponent = p_Tree.BlurrinessFactorExponent,
        Coverage = [p_Tree.TreeCoverage.min.x, p_Tree.TreeCoverage.min.y, p_Tree.TreeCoverage.max.x, p_Tree.TreeCoverage.max.y],
        LevelMax = p_Tree.LevelMax,
        NodeBorderWidth = p_Tree.NodeBorderWidth,
        Nodes = Walk<DestructionDepthTreeNode>(p_Tree.RootNode!)
            .Select(p_N => new TerrainDestructionNode(p_N.ID.Level, p_N.ID.IndexX, p_N.ID.IndexY, p_N.HasData, p_N.HasPersistent, p_N.RleData, p_N.LineSizes))
            .ToList(),
    };
}
