using System;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace RimeLib.Texture.Images;

/// <summary>
/// The BC1 compression the engine uses for colour tree tiles: with
/// the ISPC texture compressor off it is NVTT's DXT1 compressor (Quality_Production; NVTT's default
/// colour weights 1, 1, 1). NVTT's source is not in the engine tree; this follows its structure from memory: 4x4 blocks in
/// rows (partial blocks repeat edge texels); a block of one colour (alpha ignored) goes to
/// NVTT's single-colour path (endpoints from per-channel optimal tables, all indices 2, swapped into 4-colour order); any
/// other block to squish's cluster fit over the block's distinct colours, 3-colour mode tried first and 4-colour kept if
/// strictly better (libsquish ClusterFit with a single ordering, power-iteration principal axis, uniform metric).
/// </summary>
public static class BlockCompressor
{
    private static readonly byte[] s_Expand5 = Enumerable.Range(0, 32).Select(i => (byte)((i << 3) | (i >> 2))).ToArray();
    private static readonly byte[] s_Expand6 = Enumerable.Range(0, 64).Select(i => (byte)((i << 2) | (i >> 4))).ToArray();
    private static readonly byte[] s_OMatch5 = PrepareOptTable(s_Expand5);
    private static readonly byte[] s_OMatch6 = PrepareOptTable(s_Expand6);

    private static int Mul8Bit(int a, int b)
    {
        var t = a * b + 128;
        return (t + (t >> 8)) >> 8;
    }

    // the single-colour tables (Fabian Giesen's method, as in stb_dxt's stb__PrepareOptTable): for each 8-bit value the
    // endpoint pair (max, min) whose 2/3-1/3 interpolation is nearest
    private static byte[] PrepareOptTable(byte[] p_Expand)
    {
        var s_Table = new byte[512];
        for (var i = 0; i < 256; ++i)
        {
            var s_BestErr = 256;
            for (var mn = 0; mn < p_Expand.Length; ++mn)
            {
                for (var mx = 0; mx < p_Expand.Length; ++mx)
                {
                    int s_Mine = p_Expand[mn], s_Maxe = p_Expand[mx];
                    var s_Err = System.Math.Abs(s_Maxe + Mul8Bit(s_Mine - s_Maxe, 0x55) - i);
                    if (s_Err < s_BestErr)
                    {
                        s_Table[i * 2] = (byte)mx;
                        s_Table[i * 2 + 1] = (byte)mn;
                        s_BestErr = s_Err;
                    }
                }
            }
        }
        return s_Table;
    }

    /// <summary>Compresses an image of B, G, R, A samples (the colour pipeline's layout) into BC1 blocks in rows.</summary>
    public static byte[] CompressBc1Bgra(byte[] p_Bgra, int p_Width, int p_Height)
    {
        var s_BlocksX = (p_Width + 3) / 4;
        var s_BlocksY = (p_Height + 3) / 4;
        var s_Out = new byte[s_BlocksX * s_BlocksY * 8];
        var s_Rgb = new byte[16 * 3];
        // partial blocks repeat texels
        int[] s_Remainder = { 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 1, 2, 0, 1, 2, 3 };
        for (var by = 0; by < s_BlocksY; ++by)
        {
            for (var bx = 0; bx < s_BlocksX; ++bx)
            {
                var x = bx * 4;
                var y = by * 4;
                var s_Bw = System.Math.Min(p_Width - x, 4);
                var s_Bh = System.Math.Min(p_Height - y, 4);
                for (var i = 0; i < 4; ++i)
                {
                    var s_Y = y + s_Remainder[(s_Bh - 1) * 4 + i];
                    for (var e = 0; e < 4; ++e)
                    {
                        var s_X = x + s_Remainder[(s_Bw - 1) * 4 + e];
                        var s_Src = (s_X + s_Y * p_Width) * 4;
                        var s_Dst = (e + i * 4) * 3;
                        s_Rgb[s_Dst] = p_Bgra[s_Src + 2];
                        s_Rgb[s_Dst + 1] = p_Bgra[s_Src + 1];
                        s_Rgb[s_Dst + 2] = p_Bgra[s_Src];
                    }
                }
                CompressBlock(s_Rgb, s_Out.AsSpan((bx + by * s_BlocksX) * 8, 8));
            }
        }
        return s_Out;
    }

    /// <summary>
    /// One block: 16 samples of R, G, B in rows. The colours of a BC3 block need <paramref name="p_FourColors"/>, because
    /// a BC3 block has no 3-colour mode.
    /// </summary>
    public static void CompressBlock(ReadOnlySpan<byte> p_Rgb, Span<byte> p_Block, bool p_FourColors = false)
    {
        if (p_Rgb[3..48].SequenceEqual(p_Rgb[..45]))
            CompressSingleColor(p_Rgb[0], p_Rgb[1], p_Rgb[2], p_Block);
        else
            CompressClusterFit(p_Rgb, p_Block, p_FourColors);
    }

    // single-colour block: optimal endpoints from tables
    private static void CompressSingleColor(byte r, byte g, byte b, Span<byte> p_Block)
    {
        var s_Col0 = (ushort)((s_OMatch5[r * 2] << 11) | (s_OMatch6[g * 2] << 5) | s_OMatch5[b * 2]);
        var s_Col1 = (ushort)((s_OMatch5[r * 2 + 1] << 11) | (s_OMatch6[g * 2 + 1] << 5) | s_OMatch5[b * 2 + 1]);
        var s_Indices = 0xaaaaaaaau;
        if (s_Col0 < s_Col1)
        {
            (s_Col0, s_Col1) = (s_Col1, s_Col0);
            s_Indices ^= 0x55555555;
        }
        WriteBlock(s_Col0, s_Col1, s_Indices, p_Block);
    }

    private static void WriteBlock(int p_A, int p_B, uint p_Indices, Span<byte> p_Block)
    {
        p_Block[0] = (byte)p_A; p_Block[1] = (byte)(p_A >> 8);
        p_Block[2] = (byte)p_B; p_Block[3] = (byte)(p_B >> 8);
        p_Block[4] = (byte)p_Indices; p_Block[5] = (byte)(p_Indices >> 8);
        p_Block[6] = (byte)(p_Indices >> 16); p_Block[7] = (byte)(p_Indices >> 24);
    }

    // I, J and K split the ordered colours: up to I the start colour, up to J and up to K the colours between (J is K with
    // three colours), then the end colour
    private readonly record struct Fit(float Error, Vector4 Start, Vector4 End, int I, int J, int K, bool FourColors);

    private static readonly Vector4 s_Grid = new(31, 63, 31, 1);
    private static readonly Vector4 s_GridRcp = Vector4.One / s_Grid;

    private static void CompressClusterFit(ReadOnlySpan<byte> p_Rgb, Span<byte> p_Block, bool p_FourColors)
    {
        // squish's colour set: the distinct colours, weighted by count
        Span<Vector4> s_Colors = stackalloc Vector4[16];
        Span<float> s_Weights = stackalloc float[16];
        Span<int> s_Remap = stackalloc int[16];
        var s_Count = 0;
        for (var i = 0; i < 16; ++i)
        {
            var s_Color = new Vector4(p_Rgb[i * 3], p_Rgb[i * 3 + 1], p_Rgb[i * 3 + 2], 255) / 255;
            var s_Index = s_Colors[..s_Count].IndexOf(s_Color);
            if (s_Index < 0)
            {
                s_Index = s_Count++;
                s_Colors[s_Index] = s_Color;
            }
            ++s_Weights[s_Index];
            s_Remap[i] = s_Index;
        }
        s_Colors = s_Colors[..s_Count];

        var s_Axis = PrincipalAxis(s_Colors, s_Weights);
        Span<float> s_Dps = stackalloc float[s_Count];
        Span<int> s_Order = stackalloc int[s_Count];
        for (var i = 0; i < s_Count; ++i)
        {
            var s_Scaled = s_Colors[i] * s_Axis;
            s_Dps[i] = s_Scaled.X + s_Scaled.Y + s_Scaled.Z;
            s_Order[i] = i;
            // stable sort
            for (var j = i; j > 0 && s_Dps[s_Order[j]] < s_Dps[s_Order[j - 1]]; --j)
                (s_Order[j], s_Order[j - 1]) = (s_Order[j - 1], s_Order[j]);
        }

        // each colour times its weight, with the weight in W
        Span<Vector4> s_Points = stackalloc Vector4[s_Count];
        var s_Sum = Vector4.Zero;
        for (var i = 0; i < s_Count; ++i)
        {
            s_Points[i] = s_Colors[s_Order[i]] * s_Weights[s_Order[i]];
            s_Sum += s_Points[i];
        }

        var s_Best = new Fit { Error = float.MaxValue };
        if (!p_FourColors)
            FitThreeColors(s_Points, s_Sum, ref s_Best);
        FitFourColors(s_Points, s_Sum, ref s_Best);

        var s_Indices = 0u;
        for (var i = 0; i < 16; ++i)
        {
            var s_Position = s_Order.IndexOf(s_Remap[i]);
            var s_Index = s_Position < s_Best.I ? 0u : s_Position < s_Best.J ? 2u : s_Position < s_Best.K ? 3u : 1u;
            s_Indices |= s_Index << (2 * i);
        }

        // a decoder takes four colours when the first endpoint is the greater
        int a = PackTo565(s_Best.Start), b = PackTo565(s_Best.End);
        if (s_Best.FourColors ? a < b : a > b)
        {
            (a, b) = (b, a);
            // 0 and 1 change places, and with four colours 2 and 3 too
            s_Indices ^= s_Best.FourColors ? 0x55555555 : ~(s_Indices >> 1) & 0x55555555;
        }
        else if (s_Best.FourColors && a == b)
        {
            s_Indices = 0;
        }
        WriteBlock(a, b, s_Indices, p_Block);
    }

    // the principal component of the weighted covariance, by power iteration
    private static Vector4 PrincipalAxis(ReadOnlySpan<Vector4> p_Colors, ReadOnlySpan<float> p_Weights)
    {
        var s_Mean = Vector4.Zero;
        for (var i = 0; i < p_Colors.Length; ++i)
            s_Mean += p_Weights[i] * p_Colors[i];
        s_Mean /= 16;

        Vector4 s_ColumnX = Vector4.Zero, s_ColumnY = Vector4.Zero, s_ColumnZ = Vector4.Zero;
        for (var i = 0; i < p_Colors.Length; ++i)
        {
            var s_Offset = p_Colors[i] - s_Mean;
            var s_Weighted = p_Weights[i] * s_Offset;
            s_ColumnX += s_Offset.X * s_Weighted;
            s_ColumnY += s_Offset.Y * s_Weighted;
            s_ColumnZ += s_Offset.Z * s_Weighted;
        }
        // squish keeps one half of the matrix; the other half is rounded differently
        s_ColumnY.X = s_ColumnX.Y;
        s_ColumnZ.X = s_ColumnX.Z;
        s_ColumnZ.Y = s_ColumnY.Z;

        var s_Axis = Vector4.One;
        for (var i = 0; i < 8; ++i)
        {
            var s_Next = s_ColumnX * s_Axis.X + s_ColumnY * s_Axis.Y + s_ColumnZ * s_Axis.Z;
            var s_Largest = MathF.Max(s_Next.X, MathF.Max(s_Next.Y, s_Next.Z));
            if (s_Largest == 0)
                break;
            s_Axis = s_Next * (1 / s_Largest);
        }
        return s_Axis;
    }

    private static void FitThreeColors(ReadOnlySpan<Vector4> p_Points, Vector4 p_Sum, ref Fit p_Best)
    {
        var s_Half = new Vector4(0.5f, 0.5f, 0.5f, 0.25f);

        var s_Part0 = Vector4.Zero;
        for (var i = 0; i < p_Points.Length; ++i)
        {
            var s_Part1 = i == 0 ? p_Points[0] : Vector4.Zero;
            for (var j = System.Math.Max(i, 1); j <= p_Points.Length; ++j)
            {
                var s_Part2 = p_Sum - s_Part1 - s_Part0;
                var s_Alpha = s_Part1 * s_Half + s_Part0;
                var s_Beta = s_Part1 * s_Half + s_Part2;
                var s_Error = Solve(s_Alpha, s_Beta, s_Part1.W * 0.25f, out var s_Start, out var s_End);
                if (s_Error < p_Best.Error)
                    p_Best = new Fit(s_Error, s_Start, s_End, i, j, j, false);

                if (j < p_Points.Length)
                    s_Part1 += p_Points[j];
            }
            s_Part0 += p_Points[i];
        }
    }

    private static void FitFourColors(ReadOnlySpan<Vector4> p_Points, Vector4 p_Sum, ref Fit p_Best)
    {
        var s_Third = new Vector4(1.0f / 3.0f, 1.0f / 3.0f, 1.0f / 3.0f, 1.0f / 9.0f);
        var s_TwoThirds = new Vector4(2.0f / 3.0f, 2.0f / 3.0f, 2.0f / 3.0f, 4.0f / 9.0f);

        var s_Part0 = Vector4.Zero;
        for (var i = 0; i < p_Points.Length; ++i)
        {
            var s_Part1 = Vector4.Zero;
            for (var j = i; j <= p_Points.Length; ++j)
            {
                var s_Part2 = j == 0 ? p_Points[0] : Vector4.Zero;
                for (var k = System.Math.Max(j, 1); k <= p_Points.Length; ++k)
                {
                    var s_Part3 = p_Sum - s_Part2 - s_Part1 - s_Part0;
                    var s_Alpha = s_Part2 * s_Third + (s_Part1 * s_TwoThirds + s_Part0);
                    var s_Beta = s_Part1 * s_Third + (s_Part2 * s_TwoThirds + s_Part3);
                    var s_Error = Solve(s_Alpha, s_Beta, 2.0f / 9.0f * (s_Part1.W + s_Part2.W), out var s_Start, out var s_End);
                    if (s_Error < p_Best.Error)
                        p_Best = new Fit(s_Error, s_Start, s_End, i, j, k, true);

                    if (k < p_Points.Length)
                        s_Part2 += p_Points[k];
                }

                if (j < p_Points.Length)
                    s_Part1 += p_Points[j];
            }
            s_Part0 += p_Points[i];
        }
    }

    // the least-squares endpoints for the sums (with the sum of the squared weights in W), clamped and snapped to the 565
    // grid; returns the error without its constant term
    private static float Solve(Vector4 p_Alpha, Vector4 p_Beta, float p_AlphaBeta, out Vector4 p_Start, out Vector4 p_End)
    {
        var s_Factor = 1 / (p_Alpha.W * p_Beta.W - p_AlphaBeta * p_AlphaBeta);
        var a = Snap((p_Alpha * p_Beta.W - p_Beta * p_AlphaBeta) * s_Factor);
        var b = Snap((p_Beta * p_Alpha.W - p_Alpha * p_AlphaBeta) * s_Factor);
        p_Start = a;
        p_End = b;

        var e1 = a * a * p_Alpha.W + b * b * p_Beta.W;
        var e2 = a * b * p_AlphaBeta - a * p_Alpha;
        var s_Error = 2 * (e2 - b * p_Beta) + e1;
        return s_Error.X + s_Error.Y + s_Error.Z;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector4 Snap(Vector4 p_Color)
    {
        // the comparison also turns NaN into zero
        p_Color = Vector4.ConditionalSelect(Vector4.GreaterThan(p_Color, Vector4.Zero), p_Color, Vector4.Zero);
        p_Color = Vector4.MinNative(p_Color, Vector4.One);
        return Vector4.Truncate(s_Grid * p_Color + new Vector4(0.5f)) * s_GridRcp;
    }

    private static int PackTo565(Vector4 p_Color)
    {
        var s_Levels = s_Grid * p_Color + new Vector4(0.5f);
        return ((int)s_Levels.X << 11) | ((int)s_Levels.Y << 5) | (int)s_Levels.Z;
    }
}
