using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using ant;

namespace RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;

/// <summary>
/// Writes keys as a Vbr clip. The engine's compressor makes other choices (it also adds slow curves), but its decoder reads
/// both streams the same way.
/// </summary>
public static class VbrEncoder
{
    /// <summary>
    /// The error that a value may have, as a part of the range of its kind. For a vector it is also the largest error in
    /// metres, so that a joint far away does not take the precision of the others. The engine's compressor uses 0.0042 of the
    /// range. A block that cannot keep the limit gets the finest scale.
    /// </summary>
    public const float DefaultErrorLimit = 0.0005f;

    const int c_MaxPaletteSize = 256;
    const int c_MaxScale = 255;

    // The decoder's table is not a pure cosine transform (VbrCodec.Cosine), so each kind of lane has its own inverse.
    static readonly double[][] c_FirstLaneInverse = Inverse(0);
    static readonly double[][] c_OtherLaneInverse = Inverse(1);

    /// <summary>One component of an animated channel: its coefficients in every block.</summary>
    sealed class Component(bool p_IsRotation, int p_Lane, float p_ErrorLimit, float[][] p_Values)
    {
        public float ErrorLimit => p_ErrorLimit;
        public bool IsRotation => p_IsRotation;
        public int Lane => p_Lane;
        public float[][] Coefficients { get; } = p_Values.Select(p_Block => Transform(p_Block, p_Lane)).ToArray();
        public int[][] Quantized { get; } = new int[p_Values.Length][];
    }

    /// <summary>
    /// The largest error of an animated vector in the game. The game's decoder uses the processor's approximate reciprocal,
    /// which scales the distance from the middle of the range by about 1 + 1/4096.
    /// </summary>
    public static float GameVectorError(VbrAnimationAsset p_Clip) => (p_Clip.Vec3Max - p_Clip.Vec3Min) / 2 / 4096;

    /// <summary>
    /// Replaces the keys of a clip. The values are [key][channel]: rotations, then vectors, then floats. The key times are
    /// different whole frames, from 0 on.
    /// </summary>
    public static void Write(VbrAnimationAsset p_Clip, float[] p_KeyTimes, Vector4[][] p_Values, int p_Rotations, int p_Vectors,
        float p_ErrorLimit = DefaultErrorLimit)
    {
        var s_HasKey = KeyFrames(p_KeyTimes);
        var s_Channels = p_Values[0].Length;
        var s_VectorEnd = p_Rotations + p_Vectors;
        var s_IsConstant = Enumerable.Range(0, s_Channels).Select(i => p_Values.All(p_Key => p_Key[i].Equals(p_Values[0][i]))).ToArray();

        p_Clip.NumKeys = (ushort)p_Values.Length;
        (p_Clip.QuatMin, p_Clip.QuatMax) = Window(p_Values, 0, p_Rotations, 4);
        (p_Clip.Vec3Min, p_Clip.Vec3Max) = Window(p_Values, p_Rotations, s_VectorEnd, 3);
        (p_Clip.FloatMin, p_Clip.FloatMax) = Window(p_Values, s_VectorEnd, s_Channels, 1);
        (p_Clip.TrajMin, p_Clip.TrajMax) = (p_Clip.Vec3Min, p_Clip.Vec3Max);

        var s_Palette = new List<float>();
        var s_Constants = new List<byte>();
        var s_Components = new List<Component>();
        var s_AnimatedFloats = 0;

        for (var i = 0; i < s_Channels; i++)
        {
            var (s_Size, s_Min, s_Max) = i < p_Rotations ? (4, p_Clip.QuatMin, p_Clip.QuatMax)
                : i < s_VectorEnd ? (3, p_Clip.Vec3Min, p_Clip.Vec3Max)
                : (1, p_Clip.FloatMin, p_Clip.FloatMax);
            var s_ErrorLimit = s_Size == 3 ? p_ErrorLimit / System.Math.Max(1, s_Max - s_Min) : p_ErrorLimit;

            float Normalized(int p_Key, int p_Component) => s_Max == s_Min ? 0 : (p_Values[p_Key][i][p_Component] - s_Min) / (s_Max - s_Min);

            if (s_IsConstant[i])
            {
                var s_Entries = Enumerable.Range(0, s_Size).Select(c => Entry(s_Palette, Normalized(0, c))).ToArray();
                s_IsConstant[i] = s_Entries.All(p_Entry => p_Entry >= 0);

                if (s_IsConstant[i])
                {
                    s_Constants.AddRange(s_Entries.Select(p_Entry => (byte)p_Entry));
                    continue;
                }
            }

            for (var c = 0; c < s_Size; c++)
            {
                var s_Keys = Enumerable.Range(0, p_Values.Length).Select(p_Key => Normalized(p_Key, c)).ToArray();

                if (s_Keys.Any(float.IsNaN))
                    throw new InvalidDataException($"The animated channel {i} has a value that is not a number.");

                s_Components.Add(new Component(i < p_Rotations, s_Size == 1 ? s_AnimatedFloats++ % 4 : c, s_ErrorLimit, Blocks(s_Keys)));
            }
        }

        p_Clip.ConstQuaternionCount = (ushort)s_IsConstant[..p_Rotations].Count(p_Constant => p_Constant);
        p_Clip.ConstVector3Count = (ushort)s_IsConstant[p_Rotations..s_VectorEnd].Count(p_Constant => p_Constant);
        p_Clip.ConstFloatCount = (ushort)s_IsConstant[s_VectorEnd..].Count(p_Constant => p_Constant);
        p_Clip.QuaternionCount = (ushort)(p_Rotations - p_Clip.ConstQuaternionCount);
        p_Clip.Vector3Count = (ushort)(p_Vectors - p_Clip.ConstVector3Count);
        p_Clip.FloatCount = (ushort)(s_Channels - s_VectorEnd - p_Clip.ConstFloatCount);

        // A coefficient has at most 15 bits, and the decoder's fast reader takes at most 128 bits for a component. The smallest
        // scale that keeps both gives the finest steps.
        var s_Largest = s_Components.SelectMany(p_Component => p_Component.Coefficients).SelectMany(p_Block => p_Block)
            .Select(System.Math.Abs).DefaultIfEmpty().Max();
        p_Clip.Dct = System.Math.Max(s_Largest * 0.7f, 0.001f);
        var (s_Scales, s_Counts) = Quantize(p_Clip, s_Components);

        while (s_Counts.Any(p_Counts => p_Counts.Max() > 15 || p_Counts.Sum(p_Bits => p_Bits + 2) > 128))
        {
            p_Clip.Dct *= 1.2f;
            (s_Scales, s_Counts) = Quantize(p_Clip, s_Components);
        }

        var s_Blocks = s_Scales.Select((p_Scale, i) => Block(s_Components, s_Counts, i, p_Scale)).ToArray();

        var s_KeyTimes = s_HasKey.All(p_HasKey => p_HasKey) ? [] : Runs(s_HasKey);
        var s_ChannelMap = s_Constants.Count == 0 ? [] : Runs(s_IsConstant.Select(p_Constant => !p_Constant));
        var s_HasConstantTrajectory = p_Vectors > 0 && s_IsConstant[p_Rotations];

        p_Clip.Flags = (ushort)(VbrFlags.FastBitDecoder | (VbrFlags)p_Clip.Flags & VbrFlags.Cycle
            | (s_KeyTimes.Length == 0 ? VbrFlags.NoKeyTimes : 0)
            | (s_Constants.Count == 0 ? VbrFlags.NoChannelMap : 0)
            | (s_HasConstantTrajectory ? VbrFlags.ConstantTrajectory : 0));
        p_Clip.KeyTimeSize = (ushort)s_KeyTimes.Length;
        p_Clip.ConstChanMapSize = (ushort)s_ChannelMap.Length;
        p_Clip.ConstPaletteSize = (ushort)s_Palette.Count;
        p_Clip.ConstantPalette = s_Palette;
        p_Clip.VectorOffsetSize = p_Clip.FloatOffsetSize = 0;
        p_Clip.VectorOffsetScale = p_Clip.FloatOffsetScale = 0;
        p_Clip.FrameBlockSizes = s_Blocks.Select(p_Block => checked((ushort)p_Block.Length)).ToList();
        p_Clip.Data =
        [
            .. s_KeyTimes,
            .. s_Constants,
            .. s_ChannelMap,
            .. s_Counts.SelectMany(p_Counts => p_Counts.Chunk(2)).Select(p_Pair => (byte)(p_Pair[0] | p_Pair[1] << 4)),
            .. s_Blocks.SelectMany(p_Block => p_Block),
        ];
    }

    static (float Min, float Max) Window(Vector4[][] p_Values, int p_From, int p_To, int p_Size)
    {
        var (s_Min, s_Max) = (float.PositiveInfinity, float.NegativeInfinity);

        foreach (var s_Key in p_Values)
        {
            for (var i = p_From; i < p_To; i++)
            {
                for (var c = 0; c < p_Size; c++)
                {
                    s_Min = float.MinNumber(s_Min, s_Key[i][c]);
                    s_Max = float.MaxNumber(s_Max, s_Key[i][c]);
                }
            }
        }

        return s_Min <= s_Max ? (s_Min, s_Max) : (0, 0);
    }

    /// <summary>The keys of each block. The last block holds the last 8 keys. A clip of fewer keys repeats its last one.</summary>
    static float[][] Blocks(float[] p_Keys)
    {
        var s_LastStart = System.Math.Max(0, p_Keys.Length - VbrCodec.BlockKeys);

        return Enumerable.Range(0, (p_Keys.Length + VbrCodec.BlockKeys - 1) / VbrCodec.BlockKeys)
            .Select(p_Block => System.Math.Min(p_Block * VbrCodec.BlockKeys, s_LastStart))
            .Select(p_Start => Enumerable.Range(p_Start, VbrCodec.BlockKeys).Select(i => p_Keys[System.Math.Min(i, p_Keys.Length - 1)]).ToArray())
            .ToArray();
    }

    static float[] Transform(float[] p_Keys, int p_Lane)
    {
        var s_Inverse = p_Lane == 0 ? c_FirstLaneInverse : c_OtherLaneInverse;
        return s_Inverse.Select(p_Row => (float)p_Row.Zip(p_Keys, (p_Weight, p_Key) => p_Weight * (p_Key - 0.5)).Sum()).ToArray();
    }

    /// <summary>The inverse of the matrix of VbrCodec.Cosine, by Gauss-Jordan elimination.</summary>
    static double[][] Inverse(int p_Lane)
    {
        const int c_Size = VbrCodec.BlockKeys;
        var s_Rows = Enumerable.Range(0, c_Size).Select(p_Key => Enumerable.Range(0, 2 * c_Size)
            .Select(i => i < c_Size ? VbrCodec.Cosine(p_Key, i, p_Lane) : i - c_Size == p_Key ? 1.0 : 0.0).ToArray()).ToArray();

        for (var i = 0; i < c_Size; i++)
        {
            var s_Pivot = Enumerable.Range(i, c_Size - i).MaxBy(p_Row => System.Math.Abs(s_Rows[p_Row][i]));
            (s_Rows[i], s_Rows[s_Pivot]) = (s_Rows[s_Pivot], s_Rows[i]);
            s_Rows[i] = s_Rows[i].Select(p_Value => p_Value / s_Rows[i][i]).ToArray();

            for (var s_Row = 0; s_Row < c_Size; s_Row++)
            {
                if (s_Row != i)
                    s_Rows[s_Row] = s_Rows[s_Row].Zip(s_Rows[i], (p_Value, p_Other) => p_Value - p_Other * s_Rows[s_Row][i]).ToArray();
            }
        }

        return s_Rows.Select(p_Row => p_Row[c_Size..]).ToArray();
    }

    /// <summary>Finds the scales of every block and the number of bits of every coefficient.</summary>
    static ((byte Rotation, byte Other)[] Scales, int[][] Counts) Quantize(VbrAnimationAsset p_Clip, List<Component> p_Components)
    {
        var s_Rotations = p_Components.Where(p_Component => p_Component.IsRotation).ToList();
        var s_Others = p_Components.Where(p_Component => !p_Component.IsRotation).ToList();
        var s_Scales = Enumerable.Range(0, (p_Clip.NumKeys + VbrCodec.BlockKeys - 1) / VbrCodec.BlockKeys)
            .Select(i => (LargestScale(p_Clip.Dct, s_Rotations, i), LargestScale(p_Clip.Dct, s_Others, i)))
            .ToArray();
        var s_Counts = p_Components.Select(p_Component => Enumerable.Range(0, VbrCodec.BlockKeys)
            .Select(k => p_Component.Quantized.Max(p_Block => 32 - BitOperations.LeadingZeroCount((uint)System.Math.Abs(p_Block[k])))).ToArray()).ToArray();

        return (s_Scales, s_Counts);
    }

    /// <summary>Quantizes a block with the largest scale that keeps every value inside the error limit.</summary>
    static byte LargestScale(float p_Dct, List<Component> p_Components, int p_Block)
    {
        var (s_Low, s_High) = (0, c_MaxScale);

        while (s_Low < s_High)
        {
            var s_Middle = (s_Low + s_High + 1) / 2;

            if (IsWithinLimit(p_Dct, p_Components, p_Block, (byte)s_Middle))
                s_Low = s_Middle;
            else
                s_High = s_Middle - 1;
        }

        foreach (var s_Component in p_Components)
            s_Component.Quantized[p_Block] = s_Component.Coefficients[p_Block].Select((p_Value, k) => (int)MathF.Round(p_Value / VbrCodec.Step(p_Dct, (byte)s_Low, k))).ToArray();

        return (byte)s_Low;
    }

    static bool IsWithinLimit(float p_Dct, List<Component> p_Components, int p_Block, byte p_Scale)
    {
        Span<float> s_Steps = stackalloc float[VbrCodec.BlockKeys];
        Span<float> s_Errors = stackalloc float[VbrCodec.BlockKeys];

        for (var k = 0; k < s_Steps.Length; k++)
            s_Steps[k] = VbrCodec.Step(p_Dct, p_Scale, k);

        foreach (var s_Component in p_Components)
        {
            var s_Coefficients = s_Component.Coefficients[p_Block];

            for (var k = 0; k < s_Errors.Length; k++)
                s_Errors[k] = MathF.Round(s_Coefficients[k] / s_Steps[k]) * s_Steps[k] - s_Coefficients[k];

            for (var s_Key = 0; s_Key < VbrCodec.BlockKeys; s_Key++)
            {
                var s_Error = 0f;

                for (var k = 0; k < s_Errors.Length; k++)
                    s_Error += VbrCodec.Cosine(s_Key, k, s_Component.Lane) * s_Errors[k];

                if (MathF.Abs(s_Error) > s_Component.ErrorLimit)
                    return false;
            }
        }

        return true;
    }

    static byte[] Block(List<Component> p_Components, int[][] p_Counts, int p_Block, (byte Rotation, byte Other) p_Scales)
    {
        var s_Bits = new List<bool>();

        for (var i = 0; i < p_Components.Count; i++)
        {
            var s_Used = p_Components[i].Quantized[p_Block].Zip(p_Counts[i]).Where(p_Pair => p_Pair.Second > 0).ToArray();
            var s_NotZero = s_Used.Where(p_Pair => p_Pair.First != 0).ToArray();

            s_Bits.AddRange(s_Used.Select(p_Pair => p_Pair.First != 0));
            s_Bits.AddRange(s_NotZero.Select(p_Pair => p_Pair.First > 0));

            foreach (var (s_Value, s_Count) in s_NotZero)
                s_Bits.AddRange(Enumerable.Range(0, s_Count).Select(p_Bit => (System.Math.Abs(s_Value) >> p_Bit & 1) == 1));
        }

        var s_Bytes = s_Bits.Chunk(8).Select(p_Byte => (byte)p_Byte.Select((p_Bit, i) => p_Bit ? 1 << i : 0).Sum());

        // The bits run from the last byte of the block to its header.
        return [p_Scales.Rotation, p_Scales.Other, p_Scales.Other, .. s_Bytes.Reverse()];
    }

    /// <summary>For every frame, whether it has a key.</summary>
    static bool[] KeyFrames(float[] p_KeyTimes)
    {
        if (p_KeyTimes[0] != 0 || p_KeyTimes.Any(p_Time => p_Time != MathF.Floor(p_Time)) || p_KeyTimes.Zip(p_KeyTimes.Skip(1)).Any(p_Pair => p_Pair.First >= p_Pair.Second))
            throw new InvalidDataException("The key times of a Vbr clip have to be different whole frames from 0 on.");

        var s_Frames = new bool[(int)p_KeyTimes[^1] + 1];

        foreach (var s_Time in p_KeyTimes)
            s_Frames[(int)s_Time] = true;

        return s_Frames;
    }

    /// <summary>The lengths of the runs of true and false in turn. A run of more than 255 continues behind a run of 0.</summary>
    static byte[] Runs(IEnumerable<bool> p_Values)
    {
        var s_Runs = new List<byte> { 0 };

        foreach (var s_Value in p_Values)
        {
            if (s_Value != (s_Runs.Count % 2 == 1))
                s_Runs.Add(0);
            else if (s_Runs[^1] == byte.MaxValue)
                s_Runs.AddRange([0, 0]);

            s_Runs[^1]++;
        }

        return s_Runs.ToArray();
    }

    /// <summary>The palette entry of a normalized constant, or -1 when the palette is full. Its channel is stored as animated then.</summary>
    static int Entry(List<float> p_Palette, float p_Constant)
    {
        var s_Entry = p_Palette.IndexOf(p_Constant);

        if (s_Entry < 0 && p_Palette.Count < c_MaxPaletteSize)
        {
            s_Entry = p_Palette.Count;
            p_Palette.Add(p_Constant);
        }

        return s_Entry;
    }
}
