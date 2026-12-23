using System;
using System.Collections.Generic;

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
    public static int ApplyHeights(TerrainHeightmap p_Map, IEnumerable<(IReadOnlyList<TerrainDab>? Dabs, TerrainHeightmap? Source)> p_Strokes)
    {
        var s_Heights = new Dictionary<int, double>();

        foreach (var (s_Dabs, s_Source) in p_Strokes)
        {
            if (s_Source is not null)
            {
                Visit(p_Map.MinX, p_Map.MinZ, p_Map.Spacing, p_Map.Width, p_Map.Height,
                    s_Source.MinX, s_Source.MinZ, s_Source.MaxX, s_Source.MaxZ, (p_Index, p_X, p_Z) =>
                    {
                        if (s_Source.TrySample(p_X, p_Z, out var s_Value))
                            s_Heights[p_Index] = s_Value * s_Source.HeightScale / p_Map.HeightScale;
                    });
                continue;
            }

            foreach (var s_Dab in s_Dabs ?? [])
            {
                if (!s_Dab.IsUsable || s_Dab.Amount == 0)
                    continue;

                Visit(p_Map.MinX, p_Map.MinZ, p_Map.Spacing, p_Map.Width, p_Map.Height,
                    s_Dab.X - s_Dab.Radius, s_Dab.Z - s_Dab.Radius, s_Dab.X + s_Dab.Radius, s_Dab.Z + s_Dab.Radius, (p_Index, p_X, p_Z) =>
                    {
                        var s_Weight = s_Dab.Falloff(p_X, p_Z);
                        if (s_Weight > 0)
                            s_Heights[p_Index] = s_Heights.GetValueOrDefault(p_Index, p_Map.Samples[p_Index]) + s_Weight * s_Dab.Amount / p_Map.HeightScale;
                    });
            }
        }

        return Quantize(p_Map.Samples, s_Heights, 65535.0, (p_Samples, p_Index, p_Value) => p_Samples[p_Index] = (ushort)p_Value);
    }

    /// <summary>
    /// Adds paint dabs to a mask image, <see cref="TerrainDab.Amount"/> (-1 to 1) of full coverage at the centre.
    /// Returns the number of samples that changed.
    /// </summary>
    public static int PaintMask(TerrainImage p_Mask, IEnumerable<TerrainDab> p_Dabs)
    {
        var s_Coverage = new Dictionary<int, double>();

        foreach (var s_Dab in p_Dabs)
        {
            if (!s_Dab.IsUsable || s_Dab.Amount == 0)
                continue;

            Visit(p_Mask.MinX, p_Mask.MinZ, p_Mask.Spacing, p_Mask.Width, p_Mask.Height,
                s_Dab.X - s_Dab.Radius, s_Dab.Z - s_Dab.Radius, s_Dab.X + s_Dab.Radius, s_Dab.Z + s_Dab.Radius, (p_Index, p_X, p_Z) =>
                {
                    var s_Weight = s_Dab.Falloff(p_X, p_Z);
                    if (s_Weight > 0)
                        s_Coverage[p_Index] = s_Coverage.GetValueOrDefault(p_Index, p_Mask.Samples[p_Index]) + s_Weight * s_Dab.Amount * 255.0;
                });
        }

        return Quantize(p_Mask.Samples, s_Coverage, 255.0, (p_Samples, p_Index, p_Value) => p_Samples[p_Index] = (byte)p_Value);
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

            Visit(p_Image.MinX, p_Image.MinZ, p_Image.Spacing, p_Image.Width, p_Image.Height,
                s_Dab.X - s_Dab.Radius, s_Dab.Z - s_Dab.Radius, s_Dab.X + s_Dab.Radius, s_Dab.Z + s_Dab.Radius, (p_Sample, p_X, p_Z) =>
                {
                    var s_Dx = p_X - s_Dab.X;
                    var s_Dz = p_Z - s_Dab.Z;
                    if (s_Dx * s_Dx + s_Dz * s_Dz >= (double)s_Dab.Radius * s_Dab.Radius || p_Image.Samples[p_Sample] == s_Index)
                        return;

                    p_Image.Samples[p_Sample] = (byte)s_Index;
                    ++s_Changed;
                });
        }

        return s_Changed;
    }

    /// <summary>Calls <paramref name="p_Visit"/> with the index and position of every grid sample inside the box.</summary>
    private static void Visit(double p_MinX, double p_MinZ, double p_Spacing, int p_Width, int p_Height,
        double p_BoxMinX, double p_BoxMinZ, double p_BoxMaxX, double p_BoxMaxZ, Action<int, double, double> p_Visit)
    {
        var s_X0 = System.Math.Max(0, (int)System.Math.Ceiling((p_BoxMinX - p_MinX) / p_Spacing));
        var s_Z0 = System.Math.Max(0, (int)System.Math.Ceiling((p_BoxMinZ - p_MinZ) / p_Spacing));
        var s_X1 = System.Math.Min(p_Width - 1, (int)System.Math.Floor((p_BoxMaxX - p_MinX) / p_Spacing));
        var s_Z1 = System.Math.Min(p_Height - 1, (int)System.Math.Floor((p_BoxMaxZ - p_MinZ) / p_Spacing));

        for (var z = s_Z0; z <= s_Z1; ++z)
            for (var x = s_X0; x <= s_X1; ++x)
                p_Visit(z * p_Width + x, p_MinX + x * p_Spacing, p_MinZ + z * p_Spacing);
    }

    private static int Quantize<T>(T[] p_Samples, Dictionary<int, double> p_Values, double p_Max, Action<T[], int, double> p_Set)
        where T : IEquatable<T>
    {
        var s_Changed = 0;
        foreach (var (s_Index, s_Value) in p_Values)
        {
            var s_Old = p_Samples[s_Index];
            p_Set(p_Samples, s_Index, System.Math.Round(System.Math.Clamp(s_Value, 0.0, p_Max), MidpointRounding.AwayFromZero));
            if (!p_Samples[s_Index].Equals(s_Old))
                ++s_Changed;
        }

        return s_Changed;
    }
}
