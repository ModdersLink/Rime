using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Enlighten.Frostbite2013_2.Frostbite;

/// <summary>
/// The key Frostbite 2013.2 finds a mesh's lightmap by: FNV-1 over the GUID of its mesh asset and its placement in whole
/// numbers, the position in hundredths, the rotation as a quaternion in ten thousandths and the scale in hundredths.
/// </summary>
public static class EnlightenInstanceKey
{
    private const uint c_Seed = 2166136261, c_Prime = 16777619;
    private const float c_Half = 0.4999f;

    /// <summary>How far from the edge of a step a value may have been on the machine that baked the key.</summary>
    private const float c_Edge = 0.03f;

    /// <summary>The key of a mesh asset's GUID, as its 16 bytes, and a transform of three rows and a translation.</summary>
    public static uint Of(ReadOnlySpan<byte> p_Guid, ReadOnlySpan<float> p_Transform) => Hash(p_Guid, [.. Values(p_Transform).Select(p_V => (int)p_V)]);

    /// <summary>
    /// The keys a placement may have: more than one where a value is so near the edge of a step that rounding decides. A
    /// quaternion and its negative are the same rotation, and with a trace of 0 rounding decides which of them the key has.
    /// </summary>
    public static IEnumerable<uint> Candidates(byte[] p_Guid, float[] p_Transform) =>
        new[] { 1.0f, -1.0f }.SelectMany(p_Sign => Near(p_Guid, Values(p_Transform, p_Sign)));

    private static IEnumerable<uint> Near(byte[] p_Guid, float[] p_Values)
    {
        List<int[]> s_Steps = [[.. p_Values.Select(p_V => (int)p_V)]];
        for (var i = 0; i < p_Values.Length; ++i)
        {
            var s_Edge = MathF.Round(p_Values[i]);
            if (MathF.Abs(p_Values[i] - s_Edge) > c_Edge)
                continue;
            foreach (var s_Step in s_Steps.ToArray())
            {
                // The step on the edge's other side; whole numbers are cut off towards zero.
                var s_Other = (int[])s_Step.Clone();
                s_Other[i] = new[] { (int)(s_Edge - 0.5f), (int)(s_Edge + 0.5f) }.FirstOrDefault(p_V => p_V != s_Step[i], s_Step[i]);
                if (s_Other[i] != s_Step[i])
                    s_Steps.Add(s_Other);
            }
        }

        return s_Steps.Select(p_S => Hash(p_Guid, p_S));
    }

    private static uint Hash(ReadOnlySpan<byte> p_Guid, int[] p_Values)
    {
        var s_Hash = c_Seed;
        foreach (var s_Byte in p_Guid)
            s_Hash = s_Hash * c_Prime ^ s_Byte;
        foreach (var s_Byte in p_Values.SelectMany(BitConverter.GetBytes))
            s_Hash = s_Hash * c_Prime ^ s_Byte;
        return s_Hash;
    }

    private static float[] Values(ReadOnlySpan<float> p_Transform, float p_Sign = 1.0f)
    {
        var m = p_Transform.ToArray();
        float Scale(int p_Row) => MathF.Sqrt(m[p_Row] * m[p_Row] + m[p_Row + 1] * m[p_Row + 1] + m[p_Row + 2] * m[p_Row + 2]);
        return
        [
            .. m[9..12].Select(p_V => p_V * 100.0f + c_Half),
            .. Quaternion(m).Select(p_V => p_Sign * p_V * 10000.0f + c_Half),
            .. new[] { Scale(0), Scale(3), Scale(6) }.Select(p_V => p_V * 100.0f + c_Half),
        ];
    }

    /// <summary>The rotation, taken of the rows as they are: the engine does not take the scale out first.</summary>
    private static float[] Quaternion(float[] m)
    {
        var s_Trace = m[0] + m[4] + m[8];
        if (s_Trace > 0.0f)
        {
            var s_W = MathF.Sqrt(s_Trace + 1.0f) * 0.5f;
            var s_Of = 1.0f / (s_W * 4.0f);
            return [(m[5] - m[7]) * s_Of, (m[6] - m[2]) * s_Of, (m[1] - m[3]) * s_Of, s_W];
        }

        var i = m[4] > m[0] ? 1 : 0;
        if (m[8] > m[4 * i])
            i = 2;
        var (j, k) = ((i + 1) % 3, (i + 2) % 3);
        var s_Quaternion = new float[4];
        s_Quaternion[i] = MathF.Sqrt(MathF.Max(0.0f, m[4 * i] - (m[4 * j] + m[4 * k]) + 1.0f)) * 0.5f;
        var s_Inverse = s_Quaternion[i] == 0.0f ? 0.0f : 1.0f / (s_Quaternion[i] * 4.0f);
        s_Quaternion[3] = (m[3 * j + k] - m[3 * k + j]) * s_Inverse;
        s_Quaternion[j] = (m[3 * i + j] + m[3 * j + i]) * s_Inverse;
        s_Quaternion[k] = (m[3 * i + k] + m[3 * k + i]) * s_Inverse;
        return s_Quaternion;
    }
}
