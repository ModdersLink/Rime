using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.Mesh.Sets;

namespace Rime.Authoring;

internal static class Geometry
{
    static Vector3 Point(float[] p_Data, int p_Index) =>
        new(p_Data[p_Index * 3], p_Data[p_Index * 3 + 1], p_Data[p_Index * 3 + 2]);

    static Vector2 Uv(Part p_Part, int p_Index) => new(p_Part.Uv[p_Index * 2], p_Part.Uv[p_Index * 2 + 1]);

    static void WriteVertex(BinaryWriter p_Writer, Vector3 p_Position, Vector3 p_Normal, Vector2 p_Uv, Vector3 p_Du, Vector3 p_Dv)
    {
        var s_Normal = Vector3.Normalize(p_Normal);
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
        Write(s_Normal.X);
        Write(s_Normal.Y);
        Write(s_Normal.Z);
        Write(1);
        Write(s_Tangent.X);
        Write(s_Tangent.Y);
        Write(s_Tangent.Z);
        Write(1);
        Write(p_Uv.X);
        Write(p_Uv.Y);
        Write(p_Uv.X);
        Write(p_Uv.Y);
    }

    public static MeshSetModel Mesh(Asset p_Asset, string p_Name)
    {
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        var s_Faces = new List<(Part Part, int Corner, int Slot)>();
        foreach (var s_Part in p_Asset.Parts)
        {
            var s_Count = s_Part.Positions.Length / 3;
            if (s_Part.Positions.Length != 3 * s_Count || s_Part.Normals.Length != s_Count * 3 ||
                s_Part.Uv.Length != s_Count * 2 || s_Part.Indices.Length != 3 * s_Part.Slots.Length ||
                s_Part.Indices.Any(i => i < 0 || i >= s_Count) ||
                s_Part.Slots.Any(i => i < 0 || i >= p_Asset.Materials.Length))
                throw new InvalidDataException($"Invalid vertex, UV, triangle or material array on {s_Part.Id}.");

            for (var i = 0; i < s_Part.Slots.Length; i++)
                s_Faces.Add((s_Part, i * 3, s_Part.Slots[i]));
        }

        if (s_Faces.Count == 0)
            throw new InvalidDataException("The selected asset has no triangles.");

        var s_Subsets = new List<MeshSubsetModel>();
        using var s_Buffer = new MemoryStream();
        using var s_Writer = new BinaryWriter(s_Buffer);
        foreach (var s_Group in s_Faces.GroupBy(p_Face => p_Face.Slot).OrderBy(p_Group => p_Group.Key))
        {
            var s_Offset = (uint)s_Buffer.Position;
            double s_Area = 0;
            double s_UvArea = 0;
            foreach (var (s_Part, s_First, _) in s_Group)
            {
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
                    WriteVertex(s_Writer, s_Position, Point(s_Part.Normals, s_Index), Uv(s_Part, s_Index), s_Du, s_Dv);
                }
            }

            var s_Ratio = s_UvArea > 0 ? (float)Math.Sqrt(s_Area / s_UvArea) : 1f;
            s_Subsets.Add(new MeshSubsetModel
            {
                MaterialIndex = (uint)s_Group.Key,
                MaterialName = p_Asset.Materials[s_Group.Key].Name,
                VertexOffset = s_Offset,
                StartIndex = s_Offset / 32,
                PrimitiveCount = (uint)s_Group.Count(),
                VertexCount = (uint)s_Group.Count() * 3,
                VertexStride = 32,
                TexCoordRatios = [s_Ratio, s_Ratio, 1, 1, 1, 1],
                Streams = [new(32, VertexClassification.PerVertex)],
                Elements =
                [
                    new(VertexUsage.Pos, VertexFormat.Half3, 0, 0),
                    new(VertexUsage.BinormalSign, VertexFormat.Half, 6, 0),
                    new(VertexUsage.Normal, VertexFormat.Half4, 8, 0),
                    new(VertexUsage.Tangent, VertexFormat.Half4, 16, 0),
                    new(VertexUsage.TexCoord0, VertexFormat.Half2, 24, 0),
                    new(VertexUsage.TexCoord1, VertexFormat.Half2, 28, 0)
                ]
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
        var s_Lod = new MeshLodModel
        {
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
        var s_Shapes = new List<hkpCollisionShape>();
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        foreach (var s_Box in p_Asset.Colliders)
        {
            if (s_Box.Min.Length != 3 || s_Box.Max.Length != 3 || !p_Asset.Parts.Any(p_Part => p_Part.Id == s_Box.Part))
                throw new InvalidDataException($"Invalid collision box for {s_Box.Part}.");
            var s_Lower = Point(s_Box.Min, 0);
            var s_Upper = Point(s_Box.Max, 0);
            var s_Size = s_Upper - s_Lower;
            if (s_Size.X <= 0 || s_Size.Y <= 0 || s_Size.Z <= 0)
                throw new InvalidDataException($"Collision box for {s_Box.Part} needs positive thickness.");
            s_Min = Vector3.Min(s_Min, s_Lower);
            s_Max = Vector3.Max(s_Max, s_Upper);
            s_Shapes.Add(new hkpCollisionShape
            {
                Kind = "box",
                HalfExtents = s_Size * 0.5f,
                Placement = new hkpPlacement(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, (s_Lower + s_Upper) * 0.5f)
            });
        }

        var s_Bounds = new HavokAabb(new(s_Min, 0), new(s_Max, 0));
        var s_Physics = HavokPhysicsData.CreateSinglePart(HkPhysicsBuilder.Build(s_Shapes), s_Bounds, 0);
        return s_Physics.Serialize(out var s_Data) ? s_Data : throw new InvalidDataException("Cannot serialize collision.");
    }
}
