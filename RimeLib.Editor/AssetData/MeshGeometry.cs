using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Mesh.Sets;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// Decodes a <see cref="MeshSetModel"/>'s geometry from its LODs' data. A LOD's data holds the
/// subsets' vertices (<see cref="MeshLodModel.VertexDataSize"/> bytes, padded), then the indices,
/// which count from each subset's first vertex (see <see cref="VertexRepacking"/>).
/// </summary>
public static class MeshGeometry
{
    /// <param name="p_LodData">A LOD's vertex and index data (its chunk, or its part of the embedded data); none when it isn't available.</param>
    public static MeshData Decode(string p_Name, EngineType p_Engine, MeshSetModel p_Model, Func<int, MeshLodModel, byte[]?> p_LodData, CancellationToken p_Cancel = default)
    {
        var s_Warnings = new List<string>();
        var s_Lods = new List<MeshLodData>();

        for (var i = 0; i < p_Model.Lods.Count; ++i)
        {
            p_Cancel.ThrowIfCancellationRequested();
            var s_Lod = p_Model.Lods[i];
            var s_Data = p_LodData(i, s_Lod);
            if (s_Data is null)
                s_Warnings.Add($"LOD {i} ({s_Lod.ShortName}): its data isn't available (chunk {s_Lod.ChunkId} not mounted?)");
            else if (s_Data.Length < s_Lod.VertexDataSize + s_Lod.IndexDataSize)
            {
                s_Warnings.Add($"LOD {i} ({s_Lod.ShortName}): {s_Data.Length} bytes of data for {s_Lod.VertexDataSize} of vertices and {s_Lod.IndexDataSize} of indices");
                s_Data = null;
            }

            s_Lods.Add(new MeshLodData
            {
                Index = i,
                Name = s_Lod.Name,
                ShortName = s_Lod.ShortName,
                Bones = s_Lod.Bones,
                BoneShortNames = s_Lod.BoneShortNames,
                IsMissing = s_Data is null,
                Subsets = s_Lod.Subsets.Select((p_S, p_I) => DecodeSubset(i, p_I, s_Lod, p_S, s_Data, s_Warnings)).ToList(),
            });
        }

        return new MeshData
        {
            Name = p_Name,
            Engine = p_Engine,
            Kind = p_Model.Kind,
            BoundsMin = p_Model.BoundsMin,
            BoundsMax = p_Model.BoundsMax,
            Lods = s_Lods,
            Source = p_Model,
            Warnings = s_Warnings,
        };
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

    private static MeshSubsetData DecodeSubset(int p_LodIndex, int p_Index, MeshLodModel p_Lod, MeshSubsetModel p_Subset, byte[]? p_Data, List<string> p_Warnings)
    {
        var s_Where = $"LOD {p_LodIndex} subset {p_Index} ({p_Subset.MaterialName})";
        var s_Attributes = new Dictionary<VertexUsage, Vector4[]>();
        uint[] s_Indices = [];
        int[]? s_BoneIndices = null;

        if (p_Data is not null)
        {
            var s_Layout = VertexLayout.OneStream(p_Subset) ?? VertexLayout.PerVertexOfInstanced(p_Subset.Elements, p_Subset.Streams);
            if (s_Layout is null)
                p_Warnings.Add($"{s_Where}: vertices in {p_Subset.Streams.Count} streams aren't decoded yet");
            else if (p_Subset.VertexOffset + (long)p_Subset.VertexCount * s_Layout.Stride > p_Lod.VertexDataSize)
                p_Warnings.Add($"{s_Where}: its vertices run past the LOD's vertex data");
            else
                ReadVertices(p_Subset, s_Layout, p_Data, s_Attributes, s_Where, p_Warnings);

            s_Indices = ReadIndices(p_Lod, p_Subset, p_Data, s_Where, p_Warnings);
            s_BoneIndices = BoneIndices(p_Subset, s_Attributes);
        }

        return new MeshSubsetData
        {
            MaterialName = p_Subset.MaterialName,
            MaterialIndex = p_Subset.MaterialIndex,
            IsDepthOnly = IsDepthOnly(p_Lod, p_Index),
            Primitive = p_Subset.Primitive,
            VertexCount = (int)p_Subset.VertexCount,
            Attributes = s_Attributes,
            Indices = s_Indices,
            BoneIndices = s_BoneIndices,
        };
    }

    // The subset categories, in both Frostbite 2 engines: opaque, transparent, transparent decal, z-only.
    private const int c_ZOnlyCategory = 3;

    /// <summary>Whether the LOD lists the subset as z-only and in no drawn category.</summary>
    private static bool IsDepthOnly(MeshLodModel p_Lod, int p_Index)
    {
        var s_Categories = p_Lod.CategorySubsetIndices;
        if (s_Categories.Count <= c_ZOnlyCategory || Array.IndexOf(s_Categories[c_ZOnlyCategory], (byte)p_Index) < 0)
            return false;
        for (var c = 0; c < c_ZOnlyCategory; ++c)
            if (Array.IndexOf(s_Categories[c], (byte)p_Index) >= 0)
                return false;
        return true;
    }

    private static void ReadVertices(MeshSubsetModel p_Subset, VertexLayout p_Layout, byte[] p_Data, Dictionary<VertexUsage, Vector4[]> p_Into, string p_Where, List<string> p_Warnings)
    {
        var s_Elements = new List<VertexElement>();
        foreach (var s_Element in p_Layout.Elements)
        {
            if (s_Element.Usage == VertexUsage.Unknown || s_Element.Format == VertexFormat.None)
                continue;
            if (!VertexFormats.CanConvert(s_Element.Format))
                p_Warnings.Add($"{p_Where}: {s_Element.Usage} in {s_Element.Format} isn't decoded yet");
            else if (!p_Into.ContainsKey(s_Element.Usage))
            {
                s_Elements.Add(s_Element);
                p_Into[s_Element.Usage] = new Vector4[p_Subset.VertexCount];
            }
        }

        using var s_Reader = new RimeReader(new MemoryStream(p_Data, false));
        for (var v = 0; v < p_Subset.VertexCount; ++v)
        {
            var s_Vertex = p_Subset.VertexOffset + (long)v * p_Layout.Stride;
            foreach (var s_Element in s_Elements)
            {
                s_Reader.Seek(s_Vertex + s_Element.Offset, SeekOrigin.Begin);
                p_Into[s_Element.Usage][v] = VertexFormats.Read(s_Element.Format, s_Reader);
            }
        }
    }

    private static uint[] ReadIndices(MeshLodModel p_Lod, MeshSubsetModel p_Subset, byte[] p_Data, string p_Where, List<string> p_Warnings)
    {
        var s_Count = IndexCount(p_Subset.Primitive, p_Subset.PrimitiveCount);
        var s_Start = p_Lod.VertexDataSize + (long)p_Subset.StartIndex * p_Lod.IndexSize;
        if (p_Lod.IndexSize is not (2 or 4))
        {
            p_Warnings.Add($"{p_Where}: {p_Lod.IndexSize}-byte indices aren't decoded");
            return [];
        }

        if (s_Start + s_Count * p_Lod.IndexSize > p_Lod.VertexDataSize + (long)p_Lod.IndexDataSize)
        {
            p_Warnings.Add($"{p_Where}: its indices run past the LOD's index data");
            return [];
        }

        var s_Indices = new uint[s_Count];
        var s_Span = p_Data.AsSpan((int)s_Start);
        for (var i = 0; i < s_Count; ++i)
        {
            s_Indices[i] = p_Lod.IndexSize == 2
                ? BitConverter.ToUInt16(s_Span.Slice(i * 2, 2))
                : BitConverter.ToUInt32(s_Span.Slice(i * 4, 4));
        }

        return s_Indices;
    }

    /// <summary>Four LOD bone indices per vertex: the subset's own bone numbers, mapped through its bone list where it has one.</summary>
    private static int[]? BoneIndices(MeshSubsetModel p_Subset, Dictionary<VertexUsage, Vector4[]> p_Attributes)
    {
        if (!p_Attributes.TryGetValue(VertexUsage.BoneIndices, out var s_Raw))
            return null;

        var s_Map = p_Subset.BoneIndices;
        var s_Indices = new int[s_Raw.Length * 4];
        for (var v = 0; v < s_Raw.Length; ++v)
        {
            ReadOnlySpan<float> s_Values = [s_Raw[v].X, s_Raw[v].Y, s_Raw[v].Z, s_Raw[v].W];
            for (var c = 0; c < 4; ++c)
            {
                var s_Local = (int)s_Values[c];
                s_Indices[v * 4 + c] = s_Map is not null && s_Local < s_Map.Length ? s_Map[s_Local] : s_Local;
            }
        }

        return s_Indices;
    }
}
