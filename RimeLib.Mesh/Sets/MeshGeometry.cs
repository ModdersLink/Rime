using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using RimeLib.IO;

namespace RimeLib.Mesh.Sets;

/// <summary>One LOD: its subsets and, for a skinned mesh, its bones.</summary>
public sealed class MeshLodData
{
    public required int Index { get; init; }
    public required string Name { get; init; }
    public required string ShortName { get; init; }

    /// <summary>A skinned LOD's bones: the joints of the mesh's skeleton that its subsets use.</summary>
    public uint[] Bones { get; init; } = [];

    /// <summary>The hashes of the bones' short names, one per bone.</summary>
    public uint[] BoneShortNames { get; init; } = [];

    public required IReadOnlyList<MeshSubsetData> Subsets { get; init; }

    /// <summary>The LOD's geometry couldn't be read (e.g. its chunk isn't mounted); its subsets are empty.</summary>
    public bool IsMissing { get; init; }
}

/// <summary>
/// One subset (drawn with one material): its vertices, by element, and its indices, which count
/// from the subset's first vertex.
/// </summary>
public sealed class MeshSubsetData
{
    public required string MaterialName { get; init; }
    public uint MaterialIndex { get; init; }

    /// <summary>
    /// Whether it's only drawn into depth (the z-only category: a shadow or occlusion copy of geometry another
    /// subset draws, usually positions only); a viewer drawing every subset would draw that geometry twice.
    /// </summary>
    public bool IsDepthOnly { get; init; }
    public MeshPrimitive Primitive { get; init; }
    public int VertexCount { get; init; }

    /// <summary>Every decoded vertex element as four floats per vertex (missing components are 0).</summary>
    public required IReadOnlyDictionary<VertexUsage, Vector4[]> Attributes { get; init; }

    public required uint[] Indices { get; init; }

    public Vector3[] Positions => Vector3s(VertexUsage.Pos) ?? [];

    public Vector3[]? Normals => Vector3s(VertexUsage.Normal);

    /// <summary>Tangents with the binormal sign in W, where the mesh has one.</summary>
    public Vector4[]? Tangents => Attributes.GetValueOrDefault(VertexUsage.Tangent);

    public Vector4[]? Colors => Attributes.GetValueOrDefault(VertexUsage.Color0);

    /// <summary>Texture coordinate set 0–7, if the subset has it.</summary>
    public Vector2[]? TexCoords(int p_Set) =>
        p_Set is < 0 or > 7 ? null : Attributes.GetValueOrDefault(VertexUsage.TexCoord0 + p_Set)?.Select(p_V => new Vector2(p_V.X, p_V.Y)).ToArray();

    /// <summary>Per vertex, four joints of the mesh's skeleton, or for a composite mesh first the number of its part; none for a rigid mesh.</summary>
    public int[]? BoneIndices { get; init; }

    /// <summary>Per vertex, the weights of <see cref="BoneIndices"/>.</summary>
    public Vector4[]? BoneWeights => Attributes.GetValueOrDefault(VertexUsage.BoneWeights);

    private Vector3[]? Vector3s(VertexUsage p_Usage) =>
        Attributes.GetValueOrDefault(p_Usage)?.Select(p_V => new Vector3(p_V.X, p_V.Y, p_V.Z)).ToArray();
}

/// <summary>
/// Decodes a <see cref="MeshSetModel"/>'s geometry from its LODs' data. A LOD's data holds the
/// subsets' vertices (<see cref="MeshLodModel.VertexDataSize"/> bytes, padded), then the indices,
/// which count from each subset's first vertex (see <see cref="VertexRepacking"/>).
/// </summary>
public static class MeshGeometry
{
    /// <param name="p_LodData">A LOD's vertex and index data (<see cref="MeshBuffers.LodData"/>); none when it isn't available.</param>
    /// <returns>Every LOD, and what couldn't be read and was left out.</returns>
    public static (IReadOnlyList<MeshLodData> Lods, IReadOnlyList<string> Warnings) Decode(MeshSetModel p_Model, Func<int, byte[]?> p_LodData,
        CancellationToken p_Cancel = default)
    {
        var s_Warnings = new List<string>();
        var s_Lods = new List<MeshLodData>();

        for (var i = 0; i < p_Model.Lods.Count; ++i)
        {
            p_Cancel.ThrowIfCancellationRequested();
            var s_Lod = p_Model.Lods[i];
            var s_Data = p_LodData(i);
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
                Subsets = s_Lod.Subsets.Select((p_S, p_I) => DecodeSubset(i, p_I, s_Lod, p_S, s_Data, p_Model.Kind == MeshKind.Composite, s_Warnings)).ToList(),
            });
        }

        return (s_Lods, s_Warnings);
    }

    /// <summary>
    /// Writes a LOD's geometry in its subsets' layouts: the vertices back to back, padded to 16 bytes, then the indices in
    /// the LOD's <see cref="MeshLodModel.IndexSize"/>, padded to 16 bytes. Each element takes the attribute of its usage,
    /// so a BoneIndices attribute holds the values as stored (palette indices), not <see cref="MeshSubsetData.BoneIndices"/>.
    /// BoneWeights in a normalized integer format keep their sum (see <see cref="WeightSteps"/>). Throws
    /// InvalidDataException for a value the element's format cannot hold.
    /// </summary>
    /// <returns>The LOD with each subset's vertex offset, vertex count and start index and the data sizes, and its data.</returns>
    public static (MeshLodModel Lod, byte[] Data) Encode(MeshLodModel p_Lod, IReadOnlyList<MeshSubsetData> p_Subsets)
    {
        if (p_Subsets.Count != p_Lod.Subsets.Count)
            throw new ArgumentException($"{p_Subsets.Count} subsets of geometry for {p_Lod.Subsets.Count} subsets");

        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream, p_ShouldDispose: false);
        var s_Subsets = new List<MeshSubsetModel>();
        for (var i = 0; i < p_Subsets.Count; ++i)
        {
            var s_Layout = VertexLayout.Of(p_Lod.Subsets[i]);
            var s_Attributes = p_Subsets[i].Attributes;
            if (s_Layout.Elements.FirstOrDefault(p_E => !s_Attributes.ContainsKey(p_E.Usage)) is { } s_Missing)
                throw new ArgumentException($"subset {i} has no {s_Missing.Usage} for its layout");

            var s_Offset = (uint)s_Writer.Position;
            for (var v = 0; v < p_Subsets[i].VertexCount; ++v)
            {
                VertexRepacking.WriteVertex(s_Layout, s_Writer, p_E =>
                {
                    var s_Value = s_Attributes[p_E.Usage][v];
                    if (!VertexFormats.CanHold(p_E.Format, s_Value))
                        throw new InvalidDataException($"Vertex {v} of subset {i} ({p_Subsets[i].MaterialName}) has a {p_E.Usage} of {s_Value}, which {p_E.Format} cannot hold.");

                    if (p_E.Usage == VertexUsage.BoneWeights)
                        s_Value = WeightSteps(p_E.Format, s_Value);

                    VertexFormats.Write(p_E.Format, s_Value, s_Writer);
                });
            }

            s_Subsets.Add(p_Lod.Subsets[i] with { VertexOffset = s_Offset, VertexCount = (uint)p_Subsets[i].VertexCount });
        }

        VertexRepacking.Pad(s_Writer);
        var s_VertexDataSize = (uint)s_Writer.Position;
        var s_Start = 0u;
        for (var i = 0; i < p_Subsets.Count; ++i)
        {
            s_Subsets[i] = s_Subsets[i] with { StartIndex = s_Start };
            foreach (var s_Index in p_Subsets[i].Indices)
            {
                if (p_Lod.IndexSize == 2)
                    s_Writer.Write(checked((ushort)s_Index));
                else
                    s_Writer.Write(s_Index);
            }

            s_Start += (uint)p_Subsets[i].Indices.Length;
        }

        var s_IndexDataSize = (uint)s_Writer.Position - s_VertexDataSize;
        VertexRepacking.Pad(s_Writer);
        s_Writer.Flush();
        return (p_Lod with { Subsets = s_Subsets, VertexDataSize = s_VertexDataSize, IndexDataSize = s_IndexDataSize }, s_Stream.ToArray());
    }

    /// <summary>
    /// Weights in a normalized integer format rounded to its steps so that they keep their sum: each takes its share of
    /// the steps rounded down, and the largest remainders take the steps left. Ties go to the later weight, so ascending
    /// weights stay ascending. Weights in other formats are written as they are.
    /// </summary>
    private static Vector4 WeightSteps(VertexFormat p_Format, Vector4 p_Weights)
    {
        var s_Steps = p_Format switch
        {
            VertexFormat.UByte4N => 255,
            VertexFormat.UShort4N => 65535,
            _ => 0,
        };

        var s_Total = p_Weights.X + p_Weights.Y + p_Weights.Z + p_Weights.W;
        if (s_Steps == 0 || s_Total <= 0)
            return p_Weights;

        Span<float> s_Exact = [p_Weights.X, p_Weights.Y, p_Weights.Z, p_Weights.W];
        Span<float> s_Rounded = stackalloc float[4];
        var s_Left = s_Steps;
        for (var i = 0; i < 4; i++)
        {
            s_Exact[i] *= s_Steps / s_Total;
            s_Rounded[i] = MathF.Floor(s_Exact[i]);
            s_Exact[i] -= s_Rounded[i];
            s_Left -= (int)s_Rounded[i];
        }

        while (s_Left-- > 0)
        {
            var s_Largest = 0;
            for (var i = 1; i < 4; i++)
            {
                if (s_Exact[i] >= s_Exact[s_Largest])
                    s_Largest = i;
            }

            s_Rounded[s_Largest]++;
            s_Exact[s_Largest] = -1;
        }

        return new Vector4(s_Rounded) / s_Steps;
    }

    private static MeshSubsetData DecodeSubset(int p_LodIndex, int p_Index, MeshLodModel p_Lod, MeshSubsetModel p_Subset, byte[]? p_Data, bool p_IsComposite, List<string> p_Warnings)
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
            s_BoneIndices = BoneIndices(s_Attributes, p_IsComposite ? null : p_Subset.BoneIndices);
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
    public static bool IsDepthOnly(MeshLodModel p_Lod, int p_Index)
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
            else
                s_Elements.Add(s_Element);
        }

        foreach (var (s_Usage, s_Values) in MeshBuffers.ReadVertices(p_Data, p_Subset.VertexOffset, p_Subset.VertexCount, p_Layout.Stride, s_Elements))
            p_Into[s_Usage] = s_Values;
    }

    private static uint[] ReadIndices(MeshLodModel p_Lod, MeshSubsetModel p_Subset, byte[] p_Data, string p_Where, List<string> p_Warnings)
    {
        var s_Count = MeshBuffers.IndexCount(p_Subset.Primitive, p_Subset.PrimitiveCount);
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

        return MeshBuffers.ReadIndices(p_Data, s_Start, s_Count, p_Lod.IndexSize);
    }

    /// <summary>
    /// Four skeleton joints per vertex: the subset's own bone numbers, mapped through its bone list where it has one. The
    /// vertices of a composite mesh hold the number of the part itself, and its list only names the parts of the subset.
    /// </summary>
    private static int[]? BoneIndices(Dictionary<VertexUsage, Vector4[]> p_Attributes, ushort[]? p_Map)
    {
        if (!p_Attributes.TryGetValue(VertexUsage.BoneIndices, out var s_Raw))
            return null;

        var s_Indices = new int[s_Raw.Length * 4];
        for (var v = 0; v < s_Raw.Length; ++v)
        {
            ReadOnlySpan<float> s_Values = [s_Raw[v].X, s_Raw[v].Y, s_Raw[v].Z, s_Raw[v].W];
            for (var c = 0; c < 4; ++c)
            {
                var s_Local = (int)s_Values[c];
                s_Indices[v * 4 + c] = p_Map is not null && s_Local < p_Map.Length ? p_Map[s_Local] : s_Local;
            }
        }

        return s_Indices;
    }
}
