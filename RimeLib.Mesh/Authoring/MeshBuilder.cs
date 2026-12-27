using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Mesh.Sets;

namespace RimeLib.Mesh.Authoring;

/// <summary>
/// Builds a MeshSet from authored parts: one LOD of triangle lists in the vertex layout the engine's mesh shaders are
/// compiled for (<see cref="IMeshSetCodec.AuthoredFormat"/>). Rigid and composite meshes get one subset per material
/// slot. Skinned meshes split a slot's subset where its bone palette would exceed the engine's palette limit.
/// </summary>
public static class MeshBuilder
{
    private readonly record struct Face(MeshPart Part, int PartIndex, int Corner, int Slot);

    private sealed class Draw(int p_Slot)
    {
        public int Slot { get; } = p_Slot;
        public List<Face> Faces { get; } = [];
        public List<ushort> Palette { get; } = [];
    }

    /// <summary>
    /// Throws InvalidDataException naming the part for invalid arrays or skin data, when no part has triangles, or when
    /// the kind cannot keep the input's skin data or part count. Throws NotSupportedException when the engine has no
    /// authored vertex layout.
    /// </summary>
    public static MeshSetModel Build(MeshInput p_Input, IMeshSetCodec p_Codec)
    {
        if (string.IsNullOrWhiteSpace(p_Input.Name) || p_Input.Parts is null || p_Input.SlotNames is null)
            throw new InvalidDataException("A mesh needs a name, parts and slot names.");

        var s_Kind = p_Input.Kind;
        var s_Skinned = s_Kind == MeshKind.Skinned;
        var s_Composite = s_Kind == MeshKind.Composite;
        if (!s_Skinned && !s_Composite && s_Kind != MeshKind.Rigid)
            throw new InvalidDataException($"A mesh cannot be of kind {s_Kind}.");

        var (s_Layout, s_MaxPaletteBones) = p_Codec.AuthoredFormat(s_Kind, p_Input.IsReticle)
            ?? throw new NotSupportedException("This engine has no vertex layout for authored meshes.");

        if (s_Skinned)
            ValidateJoints(p_Input.Joints);
        else if (p_Input.Joints is not null)
            throw new InvalidDataException($"A {s_Kind.ToString().ToLowerInvariant()} mesh cannot keep skin joints.");

        var s_MaskSize = p_Codec.PartMaskSize;
        if (s_Composite && p_Input.Parts.Count > s_MaskSize * 8)
            throw new InvalidDataException($"A composite mesh subset uses a {s_MaskSize * 8}-bit part mask.");

        var s_Faces = new List<Face>();
        var s_PartBounds = new List<Vector4>();
        var s_KeptPoints = (p_Input.Kept ?? []).SelectMany(p_Kept => p_Kept.Points).ToLookup(p_Point => p_Point.Part, p_Point => p_Point.Point);
        for (var p = 0; p < p_Input.Parts.Count; p++)
        {
            var s_Part = p_Input.Parts[p];
            Validate(s_Part, p_Input.SlotNames.Count);
            ValidateSkin(s_Part, p_Input);

            if (s_Composite)
            {
                var s_Points = Enumerable.Range(0, s_Part.Positions.Length / 3).Select(i => Point(s_Part.Positions, i))
                    .Concat(s_KeptPoints[p]).DefaultIfEmpty().ToList();
                s_PartBounds.Add(new Vector4(s_Points.Aggregate(Vector3.Min), 0));
                s_PartBounds.Add(new Vector4(s_Points.Aggregate(Vector3.Max), 0));
            }

            for (var i = 0; i < s_Part.Slots.Length; i++)
                s_Faces.Add(new(s_Part, p, i * 3, s_Part.Slots[i]));
        }

        if (s_Faces.Count == 0)
            throw new InvalidDataException("The selected asset has no triangles.");

        var s_Parts = s_Composite ? Enumerable.Range(0, p_Input.Parts.Count).Select(i => (ushort)i).ToArray() : null;
        var s_PartMasks = new List<byte>();
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        void Enclose(int p_Part, Vector3 p_Point)
        {
            var s_InModel = p_Input.Places is { } s_Places ? Vector3.Transform(p_Point, s_Places[p_Part]) : p_Point;
            s_Min = Vector3.Min(s_Min, s_InModel);
            s_Max = Vector3.Max(s_Max, s_InModel);
        }

        var s_Subsets = new List<MeshSubsetModel>();
        var s_Geometry = new List<MeshSubsetData>();
        foreach (var s_Draw in Draws(s_Faces, p_Input, s_MaxPaletteBones))
        {
            if (s_Skinned && s_Draw.Palette.Count == 0)
                throw new InvalidDataException("A skinned subset has no weighted bones.");

            var s_Vertices = new Vertices(s_Kind);
            var s_Mask = new byte[s_MaskSize];
            var s_Format = p_Input.CoverSlots?.Contains(s_Draw.Slot) == true ? p_Codec.AuthoredFormat(s_Kind, p_Input.IsReticle, p_HasCover: true)!.Value.Layout : s_Layout;
            double s_Area = 0;
            double s_UvArea = 0;
            foreach (var (s_Part, s_PartIndex, s_First, _) in s_Draw.Faces)
            {
                if (s_Composite)
                    s_Mask[s_PartIndex / 8] |= (byte)(1 << (s_PartIndex % 8));

                var a = s_Part.Indices[s_First];
                var b = s_Part.Indices[s_First + 1];
                var c = s_Part.Indices[s_First + 2];
                var s_E1 = Point(s_Part.Positions, b) - Point(s_Part.Positions, a);
                var s_E2 = Point(s_Part.Positions, c) - Point(s_Part.Positions, a);
                var s_D1 = Uv(s_Part, b) - Uv(s_Part, a);
                var s_D2 = Uv(s_Part, c) - Uv(s_Part, a);
                var s_Det = s_D1.X * s_D2.Y - s_D1.Y * s_D2.X;
                var s_Du = s_E1;
                var s_Dv = s_E2;
                if (System.Math.Abs(s_Det) > 1e-12f)
                {
                    s_Du = (s_E1 * s_D2.Y - s_E2 * s_D1.Y) / s_Det;
                    s_Dv = (s_E2 * s_D1.X - s_E1 * s_D2.X) / s_Det;
                    s_Area += Vector3.Cross(s_E1, s_E2).Length();
                    s_UvArea += System.Math.Abs(s_Det);
                }

                for (var i = s_First; i < s_First + 3; i++)
                {
                    var s_Index = s_Part.Indices[i];
                    var s_Position = Point(s_Part.Positions, s_Index);
                    Enclose(s_PartIndex, s_Position);
                    s_Vertices.Add(s_Part, s_Index, s_Draw.Palette, s_Composite ? s_PartIndex : -1, p_Input.Joints, s_Position, s_Du, s_Dv);
                }
            }

            if (s_Composite)
                s_PartMasks.AddRange(s_Mask);

            var s_Palette = s_Skinned ? s_Draw.Palette.ToArray() : s_Parts;
            var s_Ratio = s_UvArea > 0 ? (float)System.Math.Sqrt(s_Area / s_UvArea) : 1f;
            s_Subsets.Add(new MeshSubsetModel
            {
                MaterialIndex = (uint)s_Draw.Slot,
                MaterialName = p_Input.SlotNames[s_Draw.Slot],
                PrimitiveCount = (uint)s_Draw.Faces.Count,
                VertexStride = s_Format.Stride,
                BonesPerVertex = s_Skinned ? (byte)4 : p_Input.Places != null ? (byte)1 : (byte)0,
                BoneCount = checked((byte)(s_Palette?.Length ?? 0)),
                BoneIndices = s_Palette,
                TexCoordRatios = [s_Ratio, s_Ratio, 1, 1, 1, 1],
                Streams = [new(s_Format.Stride, VertexClassification.PerVertex)],
                Elements = s_Format.Elements
            });
            s_Geometry.Add(s_Vertices.ToData(p_Input.SlotNames[s_Draw.Slot], (uint)s_Draw.Slot));
        }

        var s_Drawn = Enumerable.Range(0, s_Subsets.Count).Select(i => checked((byte)i)).ToArray();
        byte[] s_Clear = p_Input.IsReticle ? s_Drawn : s_Drawn.Where(i => p_Input.TransparentSlots?.Contains((int)s_Subsets[i].MaterialIndex) == true).ToArray();
        var s_Solid = s_Drawn.Except(s_Clear).ToArray();
        var s_Shadow = s_Solid;
        var s_Merged = s_Solid.Where(i => p_Input.DepthSlots?.Contains((int)s_Subsets[i].MaterialIndex) == true).ToArray();
        if (s_Merged.Length > 0 && p_Codec.DepthFormat(s_Kind) is { } s_DepthLayout)
        {
            var s_First = s_Subsets[s_Merged[0]];
            var s_Depth = Depth(s_Merged.Select(i => s_Geometry[i]).ToList());
            if (s_Composite)
            {
                var s_Masks = s_Merged.Select(i => s_PartMasks.GetRange(i * s_MaskSize, s_MaskSize)).ToList();
                s_PartMasks.AddRange(Enumerable.Range(0, s_MaskSize).Select(i => s_Masks.Aggregate((byte)0, (p_Bits, p_Mask) => (byte)(p_Bits | p_Mask[i]))));
            }

            s_Shadow = [.. s_Solid.Except(s_Merged), checked((byte)s_Subsets.Count)];
            s_Subsets.Add(s_First with
            {
                MaterialName = "",
                PrimitiveCount = (uint)s_Depth.Indices.Length / 3,
                VertexStride = s_DepthLayout.Stride,
                TexCoordRatios = [1, 1, 1, 1, 1, 1],
                Streams = [new(s_DepthLayout.Stride, VertexClassification.PerVertex)],
                Elements = s_DepthLayout.Elements
            });
            s_Geometry.Add(s_Depth);
        }

        // Opaque and z-only, or transparent. Shadow maps draw only the z-only category.
        List<byte>[] s_Categories = [[.. s_Solid], [.. s_Clear], [], [.. s_Shadow]];
        foreach (var s_Kept in p_Input.Kept ?? [])
        {
            foreach (var s_Category in s_Kept.Categories)
                s_Categories[s_Category].Add(checked((byte)s_Subsets.Count));

            var s_Mask = new byte[s_MaskSize];
            foreach (var (s_Part, s_Point) in s_Kept.Points)
            {
                s_Mask[s_Part / 8] |= (byte)(1 << (s_Part % 8));
                Enclose(s_Part, s_Point);
            }

            s_PartMasks.AddRange(s_Mask);
            s_Subsets.Add(s_Kept.Layout with
            {
                MaterialIndex = s_Kept.Geometry.MaterialIndex,
                PrimitiveCount = (uint)s_Kept.Geometry.Indices.Length / 3,
                BoneCount = checked((byte)s_Parts!.Length),
                BoneIndices = s_Parts
            });
            s_Geometry.Add(s_Kept.Geometry);
        }

        var s_Bones = s_Skinned
            ? s_Subsets.SelectMany(p_Subset => p_Subset.BoneIndices!).Distinct().Order().Select(i => (uint)i).ToArray()
            : [];
        var s_Name = p_Input.Name;
        var s_LodName = s_Name + "_lod0";
        var (s_Lod, s_Data) = MeshGeometry.Encode(new MeshLodModel
        {
            Kind = s_Kind,
            Bones = s_Bones,
            BoneShortNames = s_Bones.Select(i => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Input.Joints!.Names[(int)i])).ToArray(),
            PartBoundingBoxes = s_PartBounds.ToArray(),
            PartTransforms = (p_Input.Places ?? Enumerable.Repeat(Matrix4x4.Identity, s_PartBounds.Count / 2)).Select(p_Place => p_Place with { M44 = 0 }).ToArray(),
            SubsetPartIndices = s_PartMasks.ToArray(),
            Name = s_LodName,
            ShortName = s_LodName.Split('/')[^1],
            NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_LodName),
            ShaderDebugName = "Mesh:" + s_LodName,
            Flags = MeshFlags.IsBaseLod,
            IndexSize = s_Geometry.Max(p_Subset => p_Subset.VertexCount) <= 65536 ? 2 : 4,
            Subsets = s_Subsets,
            CategorySubsetIndices = s_Categories.Select(p_Category => p_Category.ToArray()).ToArray()
        }, s_Geometry);
        return new MeshSetModel
        {
            Kind = s_Kind,
            Flags = p_Input.Places != null ? MeshFlags.MovablePartsEnable : 0,
            Name = s_Name,
            ShortName = s_Name.Split('/')[^1],
            NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name),
            Lods = [s_Lod],
            BoundsMin = s_Min,
            BoundsMax = s_Max,
            EmbeddedData = s_Data
        };
    }

    /// <summary>The triangles of subsets as one, whose vertices differ only by their place and part.</summary>
    private static MeshSubsetData Depth(IReadOnlyList<MeshSubsetData> p_Subsets)
    {
        var s_Welded = new Dictionary<(Vector4 Position, Vector4 Part), uint>();
        var s_Indices = new List<uint>();
        foreach (var s_Subset in p_Subsets)
        {
            var s_Parts = s_Subset.Attributes.GetValueOrDefault(VertexUsage.BoneIndices);
            foreach (var i in s_Subset.Indices)
            {
                var s_Key = (s_Subset.Attributes[VertexUsage.Pos][i] with { W = 1 }, s_Parts?[i] ?? default);
                if (!s_Welded.TryGetValue(s_Key, out var s_Vertex))
                    s_Welded.Add(s_Key, s_Vertex = (uint)s_Welded.Count);
                s_Indices.Add(s_Vertex);
            }
        }

        return new MeshSubsetData
        {
            MaterialName = "",
            MaterialIndex = p_Subsets[0].MaterialIndex,
            IsDepthOnly = true,
            Primitive = MeshPrimitive.TriangleList,
            VertexCount = s_Welded.Count,
            Attributes = new Dictionary<VertexUsage, Vector4[]>
            {
                [VertexUsage.Pos] = s_Welded.Keys.Select(p_K => p_K.Position).ToArray(),
                [VertexUsage.BoneIndices] = s_Welded.Keys.Select(p_K => p_K.Part).ToArray()
            },
            Indices = s_Indices.ToArray()
        };
    }

    /// <summary>
    /// A subset's vertices as attributes, with the corners that hold the same values welded into one vertex. A welded
    /// vertex's tangent comes from the sum of its faces' tangents. Its binormal sign is part of what must match, so
    /// mirrored UVs keep separate vertices. Skinned vertices hold local palette indices and weights that sum to 1,
    /// ascending by weight, and a white color. Composite vertices hold their part index in BoneIndices.
    /// </summary>
    private sealed class Vertices(MeshKind p_Kind)
    {
        private readonly record struct Key(int Part, Vector3 Position, Vector3 Normal, Vector2 Uv, Vector2 Cover, Vector4 Joints, Vector4 Weights, int Sign);

        private readonly Dictionary<Key, uint> m_Welded = new();
        private readonly List<Key> m_Keys = [];
        private readonly List<Vector3> m_Du = [];
        private readonly List<uint> m_Indices = [];

        public void Add(MeshPart p_Part, int p_Index, List<ushort> p_Palette, int p_PartIndex, JointMap? p_Joints, Vector3 p_Position,
            Vector3 p_Du, Vector3 p_Dv)
        {
            var s_Normal = Vector3.Normalize(Point(p_Part.Normals, p_Index));
            var s_Uv = Uv(p_Part, p_Index);
            var s_Sign = Vector3.Dot(Vector3.Cross(s_Normal, Tangent(s_Normal, p_Du)), p_Dv) < 0 ? -1 : 1;

            var s_Cover = p_Part.CoverUv is { } s_Second ? new Vector2(s_Second[p_Index * 2], s_Second[p_Index * 2 + 1]) : s_Uv;
            ReadOnlySpan<float> s_Values = [p_Position.X, p_Position.Y, p_Position.Z, s_Normal.X, s_Normal.Y, s_Normal.Z, s_Uv.X, s_Uv.Y, s_Cover.X, s_Cover.Y];
            foreach (var s_Value in s_Values)
            {
                if (!float.IsFinite(s_Value))
                    throw new InvalidDataException($"A vertex on {p_Part.Label} has a zero normal or a value that is not finite.");
            }

            var (s_Joints, s_Weights) = p_Kind == MeshKind.Skinned ? Skin(p_Part, p_Index, p_Palette, p_Joints!) : default;
            var s_Key = new Key(p_PartIndex, p_Position, s_Normal, s_Uv, s_Cover, s_Joints, s_Weights, s_Sign);
            if (!m_Welded.TryGetValue(s_Key, out var s_Vertex))
            {
                s_Vertex = (uint)m_Keys.Count;
                m_Welded.Add(s_Key, s_Vertex);
                m_Keys.Add(s_Key);
                m_Du.Add(Vector3.Zero);
            }

            m_Du[(int)s_Vertex] += p_Du;
            m_Indices.Add(s_Vertex);
        }

        public MeshSubsetData ToData(string p_MaterialName, uint p_MaterialIndex)
        {
            var s_Attributes = new Dictionary<VertexUsage, Vector4[]>();
            void Attribute(VertexUsage p_Usage, Func<Key, Vector4> p_Value) => s_Attributes[p_Usage] = m_Keys.Select(p_Value).ToArray();

            Attribute(VertexUsage.Pos, p_K => new Vector4(p_K.Position, 0));
            Attribute(VertexUsage.BinormalSign, p_K => new Vector4(p_K.Sign, 0, 0, 0));
            Attribute(VertexUsage.Normal, p_K => new Vector4(p_K.Normal, 1));
            s_Attributes[VertexUsage.Tangent] = m_Keys.Select((p_K, i) => new Vector4(Tangent(p_K.Normal, m_Du[i]), 1)).ToArray();
            Attribute(VertexUsage.TexCoord0, p_K => new Vector4(p_K.Uv, 0, 0));
            Attribute(VertexUsage.TexCoord1, p_K => new Vector4(p_K.Cover, 0, 0));
            if (p_Kind == MeshKind.Composite)
                Attribute(VertexUsage.BoneIndices, p_K => new Vector4(p_K.Part));

            if (p_Kind == MeshKind.Skinned)
            {
                Attribute(VertexUsage.BoneIndices, p_K => p_K.Joints);
                Attribute(VertexUsage.BoneWeights, p_K => p_K.Weights);
                Attribute(VertexUsage.Color0, _ => Vector4.One);
            }

            return new MeshSubsetData
            {
                MaterialName = p_MaterialName,
                MaterialIndex = p_MaterialIndex,
                Primitive = MeshPrimitive.TriangleList,
                VertexCount = m_Keys.Count,
                Attributes = s_Attributes,
                Indices = m_Indices.ToArray()
            };
        }

        /// <summary>The direction of increasing U made orthogonal to the normal, negated as the mesh shaders read it.</summary>
        private static Vector3 Tangent(Vector3 p_Normal, Vector3 p_Du)
        {
            var s_Tangent = p_Du - p_Normal * Vector3.Dot(p_Normal, p_Du);
            if (s_Tangent.LengthSquared() < 1e-12f)
                s_Tangent = Vector3.Cross(p_Normal, System.Math.Abs(p_Normal.X) < 0.9f ? Vector3.UnitX : Vector3.UnitY);
            return -Vector3.Normalize(s_Tangent);
        }
    }

    private static void Validate(MeshPart p_Part, int p_SlotCount)
    {
        if (p_Part is null)
            throw new InvalidDataException("A mesh part is missing.");

        var s_Count = p_Part.Positions?.Length / 3;
        if (p_Part.Positions is null || p_Part.Normals is null || p_Part.Uv is null || p_Part.Indices is null ||
            p_Part.Slots is null || p_Part.Positions.Length != 3 * s_Count || p_Part.Normals.Length != s_Count * 3 ||
            p_Part.Uv.Length != s_Count * 2 || p_Part.CoverUv is { } s_Cover && s_Cover.Length != s_Count * 2 || p_Part.Indices.Length != 3 * p_Part.Slots.Length ||
            p_Part.Indices.Any(i => i < 0 || i >= s_Count) || p_Part.Slots.Any(i => i < 0 || i >= p_SlotCount))
            throw new InvalidDataException($"Invalid vertex, UV, triangle or material array on {p_Part.Label}.");
    }

    private static void ValidateJoints(JointMap? p_Joints)
    {
        if (p_Joints?.Names is null || p_Joints.Native is null)
            throw new InvalidDataException("A skinned mesh needs native joint names and indices.");

        var s_Count = p_Joints.Names.Count;
        if (s_Count > ushort.MaxValue + 1 || p_Joints.Names.Any(p_Name => p_Name is null) ||
            p_Joints.Native.Any(i => i < 0 || i >= s_Count) || p_Joints.Reference < 0 || p_Joints.Reference >= s_Count)
            throw new InvalidDataException("A skinned mesh has a native joint index outside its joint names.");
    }

    private static void ValidateSkin(MeshPart p_Part, MeshInput p_Input)
    {
        if (p_Part.Joints is null && p_Part.Weights is null)
            return;

        if (p_Input.Kind != MeshKind.Skinned)
            throw new InvalidDataException(
                $"A {p_Input.Kind.ToString().ToLowerInvariant()} mesh cannot keep the skin weights on {p_Part.Label}.");

        var s_Count = p_Part.Positions.Length / 3;
        if (p_Part.Joints?.Length != s_Count * 4 || p_Part.Weights?.Length != s_Count * 4 ||
            p_Part.Joints.Any(j => j < 0 || j >= p_Input.Joints!.Native.Count) || p_Part.Weights.Any(w => w < 0))
            throw new InvalidDataException($"Invalid skin data on {p_Part.Label}.");
    }

    /// <summary>The native joint of a vertex influence. A part without skin data follows the reference joint.</summary>
    private static ushort NativeJoint(MeshPart p_Part, int p_Influence, JointMap p_Joints) =>
        (ushort)(p_Part.Joints is null ? p_Joints.Reference : p_Joints.Native[p_Part.Joints[p_Influence]]);

    private static IEnumerable<Draw> Draws(List<Face> p_Faces, MeshInput p_Input, int p_MaxPaletteBones)
    {
        foreach (var s_Group in p_Faces.GroupBy(f => f.Slot).OrderBy(g => g.Key))
        {
            var s_Draw = new Draw(s_Group.Key);
            var s_Bones = new HashSet<ushort>();
            foreach (var s_Face in s_Group)
            {
                if (p_Input.Kind == MeshKind.Skinned)
                {
                    s_Bones.Clear();
                    var s_Part = s_Face.Part;
                    if (s_Part.Weights is null)
                        s_Bones.Add(NativeJoint(s_Part, 0, p_Input.Joints!));
                    else
                    {
                        for (var i = 0; i < 3; i++)
                        {
                            var s_Start = 4 * s_Part.Indices[s_Face.Corner + i];
                            for (var j = s_Start; j < s_Start + 4; j++)
                            {
                                if (s_Part.Weights[j] > 0)
                                    s_Bones.Add(NativeJoint(s_Part, j, p_Input.Joints!));
                            }
                        }
                    }

                    if (s_Draw.Palette.Count + s_Bones.Count(b => !s_Draw.Palette.Contains(b)) > p_MaxPaletteBones)
                    {
                        yield return s_Draw;
                        s_Draw = new Draw(s_Group.Key);
                    }

                    foreach (var s_Bone in s_Bones)
                    {
                        if (!s_Draw.Palette.Contains(s_Bone))
                            s_Draw.Palette.Add(s_Bone);
                    }
                }

                s_Draw.Faces.Add(s_Face);
            }

            yield return s_Draw;
        }
    }

    private static Vector3 Point(float[] p_Data, int p_Index) =>
        new(p_Data[p_Index * 3], p_Data[p_Index * 3 + 1], p_Data[p_Index * 3 + 2]);

    private static Vector2 Uv(MeshPart p_Part, int p_Index) => new(p_Part.Uv[p_Index * 2], p_Part.Uv[p_Index * 2 + 1]);

    /// <summary>Local palette indices and weights that sum to 1, ascending by weight.</summary>
    private static (Vector4 Indices, Vector4 Weights) Skin(MeshPart p_Part, int p_Index, List<ushort> p_Palette, JointMap p_Joints)
    {
        Span<float> s_Indices = stackalloc float[4];
        Span<float> s_Weights = stackalloc float[4];
        ReadOnlySpan<float> s_Values = p_Part.Weights is null ? [1f, 0f, 0f, 0f] : p_Part.Weights.AsSpan(4 * p_Index, 4);
        var s_Total = s_Values[0] + s_Values[1] + s_Values[2] + s_Values[3];
        if (s_Total <= 0 || !float.IsFinite(s_Total))
            throw new InvalidDataException($"Missing weights on {p_Part.Label} vertex {p_Index}.");

        for (var i = 0; i < 4; i++)
        {
            var s_Joint = NativeJoint(p_Part, p_Index * 4 + i, p_Joints);
            s_Indices[i] = s_Values[i] == 0 ? 0 : p_Palette.IndexOf(s_Joint);
            s_Weights[i] = s_Values[i] / s_Total;
        }

        s_Weights.Sort(s_Indices);
        return (new Vector4(s_Indices), new Vector4(s_Weights));
    }
}
