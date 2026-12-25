using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Mesh.Sets;

namespace RimeLib.Mesh.Authoring;

/// <summary>
/// Geometry of a composite mesh of the game that an authored composite mesh also draws, in the vertex layout that its
/// material has shaders for. Material is the index of the material in the mesh of the game, and Slot that in the authored
/// mesh. Categories are the subset categories that draw it.
/// </summary>
public sealed record KeptSubset(MeshSubsetModel Layout, MeshSubsetData Geometry, int Material, int Slot, IReadOnlyList<int> Categories)
{
    /// <summary>
    /// The parts of a mesh under the numbers that they get. One part can get several. The materials follow the first
    /// p_FirstSlot ones of the authored mesh.
    /// </summary>
    public static IReadOnlyList<KeptSubset> Of(MeshSetModel p_Model, MeshLodData p_Lod, IReadOnlyList<(int Part, int Number)> p_Parts, int p_FirstSlot)
    {
        var s_Kept = new List<KeptSubset>();
        var s_Materials = new List<int>();
        for (var i = 0; i < p_Lod.Subsets.Count; i++)
        {
            var s_Layout = p_Model.Lods[0].Subsets[i];
            var s_Subset = p_Lod.Subsets[i];
            if (s_Subset.BoneIndices is not { } s_PartOf || VertexLayout.OneStream(s_Layout) == null || s_Subset.Primitive != MeshPrimitive.TriangleList)
                continue;

            var s_Vertices = new List<(int Vertex, int Number)>();
            var s_Indices = new List<uint>();
            foreach (var (s_Part, s_Number) in p_Parts)
            {
                var s_Places = new Dictionary<uint, uint>();
                for (var t = 0; t < s_Subset.Indices.Length; t += 3)
                {
                    if (s_PartOf[s_Subset.Indices[t] * 4] != s_Part)
                        continue;

                    for (var c = t; c < t + 3; c++)
                    {
                        if (!s_Places.TryGetValue(s_Subset.Indices[c], out var s_Place))
                        {
                            s_Place = s_Places[s_Subset.Indices[c]] = (uint)s_Vertices.Count;
                            s_Vertices.Add(((int)s_Subset.Indices[c], s_Number));
                        }

                        s_Indices.Add(s_Place);
                    }
                }
            }

            if (s_Indices.Count == 0)
                continue;

            var s_Material = (int)s_Subset.MaterialIndex;
            if (!s_Materials.Contains(s_Material))
                s_Materials.Add(s_Material);

            var s_Attributes = s_Subset.Attributes.ToDictionary(p_A => p_A.Key, p_A => s_Vertices.Select(p_V => p_A.Value[p_V.Vertex]).ToArray());
            s_Attributes[VertexUsage.BoneIndices] = s_Vertices.Select(p_V => new Vector4(p_V.Number)).ToArray();
            var s_Slot = p_FirstSlot + s_Materials.IndexOf(s_Material);
            s_Kept.Add(new KeptSubset(s_Layout, new MeshSubsetData
            {
                MaterialName = s_Subset.MaterialName,
                MaterialIndex = (uint)s_Slot,
                VertexCount = s_Vertices.Count,
                Primitive = MeshPrimitive.TriangleList,
                Attributes = s_Attributes,
                Indices = s_Indices.ToArray()
            }, s_Material, s_Slot, Enumerable.Range(0, p_Model.Lods[0].CategorySubsetIndices.Count)
                .Where(p_Category => Array.IndexOf(p_Model.Lods[0].CategorySubsetIndices[p_Category], (byte)i) >= 0).ToList()));
        }

        return s_Kept;
    }

    /// <summary>Each vertex with the number of its part.</summary>
    internal IEnumerable<(int Part, Vector3 Point)> Points =>
        Geometry.Attributes[VertexUsage.BoneIndices].Select(p_Number => (int)p_Number.X).Zip(Geometry.Positions);

    /// <summary>The triangles of a part in the space of the part.</summary>
    public static (float[] Positions, int[] Indices) Triangles(IEnumerable<KeptSubset> p_Kept, int p_Number)
    {
        var s_Positions = new List<float>();
        var s_Indices = new List<int>();
        foreach (var s_Subset in p_Kept.Where(p_K => p_K.Categories.Any(p_Category => p_Category < 3)))
        {
            var s_Points = s_Subset.Points.ToList();
            foreach (var (_, s_Point) in s_Subset.Geometry.Indices.Select(p_Index => s_Points[(int)p_Index]).Where(p_Point => p_Point.Part == p_Number))
            {
                s_Indices.Add(s_Indices.Count);
                s_Positions.AddRange([s_Point.X, s_Point.Y, s_Point.Z]);
            }
        }

        return (s_Positions.ToArray(), s_Indices.ToArray());
    }
}
