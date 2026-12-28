using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Mesh.Sets;

/// <summary>A subset's vertex layout: its elements, all in one per-vertex stream, and the stride. Equal by content.</summary>
public sealed record VertexLayout(IReadOnlyList<VertexElement> Elements, byte Stride)
{
    public static VertexLayout Of(MeshSubsetModel p_Subset) =>
        OneStream(p_Subset) ?? throw new NotSupportedException($"a subset of {p_Subset.Streams.Count} vertex streams");

    /// <summary>The subset's layout; none where its vertices are not in one per-vertex stream.</summary>
    public static VertexLayout? OneStream(MeshSubsetModel p_Subset) =>
        OneStream(p_Subset.Elements, p_Subset.Streams) is { } s_Layout ? s_Layout with { Stride = p_Subset.VertexStride } : null;

    /// <summary>The layout of a declaration; none where it has other than one per-vertex stream.</summary>
    public static VertexLayout? OneStream(IReadOnlyList<VertexElement> p_Elements, IReadOnlyList<VertexStream> p_Streams) =>
        p_Streams.Count == 1 && p_Streams[0].Classification == VertexClassification.PerVertex && p_Elements.All(p_E => p_E.StreamIndex == 0)
            ? new VertexLayout(p_Elements, p_Streams[0].Stride)
            : null;

    /// <summary>
    /// The per-vertex layout of an instanced declaration: its first stream, per vertex, beside streams per instance
    /// that the engine fills from the instances' transforms. None for any other declaration.
    /// </summary>
    public static VertexLayout? PerVertexOfInstanced(IReadOnlyList<VertexElement> p_Elements, IReadOnlyList<VertexStream> p_Streams) =>
        p_Streams.Count > 1 && p_Streams[0].Classification == VertexClassification.PerVertex &&
        p_Streams.Skip(1).All(p_S => p_S.Classification == VertexClassification.PerInstance)
            ? new VertexLayout(p_Elements.Where(p_E => p_E.StreamIndex == 0).ToList(), p_Streams[0].Stride)
            : null;

    public bool Equals(VertexLayout? p_Other) => p_Other != null && Stride == p_Other.Stride && Elements.SequenceEqual(p_Other.Elements);

    public override int GetHashCode() => HashCode.Combine(Stride, Elements.Count);
}

/// <summary>
/// Rewrites a LOD's chunk for other vertex layouts. A chunk holds the subsets' vertices back to
/// back, padded to 16 bytes, then the indices, padded to 16 bytes; the indices count from each
/// subset's first vertex, so they stay as they are.
/// </summary>
public static class VertexRepacking
{
    private const int Alignment = 16;

    /// <summary>
    /// The LOD and its chunk with each subset's vertices in the layout at its index. A target
    /// element takes the source element of the same usage, converted to its format if that
    /// differs; one whose usage the source lacks is zero, and its usage is in <paramref name="p_Missing"/>.
    /// Subsets that share their vertices keep sharing them.
    /// </summary>
    public static (MeshLodModel Lod, byte[] Chunk) Repack(MeshLodModel p_Lod, byte[] p_Chunk, IReadOnlyList<VertexLayout> p_Layouts, out IReadOnlyList<VertexUsage> p_Missing)
    {
        if (p_Layouts.Count != p_Lod.Subsets.Count)
            throw new ArgumentException($"{p_Layouts.Count} layouts for {p_Lod.Subsets.Count} subsets");
        if (p_Chunk.Length < p_Lod.VertexDataSize + p_Lod.IndexDataSize)
            throw new InvalidDataException($"a {p_Chunk.Length} byte chunk for {p_Lod.VertexDataSize} bytes of vertices and {p_Lod.IndexDataSize} of indices");

        var s_Missing = new HashSet<VertexUsage>();
        var s_Placed = new Dictionary<(uint Offset, VertexLayout Layout), uint>();
        var s_Subsets = new List<MeshSubsetModel>();

        using var s_Reader = new RimeReader(new MemoryStream(p_Chunk, false));
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);

        for (var i = 0; i < p_Lod.Subsets.Count; ++i)
        {
            var s_Subset = p_Lod.Subsets[i];
            var s_From = VertexLayout.Of(s_Subset);
            var s_To = p_Layouts[i];
            if (s_Subset.VertexOffset + (long)s_Subset.VertexCount * s_From.Stride > p_Lod.VertexDataSize)
                throw new InvalidDataException("a subset's vertices past the LOD's vertex data");

            if (!s_Placed.TryGetValue((s_Subset.VertexOffset, s_To), out var s_Offset))
            {
                s_Offset = (uint)s_Writer.Position;
                s_Placed[(s_Subset.VertexOffset, s_To)] = s_Offset;
                for (var v = 0L; v < s_Subset.VertexCount; ++v)
                    WriteVertex(s_Reader, s_Subset.VertexOffset + v * s_From.Stride, s_From, s_To, s_Writer, s_Missing);
            }

            s_Subsets.Add(s_Subset with
            {
                VertexOffset = s_Offset,
                VertexStride = s_To.Stride,
                Elements = s_To.Elements,
                Streams = [new VertexStream(s_To.Stride, VertexClassification.PerVertex)],
            });
        }

        Pad(s_Writer);
        var s_VertexDataSize = (uint)s_Writer.Position;
        s_Reader.Seek(p_Lod.VertexDataSize, SeekOrigin.Begin);
        s_Writer.Write(s_Reader.ReadBytes((int)p_Lod.IndexDataSize));
        Pad(s_Writer);
        s_Writer.Flush();

        p_Missing = s_Missing.Order().ToList();
        return (p_Lod with { Subsets = s_Subsets, VertexDataSize = s_VertexDataSize }, s_Stream.ToArray());
    }

    /// <summary>
    /// The mesh with the LODs embedded in its resource repacked, each subset that has a layout to it. The
    /// embedded data holds each LOD's vertices, then its indices, from the LOD's offset into it.
    /// </summary>
    public static MeshSetModel RepackEmbedded(MeshSetModel p_Model, IReadOnlyDictionary<(int Lod, int Subset), VertexLayout> p_Layouts)
    {
        bool Embedded(MeshLodModel p_Lod) => p_Lod.ChunkId == GUID.Empty;
        if (!p_Layouts.Keys.Any(p_K => Embedded(p_Model.Lods[p_K.Lod])))
            return p_Model;

        var s_Lods = p_Model.Lods.ToList();
        var s_Embedded = new MemoryStream();
        for (var l = 0; l < s_Lods.Count; ++l)
        {
            var s_Lod = s_Lods[l];
            if (!Embedded(s_Lod))
                continue;

            var s_Data = p_Model.EmbeddedData.AsSpan((int)s_Lod.AuxVertexIndexDataOffset, (int)(s_Lod.VertexDataSize + s_Lod.IndexDataSize)).ToArray();
            if (Enumerable.Range(0, s_Lod.Subsets.Count).Any(i => p_Layouts.ContainsKey((l, i))))
            {
                var s_Layouts = s_Lod.Subsets.Select((p_S, i) => p_Layouts.TryGetValue((l, i), out var s_Layout) ? s_Layout : VertexLayout.Of(p_S)).ToList();
                (s_Lod, s_Data) = Repack(s_Lod, s_Data, s_Layouts, out _);
            }

            s_Lods[l] = s_Lod with { AuxVertexIndexDataOffset = (uint)s_Embedded.Length };
            s_Embedded.Write(s_Data);
            s_Embedded.Write(new byte[(Alignment - s_Embedded.Length % Alignment) % Alignment]);
        }

        return p_Model with { Lods = s_Lods, EmbeddedData = s_Embedded.ToArray() };
    }

    private static void WriteVertex(RimeReader p_Reader, long p_Vertex, VertexLayout p_From, VertexLayout p_To, RimeWriter p_Writer, ISet<VertexUsage> p_Missing) =>
        WriteVertex(p_To, p_Writer, p_Element =>
        {
            var s_Source = p_From.Elements.FirstOrDefault(p_E => p_E.Usage == p_Element.Usage);
            if (s_Source == null)
            {
                p_Missing.Add(p_Element.Usage);
                p_Writer.WriteNullBytes((uint)VertexFormats.Size(p_Element.Format));
                return;
            }

            p_Reader.Seek(p_Vertex + s_Source.Offset, SeekOrigin.Begin);
            if (s_Source.Format == p_Element.Format)
                p_Writer.Write(p_Reader.ReadBytes(VertexFormats.Size(p_Element.Format)));
            else
                VertexFormats.Write(p_Element.Format, VertexFormats.Read(s_Source.Format, p_Reader), p_Writer);
        });

    /// <summary>Writes one vertex of the layout: each element at its offset, with zeros between them and up to the stride.</summary>
    internal static void WriteVertex(VertexLayout p_Layout, RimeWriter p_Writer, Action<VertexElement> p_WriteElement)
    {
        var s_Start = p_Writer.Position;
        foreach (var s_Element in p_Layout.Elements.OrderBy(p_E => p_E.Offset))
        {
            if (s_Element.Offset < p_Writer.Position - s_Start)
                throw new InvalidDataException($"overlapping vertex elements at offset {s_Element.Offset}");
            p_Writer.WriteNullBytes((uint)(s_Start + s_Element.Offset - p_Writer.Position));
            p_WriteElement(s_Element);
        }

        if (p_Writer.Position - s_Start > p_Layout.Stride)
            throw new InvalidDataException($"vertex elements past the stride of {p_Layout.Stride}");
        p_Writer.WriteNullBytes((uint)(s_Start + p_Layout.Stride - p_Writer.Position));
    }

    internal static void Pad(RimeWriter p_Writer) =>
        p_Writer.WriteNullBytes((uint)((Alignment - p_Writer.Position % Alignment) % Alignment));
}
