using System.Linq;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// One visual layer's mask as an image over the mask tree.
/// </summary>
public static class TerrainMaskImage
{
    private const int c_BorderWidth = 1;

    /// <summary>
    /// The layer's coverage over the mask tree at the finest subtile's sample spacing, cell centred. Each sample
    /// comes from the subtile that is the layer's leaf there, and is 0 where the layer has none.
    /// </summary>
    public static TerrainImage Create(TerrainMaskLayers p_Masks, int p_Layer)
    {
        var s_Interior = p_Masks.TileSamplesPerSide - 2 * c_BorderWidth;
        var s_FinestNode = p_Masks.Nodes.Min(p_N => p_N.MaxX - p_N.MinX);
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

        foreach (var s_Mask in p_Masks.Nodes.SelectMany(p_N => p_N.Layers).Where(p_L => p_L.IsLeaf && p_L.Layer == p_Layer))
        {
            var s_Cell = (double)(s_Mask.MaxX - s_Mask.MinX) / s_Interior;
            Visit(s_Image, s_Mask.MinX, s_Mask.MinZ, s_Mask.MaxX, s_Mask.MaxZ, (p_Index, p_X, p_Z) =>
                s_Image.Samples[p_Index] = System.Math.Max(s_Image.Samples[p_Index], s_Mask.Samples is { } s_Samples
                    ? s_Samples[SampleIndex(s_Mask, s_Cell, p_Masks.TileSamplesPerSide, p_X, p_Z)]
                    : (byte)255));
        }

        return s_Image;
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
}
