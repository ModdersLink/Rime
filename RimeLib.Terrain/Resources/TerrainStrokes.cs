using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace RimeLib.Terrain.Resources;

/// <summary>One dab of a brush stroke, in world metres. <see cref="Amount"/> is the change at its centre.</summary>
public readonly record struct TerrainDab(float X, float Z, float Radius, float Amount)
{
    public bool IsUsable => Radius > 0 && float.IsFinite(Radius) && float.IsFinite(X) && float.IsFinite(Z) && float.IsFinite(Amount);

    /// <summary>
    /// The dab's weight at a distance from its centre: 1 - smoothstep(d / r), the falloff of the live height brush
    /// (HeightfieldTree::applyHeightEditsToTile). 0 at and past the radius.
    /// </summary>
    public double Falloff(double p_X, double p_Z)
    {
        var s_Dx = p_X - X;
        var s_Dz = p_Z - Z;
        var s_Distance = System.Math.Sqrt(s_Dx * s_Dx + s_Dz * s_Dz);
        if (s_Distance >= Radius)
            return 0;

        var t = 1.0 - s_Distance / Radius;
        return t * t * (3.0 - 2.0 * t);
    }
}

/// <summary>
/// The project's terrain strokes evaluated on layer grids: the bake that turns stock layers plus strokes into the
/// layer files a terrain build takes.
/// </summary>
public static class TerrainStrokes
{
    /// <summary>
    /// Adds height dabs to the map, <see cref="TerrainDab.Amount"/> metres at the centre, or replaces the samples a
    /// heightmap covers. Strokes apply in order and each sample is quantized once at the end. Returns the number of
    /// samples that changed.
    /// </summary>
    public static int ApplyHeights(TerrainHeightmap p_Map, IEnumerable<(IReadOnlyList<TerrainDab>? Dabs, TerrainHeightmapFile? Source)> p_Strokes)
    {
        var s_Changes = new List<Change>();

        foreach (var (s_Dabs, s_Source) in p_Strokes)
        {
            if (s_Source is not null)
            {
                var s_Grid = s_Source.Map;
                s_Changes.Add(new Change(Box(p_Map.MinX, p_Map.MinZ, p_Map.Spacing, p_Map.Width, p_Map.Height, s_Grid.MinX, s_Grid.MinZ, s_Grid.MaxX, s_Grid.MaxZ), p_Z =>
                {
                    var s_Rows = s_Source.RowsAt(p_Z);
                    return (p_X, p_Value) => s_Rows.TrySample(p_X, p_Z, out var s_Value) ? s_Value * s_Grid.HeightScale / p_Map.HeightScale : p_Value;
                }));
                continue;
            }

            foreach (var s_Dab in s_Dabs ?? [])
            {
                if (s_Dab.IsUsable && s_Dab.Amount != 0)
                    s_Changes.Add(new Change(Box(p_Map.MinX, p_Map.MinZ, p_Map.Spacing, p_Map.Width, p_Map.Height, s_Dab),
                        p_Z => (p_X, p_Value) => p_Value + s_Dab.Falloff(p_X, p_Z) * s_Dab.Amount / p_Map.HeightScale));
            }
        }

        return Apply(p_Map.Samples, p_Map.MinX, p_Map.MinZ, p_Map.Spacing, p_Map.Width, s_Changes);
    }

    /// <summary>
    /// Adds paint dabs to a mask image, <see cref="TerrainDab.Amount"/> (-1 to 1) of full coverage at the centre.
    /// Returns the number of samples that changed.
    /// </summary>
    public static int PaintMask(TerrainImage p_Mask, IEnumerable<TerrainDab> p_Dabs)
    {
        var s_Changes = new List<Change>();

        foreach (var s_Dab in p_Dabs)
        {
            if (s_Dab.IsUsable && s_Dab.Amount != 0)
                s_Changes.Add(new Change(Box(p_Mask.MinX, p_Mask.MinZ, p_Mask.Spacing, p_Mask.Width, p_Mask.Height, s_Dab),
                    p_Z => (p_X, p_Value) => p_Value + s_Dab.Falloff(p_X, p_Z) * s_Dab.Amount * 255.0));
        }

        return Apply(p_Mask.Samples, p_Mask.MinX, p_Mask.MinZ, p_Mask.Spacing, p_Mask.Width, s_Changes);
    }

    /// <summary>The most materials one terrain holds: its samples are 4-bit palette indices.</summary>
    public const int MaterialPaletteMax = 16;

    /// <summary>
    /// Sets every sample of a material image whose centre lies inside a dab to <paramref name="p_Material"/>, a packed
    /// material as the palette holds them. A material the palette lacks is added to it. Returns the number of samples
    /// that changed.
    /// </summary>
    public static int PaintMaterial(TerrainImage p_Image, uint p_Material, IEnumerable<TerrainDab> p_Dabs)
    {
        var s_Palette = p_Image.Palette ?? throw new InvalidOperationException("A material image needs a palette.");
        var s_Index = s_Palette.IndexOf(p_Material);
        if (s_Index < 0)
        {
            if (s_Palette.Count >= MaterialPaletteMax)
                throw new InvalidOperationException($"Material {p_Material} would be this terrain's {MaterialPaletteMax + 1}th physical material; it holds at most {MaterialPaletteMax}.");

            s_Index = s_Palette.Count;
            s_Palette.Add(p_Material);
        }

        var s_Changed = 0;
        foreach (var s_Dab in p_Dabs)
        {
            if (!s_Dab.IsUsable)
                continue;

            var s_Box = Box(p_Image.MinX, p_Image.MinZ, p_Image.Spacing, p_Image.Width, p_Image.Height, s_Dab);
            for (var z = s_Box.Z0; z <= s_Box.Z1; ++z)
            {
                for (var x = s_Box.X0; x <= s_Box.X1; ++x)
                {
                    var s_Sample = z * p_Image.Width + x;
                    var s_Dx = p_Image.MinX + x * p_Image.Spacing - s_Dab.X;
                    var s_Dz = p_Image.MinZ + z * p_Image.Spacing - s_Dab.Z;
                    if (s_Dx * s_Dx + s_Dz * s_Dz >= (double)s_Dab.Radius * s_Dab.Radius || p_Image.Samples[s_Sample] == s_Index)
                        continue;

                    p_Image.Samples[s_Sample] = (byte)s_Index;
                    ++s_Changed;
                }
            }
        }

        return s_Changed;
    }

    /// <summary>The first and last grid samples inside a box of the world.</summary>
    private readonly record struct GridBox(int X0, int Z0, int X1, int Z1);

    private static GridBox Box(double p_MinX, double p_MinZ, double p_Spacing, int p_Width, int p_Height,
        double p_BoxMinX, double p_BoxMinZ, double p_BoxMaxX, double p_BoxMaxZ) => new(
        System.Math.Max(0, (int)System.Math.Ceiling((p_BoxMinX - p_MinX) / p_Spacing)),
        System.Math.Max(0, (int)System.Math.Ceiling((p_BoxMinZ - p_MinZ) / p_Spacing)),
        System.Math.Min(p_Width - 1, (int)System.Math.Floor((p_BoxMaxX - p_MinX) / p_Spacing)),
        System.Math.Min(p_Height - 1, (int)System.Math.Floor((p_BoxMaxZ - p_MinZ) / p_Spacing)));

    private static GridBox Box(double p_MinX, double p_MinZ, double p_Spacing, int p_Width, int p_Height, TerrainDab p_Dab) =>
        Box(p_MinX, p_MinZ, p_Spacing, p_Width, p_Height, p_Dab.X - p_Dab.Radius, p_Dab.Z - p_Dab.Radius, p_Dab.X + p_Dab.Radius, p_Dab.Z + p_Dab.Radius);

    /// <summary>A change of the samples in a box: for a row's Z, from a sample's X and value to its new value.</summary>
    private sealed record Change(GridBox Box, Func<double, Func<double, double, double>> Row);

    /// <summary>
    /// Applies the changes in order, row by row, so that only one row of unrounded values is held at a time. Returns the
    /// number of samples that changed.
    /// </summary>
    private static int Apply<T>(T[] p_Samples, double p_MinX, double p_MinZ, double p_Spacing, int p_Width, List<Change> p_Changes)
        where T : unmanaged, IBinaryInteger<T>, IMinMaxValue<T>
    {
        if (p_Changes.Count == 0)
            return 0;

        var s_Max = double.CreateChecked(T.MaxValue);
        var s_Changed = 0;

        Parallel.For(p_Changes.Min(p_C => p_C.Box.Z0), p_Changes.Max(p_C => p_C.Box.Z1) + 1, () => new double[p_Width], (z, _, p_Values) =>
        {
            var s_Row = p_Samples.AsSpan(z * p_Width, p_Width);
            for (var x = 0; x < p_Width; ++x)
                p_Values[x] = double.CreateChecked(s_Row[x]);

            foreach (var s_Change in p_Changes)
            {
                if (z < s_Change.Box.Z0 || z > s_Change.Box.Z1)
                    continue;

                var s_NewValue = s_Change.Row(p_MinZ + z * p_Spacing);
                for (var x = s_Change.Box.X0; x <= s_Change.Box.X1; ++x)
                    p_Values[x] = s_NewValue(p_MinX + x * p_Spacing, p_Values[x]);
            }

            var s_RowChanged = 0;
            for (var x = 0; x < p_Width; ++x)
            {
                var s_Value = T.CreateTruncating(System.Math.Round(System.Math.Clamp(p_Values[x], 0.0, s_Max), MidpointRounding.AwayFromZero));
                if (s_Value == s_Row[x])
                    continue;

                s_Row[x] = s_Value;
                ++s_RowChanged;
            }

            Interlocked.Add(ref s_Changed, s_RowChanged);
            return p_Values;
        }, _ => { });

        return s_Changed;
    }
}
