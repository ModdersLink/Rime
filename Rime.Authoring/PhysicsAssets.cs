using System.Numerics;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Packfile;

namespace Rime.Authoring;

internal record RagdollBody(float Mass, string Type, float[] Twist, float Cone, float[] Plane);

internal static partial class PhysicsAssets
{
    internal static bool IsBreakable(Asset p_Asset) => p_Asset.Bones is not { Length: > 0 } &&
        p_Asset.Parts.Length > 1 && p_Asset.Editor?.Connections is { Length: > 0 };

    internal static bool HasCollision(Asset p_Asset) =>
        IsBreakable(p_Asset) || p_Asset.Colliders.Any(c => c.Bone == null);

    internal static bool IsFixed(Asset p_Asset, Part p_Part) =>
        p_Asset.Editor?.Fixed?.GetValueOrDefault(p_Part.Id, p_Part.Fixed) ?? p_Part.Fixed;

    private readonly record struct Bounds(Vector3 Min, Vector3 Max)
    {
        public Vector3 Center => (Min + Max) / 2;
        public Vector3 Size => Max - Min;
        public HavokAabb Box => new(new Vector4(Min, 0), new Vector4(Max, 0));

        public Bounds Union(Bounds p_Other) =>
            new(Vector3.Min(Min, p_Other.Min), Vector3.Max(Max, p_Other.Max));
    }

    private static Bounds Box(Collider p_Collider)
    {
        if (p_Collider.Min.Length != 3 || p_Collider.Max.Length != 3)
            throw new InvalidDataException($"Invalid collision bounds for {p_Collider.Part}.");
        var s_Box = new Bounds(new Vector3(p_Collider.Min), new Vector3(p_Collider.Max));
        if (p_Collider.Kind != "mesh" && (s_Box.Size.X <= 0 || s_Box.Size.Y <= 0 || s_Box.Size.Z <= 0))
            throw new InvalidDataException($"Collision for {p_Collider.Part} needs positive thickness.");
        return s_Box;
    }

    private static Collider Fit(Part p_Part)
    {
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        foreach (var s_Index in p_Part.Indices)
        {
            var s_Vertex = new Vector3(p_Part.Positions.AsSpan(s_Index * 3, 3));
            s_Min = Vector3.Min(s_Min, s_Vertex);
            s_Max = Vector3.Max(s_Max, s_Vertex);
        }
        return new Collider(p_Part.Id, [s_Min.X, s_Min.Y, s_Min.Z], [s_Max.X, s_Max.Y, s_Max.Z]);
    }

    private static hkpCollisionShape Shape(Collider p_Collider)
    {
        var s_Box = Box(p_Collider);
        var s_Half = s_Box.Size / 2;
        var s_Shape = new hkpCollisionShape
        {
            Kind = p_Collider.Kind,
            Placement = new hkpPlacement(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, s_Box.Center)
        };
        switch (p_Collider.Kind)
        {
            case "box":
                s_Shape.HalfExtents = s_Half;
                break;
            case "sphere":
                s_Shape.Radius = Math.Min(s_Half.X, Math.Min(s_Half.Y, s_Half.Z));
                break;
            case "cylinder":
            case "capsule":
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
            case "mesh":
                AddMesh(s_Shape, p_Collider);
                break;
            case "convex":
                if (p_Collider.Vertices is not { Length: >= 12 } || p_Collider.Vertices.Length % 3 != 0 ||
                    p_Collider.Planes is not { Length: >= 16 } || p_Collider.Planes.Length % 4 != 0)
                    throw new InvalidDataException($"Invalid hull for {p_Collider.Part}.");
                s_Shape.Placement = hkpPlacement.Identity;
                for (int i = 0; i < p_Collider.Vertices.Length; i += 3)
                    s_Shape.Vertices.Add(new Vector3(p_Collider.Vertices.AsSpan(i, 3)));
                for (int i = 0; i < p_Collider.Planes.Length; i += 4)
                    s_Shape.Planes.Add(new Vector4(p_Collider.Planes.AsSpan(i, 4)));
                break;
            default:
                throw new InvalidDataException($"Unknown collision shape {p_Collider.Kind}.");
        }
        return s_Shape;
    }

    private static void AddMesh(hkpCollisionShape p_Shape, Collider p_Collider)
    {
        var s_Vertices = p_Collider.Vertices;
        var s_Indices = p_Collider.Indices;
        if (s_Vertices == null || s_Vertices.Length % 3 != 0 || s_Indices == null || s_Indices.Length % 3 != 0 ||
            s_Indices.Any(i => i < 0 || i >= s_Vertices.Length / 3))
            throw new InvalidDataException($"Invalid triangle collision on {p_Collider.Part}.");

        var s_Compact = new Dictionary<int, int>();
        p_Shape.Placement = hkpPlacement.Identity;
        Vector3 Point(int i) => new(s_Vertices.AsSpan(i * 3, 3));
        for (int i = 0; i < s_Indices.Length; i += 3)
        {
            var a = Point(s_Indices[i]);
            var b = Point(s_Indices[i + 1]);
            var c = Point(s_Indices[i + 2]);
            // Match hkpTriangleUtil::isDegenerate before assigning shape keys.
            var q = a - b;
            var r = c - b;
            var qr = Vector3.Dot(q, r);
            if (Vector3.Cross(q, a - c).LengthSquared() < 1e-7f || Vector3.Cross(q, r).LengthSquared() < 1e-7f ||
                q.LengthSquared() * r.LengthSquared() == qr * qr)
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

    internal static HavokPhysicsData Collision(Asset p_Asset)
    {
        var s_Colliders = p_Asset.Colliders.Where(c => c.Bone == null).ToList();
        if (s_Colliders.Any(c => !p_Asset.Parts.Any(p => p.Id == c.Part)))
            throw new InvalidDataException("A collision shape refers to a missing part.");
        if (!IsBreakable(p_Asset))
        {
            var s_Root = HkPhysicsBuilder.Build(s_Colliders.Select(Shape).ToList());
            var s_Total = s_Colliders.Select(Box).Aggregate((a, b) => a.Union(b));
            return HavokPhysicsData.CreateSinglePart(s_Root, s_Total.Box, 0);
        }

        if (s_Colliders.Any(c => c.Kind == "mesh"))
            throw new InvalidDataException("Use a convex hull or a primitive for breakable parts.");

        // GameEntityData.RuntimeComponentCount includes the controller and is a signed byte.
        if (p_Asset.Parts.Length >= sbyte.MaxValue)
            throw new InvalidDataException("Split this breakable asset into groups of at most 126 parts.");

        var s_Children = new List<(IReadOnlyList<hkpCollisionShape>, hkpPlacement)>();
        var s_Bounds = new List<Bounds>();
        foreach (var s_Part in p_Asset.Parts)
        {
            var s_Proxies = s_Colliders.Where(c => c.Part == s_Part.Id).ToList();
            if (s_Proxies.Count == 0)
                s_Proxies.Add(Fit(s_Part));
            s_Children.Add((s_Proxies.Select(Shape).ToList(), hkpPlacement.Identity));
            s_Bounds.Add(s_Proxies.Select(Box).Aggregate((a, b) => a.Union(b)));
        }
        var (s_Whole, s_Shapes, s_Keys) = HkPhysicsBuilder.BuildBreakable(s_Children);
        var s_Container = new HavokPhysicsContainer { Shapes = [s_Whole] };
        var s_Main = Building(p_Asset, s_Bounds, s_Whole, s_Shapes, s_Keys);
        var s_Bodies = new HkMemoryResourceContainer
        {
            ResourceHandles = [new HkMemoryResourceHandle { Name = "Breakable Body 0", Variant = s_Main }]
        };
        var s_Packfile = new HkRootLevelContainer
        {
            NamedVariants =
            [
                new("PhysicsContainer", s_Container.ClassName, s_Container),
                new("Breakable Bodies", s_Bodies.ClassName, s_Bodies)
            ]
        };
        return HavokPhysicsData.CreateBreakable(s_Packfile, s_Bounds.Select(b => b.Box).ToList());
    }

    private static HkdProperty Flags(params (uint Key, uint Value)[] p_Flags) =>
        new(unchecked((int)0xF0001013), new HkdPropertyFlagSet
        {
            Properties = p_Flags.Select(f => new HkdPropertyFlagSet.Property(f.Key, 0, f.Value, 0)).ToList()
        });

    // hkHalf8 holds the upper bits of rounded float values. The inertia proxy is a solid box.
    private static ushort Packed(float p_Value) =>
        (ushort)(BitConverter.SingleToUInt32Bits(p_Value * 1.00390625f) >> 16);

    private static void SetMass(HkdBreakableShape p_Shape, Bounds p_Bounds)
    {
        var s_Size = p_Bounds.Size;
        var s_Volume = s_Size.X * s_Size.Y * s_Size.Z;
        var s_Mass = s_Volume * 1000;
        var s_Second = s_Size * s_Size * (s_Mass / 12);
        p_Shape.ComAndMass = new Vector4(p_Bounds.Center, s_Mass);
        p_Shape.InertiaAndValues =
        [
            Packed(s_Second.Y + s_Second.Z), Packed(s_Second.X + s_Second.Z), Packed(s_Second.X + s_Second.Y),
            Packed(s_Volume), 0, 0, Packed(0.1f), Packed(p_Shape is HkdCompoundBreakableShape ? 0.7f : 1)
        ];
        p_Shape.MajorAxisSpace = 0xf4808080; // Packed identity quaternion.
    }

    private static HkdBreakableBody Building(Asset p_Asset, List<Bounds> p_Bounds, HkpMoppBvTreeShape p_Whole,
        List<HkpShape> p_Shapes, List<List<uint>> p_Keys)
    {
        var s_Links = new HkdBreakableShapeConnectionList();
        var s_Map = new HkdBreakableBodyShapeKeyToChildMap();
        var s_Compound = new HkdCompoundBreakableShape
        {
            TypeAndFlags = 2,
            ConnectivityType = 2,
            UseChildrenBreakableThreshold = true,
            PhysicsShape = p_Whole,
            ObjectProperties = [new(unchecked((int)0xF0001010), s_Links)]
        };

        // The building controller runs ContactRegion on every detached body. A no-template
        // fracture removes the piece without asking for an external debris cluster.
        var s_Fracture = new HkdDebrisFracture
        {
            RootToLeafRatio = 1_000_000,
            MaxDistanceForConnection = 0.1f,
            RefitPhysicsShapes = 1,
            InsertType = 2,
            Density = 1,
            MaxNumPieces = 0xFFFF001E
        };

        var s_Index = new Dictionary<string, int>();
        for (int i = 0; i < p_Asset.Parts.Length; i++)
        {
            var s_Part = p_Asset.Parts[i];
            s_Index.Add(s_Part.Id, i);
            var s_Keys = p_Keys[i];
            var s_Graphics = new HavokGraphicsShape { NumChildTransforms = 1, DisplayParts = [new((ushort)i, 1)] };
            var s_Child = new HkdBreakableShape
            {
                TypeAndFlags = 1,
                ConnectivityType = 2,
                QualityType = IsFixed(p_Asset, s_Part) ? (byte)1 : (byte)0,
                PhysicsShape = p_Shapes[i],
                UserData = (uint)i,
                ObjectProperties =
                [
                    Flags((0xF0010001, 1), (0xF023DFE4, s_Keys[0] & 0x7fffffff), (0xF023DFE5, (uint)s_Keys.Count)),
                    new(unchecked((int)0xF0010000), s_Graphics)
                ]
            };
            if (s_Child.QualityType != 1)
                s_Child.ObjectProperties.Add(new(unchecked((int)0xF0001012), s_Fracture));
            SetMass(s_Child, p_Bounds[i]);
            s_Compound.Children.Add(new(Vector4.UnitW, Vector4.Zero, s_Child, 0, 0, ushort.MaxValue, 0, 0, 0));
            s_Map.ShapeKeyToChildren.Add(new(s_Keys, s_Child));
            if (s_Child.QualityType == 1)
            {
                s_Compound.TypeAndFlags |= 16;
                s_Compound.QualityType = 1;
            }
        }

        foreach (var s_Edge in p_Asset.Editor!.Connections!)
        {
            if (s_Edge.Length != 2 || s_Edge[0] == s_Edge[1])
                throw new InvalidDataException("Connect two different support pieces.");
            int a = s_Index[s_Edge[0]], b = s_Index[s_Edge[1]];
            var s_Direction = p_Bounds[a].Center - p_Bounds[b].Center;
            var s_Normal = s_Direction == Vector3.Zero ? Vector3.UnitY : Vector3.Normalize(s_Direction);
            var s_Pivot = new Vector4((p_Bounds[a].Center + p_Bounds[b].Center) / 2, 0);
            s_Links.Connections.Add(new(s_Pivot, s_Pivot, new Vector4(s_Normal, 0), 1,
                s_Compound.Children[a].Shape, s_Compound.Children[b].Shape));
        }

        var s_Total = p_Bounds.Aggregate((a, b) => a.Union(b));
        SetMass(s_Compound, s_Total);
        var s_Rigid = HkpRigidBody.ForBreakableBody(p_Whole, s_Total.Size.Length() / 2, 5);
        // The MOPP exposes the subpart directly. A translated convex leaf adds one level.
        var s_Mesh = (HkpExtendedMeshShape)p_Whole.Child!;
        var s_Wrapped = s_Mesh.ShapesSubparts[0].ChildShapes.Any(s => s is HkpConvexWrapperShape);
        s_Rigid.NumShapeKeysInContactPointProperties = s_Wrapped ? (byte)2 : (byte)1;
        return new HkdBreakableBody
        {
            BodyTypeAndFlags = 1,
            PhysicsBody = s_Rigid,
            BreakableShape = s_Compound,
            Controller = new HkdBuildingController { Type = 7 },
            ObjectProperties = [Flags((0xF0010006, 1)), new(unchecked((int)0xF0001015), s_Map)]
        };
    }
}
