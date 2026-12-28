using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;
using RimeLib.Terrain.Frostbite2013_2.Frostbite;
using RimeLib.Terrain.Resources;
using ColorTree = RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor.TerrainColorTree;
using TerrainColorTiles = RimeLib.Terrain.Frostbite2_0.TerrainColorTiles;
using HeightfieldTreeNode = RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield.HeightfieldTreeNode;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>
/// This engine's terrain streaming trees as <see cref="TerrainLayers"/>. This engine has no <see cref="ITerrainWriter"/>:
/// its trees are read, not written.
/// </summary>
/// <remarks>
/// A streaming node's first chunk holds its own data, its second its children's, last child first, each tree's after
/// the previous tree's for every child. The heights are written onto one grid at the finest level, coarser nodes
/// filling where no finer one is. A node that marks samples as no ground keeps them at zero, and those are the holes.
/// Ground at zero elsewhere is raised by one step, so zero means a hole only.
/// </remarks>
public class TerrainCodec : Frostbite2_0.TerrainCodec
{
    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public override TerrainLayers Decode(byte[] p_Tree, Func<GUID, byte[]?> p_ReadChunk, bool p_WithHeights = true)
    {
        var s_Tree = new TerrainStreamingTree();
        s_Tree.Deserialize(p_Tree);
        if (s_Tree.HeightfieldTree is not HeightfieldTree { HeightfieldRootNode: { } s_Root } s_Heights)
            throw new InvalidDataException("The streaming tree has no heightfield.");

        var s_Mask = s_Tree.TerrainMaskTree as TerrainMaskTree;
        var s_Color = s_Tree.TerrainColorTree;
        var (s_Blocks, s_MaskSamples, s_ColorTiles) = Blocks(s_Tree, s_Heights, s_Mask, s_Color, p_ReadChunk);

        var s_Box = s_Root.BoundingBox;
        var s_Side = (int)s_Heights.NodeSamplesPerSide;
        var s_Intervals = (int)(s_Heights.NodeSamplesPerSide - 2 * s_Heights.NodeBorderWidth - 1);
        var s_Surface = new TerrainSurface
        {
            SamplesPerSide = s_Side,
            BorderWidth = (int)s_Heights.NodeBorderWidth,
            WorldScaleY = s_Heights.WorldScaleY,
        };

        var s_Layers = new TerrainLayers { Settings = DecodeSettings(s_Tree, s_Heights) };
        // Frostbite 2013's heightfield has no crop width (it holds PhysicsAdditionalLevelCount there): its physics covers
        // the whole root. Left at 0, Frostbite 2's HeightfieldGrid divides by a crop factor of 0 and the level fails to load.
        s_Layers.Settings.PhysicsCropWidth = -1;
        var s_HasHoles = false;
        foreach (var s_Node in Walk<HeightfieldTreeNode>(s_Root))
        {
            if (s_Node.Disabled)
            {
                s_Layers.Disabled.Add(Id(s_Node.ID));
                continue;
            }

            var s_Block = s_Node.EmbeddedData.Length > 0 ? s_Node.EmbeddedData : s_Node.HasData ? s_Blocks.GetValueOrDefault(Key(s_Node.ID)) : null;
            if (s_Block is null)
                continue;

            var s_Samples = new ushort[s_Side * s_Side];
            Buffer.BlockCopy(s_Block, 0, s_Samples, 0, s_Samples.Length * 2);
            s_HasHoles |= WithHoles(s_Samples, s_Node.PartialNonPhysics);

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
                Heights = s_Samples,
            });
        }

        if (s_Mask is not null)
        {
            var s_Streamed = Walk<Frostbite2_0.Frostbite.TerrainMask.TerrainMaskTree.Node>(s_Mask.RootNode!)
                .Where(p_N => s_MaskSamples.ContainsKey(Key(p_N.ID)))
                .ToDictionary(p_N => (RasterTreeNode)p_N, p_N => new ArraySegment<byte>(s_MaskSamples[Key(p_N.ID)]));
            s_Layers.Masks = DecodeMasks(s_Mask, s_Streamed);
        }

        if (s_HasHoles && s_Layers.Masks is not null)
            CutPaintedHoles(s_Surface, s_Layers.Masks);

        if (p_WithHeights)
        {
            var s_Finest = s_Surface.Tiles.Max(p_T => p_T.Level);
            var s_Spacing = (double)(s_Box.max.x - s_Box.min.x) / s_Intervals / (1 << s_Finest);
            s_Layers.Height = TerrainHeightmap.FromSurface(s_Surface, null, [s_Box.min.x, s_Box.min.z, s_Box.max.x, s_Box.max.z], s_Spacing);
            if (s_HasHoles)
                s_Layers.Holes = s_Layers.Height.Samples.Select(p_S => p_S == 0).ToArray();
        }

        if (s_Tree.TerrainMaterialTree is { } s_Material)
            s_Layers.Material = DecodeMaterial(s_Material);
        if (s_Color is not null)
            s_Layers.Color = DecodeColor(s_Color, s_ColorTiles);
        if (s_Tree.DestructionTree is { } s_Destruction)
            s_Layers.Destruction = DecodeDestruction(s_Destruction);

        return s_Layers;
    }

    private static (int, int, int) Key(QuadtreeNodeId p_Id) => (p_Id.Level, p_Id.IndexX, p_Id.IndexY);

    /// <summary>
    /// Each node's data from the chunks, by tree and node: its heightfield block (samples, min/max stack, occluder
    /// grid, density map), the samples of its mask subtiles that are not full, and its colour tile.
    /// </summary>
    private static (Dictionary<(int, int, int), byte[]> Heights, Dictionary<(int, int, int), byte[]> Masks, Dictionary<(int, int, int), byte[]> Colors) Blocks(
        TerrainStreamingTree p_Tree, HeightfieldTree p_Heights, TerrainMaskTree? p_Mask, ColorTree? p_Color, Func<GUID, byte[]?> p_ReadChunk)
    {
        var s_BlockSize = (int)(p_Heights.NodeSamplesPerSide * p_Heights.NodeSamplesPerSide * 2 + p_Heights.MinMaxStackSize * 2
            + p_Heights.OccluderGridStackSize * 2 + p_Heights.DensityMapSize);
        var s_MaskNodes = p_Mask?.Nodes.ToDictionary(p_N => Key(p_N.ID)) ?? [];
        var s_TileSize = (int)(p_Mask == null ? 0 : p_Mask.TileSamplesPerSide * p_Mask.TileSamplesPerSide);
        var s_ColorNodes = p_Color?.RootNode is ColorTree.Node s_ColorRoot
            ? Walk<ColorTree.Node>(s_ColorRoot).ToDictionary(p_N => Key(p_N.ID))
            : [];

        // Each tree's data for a node, in the order the chunks keep the trees.
        (Func<QuadtreeNodeId, int> Size, Dictionary<(int, int, int), byte[]> Data)[] s_Trees =
        [
            (p_Id => p_Heights.TryFindNode(p_Id) is { HasData: true } ? s_BlockSize : 0, new()),
            (p_Id => s_MaskNodes.TryGetValue(Key(p_Id), out var s_Node) && !s_Node.HasBeenPruned ? s_Node.Subtiles.Count(p_S => !p_S.IsFull) * s_TileSize : 0, new()),
            (p_Id => s_ColorNodes.TryGetValue(Key(p_Id), out var s_Node) && s_Node is { HasData: true, HasPersistent: false } ? p_Color!.TileSize : 0, new()),
        ];

        void Read(GUID p_Chunk, IReadOnlyList<QuadtreeNodeId> p_Nodes)
        {
            var s_Data = p_ReadChunk(p_Chunk) ?? throw new InvalidDataException($"Terrain chunk {p_Chunk} is not mounted.");
            var s_Offset = 0;
            foreach (var (s_Size, s_Out) in s_Trees)
            {
                foreach (var s_Id in p_Nodes)
                {
                    var s_Length = s_Size(s_Id);
                    if (s_Length == 0 || s_Offset + s_Length > s_Data.Length)
                        continue;

                    s_Out[Key(s_Id)] = s_Data[s_Offset..(s_Offset + s_Length)];
                    s_Offset += s_Length;
                }
            }
        }

        void Walk(HeightfieldNode p_Node)
        {
            if (p_Node.Lod0ChunkID != GUID.Empty)
                Read(p_Node.Lod0ChunkID, [p_Node.ID]);

            if (p_Node.Lod1ChunkID != GUID.Empty)
                Read(p_Node.Lod1ChunkID, [p_Node.ID.Child(3), p_Node.ID.Child(2), p_Node.ID.Child(1), p_Node.ID.Child(0)]);

            foreach (var s_Child in p_Node.Children)
                Walk(s_Child);
        }

        Walk(p_Tree.RootNode);
        return (s_Trees[0].Data, s_Trees[1].Data, s_Trees[2].Data);
    }

    /// <summary>Raises ground at zero by one step unless the node marks samples as no ground. True when it has holes.</summary>
    private static bool WithHoles(ushort[] p_Samples, bool p_HasHoles)
    {
        var s_Holes = false;
        for (var i = 0; i < p_Samples.Length; ++i)
        {
            if (p_Samples[i] != 0)
                continue;

            if (p_HasHoles)
                s_Holes = true;
            else
                p_Samples[i] = 1;
        }

        return s_Holes;
    }

    /// <summary>
    /// Cuts the ground out where the source's shaders hide it. A terrain there has a layer painted over its holes,
    /// whose shader discards every pixel it covers, and it covers more than the samples without ground: what it hides
    /// besides stands out of the floors around a hole. The layer is the one with the least ground under it of those
    /// painted over all holes. The mask is blended between its samples, which lie in the middle of the ground's cells,
    /// and any of it hides the ground, so the quarter of a cell at a corner goes when one of the four cells around
    /// the corner is painted; a sample is cut when each cell around it loses half or more.
    /// </summary>
    private static void CutPaintedHoles(TerrainSurface p_Surface, TerrainMaskLayers p_Masks)
    {
        var s_Side = p_Surface.SamplesPerSide;
        var s_Border = p_Surface.BorderWidth;
        var s_TileSide = p_Masks.TileSamplesPerSide;

        // Only the finest nodes have holes, at their samples' distance.
        var s_Level = p_Surface.Tiles.Max(p_T => p_T.Level);
        var s_Tiles = p_Surface.Tiles.Where(p_T => p_T.Level == s_Level).ToList();
        var s_Step = (s_Tiles[0].MaxX - s_Tiles[0].MinX) / (s_Side - 2 * s_Border - 1);

        // The painted cells of each layer, by the cell's lower corner in steps.
        var s_Painted = new Dictionary<int, HashSet<(int X, int Z)>>();
        var s_Inner = s_TileSide - 2;
        foreach (var s_Mask in p_Masks.Nodes.SelectMany(p_N => p_N.Layers))
        {
            if (s_Mask.Samples is not { } s_Samples || MathF.Abs((s_Mask.MaxX - s_Mask.MinX) / s_Inner - s_Step) > 0.001f)
                continue;

            if (!s_Painted.TryGetValue(s_Mask.Layer, out var s_Cells))
                s_Painted[s_Mask.Layer] = s_Cells = [];
            var (s_X, s_Z) = ((int)MathF.Round(s_Mask.MinX / s_Step), (int)MathF.Round(s_Mask.MinZ / s_Step));
            for (var i = 0; i < s_Inner * s_Inner; ++i)
            {
                if (s_Samples[(i / s_Inner + 1) * s_TileSide + i % s_Inner + 1] != 0)
                    s_Cells.Add((s_X + i % s_Inner, s_Z + i / s_Inner));
            }
        }

        // The four cells around a corner, by their lower corners, and whether a cell is hidden, and all around a corner.
        static (int X, int Z)[] Around((int X, int Z) p_At) => [p_At, (p_At.X - 1, p_At.Z), (p_At.X, p_At.Z - 1), (p_At.X - 1, p_At.Z - 1)];
        static bool IsHidden(HashSet<(int X, int Z)> p_Cells, (int X, int Z) p_Cell) =>
            new[] { p_Cell, (p_Cell.X + 1, p_Cell.Z), (p_Cell.X, p_Cell.Z + 1), (p_Cell.X + 1, p_Cell.Z + 1) }.Count(p_Corner => Around(p_Corner).Any(p_Cells.Contains)) >= 2;
        static bool IsCut(HashSet<(int X, int Z)> p_Cells, (int X, int Z) p_At) => Around(p_At).All(p_Cell => IsHidden(p_Cells, p_Cell));
        (int X, int Z) At(TerrainSurfaceTile p_Tile, int p_Index) => ((int)MathF.Round(p_Tile.MinX / s_Step) + p_Index % s_Side - s_Border,
            (int)MathF.Round(p_Tile.MinZ / s_Step) + p_Index / s_Side - s_Border);

        var s_Holes = s_Tiles.SelectMany(p_T => Enumerable.Range(0, s_Side * s_Side).Where(p_I => p_T.Heights[p_I] == 0).Select(p_I => At(p_T, p_I))).ToHashSet();
        if (s_Holes.Count == 0)
            return;

        var s_Layer = s_Painted.Where(p_L => s_Holes.All(p_H => IsCut(p_L.Value, p_H))).OrderBy(p_L => p_L.Value.Count).Select(p_L => p_L.Value).FirstOrDefault();
        if (s_Layer is null)
            return;

        foreach (var s_Tile in s_Tiles)
        {
            for (var i = 0; i < s_Side * s_Side; ++i)
            {
                if (s_Tile.Heights[i] != 0 && IsCut(s_Layer, At(s_Tile, i)))
                    s_Tile.Heights[i] = 0;
            }
        }
    }

    /// <summary>
    /// The colour layer, with every tile read. A pruned node whose four children have tiles gets one from theirs, as
    /// Frostbite 2 retries a terrain tile at ever coarser colour until it finds a loaded node and never finds one
    /// under a pruned root.
    /// </summary>
    private static TerrainColorLayer DecodeColor(ColorTree p_Tree, Dictionary<(int, int, int), byte[]> p_Tiles)
    {
        var s_Side = (int)p_Tree.NodeSamplesPerSide;
        var s_Border = (int)p_Tree.TileBorderWidth;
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

        void Read(ColorTree.Node p_Node)
        {
            if (p_Node.HasData && !p_Node.HasPersistent)
                p_Node.Samples = p_Tiles.GetValueOrDefault(Key(p_Node.ID)) ?? throw new InvalidDataException(
                    $"No terrain chunk holds the colour of node {p_Node.ID.Level} ({p_Node.ID.IndexX}, {p_Node.ID.IndexY}).");

            foreach (var s_Child in p_Node.Children.Cast<ColorTree.Node>())
                Read(s_Child);

            if (p_Node is { HasBeenPruned: true, HasData: false } && p_Node.Children.Length == 4
                && p_Node.Children.Any(p_C => p_C is ColorTree.Node { HasData: true }))
            {
                p_Node.Samples = TerrainColorTiles.FromChildren(p_Node, s_Side, s_Border);
                p_Node.HasBeenPruned = false;
                p_Node.HasData = true;
            }
        }

        Read((ColorTree.Node)p_Tree.RootNode!);
        foreach (var s_Node in Walk<ColorTree.Node>(p_Tree.RootNode!))
            s_Color.Nodes.Add(new TerrainColorNode(s_Node.ID.Level, s_Node.ID.IndexX, s_Node.ID.IndexY, s_Node.HasBeenPruned, s_Node.HasPersistent,
                s_Node.HasData ? s_Node.Samples : null));

        return s_Color;
    }
}
