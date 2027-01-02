using System.Numerics;

namespace RimeLib.Havok.Authoring;

/// <summary>
/// One fitted shape as the Blender export contract writes it: anchor space, metres. Kind is box (the default), sphere,
/// capsule, cylinder, convex (flat vertex triples and plane quadruples) or mesh (flat vertex triples and triangle
/// indices). A collider with a bone belongs to bone collision or a ragdoll (<see cref="IRigPhysicsBuilder"/>):
/// LocalMin and LocalMax are its bounds in the bone's rest space, BoneCollision makes it a capsule that follows the
/// animated bone and Ragdoll makes it a simulated body.
/// </summary>
public sealed record Collider(string Part, float[] Min, float[] Max, string Kind = "box", int? Bone = null,
    float[]? Vertices = null, float[]? Planes = null, int[]? Indices = null, float[]? LocalMin = null,
    float[]? LocalMax = null, RagdollLimits? Ragdoll = null, bool BoneCollision = true)
{
    /// <summary>An axis-aligned box.</summary>
    public readonly record struct Bounds(Vector3 Min, Vector3 Max)
    {
        public Vector3 Center => (Min + Max) / 2;
        public Vector3 Size => Max - Min;

        public Bounds Union(Bounds p_Other) => new(Vector3.Min(Min, p_Other.Min), Vector3.Max(Max, p_Other.Max));
    }

    /// <summary>A box around the vertices that the triangles of a part use.</summary>
    public static Collider Fit(string p_Part, float[] p_Positions, int[] p_Indices)
    {
        if (p_Positions.Length % 3 != 0 || p_Indices.Length % 3 != 0 || p_Indices.Any(p_I => p_I < 0 || p_I >= p_Positions.Length / 3))
            throw new InvalidDataException($"Invalid vertex or triangle array on {p_Part}.");

        if (p_Indices.Length == 0)
            throw new InvalidDataException($"Part {p_Part} has no triangles to fit a collision box to. Give it a collider or geometry.");

        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        foreach (var s_Index in p_Indices)
        {
            var s_Vertex = new Vector3(p_Positions.AsSpan(s_Index * 3, 3));
            s_Min = Vector3.Min(s_Min, s_Vertex);
            s_Max = Vector3.Max(s_Max, s_Vertex);
        }

        return new Collider(p_Part, [s_Min.X, s_Min.Y, s_Min.Z], [s_Max.X, s_Max.Y, s_Max.Z]);
    }

    /// <summary>The collider's box. Throws InvalidDataException naming the part for invalid bounds.</summary>
    public static Bounds Box(Collider p_Collider)
    {
        if (p_Collider.Min is not { Length: 3 } || p_Collider.Max is not { Length: 3 })
            throw new InvalidDataException($"Invalid collision bounds for {p_Collider.Part}.");

        var s_Box = new Bounds(new Vector3(p_Collider.Min), new Vector3(p_Collider.Max));
        if (p_Collider.Kind != "mesh" && (s_Box.Size.X <= 0 || s_Box.Size.Y <= 0 || s_Box.Size.Z <= 0))
            throw new InvalidDataException($"Collision for {p_Collider.Part} needs positive thickness.");

        return s_Box;
    }

    /// <summary>The collider with its bounds in the bone's rest space. Throws InvalidDataException naming the part when it has none.</summary>
    public static Collider Local(Collider p_Collider)
    {
        if (p_Collider.LocalMin == null || p_Collider.LocalMax == null)
            throw new InvalidDataException($"Missing joint-space bounds on {p_Collider.Part}.");

        return p_Collider with { Min = p_Collider.LocalMin, Max = p_Collider.LocalMax };
    }

    /// <summary>The axis along the longest side, the radius from the smaller remaining side and the length between the end centres.</summary>
    public static (int Axis, float Radius, float Length) Capsule(Bounds p_Box)
    {
        var s_Size = p_Box.Size;
        var s_Axis = s_Size.X >= MathF.Max(s_Size.Y, s_Size.Z) ? 0 : s_Size.Y >= s_Size.Z ? 1 : 2;
        var s_Diameter = MathF.Min(s_Size[(s_Axis + 1) % 3], s_Size[(s_Axis + 2) % 3]);
        return (s_Axis, s_Diameter / 2, s_Size[s_Axis] - s_Diameter);
    }

    /// <summary>The collider as one collision leaf in anchor space. Throws InvalidDataException naming the part for an invalid shape.</summary>
    public static hkpCollisionShape Shape(Collider p_Collider)
    {
        var s_Box = Box(p_Collider);
        var s_Half = s_Box.Size / 2;
        var s_Shape = new hkpCollisionShape
        {
            Kind = p_Collider.Kind,
            Placement = new hkpPlacement(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, s_Box.Center),
        };

        switch (p_Collider.Kind)
        {
            case "box":
                s_Shape.HalfExtents = s_Half;
                break;

            case "sphere":
                s_Shape.Radius = MathF.Min(s_Half.X, MathF.Min(s_Half.Y, s_Half.Z));
                break;

            case "cylinder":
            case "capsule":
            {
                var (s_Axis, s_Radius, s_Length) = Capsule(s_Box);
                var s_End = Vector3.Zero;
                if (p_Collider.Kind == "capsule")
                {
                    s_Shape.Radius = s_Radius;
                    s_End[s_Axis] = s_Length / 2;
                    if (s_End == Vector3.Zero)
                        s_Shape.Kind = "sphere";
                }
                else
                {
                    s_Shape.CylinderRadius = s_Radius;
                    s_End[s_Axis] = s_Half[s_Axis];
                }

                s_Shape.VertexA = -s_End;
                s_Shape.VertexB = s_End;
                break;
            }

            case "convex":
                if (p_Collider.Vertices is not { Length: >= 12 } || p_Collider.Vertices.Length % 3 != 0 ||
                    p_Collider.Planes is not { Length: >= 16 } || p_Collider.Planes.Length % 4 != 0)
                    throw new InvalidDataException($"Invalid hull for {p_Collider.Part}.");

                s_Shape.Placement = hkpPlacement.Identity;
                for (var i = 0; i < p_Collider.Vertices.Length; i += 3)
                    s_Shape.Vertices.Add(new Vector3(p_Collider.Vertices.AsSpan(i, 3)));
                for (var i = 0; i < p_Collider.Planes.Length; i += 4)
                    s_Shape.Planes.Add(new Vector4(p_Collider.Planes.AsSpan(i, 4)));
                break;

            case "mesh":
                AddMesh(s_Shape, p_Collider);
                break;

            default:
                throw new InvalidDataException($"Unknown collision shape {p_Collider.Kind} on {p_Collider.Part}.");
        }

        return s_Shape;
    }

    static void AddMesh(hkpCollisionShape p_Shape, Collider p_Collider)
    {
        var s_Vertices = p_Collider.Vertices;
        var s_Indices = p_Collider.Indices;
        if (s_Vertices == null || s_Vertices.Length % 3 != 0 || s_Indices == null || s_Indices.Length % 3 != 0 ||
            s_Indices.Any(p_I => p_I < 0 || p_I >= s_Vertices.Length / 3))
            throw new InvalidDataException($"Invalid triangle collision on {p_Collider.Part}.");

        var s_Compact = new Dictionary<int, int>();
        p_Shape.Placement = hkpPlacement.Identity;
        Vector3 Point(int p_Index) => new(s_Vertices.AsSpan(p_Index * 3, 3));

        for (var i = 0; i < s_Indices.Length; i += 3)
        {
            var a = Point(s_Indices[i]);
            var b = Point(s_Indices[i + 1]);
            var c = Point(s_Indices[i + 2]);

            // The engine gives degenerate triangles no shape key.
            if (IsDegenerate(a, b, c))
                continue;

            foreach (var s_Index in s_Indices.AsSpan(i, 3))
            {
                if (s_Compact.TryAdd(s_Index, s_Compact.Count))
                    p_Shape.Vertices.Add(Point(s_Index));
                p_Shape.Indices.Add(s_Compact[s_Index]);
            }
        }

        if (p_Shape.Indices.Count == 0)
            throw new InvalidDataException($"No usable collision triangles on {p_Collider.Part}.");
    }

    /// <summary>hkpTriangleUtil::isDegenerate with the default tolerance, which getNextKey uses to skip triangles.</summary>
    public static bool IsDegenerate(Vector3 a, Vector3 b, Vector3 c)
    {
        var q = a - b;
        var r = c - b;
        var qr = Vector3.Dot(q, r);
        return Vector3.Cross(q, a - c).LengthSquared() < 1e-7f || Vector3.Cross(q, r).LengthSquared() < 1e-7f ||
            q.LengthSquared() * r.LengthSquared() == qr * qr;
    }
}

