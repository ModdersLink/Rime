using System.Numerics;
using RimeLib.Math;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Authoring;

/// <summary>Draws an imported level from above, for the map that players see.</summary>
public static class TacticalMap
{
    /// <summary>What stands less than this above the ground is left out, in metres.</summary>
    private const float c_LowestObject = 1.5f;

    /// <summary>The brightness of what is drawn over the ground. Buildings stand out, water and roads are dark.</summary>
    private const float c_Water = 0.08f, c_PavedRoad = 0.16f, c_DirtRoad = 0.62f, c_Roof = 0.95f, c_Prop = 0.6f;

    /// <summary>The mean brightness of the ground, whatever its textures are like.</summary>
    private const float c_Ground = 0.42f;

    /// <summary>Square metres that a building takes at least. Rocks and other things are drawn less brightly.</summary>
    private const float c_BuildingArea = 45;

    /// <summary>Texels of a texture's side that its mean is taken from.</summary>
    private const int c_Samples = 64;

    /// <summary>How bright each channel of a colour is.</summary>
    private static readonly Vector3 s_Brightness = new(0.3f, 0.59f, 0.11f);

    /// <summary>To the light that shows the hills and roofs, from the upper left of the picture.</summary>
    private static readonly Vector3 s_ToLight = Vector3.Normalize(new Vector3(1, 1.6f, 1));

    /// <summary>
    /// The brightness of each pixel, by rows. The top of the picture is at the largest z, its left at the largest x and its middle
    /// at the origin.
    /// </summary>
    /// <param name="p_Side">Pixels of a side.</param>
    /// <param name="p_Metres">Metres of a side.</param>
    public static byte[] Draw(ImportedLevel p_Level, int p_Side, float p_Metres)
    {
        var s_Step = p_Metres / p_Side;
        float At(int p_Pixel) => p_Metres / 2 - (p_Pixel + 0.5f) * s_Step;
        var s_Ground = p_Level.Ground;
        var s_Heights = new float[p_Side * p_Side];
        var s_Picture = new float[p_Side * p_Side];

        Parallel.For(0, p_Side, y =>
        {
            for (var x = 0; x < p_Side; x++)
                s_Heights[y * p_Side + x] = (float)s_Ground.Height(At(x), At(y));
        });

        PaintGround(s_Ground, p_Level.Texture, s_Picture, p_Side, At);
        for (var y = 0; y < p_Side; y++)
        for (var x = 0; x < p_Side; x++)
        {
            float Height(int p_X, int p_Y) => s_Heights[System.Math.Clamp(p_Y, 0, p_Side - 1) * p_Side + System.Math.Clamp(p_X, 0, p_Side - 1)];
            var s_Normal = Vector3.Normalize(new Vector3(Height(x + 1, y) - Height(x - 1, y), 2 * s_Step, Height(x, y + 1) - Height(x, y - 1)));
            s_Picture[y * p_Side + x] *= Shade(s_Normal);
        }

        if (s_Ground.Water is { } s_Water)
        {
            Vector3 Point(int i) => new(s_Water.Vertices[i].X, s_Water.Height, s_Water.Vertices[i].Y);
            for (var i = 0; i + 2 < s_Water.Indices.Length; i += 3)
                Fill(Point(s_Water.Indices[i]), Point(s_Water.Indices[i + 1]), Point(s_Water.Indices[i + 2]), p_Side, p_Metres, (p_Pixel, p_Height) =>
                {
                    if (s_Heights[p_Pixel] < p_Height)
                        (s_Picture[p_Pixel], s_Heights[p_Pixel]) = (c_Water, p_Height);
                });
        }

        foreach (var s_Road in s_Ground.Decals.Where(p_D => p_D.Kind != DecalKind.Mark).OrderBy(p_D => p_D.Kind == DecalKind.PavedRoad))
            for (var i = 0; i + 2 < s_Road.Indices.Length; i += 3)
            {
                var (a, b, c) = (s_Road.Vertices[s_Road.Indices[i]], s_Road.Vertices[s_Road.Indices[i + 1]], s_Road.Vertices[s_Road.Indices[i + 2]]);
                var s_Opacity = (a.Opacity + b.Opacity + c.Opacity) / 3;
                Fill(a.Position, b.Position, c.Position, p_Side, p_Metres, (p_Pixel, _) =>
                    s_Picture[p_Pixel] = StableMath.Lerp(s_Picture[p_Pixel], s_Road.Kind == DecalKind.PavedRoad ? c_PavedRoad : c_DirtRoad, s_Opacity));
            }

        // The highest of the models counts, so the roofs are drawn first in a buffer of heights.
        var s_Tops = new float[p_Side * p_Side];
        Array.Fill(s_Tops, float.MinValue);
        var s_Roofs = new float[p_Side * p_Side];
        var s_Areas = p_Level.Models.Select(Area).ToArray();
        foreach (var s_Placement in p_Level.Placements)
        {
            var s_Model = p_Level.Models[s_Placement.Model];
            var s_Brightness = s_Areas[s_Placement.Model] < c_BuildingArea ? c_Prop : c_Roof;
            foreach (var s_Subset in s_Model.Lods.Count == 0 ? [] : s_Model.Whole(s_Model.Lods.Count - 1))
            {
                // Leaves, fences and wires would only clutter the map.
                if (s_Model.Materials[s_Subset.Material].IsAlphaTested)
                    continue;

                var s_Points = Array.ConvertAll(s_Subset.Positions, p_P => StableMath.Transform(p_P, s_Placement.Transform));
                for (var i = 0; i + 2 < s_Subset.Indices.Length; i += 3)
                {
                    var (a, b, c) = (s_Points[s_Subset.Indices[i]], s_Points[s_Subset.Indices[i + 1]], s_Points[s_Subset.Indices[i + 2]]);
                    var s_Normal = Vector3.Cross(b - a, c - a);
                    if (s_Normal.Y < 0)
                        s_Normal = -s_Normal;
                    if (s_Normal.LengthSquared() < 1e-12f)
                        continue;

                    var s_Shade = s_Brightness * Shade(Vector3.Normalize(s_Normal));
                    Fill(a, b, c, p_Side, p_Metres, (p_Pixel, p_Height) =>
                    {
                        if (p_Height > s_Tops[p_Pixel])
                            (s_Tops[p_Pixel], s_Roofs[p_Pixel]) = (p_Height, s_Shade);
                    });
                }
            }
        }

        return s_Picture.Select((p_Value, i) =>
            (byte)System.Math.Round(255 * System.Math.Clamp(s_Tops[i] > s_Heights[i] + c_LowestObject ? s_Roofs[i] : p_Value, 0, 1))).ToArray();
    }

    /// <summary>The square metres of the box around a model, seen from above.</summary>
    private static float Area(ImportedModel p_Model)
    {
        var s_Points = (p_Model.Lods.Count == 0 ? [] : p_Model.Whole(p_Model.Lods.Count - 1)).SelectMany(p_S => p_S.Positions).ToList();
        return s_Points.Count == 0 ? 0 : (s_Points.Max(p_P => p_P.X) - s_Points.Min(p_P => p_P.X)) * (s_Points.Max(p_P => p_P.Z) - s_Points.Min(p_P => p_P.Z));
    }

    /// <summary>One for what lies level.</summary>
    private static float Shade(Vector3 p_Normal) => System.Math.Clamp(0.35f + 0.65f * Vector3.Dot(p_Normal, s_ToLight) / s_ToLight.Y, 0.25f, 1.5f);

    private static void PaintGround(ImportedGround p_Ground, Func<string, TextureImage> p_Texture, float[] p_Picture, int p_Side, Func<int, float> p_At)
    {
        if (p_Ground.Cover is not { } s_Cover)
        {
            Array.Fill(p_Picture, c_Ground);
            return;
        }

        var s_Layers = s_Cover.Layers.Select(p_L => Brightness(p_Texture(p_L.Texture))).ToArray();
        Parallel.For(0, p_Side, y =>
        {
            var s_Shares = new float[s_Layers.Length];
            for (var x = 0; x < p_Side; x++)
            {
                if (s_Cover.Color is { } s_Color)
                {
                    // The eye sees about the square root of the light.
                    p_Picture[y * p_Side + x] = MathF.Sqrt(Vector3.Dot(s_Color(p_At(x), p_At(y)), s_Brightness));
                    continue;
                }

                s_Cover.Shares(p_At(x), p_At(y), s_Shares);
                for (var i = 0; i < s_Shares.Length; i++)
                    p_Picture[y * p_Side + x] += s_Shares[i] * s_Layers[i];
            }
        });

        // The layers often are about as bright. Their differences are stretched, or none of them would be seen.
        var s_Mean = p_Picture.Average();
        for (var i = 0; i < p_Picture.Length; i++)
            p_Picture[i] = System.Math.Clamp(c_Ground * (1 + 2 * (p_Picture[i] / s_Mean - 1)), 0.7f * c_Ground, 1.5f * c_Ground);
    }

    /// <summary>The mean brightness of a texture as the eye sees it.</summary>
    private static float Brightness(TextureImage p_Image)
    {
        var s_Sampler = new TextureSampler(p_Image);
        var s_Sum = 0f;
        for (var i = 0; i < c_Samples * c_Samples; i++)
        {
            var s_Color = s_Sampler.Raw((i % c_Samples + 0.5f) / c_Samples, (i / c_Samples + 0.5f) / c_Samples);
            s_Sum += Vector3.Dot(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), s_Brightness);
        }

        return s_Sum / (c_Samples * c_Samples);
    }

    /// <summary>Gives the pixels whose middle is in a triangle, seen from above, with the height of it there.</summary>
    private static void Fill(Vector3 a, Vector3 b, Vector3 c, int p_Side, float p_Metres, Action<int, float> p_Pixel)
    {
        Vector3 Pixels(Vector3 p_Point) => new((p_Metres / 2 - p_Point.X) * p_Side / p_Metres - 0.5f, (p_Metres / 2 - p_Point.Z) * p_Side / p_Metres - 0.5f, p_Point.Y);
        (a, b, c) = (Pixels(a), Pixels(b), Pixels(c));
        var s_Area = (b.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (b.Y - a.Y);
        if (System.Math.Abs(s_Area) < 1e-6f)
            return;

        var (s_Min, s_Max) = (Vector3.Min(a, Vector3.Min(b, c)), Vector3.Max(a, Vector3.Max(b, c)));
        var (s_Left, s_Right) = ((int)MathF.Ceiling(System.Math.Max(s_Min.X, 0)), (int)MathF.Floor(System.Math.Min(s_Max.X, p_Side - 1)));
        var (s_Top, s_Bottom) = ((int)MathF.Ceiling(System.Math.Max(s_Min.Y, 0)), (int)MathF.Floor(System.Math.Min(s_Max.Y, p_Side - 1)));
        for (var y = s_Top; y <= s_Bottom; y++)
        for (var x = s_Left; x <= s_Right; x++)
        {
            var u = ((x - a.X) * (c.Y - a.Y) - (c.X - a.X) * (y - a.Y)) / s_Area;
            var v = ((b.X - a.X) * (y - a.Y) - (x - a.X) * (b.Y - a.Y)) / s_Area;
            if (u >= 0 && v >= 0 && u + v <= 1)
                p_Pixel(y * p_Side + x, a.Z + u * (b.Z - a.Z) + v * (c.Z - a.Z));
        }
    }
}
