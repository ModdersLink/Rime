using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.IO;
using GUID = RimeLib.Frostbite.Core.GUID;

namespace RimeLib.Mesh.Sets;

/// <summary>
/// Reads a LOD's vertices and indices. A LOD's data holds the subsets' vertices
/// (<see cref="MeshLodModel.VertexDataSize"/> bytes, padded), then the indices, which count from
/// each subset's first vertex.
/// </summary>
public static class MeshBuffers
{
    /// <summary>
    /// A LOD's vertex and index data: its chunk, or for a LOD without one its part of the embedded data, from
    /// <see cref="MeshLodModel.AuxVertexIndexDataOffset"/>. None when the chunk is not mounted or the embedded data is too short.
    /// </summary>
    public static byte[]? LodData(IEngineMounter p_Mounter, MeshSetModel p_Model, int p_Lod)
    {
        var s_Lod = p_Model.Lods[p_Lod];
        if (s_Lod.ChunkId != GUID.Empty)
            return p_Mounter.ReadChunk(s_Lod.ChunkId);

        var s_Length = s_Lod.VertexDataSize + (long)s_Lod.IndexDataSize;
        return s_Lod.AuxVertexIndexDataOffset + s_Length <= p_Model.EmbeddedData.Length
            ? p_Model.EmbeddedData.AsSpan((int)s_Lod.AuxVertexIndexDataOffset, (int)s_Length).ToArray()
            : null;
    }

    /// <summary>How many indices a subset's primitives take.</summary>
    public static long IndexCount(MeshPrimitive p_Primitive, uint p_PrimitiveCount) => p_Primitive switch
    {
        MeshPrimitive.PointList => p_PrimitiveCount,
        MeshPrimitive.LineList => 2L * p_PrimitiveCount,
        MeshPrimitive.LineStrip => p_PrimitiveCount == 0 ? 0 : p_PrimitiveCount + 1L,
        MeshPrimitive.TriangleStrip => p_PrimitiveCount == 0 ? 0 : p_PrimitiveCount + 2L,
        MeshPrimitive.QuadList => 4L * p_PrimitiveCount,
        _ => 3L * p_PrimitiveCount, // triangle and rect lists
    };

    /// <summary>
    /// Per usage, the values of each vertex. The first element of a usage is read, and every
    /// element's format must be one <see cref="VertexFormats.CanConvert"/> handles.
    /// </summary>
    public static Dictionary<VertexUsage, Vector4[]> ReadVertices(byte[] p_Data, long p_VertexOffset, uint p_VertexCount, int p_Stride, IEnumerable<VertexElement> p_Elements)
    {
        if (p_VertexOffset + (long)p_VertexCount * p_Stride > p_Data.Length)
            throw new InvalidDataException($"{p_VertexCount} vertices of {p_Stride} bytes at {p_VertexOffset} run past {p_Data.Length} bytes of data");

        var s_Elements = new List<VertexElement>();
        var s_Values = new Dictionary<VertexUsage, Vector4[]>();
        foreach (var s_Element in p_Elements)
        {
            if (s_Values.ContainsKey(s_Element.Usage))
                continue;

            s_Values.Add(s_Element.Usage, new Vector4[p_VertexCount]);
            s_Elements.Add(s_Element);
        }

        using var s_Reader = new RimeReader(new MemoryStream(p_Data, false));
        for (var v = 0; v < p_VertexCount; ++v)
        {
            var s_Vertex = p_VertexOffset + (long)v * p_Stride;
            foreach (var s_Element in s_Elements)
            {
                s_Reader.Seek(s_Vertex + s_Element.Offset, SeekOrigin.Begin);
                s_Values[s_Element.Usage][v] = VertexFormats.Read(s_Element.Format, s_Reader);
            }
        }

        return s_Values;
    }

    /// <param name="p_Start">The byte offset of the first index in <paramref name="p_Data"/>.</param>
    /// <param name="p_IndexSize">The bytes an index takes: 2 or 4.</param>
    public static uint[] ReadIndices(byte[] p_Data, long p_Start, long p_Count, int p_IndexSize)
    {
        if (p_IndexSize is not (2 or 4))
            throw new NotSupportedException($"{p_IndexSize}-byte indices");
        if (p_Start + p_Count * p_IndexSize > p_Data.Length)
            throw new InvalidDataException($"{p_Count} indices at {p_Start} run past {p_Data.Length} bytes of data");

        var s_Indices = new uint[p_Count];
        var s_Span = p_Data.AsSpan((int)p_Start);
        for (var i = 0; i < p_Count; ++i)
        {
            s_Indices[i] = p_IndexSize == 2
                ? BitConverter.ToUInt16(s_Span.Slice(i * 2, 2))
                : BitConverter.ToUInt32(s_Span.Slice(i * 4, 4));
        }

        return s_Indices;
    }
}
