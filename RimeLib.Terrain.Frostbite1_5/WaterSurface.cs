using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace RimeLib.Terrain.Frostbite1_5;

/// <summary>The water of a level: triangles by the shader they are drawn with.</summary>
public sealed class WaterSurface
{
    public WaterSurface(byte[] p_Data)
    {
        var s_Position = 4;
        int Integer()
        {
            s_Position += 4;
            return BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(s_Position - 4));
        }

        ReadOnlySpan<byte> Bytes(int p_Count)
        {
            s_Position += p_Count;
            return p_Data.AsSpan(s_Position - p_Count, p_Count);
        }

        string Text()
        {
            var s_Text = Encoding.Latin1.GetString(Bytes(p_Data.AsSpan(s_Position).IndexOf((byte)0)));
            s_Position++;
            return s_Text;
        }

        var s_Stride = Integer();
        var s_Vertices = Bytes(Integer());
        if (s_Stride < 6 || s_Vertices.Length % s_Stride != 0)
            throw new InvalidDataException($"{s_Vertices.Length} bytes of water vertices of {s_Stride} bytes.");

        Vertices = new Vector3[s_Vertices.Length / s_Stride];
        for (var i = 0; i < Vertices.Length; i++)
        {
            var s_Place = MemoryMarshal.Cast<byte, Half>(s_Vertices.Slice(i * s_Stride, 6));
            Vertices[i] = new Vector3((float)s_Place[0], (float)s_Place[1], (float)s_Place[2]);
        }

        var s_Indices = MemoryMarshal.Cast<byte, int>(Bytes(Integer())).ToArray();
        var s_Shaders = Enumerable.Range(0, Integer()).Select(_ =>
        {
            var s_Name = Text();
            Text();
            return s_Name;
        }).ToArray();
        Parts = Enumerable.Range(0, Integer()).Select(_ =>
        {
            var s_Shader = s_Shaders[Integer()];
            Integer();
            var s_First = Integer();
            return (s_Shader, s_Indices.AsSpan(s_First, Integer()).ToArray());
        }).ToList();
        if (Parts.Any(p_Part => p_Part.Indices.Any(i => i < 0 || i >= Vertices.Length)))
            throw new InvalidDataException("The water has triangles without vertices.");
    }

    public Vector3[] Vertices { get; }

    /// <summary>From the lowest to the highest that is drawn, with indices into <see cref="Vertices"/>.</summary>
    public IReadOnlyList<(string Shader, int[] Indices)> Parts { get; }
}
