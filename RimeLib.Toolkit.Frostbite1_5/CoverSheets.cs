using System.Collections.Concurrent;
using System.Numerics;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// Draws the textures that cover the models. The materials of a house are at different places of the same texture, so they share
/// one as long as they do not lie on each other, as those of a house in another colour do.
/// </summary>
internal sealed class CoverSheets
{
    /// <summary>The triangles of one texel that count. Those of a mirrored wall can lie on each other.</summary>
    private const int c_Depth = 4;

    /// <summary>The texels on a side by which it is seen what lies on each other, and the share of them that may.</summary>
    private const int c_MaskSize = 256;
    private const float c_Shared = 0.01f;

    private readonly Dictionary<LayeredSurface, Lazy<TextureImage>> m_Sheets = [];

    /// <param name="p_Surfaces">All that there are, with all their triangles.</param>
    public CoverSheets(IEnumerable<LayeredSurface> p_Surfaces)
    {
        foreach (var s_Family in p_Surfaces.GroupBy(p_S => p_S.Family))
        {
            var s_Sheets = new List<(bool[] Mask, List<LayeredSurface> Surfaces)>();
            foreach (var s_Surface in s_Family)
            {
                var s_Texels = s_Surface.Texels(c_MaskSize).Select(p_T => p_T.Texel).ToHashSet();
                var s_Sheet = s_Sheets.FirstOrDefault(p_S => s_Texels.Count(p_T => p_S.Mask[p_T]) <= c_Shared * s_Texels.Count);
                if (s_Sheet.Mask == null)
                    s_Sheets.Add(s_Sheet = (new bool[c_MaskSize * c_MaskSize], []));
                s_Sheet.Surfaces.Add(s_Surface);
                foreach (var s_Texel in s_Texels)
                    s_Sheet.Mask[s_Texel] = true;
            }

            foreach (var (_, s_Surfaces) in s_Sheets)
            {
                var s_Image = new Lazy<TextureImage>(() => Draw(s_Surfaces));
                foreach (var s_Surface in s_Surfaces)
                    m_Sheets[s_Surface] = s_Image;
            }
        }
    }

    public TextureImage this[LayeredSurface p_Surface] => m_Sheets[p_Surface].Value;

    private static TextureImage Draw(IReadOnlyList<LayeredSurface> p_Surfaces)
    {
        var s_Size = p_Surfaces.Max(p_S => p_S.Size);
        var s_Texels = new (int Surface, List<(int Triangle, Vector3 Shares)> Triangles)[s_Size * s_Size];
        for (var i = 0; i < p_Surfaces.Count; i++)
        {
            foreach (var (s_At, s_Triangle, s_Shares) in p_Surfaces[i].Texels(s_Size))
            {
                ref var s_Texel = ref s_Texels[s_At];
                if (s_Texel.Triangles == null)
                    s_Texel = (i, new List<(int, Vector3)>(1));
                if (s_Texel.Surface == i && s_Texel.Triangles.Count < c_Depth)
                    s_Texel.Triangles.Add((s_Triangle, s_Shares));
            }
        }

        var s_Colors = new Vector4[s_Size * s_Size];
        var s_Decoded = new ConcurrentDictionary<(TextureImage, int), Lazy<TextureSampler>>();
        var s_Shared = new LayeredSurface.Pixel[p_Surfaces.Count];
        Parallel.For(0, s_Shared.Length, i => s_Shared[i] = p_Surfaces[i].CreatePixel(s_Size, s_Decoded));
        using var s_Pixels = new ThreadLocal<LayeredSurface.Pixel?[]>(() => new LayeredSurface.Pixel?[p_Surfaces.Count]);
        Parallel.For(0, s_Size, y =>
        {
            var s_Own = s_Pixels.Value!;
            for (var i = y * s_Size; i < (y + 1) * s_Size; i++)
            {
                if (s_Texels[i] is ({ } s_Surface, { } s_Triangles))
                    s_Colors[i] = new Vector4(p_Surfaces[s_Surface].Cover(s_Own[s_Surface] ??= new LayeredSurface.Pixel(s_Shared[s_Surface]), s_Triangles), 1);
            }
        });

        Fill(s_Colors, s_Size);
        return LayeredSurface.Picture(s_Colors.Select(p_C => new Vector3(p_C.X, p_C.Y, p_C.Z)), s_Size, s_Size);
    }

    /// <summary>Gives the texels that no triangle covers the colours around them, for the smaller mip levels.</summary>
    private static void Fill(Vector4[] p_Colors, int p_Size)
    {
        if (p_Size == 1)
            return;

        var s_Half = p_Size / 2;
        var s_Smaller = new Vector4[s_Half * s_Half];
        for (var i = 0; i < p_Colors.Length; i++)
            s_Smaller[i / p_Size / 2 * s_Half + i % p_Size / 2] += p_Colors[i];
        for (var i = 0; i < s_Smaller.Length; i++)
            s_Smaller[i] = s_Smaller[i].W > 0 ? s_Smaller[i] / s_Smaller[i].W : Vector4.Zero;
        Fill(s_Smaller, s_Half);
        for (var i = 0; i < p_Colors.Length; i++)
        {
            if (p_Colors[i].W == 0)
                p_Colors[i] = s_Smaller[i / p_Size / 2 * s_Half + i % p_Size / 2];
        }
    }
}
