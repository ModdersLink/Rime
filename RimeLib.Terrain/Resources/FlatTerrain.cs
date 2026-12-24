using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// A square of level ground around the world's origin, covered by the lowest visual layer and the most used material of
/// another terrain.
/// </summary>
public static class FlatTerrain
{
    /// <summary>The level of the finest colour tiles, 8 on a side of the ground.</summary>
    private const int c_ColorLevelMax = 3;

    /// <param name="p_Template">The terrain whose settings, lowest layer and materials the ground has.</param>
    /// <param name="p_Size">Metres of a side.</param>
    /// <param name="p_Spacing">Metres between two samples of the heights.</param>
    /// <param name="p_Ground">The height of the ground, in metres.</param>
    /// <param name="p_HeightMax">The highest ground the terrain can have, in metres.</param>
    /// <param name="p_PaintMaterials">Whether to give every sample of the heights a material of its own, or only as few as a tree has.</param>
    public static TerrainLayers Create(TerrainLayers p_Template, int p_Size, int p_Spacing, float p_Ground, float p_HeightMax, bool p_PaintMaterials)
    {
        if (p_Template.Material is not { } s_Material || p_Template.Masks is not { } s_Masks)
            throw new InvalidDataException("The template terrain has no materials or no layer masks.");
        if (p_Template.Color is not { AtlasTextureFormat: TerrainColorLayer.Dxt1Format } s_Color)
            throw new InvalidDataException("The template terrain has no DXT1 colour map.");
        if (p_Template.Destruction is not { } s_Destruction)
            throw new InvalidDataException("The template terrain has no destruction depths.");

        var s_Settings = p_Template.Settings;
        s_Settings.WorldSizeY = p_HeightMax;
        s_Settings.PhysicsMetersPerSample = p_Spacing;

        return new TerrainLayers
        {
            Height = Height(s_Settings, p_Size, p_Spacing, p_Ground),
            Material = Material(s_Material, p_Size, p_PaintMaterials ? p_Size / p_Spacing : s_Settings.MaterialNodeSamplesPerSide),
            Masks = Masks(s_Masks, p_Size),
            Color = Color(s_Color, p_Size),
            Destruction = Destruction(s_Destruction, p_Size),
            Settings = s_Settings,
        };
    }

    private static TerrainHeightmap Height(TerrainSettings p_Settings, int p_Size, int p_Spacing, float p_Ground)
    {
        var s_Side = p_Size / p_Spacing;
        var s_Samples = new ushort[(s_Side + 1) * (s_Side + 1)];
        Array.Fill(s_Samples, (ushort)MathF.Round(p_Ground / p_Settings.WorldSizeY * ushort.MaxValue));

        return new TerrainHeightmap
        {
            Width = s_Side + 1,
            Height = s_Side + 1,
            MinX = -p_Size / 2,
            MinZ = -p_Size / 2,
            Spacing = p_Spacing,
            HeightScale = p_Settings.WorldSizeY / ushort.MaxValue,
            Samples = s_Samples,
        };
    }

    private static TerrainImage Material(TerrainImage p_Template, int p_Size, int p_Side)
    {
        var s_Spacing = (double)p_Size / p_Side;
        var s_Samples = new byte[p_Side * p_Side];
        var s_Counts = new int[256];
        foreach (var s_Sample in p_Template.Samples)
            s_Counts[s_Sample]++;
        s_Counts[TerrainImage.Background] = 0;
        Array.Fill(s_Samples, (byte)Array.IndexOf(s_Counts, s_Counts.Max()));

        return new TerrainImage
        {
            Width = p_Side,
            Height = p_Side,
            MinX = (s_Spacing - p_Size) / 2,
            MinZ = (s_Spacing - p_Size) / 2,
            Spacing = s_Spacing,
            Samples = s_Samples,
            Palette = p_Template.Palette,
            BackgroundMaterial = p_Template.BackgroundMaterial,
        };
    }

    /// <summary>The template's root node with its lowest layer alone, which covers all of the ground.</summary>
    private static TerrainMaskLayers Masks(TerrainMaskLayers p_Template, int p_Size)
    {
        var s_Root = p_Template.Nodes.Single(p_N => p_N.Level == 0);
        var s_Lowest = s_Root.Layers.Min(p_L => p_L.Layer);
        var s_Scale = p_Size / (p_Template.Coverage[2] - p_Template.Coverage[0]);
        float X(float p_X) => (p_X - p_Template.Coverage[0]) * s_Scale - p_Size / 2;
        float Z(float p_Z) => (p_Z - p_Template.Coverage[1]) * s_Scale - p_Size / 2;

        var s_Node = new TerrainMaskNode
        {
            MinX = -p_Size / 2,
            MinZ = -p_Size / 2,
            MaxX = p_Size / 2,
            MaxZ = p_Size / 2,
            Persistent = s_Root.Persistent,
        };
        foreach (var s_Tile in s_Root.Layers.Where(p_L => p_L.Layer == s_Lowest))
        {
            s_Node.Layers.Add(new TerrainLayerMask
            {
                Layer = s_Lowest,
                MinX = X(s_Tile.MinX),
                MinZ = Z(s_Tile.MinZ),
                MaxX = X(s_Tile.MaxX),
                MaxZ = Z(s_Tile.MaxZ),
                IsLeaf = true,
                CoverageGridStack = s_Tile.CoverageGridStack,
            });
        }

        return new TerrainMaskLayers
        {
            TileSamplesPerSide = p_Template.TileSamplesPerSide,
            TilesPerNodeSide = p_Template.TilesPerNodeSide,
            ResourceAtlasSampleCountX = p_Template.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Template.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Template.BlurrinessFactorExponent,
            Coverage = [-p_Size / 2, -p_Size / 2, p_Size / 2, p_Size / 2],
            SubtileCount = (uint)s_Node.Layers.Count,
            Nodes = [s_Node],
        };
    }

    /// <summary>A grey colour map, which leaves the colours of the layers as they are, for colour strokes to change.</summary>
    private static TerrainColorLayer Color(TerrainColorLayer p_Template, int p_Size)
    {
        // Two thirds of the nearest greys above and one third of those below 50 % in 5, 6 and 5 bits.
        byte[] s_GreyBlock = [0x10, 0x84, 0xEF, 0x7B, 0xAA, 0xAA, 0xAA, 0xAA];
        var s_BlocksPerSide = (int)p_Template.NodeSamplesPerSide / 4;
        var s_Tile = Enumerable.Repeat(s_GreyBlock, s_BlocksPerSide * s_BlocksPerSide).SelectMany(p_B => p_B).ToArray();
        var s_Color = new TerrainColorLayer
        {
            NodeSamplesPerSide = p_Template.NodeSamplesPerSide,
            TileBorderWidth = p_Template.TileBorderWidth,
            ResourceAtlasSampleCountX = p_Template.ResourceAtlasSampleCountX,
            ResourceAtlasSampleCountY = p_Template.ResourceAtlasSampleCountY,
            BlurrinessFactorExponent = p_Template.BlurrinessFactorExponent,
            Coverage = [-p_Size / 2, -p_Size / 2, p_Size / 2, p_Size / 2],
            AtlasTextureFormat = p_Template.AtlasTextureFormat,
            SourceTexturesChannelCount = p_Template.SourceTexturesChannelCount,
        };

        void Add(int p_Level, int p_X, int p_Y)
        {
            s_Color.Nodes.Add(new TerrainColorNode(p_Level, p_X, p_Y, false, p_Level == 0, s_Tile));
            if (p_Level == c_ColorLevelMax)
                return;

            Add(p_Level + 1, p_X * 2, p_Y * 2);
            Add(p_Level + 1, p_X * 2 + 1, p_Y * 2);
            Add(p_Level + 1, p_X * 2 + 1, p_Y * 2 + 1);
            Add(p_Level + 1, p_X * 2, p_Y * 2 + 1);
        }

        Add(0, 0, 0);
        return s_Color;
    }

    /// <summary>One node without samples, where the engine makes every crater at its full depth.</summary>
    private static TerrainDestructionLayer Destruction(TerrainDestructionLayer p_Template, int p_Size)
    {
        return new TerrainDestructionLayer
        {
            NodeSamplesPerSide = p_Template.NodeSamplesPerSide,
            BlurrinessFactorExponent = p_Template.BlurrinessFactorExponent,
            Coverage = [-p_Size / 2, -p_Size / 2, p_Size / 2, p_Size / 2],
            NodeBorderWidth = p_Template.NodeBorderWidth,
            Nodes = [new TerrainDestructionNode(0, 0, 0, false, false, [], [])],
        };
    }
}
