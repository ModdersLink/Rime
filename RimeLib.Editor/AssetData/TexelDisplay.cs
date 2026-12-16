namespace RimeLib.Editor.AssetData;

/// <summary>How the texture viewer shows alpha.</summary>
public enum TexelAlphaMode
{
    /// <summary>Texels are transparent where alpha is low, over whatever is drawn behind (a checkerboard).</summary>
    Blend,

    /// <summary>Alpha is ignored: every texel is opaque.</summary>
    Opaque,
}

/// <summary>
/// What the texture viewer shows of decoded texels. Colour values are mapped from
/// [<see cref="Min"/>, <see cref="Max"/>] to 0..1, then scaled by 2^<see cref="Exposure"/>; alpha is
/// used as stored (clamped to 0..1).
/// </summary>
public sealed record TexelDisplayOptions
{
    public bool Red { get; init; } = true;
    public bool Green { get; init; } = true;
    public bool Blue { get; init; } = true;
    public bool Alpha { get; init; } = true;
    public TexelAlphaMode AlphaMode { get; init; } = TexelAlphaMode.Blend;
    public float Min { get; init; }
    public float Max { get; init; } = 1;
    public float Exposure { get; init; }
}

/// <summary>Turns <see cref="DecodedTexels"/> into displayable pixels.</summary>
public static class TexelDisplay
{
    /// <summary>The range a format's values usually span; integer and depth formats are measured instead.</summary>
    public static (float Min, float Max) DefaultRange(DecodedTexels p_Texels) => p_Texels.ValueKind switch
    {
        TexelValueKind.Snorm => (-1, 1),
        TexelValueKind.Uint or TexelValueKind.Depth => MeasureRange(p_Texels),
        _ => (0, 1),
    };

    /// <summary>
    /// The smallest and largest finite value in the colour channels the format holds (only red for depth,
    /// whose green is stencil). (0, 1) when there are none; a single value v gives (v, v + 1).
    /// </summary>
    public static (float Min, float Max) MeasureRange(DecodedTexels p_Texels)
    {
        var s_Channels = p_Texels.ValueKind == TexelValueKind.Depth ? TexelChannels.R : p_Texels.Channels & TexelChannels.Rgb;
        var s_Min = float.PositiveInfinity;
        var s_Max = float.NegativeInfinity;
        var s_Count = p_Texels.Width * p_Texels.Height;

        for (var c = 0; c < 3; ++c)
        {
            if ((s_Channels & (TexelChannels)(1 << c)) == 0)
                continue;

            for (var i = 0; i < s_Count; ++i)
            {
                var v = p_Texels.RgbaF is { } s_F ? s_F[i * 4 + c] : p_Texels.Rgba8![i * 4 + c] / 255f;
                if (!float.IsFinite(v))
                    continue;
                s_Min = MathF.Min(s_Min, v);
                s_Max = MathF.Max(s_Max, v);
            }
        }

        if (s_Min > s_Max)
            return (0, 1);
        return s_Min == s_Max ? (s_Min, s_Min + 1) : (s_Min, s_Max);
    }

    /// <summary>
    /// Pixels for the texels: BGRA, alpha premultiplied, row by row. A format holding only red is
    /// shown as grey; so is a single ticked channel (alpha included), opaque.
    /// </summary>
    public static byte[] ToBgra(DecodedTexels p_Texels, TexelDisplayOptions p_Options, CancellationToken p_Cancel = default)
    {
        var s_Held = p_Texels.Channels;
        var s_Show = (p_Options.Red ? TexelChannels.R : 0) | (p_Options.Green ? TexelChannels.G : 0)
            | (p_Options.Blue ? TexelChannels.B : 0) | (p_Options.Alpha ? TexelChannels.A : 0);
        s_Show &= s_Held;

        // Grey of one channel: the format holds only red, or exactly one channel is ticked.
        var s_GreyChannel = -1;
        if (s_Held == TexelChannels.R)
            s_GreyChannel = (s_Show & TexelChannels.R) != 0 ? 0 : -2;
        else if (System.Numerics.BitOperations.PopCount((uint)s_Show) == 1)
            s_GreyChannel = System.Numerics.BitOperations.TrailingZeroCount((uint)s_Show);

        var s_Blend = p_Options.AlphaMode == TexelAlphaMode.Blend && (s_Show & TexelChannels.A) != 0 && s_GreyChannel == -1;
        var s_Scale = MathF.Pow(2, p_Options.Exposure) / MathF.Max(p_Options.Max - p_Options.Min, 1e-20f);
        var s_Min = p_Options.Min;
        var s_Width = p_Texels.Width;
        var s_Pixels = new byte[s_Width * p_Texels.Height * 4];

        Parallel.For(0, p_Texels.Height, new ParallelOptions { CancellationToken = p_Cancel }, p_Y =>
        {
            Span<float> s_Texel = stackalloc float[4];
            for (var x = 0; x < s_Width; ++x)
            {
                var s_Index = (p_Y * s_Width + x) * 4;
                for (var c = 0; c < 4; ++c)
                    s_Texel[c] = p_Texels.RgbaF is { } s_F ? s_F[s_Index + c] : p_Texels.Rgba8![s_Index + c] / 255f;

                float r, g, b, a = 1;
                if (s_GreyChannel == -2)
                {
                    r = g = b = 0;
                }
                else if (s_GreyChannel >= 0)
                {
                    // Alpha shown alone is a coverage value: it isn't remapped.
                    r = g = b = s_GreyChannel == 3 ? Clamp(s_Texel[3]) : Map(s_Texel[s_GreyChannel]);
                }
                else
                {
                    r = (s_Show & TexelChannels.R) != 0 ? Map(s_Texel[0]) : 0;
                    g = (s_Show & TexelChannels.G) != 0 ? Map(s_Texel[1]) : 0;
                    b = (s_Show & TexelChannels.B) != 0 ? Map(s_Texel[2]) : 0;
                    if (s_Blend)
                        a = Clamp(s_Texel[3]);
                }

                s_Pixels[s_Index] = ToByte(b * a);
                s_Pixels[s_Index + 1] = ToByte(g * a);
                s_Pixels[s_Index + 2] = ToByte(r * a);
                s_Pixels[s_Index + 3] = ToByte(a);
            }
        });

        return s_Pixels;

        float Map(float p_Value) => Clamp((p_Value - s_Min) * s_Scale);
    }

    private static float Clamp(float p_Value) => float.IsNaN(p_Value) ? 0 : System.Math.Clamp(p_Value, 0, 1);

    private static byte ToByte(float p_Value) => (byte)(p_Value * 255 + 0.5f);
}
