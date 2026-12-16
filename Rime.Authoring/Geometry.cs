using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.Mesh.Sets;

namespace Rime.Authoring;

internal static class Geometry
{
    public const uint SkinHash = 0x56576ebb;
    public const uint CompositeHash = 0xa839d484;

    readonly record struct Face(Part Part, int Corner, int Slot);
    sealed class Draw(int p_Slot)
    {
        public int Slot { get; } = p_Slot;
        public List<Face> Faces { get; } = [];
        public List<ushort> Palette { get; } = [];
    }

    static IEnumerable<Draw> Draws(List<Face> p_Faces, MeshKind p_Kind)
    {
        foreach (var s_Group in p_Faces.GroupBy(f => f.Slot).OrderBy(g => g.Key))
        {
            var s_Draw = new Draw(s_Group.Key);
            var s_Bones = new HashSet<ushort>();
            foreach (var s_Face in s_Group)
            {
                if (p_Kind == MeshKind.Skinned)
                {
                    s_Bones.Clear();
                    var s_Part = s_Face.Part;
                    if (s_Part.Joints == null)
                        s_Bones.Add(0);
                    else
                    {
                        for (var i = 0; i < 3; i++)
                        {
                            var s_Start = 4 * s_Part.Indices[s_Face.Corner + i];
                            for (var j = s_Start; j < s_Start + 4; j++)
                                if (s_Part.Weights![j] > 0)
                                    s_Bones.Add(checked((ushort)(s_Part.Joints[j] + Animation.HelperCount)));
                        }
                    }

                    // Linear skinning consumes three constants per bone, with 180 available.
                    if (s_Draw.Palette.Count + s_Bones.Count(b => !s_Draw.Palette.Contains(b)) > 60)
                    {
                        yield return s_Draw;
                        s_Draw = new Draw(s_Group.Key);
                    }
                    foreach (var s_Bone in s_Bones)
                        if (!s_Draw.Palette.Contains(s_Bone))
                            s_Draw.Palette.Add(s_Bone);
                }
                s_Draw.Faces.Add(s_Face);
            }
            yield return s_Draw;
        }
    }

    static void WriteSkin(BinaryWriter p_Writer, Part p_Part, int p_Index, List<ushort> p_Palette)
    {
        Span<byte> s_Indices = stackalloc byte[4];
        Span<byte> s_Weights = stackalloc byte[4];
        Span<float> s_Remainders = stackalloc float[4];
        ReadOnlySpan<float> s_Values = p_Part.Weights == null ? [1f, 0f, 0f, 0f] : p_Part.Weights.AsSpan(4 * p_Index, 4);
        var s_Total = s_Values[0] + s_Values[1] + s_Values[2] + s_Values[3];
        if (s_Total <= 0 || !float.IsFinite(s_Total))
            throw new InvalidDataException($"Missing weights on {p_Part.Id} vertex {p_Index}.");

        var s_Remaining = 255;
        for (var i = 0; i < 4; i++)
        {
            var j = p_Index * 4 + i;
            var s_Joint = p_Part.Joints == null ? 0 : p_Part.Joints[j] + Animation.HelperCount;
            s_Indices[i] = s_Values[i] == 0 ? (byte)0 : checked((byte)p_Palette.IndexOf((ushort)s_Joint));
            var s_Exact = 255 * (s_Values[i] / s_Total);
            s_Weights[i] = (byte)s_Exact;
            s_Remaining -= s_Weights[i];
            s_Remainders[i] = s_Exact - s_Weights[i];
        }
        while (s_Remaining-- > 0)
        {
            var i = 0;
            for (var j = 1; j < 4; j++)
                if (s_Remainders[j] > s_Remainders[i])
                    i = j;
            s_Weights[i]++;
            s_Remainders[i] = -1;
        }
        s_Weights.Sort(s_Indices);
        p_Writer.Write(s_Indices);
        p_Writer.Write(s_Weights);
        p_Writer.Write(uint.MaxValue);
    }

    static List<VertexElement> Elements(MeshKind p_Kind)
    {
        var s_Elements = new List<VertexElement>
        {
            new(VertexUsage.Pos, VertexFormat.Half3, 0, 0),
            new(VertexUsage.BinormalSign, VertexFormat.Half, 6, 0)
        };
        if (p_Kind == MeshKind.Skinned)
        {
            s_Elements.Add(new(VertexUsage.BoneIndices, VertexFormat.UByte4, 8, 0));
            s_Elements.Add(new(VertexUsage.BoneWeights, VertexFormat.UByte4N, 12, 0));
            s_Elements.Add(new(VertexUsage.Color0, VertexFormat.UByte4N, 16, 0));
        }
        var s_Normal = p_Kind == MeshKind.Skinned ? 20 : 8;
        s_Elements.Add(new(VertexUsage.Normal, VertexFormat.Half4, (byte)s_Normal, 0));
        s_Elements.Add(new(VertexUsage.Tangent, VertexFormat.Half4, (byte)(s_Normal + 8), 0));
        s_Elements.Add(new(VertexUsage.TexCoord0, VertexFormat.Half2, (byte)(s_Normal + 16), 0));
        if (p_Kind == MeshKind.Composite)
            s_Elements.Add(new(VertexUsage.BoneIndices, VertexFormat.UByte4, 28, 0));
        else
            s_Elements.Add(new(VertexUsage.TexCoord1, VertexFormat.Half2, (byte)(s_Normal + 20), 0));
        return s_Elements;
    }

    static Vector3 Point(float[] p_Data, int p_Index) =>
        new(p_Data[p_Index * 3], p_Data[p_Index * 3 + 1], p_Data[p_Index * 3 + 2]);

    static Vector2 Uv(Part p_Part, int p_Index) => new(p_Part.Uv[p_Index * 2], p_Part.Uv[p_Index * 2 + 1]);

    static void WriteVertex(BinaryWriter p_Writer, Part p_Part, int p_Index, Draw p_Draw, int p_PartIndex,
        Vector3 p_Position, Vector3 p_Du, Vector3 p_Dv)
    {
        var s_Normal = Vector3.Normalize(Point(p_Part.Normals, p_Index));
        var s_Uv = Uv(p_Part, p_Index);
        var s_Tangent = p_Du - s_Normal * Vector3.Dot(s_Normal, p_Du);
        if (s_Tangent.LengthSquared() < 1e-12f)
            s_Tangent = Vector3.Cross(s_Normal, Math.Abs(s_Normal.X) < 0.9f ? Vector3.UnitX : Vector3.UnitY);
        s_Tangent = -Vector3.Normalize(s_Tangent);
        var s_Sign = Vector3.Dot(Vector3.Cross(s_Normal, s_Tangent), p_Dv) < 0 ? -1 : 1;

        void Write(float p_Number)
        {
            var s_Value = (Half)p_Number;
            if (!Half.IsFinite(s_Value))
                throw new InvalidDataException("A vertex has a zero normal or a value outside the half-float range.");
            p_Writer.Write(s_Value);
        }

        Write(p_Position.X);
        Write(p_Position.Y);
        Write(p_Position.Z);
        Write(s_Sign);
        if (p_Draw.Palette.Count > 0)
            WriteSkin(p_Writer, p_Part, p_Index, p_Draw.Palette);
        Write(s_Normal.X);
        Write(s_Normal.Y);
        Write(s_Normal.Z);
        Write(1);
        Write(s_Tangent.X);
        Write(s_Tangent.Y);
        Write(s_Tangent.Z);
        Write(1);
        Write(s_Uv.X);
        Write(s_Uv.Y);
        if (p_PartIndex >= 0)
            p_Writer.Write((uint)p_PartIndex * 0x01010101u);
        else
        {
            Write(s_Uv.X);
            Write(s_Uv.Y);
            if (p_Draw.Palette.Count > 0)
                p_Writer.Write(0u);
        }
    }

    public static MeshSetModel Mesh(Asset p_Asset, string p_Name)
    {
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        var s_Composite = PhysicsAssets.IsBreakable(p_Asset);
        var s_Skinned = p_Asset.Bones is { Length: > 0 };
        var s_Kind = s_Composite ? MeshKind.Composite : s_Skinned ? MeshKind.Skinned : MeshKind.Rigid;
        byte s_Stride = s_Skinned ? (byte)48 : (byte)32;
        if (s_Composite && p_Asset.Parts.Length > 192)
            throw new InvalidDataException("A composite mesh subset uses a 192-bit part mask.");
        var s_Parts = s_Composite ? Enumerable.Range(0, p_Asset.Parts.Length).Select(i => (ushort)i).ToArray() : null;
        var s_Elements = Elements(s_Kind);
        var s_Faces = new List<Face>();
        var s_PartBounds = new List<Vector4>();
        var s_PartMasks = new List<byte>();
        foreach (var s_Part in p_Asset.Parts)
        {
            var s_Count = s_Part.Positions.Length / 3;
            if (s_Part.Positions.Length != 3 * s_Count || s_Part.Normals.Length != s_Count * 3 ||
                s_Part.Uv.Length != s_Count * 2 || s_Part.Indices.Length != 3 * s_Part.Slots.Length ||
                s_Part.Indices.Any(i => i < 0 || i >= s_Count) ||
                s_Part.Slots.Any(i => i < 0 || i >= p_Asset.Materials.Length))
                throw new InvalidDataException($"Invalid vertex, UV, triangle or material array on {s_Part.Id}.");

            if (s_Part.Joints != null || s_Part.Weights != null)
            {
                if (!s_Skinned || s_Part.Joints?.Length != s_Count * 4 || s_Part.Weights?.Length != s_Count * 4 ||
                    s_Part.Joints.Any(j => j < 0 || j >= p_Asset.Bones!.Length) || s_Part.Weights.Any(w => w < 0))
                    throw new InvalidDataException($"Invalid skin data on {s_Part.Id}.");
            }

            if (s_Composite)
            {
                var s_Lower = new Vector3(float.MaxValue);
                var s_Upper = new Vector3(float.MinValue);
                for (var i = 0; i < s_Count; i++)
                {
                    var s_Point = Point(s_Part.Positions, i);
                    s_Lower = Vector3.Min(s_Lower, s_Point);
                    s_Upper = Vector3.Max(s_Upper, s_Point);
                }
                s_PartBounds.Add(new Vector4(s_Lower, 0));
                s_PartBounds.Add(new Vector4(s_Upper, 0));
            }
            for (var i = 0; i < s_Part.Slots.Length; i++)
                s_Faces.Add(new(s_Part, i * 3, s_Part.Slots[i]));
        }

        if (s_Faces.Count == 0)
            throw new InvalidDataException("The selected asset has no triangles.");

        var s_Subsets = new List<MeshSubsetModel>();
        using var s_Buffer = new MemoryStream();
        using var s_Writer = new BinaryWriter(s_Buffer);
        foreach (var s_Draw in Draws(s_Faces, s_Kind))
        {
            if (s_Skinned && s_Draw.Palette.Count == 0)
                throw new InvalidDataException("A skinned subset has no weighted bones.");
            var s_Offset = (uint)s_Buffer.Position;
            var s_Mask = new byte[24];
            double s_Area = 0;
            double s_UvArea = 0;
            foreach (var (s_Part, s_First, _) in s_Draw.Faces)
            {
                var s_PartIndex = s_Composite ? Array.IndexOf(p_Asset.Parts, s_Part) : -1;
                if (s_PartIndex >= 0)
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
                if (Math.Abs(s_Det) > 1e-12f)
                {
                    s_Du = (s_E1 * s_D2.Y - s_E2 * s_D1.Y) / s_Det;
                    s_Dv = (s_E2 * s_D1.X - s_E1 * s_D2.X) / s_Det;
                    s_Area += Vector3.Cross(s_E1, s_E2).Length();
                    s_UvArea += Math.Abs(s_Det);
                }

                for (var i = s_First; i < s_First + 3; i++)
                {
                    var s_Index = s_Part.Indices[i];
                    var s_Position = Point(s_Part.Positions, s_Index);
                    s_Min = Vector3.Min(s_Min, s_Position);
                    s_Max = Vector3.Max(s_Max, s_Position);
                    WriteVertex(s_Writer, s_Part, s_Index, s_Draw, s_PartIndex, s_Position, s_Du, s_Dv);
                }
            }

            if (s_Composite)
                s_PartMasks.AddRange(s_Mask);
            var s_Palette = s_Skinned ? s_Draw.Palette.ToArray() : s_Parts;
            var s_Ratio = s_UvArea > 0 ? (float)Math.Sqrt(s_Area / s_UvArea) : 1f;
            s_Subsets.Add(new MeshSubsetModel
            {
                MaterialIndex = (uint)s_Draw.Slot,
                MaterialName = p_Asset.Materials[s_Draw.Slot].Name,
                VertexOffset = s_Offset,
                StartIndex = s_Offset / s_Stride,
                PrimitiveCount = (uint)s_Draw.Faces.Count,
                VertexCount = (uint)s_Draw.Faces.Count * 3,
                VertexStride = s_Stride,
                BonesPerVertex = s_Skinned ? (byte)4 : (byte)0,
                BoneCount = checked((byte)(s_Palette?.Length ?? 0)),
                BoneIndices = s_Palette,
                TexCoordRatios = [s_Ratio, s_Ratio, 1, 1, 1, 1],
                Streams = [new(s_Stride, VertexClassification.PerVertex)],
                Elements = s_Elements
            });
        }

        var s_VertexBytes = (uint)s_Buffer.Position;
        var s_IndexSize = s_Subsets.Max(p_Subset => p_Subset.VertexCount) <= 65536 ? 2 : 4;
        foreach (var s_Subset in s_Subsets)
        {
            for (uint i = 0; i < s_Subset.VertexCount; i++)
            {
                if (s_IndexSize == 2)
                    s_Writer.Write((ushort)i);
                else
                    s_Writer.Write(i);
            }
        }

        var s_IndexBytes = (uint)s_Buffer.Position - s_VertexBytes;
        while (s_Buffer.Position % 16 != 0)
            s_Writer.Write((byte)0);

        var s_LodName = p_Name + "_lod0";
        var s_Bones = s_Skinned
            ? s_Subsets.SelectMany(s => s.BoneIndices!).Distinct().Order().Select(i => (uint)i).ToArray()
            : [];
        var s_Lod = new MeshLodModel
        {
            Kind = s_Kind,
            Bones = s_Bones,
            BoneShortNames = s_Bones.Select(i => Utils.HashQuickLowerCase(
                i == 0 ? "Reference" : p_Asset.Bones![i - Animation.HelperCount].Name.Replace('.', '_'))).ToArray(),
            PartBoundingBoxes = s_PartBounds.ToArray(),
            PartTransforms = Enumerable.Repeat(Matrix4x4.Identity with { M44 = 0 }, s_PartBounds.Count / 2).ToArray(),
            SubsetPartIndices = s_PartMasks.ToArray(),
            Name = s_LodName,
            ShortName = s_LodName.Split('/')[^1],
            NameHash = Utils.HashQuickLowerCase(s_LodName),
            ShaderDebugName = "Mesh:" + s_LodName,
            Flags = MeshFlags.IsBaseLod,
            VertexDataSize = s_VertexBytes,
            IndexDataSize = s_IndexBytes,
            IndexSize = s_IndexSize,
            Subsets = s_Subsets,
            CategorySubsetIndices = [Enumerable.Range(0, s_Subsets.Count).Select(i => checked((byte)i)).ToArray(), [], [], []]
        };
        return new MeshSetModel
        {
            Kind = s_Kind,
            Name = p_Name,
            ShortName = p_Name.Split('/')[^1],
            NameHash = Utils.HashQuickLowerCase(p_Name),
            Lods = [s_Lod],
            BoundsMin = s_Min,
            BoundsMax = s_Max,
            EmbeddedData = s_Buffer.ToArray()
        };
    }

    public static byte[] Collision(Asset p_Asset)
    {
        var s_Physics = PhysicsAssets.Collision(p_Asset);
        return s_Physics.Serialize(out var s_Data) ? s_Data : throw new InvalidDataException("Cannot serialize collision.");
    }
}
