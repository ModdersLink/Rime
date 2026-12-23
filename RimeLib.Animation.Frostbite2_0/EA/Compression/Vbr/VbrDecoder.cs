using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using ant;

namespace RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;

/// <summary>
/// Decodes the keys of a Vbr clip. A block holds 8 keys. Each animated component has eight DCT coefficients in a block, and
/// a table of the clip gives the number of bits of each.
/// </summary>
public static class VbrDecoder
{
    /// <summary>The frame of each key.</summary>
    public static float[] KeyTimes(VbrAnimationAsset p_Clip)
    {
        if (((VbrFlags)p_Clip.Flags).HasFlag(VbrFlags.NoKeyTimes))
            return Enumerable.Range(0, p_Clip.NumKeys).Select(i => (float)i).ToArray();

        var s_Times = Expand(p_Clip.Data.Take(p_Clip.KeyTimeSize)).Index().Where(p_Frame => p_Frame.Item)
            .Select(p_Frame => (float)p_Frame.Index).Take(p_Clip.NumKeys).ToArray();

        if (s_Times.Length < p_Clip.NumKeys)
            throw new InvalidDataException($"The key times of the Vbr clip give {s_Times.Length} of {p_Clip.NumKeys} keys.");

        return s_Times;
    }

    /// <summary>The opposite of <see cref="VbrEncoder.Runs"/>.</summary>
    static IEnumerable<bool> Expand(IEnumerable<byte> p_Runs) => p_Runs.SelectMany((p_Run, i) => Enumerable.Repeat(i % 2 == 0, p_Run));

    /// <summary>
    /// The value of every channel at every key: rotations, then vectors, then floats. The rotations are as stored, so their
    /// length is not exactly one.
    /// </summary>
    public static Vector4[][] Decode(VbrAnimationAsset p_Clip)
    {
        var s_Data = p_Clip.Data.ToArray();
        var s_Sections = VbrCodec.Split(p_Clip);
        var s_Blocks = new float[p_Clip.FrameBlockSizes.Count][];
        var s_At = s_Sections.Blocks;

        for (var i = 0; i < s_Blocks.Length; i++)
        {
            s_Blocks[i] = Block(p_Clip, s_Data, s_Sections, s_Data.AsSpan(s_At, p_Clip.FrameBlockSizes[i]), i);
            s_At += p_Clip.FrameBlockSizes[i];
        }

        var s_Rotations = p_Clip.QuaternionCount + p_Clip.ConstQuaternionCount;
        var s_Vectors = p_Clip.Vector3Count + p_Clip.ConstVector3Count;
        var s_IsConstant = ConstantChannels(p_Clip, s_Data.Skip(s_Sections.ConstChanMap).Take(p_Clip.ConstChanMapSize));
        var s_Constants = VbrCodec.DecodeConstants(p_Clip);
        var s_Keys = new Vector4[p_Clip.NumKeys][];

        for (var s_Key = 0; s_Key < s_Keys.Length; s_Key++)
        {
            var s_Floats = Key(p_Clip, s_Blocks, s_Key);
            var s_Row = s_Keys[s_Key] = new Vector4[s_IsConstant.Length];
            var (s_Animated, s_Constant) = (0, 0);

            for (var i = 0; i < s_Row.Length; i++)
            {
                var s_Size = i < s_Rotations ? 4 : i < s_Rotations + s_Vectors ? 3 : 1;

                if (s_IsConstant[i])
                {
                    s_Row[i] = ToVector(s_Constants.AsSpan(s_Constant, s_Size));
                    s_Constant += s_Size;
                }
                else
                {
                    s_Row[i] = ToVector(s_Floats.Slice(s_Animated, s_Size));
                    s_Animated += s_Size == 3 ? 4 : s_Size;
                }
            }
        }

        return s_Keys;
    }

    static Vector4 ToVector(ReadOnlySpan<float> p_Value) => p_Value.Length switch
    {
        4 => new Vector4(p_Value),
        3 => new Vector4(new Vector3(p_Value), 0),
        _ => new Vector4(p_Value[0], 0, 0, 0),
    };

    /// <summary>The channel map holds the lengths of the runs of animated and constant channels in turn.</summary>
    static bool[] ConstantChannels(VbrAnimationAsset p_Clip, IEnumerable<byte> p_Runs)
    {
        var s_IsConstant = new bool[p_Clip.QuaternionCount + p_Clip.ConstQuaternionCount + p_Clip.Vector3Count + p_Clip.ConstVector3Count
            + p_Clip.FloatCount + p_Clip.ConstFloatCount];

        if (((VbrFlags)p_Clip.Flags).HasFlag(VbrFlags.NoChannelMap))
            return s_IsConstant;

        foreach (var (i, s_IsAnimated) in Expand(p_Runs).Take(s_IsConstant.Length).Index())
            s_IsConstant[i] = !s_IsAnimated;

        return s_IsConstant;
    }

    /// <summary>
    /// The last block holds the last 8 keys, so it can repeat keys of the block before it. A clip of fewer than 8 keys
    /// starts at the first key of its block if it has the FastBitDecoder flag.
    /// </summary>
    static ReadOnlySpan<float> Key(VbrAnimationAsset p_Clip, float[][] p_Blocks, int p_Key)
    {
        if (p_Blocks.Length == 0)
            return default;

        var s_IsInLastEight = p_Key >= p_Clip.NumKeys - p_Clip.NumKeys % VbrCodec.BlockKeys
                              && (p_Key >= VbrCodec.BlockKeys || !((VbrFlags)p_Clip.Flags).HasFlag(VbrFlags.FastBitDecoder));
        var s_Row = s_IsInLastEight ? p_Key - p_Clip.NumKeys + VbrCodec.BlockKeys : p_Key % VbrCodec.BlockKeys;
        var s_Size = VbrCodec.KeySize(p_Clip);

        return p_Blocks[p_Key / VbrCodec.BlockKeys].AsSpan(s_Row * s_Size, s_Size);
    }

    /// <summary>The 8 keys of a block, one after the other.</summary>
    static float[] Block(VbrAnimationAsset p_Clip, byte[] p_Data, VbrCodec.Sections p_Sections, ReadOnlySpan<byte> p_Block, int p_Index)
    {
        var s_KeySize = VbrCodec.KeySize(p_Clip);
        var s_Keys = new float[s_KeySize * VbrCodec.BlockKeys];

        // The bits run from the last byte of the block to its header.
        var s_Bytes = p_Block[VbrCodec.BlockHeaderSize..].ToArray();
        Array.Reverse(s_Bytes);

        var s_Bits = new BitReader(s_Bytes);
        Span<int> s_Quantized = stackalloc int[VbrCodec.BlockKeys];
        Span<float> s_Coefficients = stackalloc float[VbrCodec.BlockKeys];

        for (var i = 0; i < p_Sections.AnimatedComponents; i++)
        {
            Read(s_Bits, p_Data.AsSpan(p_Sections.BitCounts + 4 * i, 4), s_Quantized);

            var s_Slot = VbrCodec.KeySlot(p_Clip, i);
            var s_Scale = p_Block[VbrCodec.ScaleIndex(p_Clip, s_Slot)];
            var (s_Min, s_Max) = VbrCodec.RangeOf(p_Clip, s_Slot / 4);

            for (var k = 0; k < VbrCodec.BlockKeys; k++)
                s_Coefficients[k] = s_Quantized[k] == 0 ? 0 : s_Quantized[k] * VbrCodec.Step(p_Clip.Dct, s_Scale, k);

            for (var s_Key = 0; s_Key < VbrCodec.BlockKeys; s_Key++)
            {
                var s_Value = 0.5f;

                for (var k = 0; k < VbrCodec.BlockKeys; k++)
                    s_Value += VbrCodec.Cosine(s_Key, k, s_Slot % 4) * s_Coefficients[k];

                s_Keys[s_Key * s_KeySize + s_Slot] = s_Value * (s_Max - s_Min) + s_Min;
            }
        }

        var s_Vectors = 4 * p_Clip.QuaternionCount;
        var s_Floats = s_Vectors + 4 * p_Clip.Vector3Count;

        AddOffsets(p_Clip, s_Keys.AsSpan(s_Vectors), p_Data.AsSpan(p_Sections.VectorOffsets, p_Clip.VectorOffsetSize), p_Clip.VectorOffsetScale, p_Index);
        AddOffsets(p_Clip, s_Keys.AsSpan(s_Floats), p_Data.AsSpan(p_Sections.FloatOffsets, p_Clip.FloatOffsetSize), p_Clip.FloatOffsetScale, p_Index);
        return s_Keys;
    }

    /// <summary>
    /// The bit counts are in four bits each, the first coefficient lowest. The block has a bit for each coefficient with a
    /// count, which tells whether it is not zero, then the signs of those, then their values.
    /// </summary>
    static void Read(BitReader p_Bits, ReadOnlySpan<byte> p_Counts, Span<int> p_Coefficients)
    {
        Span<int> s_Counts = stackalloc int[VbrCodec.BlockKeys];
        Span<int> s_Signs = stackalloc int[VbrCodec.BlockKeys];

        for (var k = 0; k < s_Counts.Length; k++)
        {
            var s_Count = p_Counts[k / 2] >> 4 * (k % 2) & 0xF;
            s_Counts[k] = s_Count > 0 && p_Bits.Read(1) == 1 ? s_Count : 0;
        }

        for (var k = 0; k < s_Counts.Length; k++)
            s_Signs[k] = s_Counts[k] > 0 && p_Bits.Read(1) == 1 ? 1 : -1;

        for (var k = 0; k < s_Counts.Length; k++)
            p_Coefficients[k] = p_Bits.Read(s_Counts[k]) * s_Signs[k];
    }

    /// <summary>
    /// Adds a slow curve to some components: a point, how many blocks later the next point is, and so on. The last block is
    /// calculated from the block before it, because its keys start at the last whole block minus the keys that are missing.
    /// </summary>
    static void AddOffsets(VbrAnimationAsset p_Clip, Span<float> p_Keys, ReadOnlySpan<byte> p_Curves, float p_Scale, int p_Block)
    {
        if (p_Curves.IsEmpty)
            return;

        var s_KeySize = VbrCodec.KeySize(p_Clip);
        var s_IsPartial = p_Block > 0 && p_Block == p_Clip.NumKeys / VbrCodec.BlockKeys;
        var s_FirstKey = s_IsPartial ? p_Clip.NumKeys % VbrCodec.BlockKeys : 0;
        var s_At = 1;
        var s_Slot = 0;

        for (var c = 0; c < p_Curves[0]; c++)
        {
            s_Slot += p_Curves[s_At];

            var s_PointCount = p_Curves[s_At + 1];
            var s_Points = p_Curves.Slice(s_At + 2, 2 * s_PointCount - 1);
            s_At += 2 + s_Points.Length;

            var s_Block = s_IsPartial ? p_Block - 1 : p_Block;
            var s_Point = 0;

            for (; s_Point < s_PointCount - 1 && s_Block >= s_Points[2 * s_Point + 1]; s_Point++)
                s_Block -= s_Points[2 * s_Point + 1];

            var s_From = (sbyte)s_Points[2 * s_Point] * p_Scale / 127;
            var s_Step = 0f;

            if (s_Point < s_PointCount - 1)
            {
                var s_To = (sbyte)s_Points[2 * s_Point + 2] * p_Scale / 127;
                s_Step = (s_To - s_From) / (VbrCodec.BlockKeys * s_Points[2 * s_Point + 1]);
            }

            for (var s_Key = 0; s_Key < VbrCodec.BlockKeys; s_Key++)
                p_Keys[s_Key * s_KeySize + s_Slot] += s_From + (s_FirstKey + s_Block * VbrCodec.BlockKeys + s_Key) * s_Step;
        }
    }

    /// <summary>Reads numbers from the lowest bit of the first byte on.</summary>
    sealed class BitReader(byte[] p_Data)
    {
        int m_Position;

        public int Read(int p_Bits)
        {
            var s_Value = 0;

            for (var i = 0; i < p_Bits; i++, m_Position++)
            {
                if (m_Position / 8 >= p_Data.Length)
                    throw new InvalidDataException("A block of the Vbr clip ends too early.");

                s_Value |= (p_Data[m_Position / 8] >> m_Position % 8 & 1) << i;
            }

            return s_Value;
        }
    }
}
