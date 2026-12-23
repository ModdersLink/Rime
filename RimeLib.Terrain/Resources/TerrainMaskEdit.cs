using System.Linq;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// One visual layer's mask as an image over the mask tree, and that image written back into the tree's subtiles.
/// </summary>
/// <remarks>
/// Samples change only inside subtiles that store samples. A layer cannot be raised where its subtile's coverage
/// grid is clear, or lowered in a full subtile: either changes which layers overlap there, and with it the layer
/// combination and shaders the renderer selects.
/// </remarks>
public static class TerrainMaskEdit
{
    private const int c_BorderWidth = 1;
    private const int c_CoverageGridLevels = 4;

    /// <summary>
    /// The layer's coverage over the mask tree at the finest subtile's sample spacing, cell centred. Each sample
    /// comes from the finest node over it, and is 0 where that node does not have the layer.
    /// </summary>
    public static TerrainImage Grid(TerrainMaskLayers p_Masks, int p_Layer)
    {
        var s_Interior = p_Masks.TileSamplesPerSide - 2 * c_BorderWidth;
        var s_Nodes = p_Masks.Nodes.Where(p_N => !p_N.Pruned).OrderBy(p_N => p_N.Level).ToList();
        var s_FinestNode = s_Nodes.Count == 0 ? p_Masks.Coverage[2] - p_Masks.Coverage[0] : s_Nodes.Min(p_N => p_N.MaxX - p_N.MinX);
        var s_Spacing = (double)s_FinestNode / p_Masks.TilesPerNodeSide / s_Interior;
        var s_Side = (int)System.Math.Round((p_Masks.Coverage[2] - p_Masks.Coverage[0]) / s_Spacing);

        var s_Image = new TerrainImage
        {
            Width = s_Side,
            Height = s_Side,
            MinX = p_Masks.Coverage[0] + s_Spacing / 2,
            MinZ = p_Masks.Coverage[1] + s_Spacing / 2,
            Spacing = s_Spacing,
            Samples = new byte[s_Side * s_Side],
        };

        foreach (var s_Node in s_Nodes)
        {
            Visit(s_Image, s_Node.MinX, s_Node.MinZ, s_Node.MaxX, s_Node.MaxZ, (p_Index, _, _) => s_Image.Samples[p_Index] = 0);

            foreach (var s_Mask in s_Node.Layers.Where(p_L => p_L.Layer == p_Layer))
            {
                var s_Cell = (double)(s_Mask.MaxX - s_Mask.MinX) / s_Interior;
                Visit(s_Image, s_Mask.MinX, s_Mask.MinZ, s_Mask.MaxX, s_Mask.MaxZ, (p_Index, p_X, p_Z) =>
                    s_Image.Samples[p_Index] = s_Mask.Samples is { } s_Samples
                        ? s_Samples[SampleIndex(s_Mask, s_Cell, p_Masks.TileSamplesPerSide, p_X, p_Z)]
                        : (byte)255);
            }
        }

        return s_Image;
    }

    /// <summary>
    /// Writes into the layer's subtiles what <paramref name="p_Edited"/>, an image placed as <see cref="Grid"/> places
    /// it, changes against the layer as it stands: each subtile sample takes the change at the image sample nearest
    /// to it. Returns the number of subtile samples that changed, and in <paramref name="p_Clipped"/> those that kept
    /// their value because the layer has no coverage there to raise, or because the subtile is full.
    /// </summary>
    public static int Apply(TerrainMaskLayers p_Masks, int p_Layer, TerrainImage p_Edited, out int p_Clipped)
    {
        var s_Stock = Grid(p_Masks, p_Layer);
        if (p_Edited.Width != s_Stock.Width || p_Edited.Height != s_Stock.Height ||
            System.Math.Abs(p_Edited.MinX - s_Stock.MinX) > 1e-3 || System.Math.Abs(p_Edited.MinZ - s_Stock.MinZ) > 1e-3 ||
            System.Math.Abs(p_Edited.Spacing - s_Stock.Spacing) > 1e-6)
            throw new System.IO.InvalidDataException(
                $"The mask of layer {p_Layer} must be {s_Stock.Width}x{s_Stock.Height} samples from {s_Stock.MinX}, {s_Stock.MinZ} every {s_Stock.Spacing} m.");

        var s_Side = p_Masks.TileSamplesPerSide;
        var s_Interior = s_Side - 2 * c_BorderWidth;
        var s_Changed = 0;
        var s_Clipped = 0;

        foreach (var s_Node in p_Masks.Nodes.Where(p_N => !p_N.Pruned))
        {
            foreach (var s_Mask in s_Node.Layers.Where(p_L => p_L.Layer == p_Layer))
            {
                var s_Cell = (double)(s_Mask.MaxX - s_Mask.MinX) / s_Interior;

                for (var z = 0; z < s_Side; ++z)
                {
                    for (var x = 0; x < s_Side; ++x)
                    {
                        var s_X = (int)System.Math.Round((s_Mask.MinX + (x - c_BorderWidth + 0.5) * s_Cell - s_Stock.MinX) / s_Stock.Spacing);
                        var s_Z = (int)System.Math.Round((s_Mask.MinZ + (z - c_BorderWidth + 0.5) * s_Cell - s_Stock.MinZ) / s_Stock.Spacing);
                        if (s_X < 0 || s_Z < 0 || s_X >= s_Stock.Width || s_Z >= s_Stock.Height)
                            continue;

                        var s_Delta = p_Edited.Samples[s_Z * s_Stock.Width + s_X] - s_Stock.Samples[s_Z * s_Stock.Width + s_X];
                        if (s_Delta == 0)
                            continue;

                        if (s_Mask.Samples is not { } s_Samples)
                        {
                            if (s_Delta < 0)
                                ++s_Clipped;
                            continue;
                        }

                        var i = z * s_Side + x;
                        var s_Old = s_Samples[i];
                        var s_New = (byte)System.Math.Clamp(s_Old + s_Delta, 0, 255);
                        if (s_New == s_Old)
                            continue;

                        var s_U = System.Math.Clamp((x - c_BorderWidth + 0.5) / s_Interior, 0.0, 1.0);
                        var s_V = System.Math.Clamp((z - c_BorderWidth + 0.5) / s_Interior, 0.0, 1.0);
                        if (s_New > s_Old && !IsCovered(s_Mask.CoverageGridStack, s_U, s_V))
                        {
                            ++s_Clipped;
                            continue;
                        }

                        s_Samples[i] = s_New;
                        ++s_Changed;
                    }
                }
            }
        }

        p_Clipped = s_Clipped;
        return s_Changed;
    }

    /// <summary>
    /// Writes a painted image of the layer into its subtiles: the image is applied with the clip rule, then the layer's
    /// grid as that leaves it is applied to the layer as it stood. So every level of the tree takes what the finest
    /// node over a point keeps, and coarser nodes do not show paint the finest one clipped. Returns the subtile samples
    /// that changed, and in <paramref name="p_Clipped"/> those the clip rule kept.
    /// </summary>
    public static int Paint(TerrainMaskLayers p_Masks, int p_Layer, TerrainImage p_Painted, out int p_Clipped)
    {
        var s_Masks = p_Masks.Nodes.Where(p_N => !p_N.Pruned).SelectMany(p_N => p_N.Layers).Where(p_L => p_L.Layer == p_Layer && p_L.Samples is not null).ToList();
        var s_Stock = s_Masks.Select(p_M => (byte[])p_M.Samples!.Clone()).ToList();

        Apply(p_Masks, p_Layer, p_Painted, out p_Clipped);
        var s_Kept = Grid(p_Masks, p_Layer);

        for (var i = 0; i < s_Masks.Count; ++i)
            s_Masks[i].Samples = s_Stock[i];

        return Apply(p_Masks, p_Layer, s_Kept, out _);
    }

    /// <summary>The sample of a partial subtile under a point inside it: samples are texel centred, with a border of one.</summary>
    private static int SampleIndex(TerrainLayerMask p_Mask, double p_Cell, int p_Side, double p_X, double p_Z)
    {
        var s_X = System.Math.Clamp((int)System.Math.Floor((p_X - p_Mask.MinX) / p_Cell), 0, p_Side - 2 * c_BorderWidth - 1) + c_BorderWidth;
        var s_Z = System.Math.Clamp((int)System.Math.Floor((p_Z - p_Mask.MinZ) / p_Cell), 0, p_Side - 2 * c_BorderWidth - 1) + c_BorderWidth;
        return s_Z * p_Side + s_X;
    }

    /// <summary>Calls <paramref name="p_Visit"/> for every image sample whose centre lies inside the box.</summary>
    private static void Visit(TerrainImage p_Image, double p_MinX, double p_MinZ, double p_MaxX, double p_MaxZ, System.Action<int, double, double> p_Visit)
    {
        var s_X0 = System.Math.Max(0, (int)System.Math.Ceiling((p_MinX - p_Image.MinX) / p_Image.Spacing));
        var s_Z0 = System.Math.Max(0, (int)System.Math.Ceiling((p_MinZ - p_Image.MinZ) / p_Image.Spacing));
        var s_X1 = System.Math.Min(p_Image.Width - 1, (int)System.Math.Ceiling((p_MaxX - p_Image.MinX) / p_Image.Spacing) - 1);
        var s_Z1 = System.Math.Min(p_Image.Height - 1, (int)System.Math.Ceiling((p_MaxZ - p_Image.MinZ) / p_Image.Spacing) - 1);

        for (var z = s_Z0; z <= s_Z1; ++z)
            for (var x = s_X0; x <= s_X1; ++x)
                p_Visit(z * p_Image.Width + x, p_Image.MinX + x * p_Image.Spacing, p_Image.MinZ + z * p_Image.Spacing);
    }

    /// <summary>
    /// Whether every level of the subtile's coverage grid stack marks the cell at (u, v), 0 to 1 across the subtile.
    /// Level l has 2^l cells per side and starts at bit (4^l - 1) / 3, as TerrainTextureGenerator and TerrainBuildJob
    /// read it. The renderer skips a subtile in a cell whose bit is clear.
    /// </summary>
    private static bool IsCovered(byte[] p_Stack, double p_U, double p_V)
    {
        for (var s_Level = 0; s_Level < c_CoverageGridLevels; ++s_Level)
        {
            var s_Side = 1 << s_Level;
            var s_X = System.Math.Min(s_Side - 1, (int)(p_U * s_Side));
            var s_Y = System.Math.Min(s_Side - 1, (int)(p_V * s_Side));
            var s_Bit = ((1 << (2 * s_Level)) - 1) / 3 + s_Y * s_Side + s_X;

            if (s_Bit / 8 >= p_Stack.Length || (p_Stack[s_Bit / 8] & (1 << (s_Bit % 8))) == 0)
                return false;
        }

        return true;
    }
}
