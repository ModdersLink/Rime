using System.Buffers.Binary;
using System.Numerics;

namespace RimeLib.Havok.Frostbite1_5;

/// <param name="Name">What the body is for. The one the world collides with is called <see cref="PhysicsFile.Hull"/>.</param>
/// <param name="Shapes">Its shapes, each with its part and its place in the body.</param>
public sealed record PhysicsBody(string Name, IReadOnlyList<PhysicsShape> Shapes);

/// <param name="Part">The part of the object the shape is of.</param>
/// <param name="Material">The physics material, -1 when the shape has none of its own.</param>
public sealed record PhysicsShape(int Part, int Material, hkpCollisionShape Shape);

/// <summary>
/// A Frostbite 1.5 HavokPhysicsData: the names and bounds of the object's parts, then its rigid bodies as a Havok 5.5 packfile.
/// </summary>
public sealed class PhysicsFile
{
    /// <summary>The body the world, with its bullets and soldiers, collides with.</summary>
    public const string Hull = "h";

    /// <summary>The bodies of a model group with the exact shapes of its members: one of each member, in the member's own space.</summary>
    public const string Detail = "detail";

    private const int c_MaxDepth = 64;

    private readonly Packfile m_Packfile;

    public PhysicsFile(byte[] p_Resource)
    {
        m_Packfile = new Packfile(p_Resource);
        if (m_Packfile.Start >= 8)
        {
            var s_Count = BinaryPrimitives.ReadInt32LittleEndian(p_Resource);
            PartHashes = Enumerable.Range(0, s_Count).Select(i => BinaryPrimitives.ReadUInt32LittleEndian(p_Resource.AsSpan(8 + 4 * i))).ToArray();
        }

        Materials = m_Packfile.Objects("HavokMaterial").Select(p_Material => m_Packfile.Pointer(p_Material) is { } s_Name ? m_Packfile.Text(s_Name) : "").ToArray();
        Bodies = m_Packfile.Objects("hkpRigidBody").Select(ReadBody).ToArray();
    }

    /// <summary>The hashes of the parts' names in lower case.</summary>
    public IReadOnlyList<uint> PartHashes { get; } = [];

    public IReadOnlyList<string> Materials { get; }
    public IReadOnlyList<PhysicsBody> Bodies { get; }

    private PhysicsBody ReadBody(int p_Body)
    {
        var s_Shapes = new List<PhysicsShape>();
        if (m_Packfile.Pointer(p_Body + 0x10) is { } s_Shape)
        {
            var s_Transform = p_Body + 0xE0;
            AddShape(s_Shape, new hkpPlacement(m_Packfile.Vector(s_Transform), m_Packfile.Vector(s_Transform + 16), m_Packfile.Vector(s_Transform + 32),
                m_Packfile.Vector(s_Transform + 48)), 0, s_Shapes);
        }

        return new(m_Packfile.Pointer(p_Body + 0x70) is { } s_Name ? m_Packfile.Text(s_Name) : "", s_Shapes);
    }

    private void AddShape(int p_Shape, hkpPlacement p_Placement, int p_Depth, List<PhysicsShape> p_Shapes)
    {
        if (p_Depth > c_MaxDepth)
            throw new InvalidDataException("The shapes of the Havok packfile are nested too deep.");

        var s_Class = m_Packfile.Class(p_Shape);
        var s_Part = m_Packfile.Int32(p_Shape + 8) & 0xFF;
        var s_Radius = m_Packfile.Float(p_Shape + 0x10);
        void Add(hkpCollisionShape p_Leaf)
        {
            p_Leaf.Placement = p_Placement;
            p_Leaf.Centre = p_Placement.Translation;
            p_Shapes.Add(new(s_Part, -1, p_Leaf));
        }

        switch (s_Class)
        {
            case "hkpMoppBvTreeShape":
                AddShape(m_Packfile.Target(p_Shape + 0x34), p_Placement, p_Depth + 1, p_Shapes);
                break;
            case "hkpListShape":
                foreach (var s_Child in m_Packfile.Array(p_Shape + 0x18, 16))
                    AddShape(m_Packfile.Target(s_Child), p_Placement, p_Depth + 1, p_Shapes);
                break;
            case "hkpConvexTranslateShape":
                AddShape(m_Packfile.Target(p_Shape + 0x18), p_Placement.Compose(hkpPlacement.FromTranslation(m_Packfile.Vector(p_Shape + 0x20))), p_Depth + 1, p_Shapes);
                break;
            case "hkpBoxShape":
                Add(new() { Kind = "box", Radius = s_Radius, HalfExtents = m_Packfile.Vector(p_Shape + 0x20) });
                break;
            case "hkpSphereShape":
                Add(new() { Kind = "sphere", Radius = s_Radius });
                break;
            case "hkpCapsuleShape":
                Add(new() { Kind = "capsule", Radius = s_Radius, VertexA = m_Packfile.Vector(p_Shape + 0x20), VertexB = m_Packfile.Vector(p_Shape + 0x30) });
                break;
            case "hkpCylinderShape":
                Add(new()
                {
                    Kind = "cylinder", Radius = s_Radius, CylinderRadius = m_Packfile.Float(p_Shape + 0x14),
                    VertexA = m_Packfile.Vector(p_Shape + 0x20), VertexB = m_Packfile.Vector(p_Shape + 0x30),
                });
                break;
            case "hkpConvexVerticesShape":
                Add(new()
                {
                    Kind = "convex", Radius = s_Radius,
                    // Blocks of the x, the y and the z of four vertices, the last filled up.
                    Vertices = m_Packfile.Array(p_Shape + 0x40, 48).SelectMany(p_Block => Enumerable.Range(0, 4).Select(i =>
                            new Vector3(m_Packfile.Float(p_Block + 4 * i), m_Packfile.Float(p_Block + 16 + 4 * i), m_Packfile.Float(p_Block + 32 + 4 * i))))
                        .Take(m_Packfile.Int32(p_Shape + 0x4C)).ToList(),
                    Planes = m_Packfile.Array(p_Shape + 0x50, 16).Select(m_Packfile.Vector4).ToList(),
                });
                break;
            case "hkpExtendedMeshShape" or "hkpStorageExtendedMeshShape":
                AddMesh(p_Shape, p_Placement, p_Depth, p_Shapes, s_Class == "hkpStorageExtendedMeshShape");
                break;
            default:
                throw new NotSupportedException($"The Havok packfile has a shape of the class '{s_Class}'.");
        }
    }

    private void AddMesh(int p_Shape, hkpPlacement p_Placement, int p_Depth, List<PhysicsShape> p_Shapes, bool p_IsStored)
    {
        // Only a subpart that has triangles has them stored.
        var s_Triangles = m_Packfile.Array(p_Shape + 0x50, 64).Where(p_Subpart => m_Packfile.Int32(p_Subpart + 0x10) > 0).ToArray();
        var s_Stored = p_IsStored ? m_Packfile.Array(p_Shape + 0xC0, 4).Select(m_Packfile.Target).ToArray() : [];
        if (s_Triangles.Length > s_Stored.Length)
            throw new NotSupportedException("The Havok packfile has a mesh without its triangles.");

        for (var i = 0; i < s_Triangles.Length; i++)
        {
            var s_Storage = s_Stored[i];
            var s_Indices = m_Packfile.Array(s_Storage + 0x14, 2).Select(p_Index => (int)m_Packfile.UInt16(p_Index)).ToArray();
            var s_Materials = m_Packfile.Array(s_Storage + 0x38, 4).Take(1).Select(m_Packfile.Int32).ToArray();
            p_Shapes.Add(new(m_Packfile.Int32(s_Triangles[i] + 0x20) & 0xFF, s_Materials is [var s_Material] ? s_Material : -1, new hkpCollisionShape
            {
                Kind = "mesh",
                Placement = p_Placement,
                Centre = p_Placement.Translation,
                Vertices = m_Packfile.Array(s_Storage + 0x08, 16).Select(m_Packfile.Vector).ToList(),
                // Four indices a triangle, of which the last is none.
                Indices = s_Indices.Where((_, p_Index) => p_Index % 4 != 3).ToList(),
            }));
        }

        foreach (var s_Subpart in m_Packfile.Array(p_Shape + 0x58, 64))
        {
            var s_Rotation = m_Packfile.Vector4(s_Subpart + 0x20);
            var s_Placement = p_Placement.Compose(hkpPlacement.FromQsTransform(m_Packfile.Vector(s_Subpart + 0x30),
                new Quaternion(s_Rotation.X, s_Rotation.Y, s_Rotation.Z, s_Rotation.W), Vector3.One));
            foreach (var s_Child in m_Packfile.Array(s_Subpart + 0x10, 4))
                AddShape(m_Packfile.Target(s_Child), s_Placement, p_Depth + 1, p_Shapes);
        }
    }
}
