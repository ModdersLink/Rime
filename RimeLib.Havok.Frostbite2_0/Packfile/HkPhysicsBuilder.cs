using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Havok.Frostbite2_0.Mopp;

namespace RimeLib.Havok.Frostbite2_0.Packfile;

/// <summary>
/// Builds the Havok 2010 objects of a physics resource from its shapes, one container shape per root, the way BF3's
/// own are made: a convex shape placed by a translate or transform wrapper (or, where a placement
/// scales it, with the placement baked in), several of them in a list, behind a MOPP where the list
/// is long, and triangles in a compressed mesh behind a MOPP. Leaves under instances, a static
/// model group's members, go into an extended mesh with a shape subpart per instance, over child
/// shapes the instances share.
/// </summary>
public static class HkPhysicsBuilder
{
    /// <summary>A list longer than this gets a MOPP over its children, as BF3's long lists have.</summary>
    private const int c_ListMoppThreshold = 4;

    /// <summary>How many children a list holds: one bit each in its eight words of enabled children.</summary>
    private const int c_ListCapacity = 8 * 32;

    /// <summary>The user data BF3 gives the shapes that hold other shapes.</summary>
    private const ulong c_ContainerUserData = 0xFFFFFFFF;

    /// <summary>What BF3's compressed meshes give for the error of quantising chunk vertices.</summary>
    private const float c_QuantisationError = 0.001f;

    public static HkRootLevelContainer Build(IReadOnlyList<hkpCollisionShape> p_Shapes, hkpHinge? p_Hinge = null)
    {
        var s_Container = new HavokPhysicsContainer();
        var s_RootCount = p_Shapes.Select(p_S => p_S.Root + 1).DefaultIfEmpty(0).Max();
        for (var s_Root = 0; s_Root < s_RootCount; ++s_Root)
            s_Container.Shapes.Add(Root(p_Shapes.Where(p_S => p_S.Root == s_Root).ToList()));
        if (p_Hinge != null)
            s_Container.Constraints.Add(Hinge(p_Hinge, s_Container.Shapes.FirstOrDefault()));

        return new HkRootLevelContainer
        {
            NamedVariants = [new HkRootLevelContainer.NamedVariant("PhysicsContainer", s_Container.ClassName, s_Container)],
        };
    }

    /// <summary>
    /// A hinge as BF3's hung objects have it: the axis first in a frame that is the same for both
    /// bodies, as the game sets the world's from where it puts the object.
    /// </summary>
    private static HkpConstraintInstance Hinge(hkpHinge p_Hinge, HkpShape? p_Shape)
    {
        var s_Across = Vector3.Normalize(Vector3.Cross(p_Hinge.Axis, p_Hinge.Up));
        Vector4[] Frame() => [Point(p_Hinge.Axis), Point(Vector3.Cross(s_Across, p_Hinge.Axis)), Point(s_Across), Point(p_Hinge.Pivot)];
        var s_Transforms = new HkpSetLocalTransformsAtom { TransformA = Frame(), TransformB = Frame() };

        return new HkpConstraintInstance
        {
            Data = p_Hinge.Limits is var (s_Min, s_Max)
                ? new HkpLimitedHingeConstraintData { Transforms = s_Transforms, MinAngle = s_Min, MaxAngle = s_Max, MaxFrictionTorque = p_Hinge.Friction }
                : new HkpHingeConstraintData { Transforms = s_Transforms },
            EntityA = p_Shape != null ? HkpRigidBody.ForConstraint(p_Shape) : null,
        };
    }

    /// <summary>
    /// The objects of a debris cluster's physics resource as each of BF3's has them: one list with a child
    /// per part at the part's index, which the game takes a flying part's shape out of without a check.
    /// </summary>
    public static HkRootLevelContainer BuildPartList(IReadOnlyList<hkpCollisionShape> p_Shapes, int p_PartCount)
    {
        if (p_Shapes.Any(p_S => p_S.Root != 0))
            throw new NotSupportedException("A debris cluster with more than one container shape.");

        var s_Parts = p_Shapes.ToLookup(p_S => p_S.UserData);
        if (s_Parts.Count != p_PartCount || s_Parts.Any(p_P => p_P.Key >= p_PartCount))
            throw new InvalidDataException($"A debris cluster of {p_PartCount} parts with shapes of parts {string.Join(", ", s_Parts.Select(p_P => p_P.Key).Order())}.");

        return new HkRootLevelContainer
        {
            NamedVariants = [PhysicsContainer(PartList(Enumerable.Range(0, p_PartCount).Select(p_I => Part([.. s_Parts[(uint)p_I]], p_I)).ToList()))],
        };
    }

    /// <summary>
    /// The objects of a vehicle: what it drives and collides with, in the space of the vehicle, and a list with the
    /// shape of each part at its index for bullets, in the space of the part.
    /// </summary>
    /// <param name="p_PartsFirst">Whether the list is the first of the two.</param>
    public static HkRootLevelContainer BuildVehicle(IReadOnlyList<hkpCollisionShape> p_Body, IReadOnlyList<hkpCollisionShape> p_Parts, bool p_PartsFirst)
    {
        var s_Body = BuildRoot(p_Body);
        var s_Parts = PartList(p_Parts.Select((p_Shape, i) => WithUserData(BuildRoot([p_Shape]), (ulong)i)).ToList());
        return new HkRootLevelContainer { NamedVariants = [p_PartsFirst ? PhysicsContainer(s_Parts, s_Body) : PhysicsContainer(s_Body, s_Parts)] };
    }

    /// <summary>The list of a debris cluster's parts, with no MOPP over it however many they are.</summary>
    public static HkpListShape PartList(List<HkpShape> p_Parts) => p_Parts.Count <= c_ListCapacity
        ? PlainList(p_Parts, out _)
        : throw new NotSupportedException($"A debris cluster of {p_Parts.Count} parts, more than a list holds.");

    /// <summary>A part's leaves as one shape: the leaf alone, or a list of them, with the part as their user data.</summary>
    private static HkpShape Part(IReadOnlyList<hkpCollisionShape> p_Leaves, int p_Part)
    {
        if (p_Leaves.Any(p_L => p_L.Kind == "mesh"))
            throw new NotSupportedException("A debris cluster part whose physics is a mesh, which a body cannot move with.");
        if (p_Leaves.Count > c_ListCapacity)
            throw new NotSupportedException($"A debris cluster part of {p_Leaves.Count} pieces, more than a list holds.");

        var s_Pieces = p_Leaves.Select(p_L => WithUserData(Convex(p_L, p_L.Placement), (ulong)p_Part)).ToList<HkpShape>();
        return s_Pieces.Count == 1 ? s_Pieces[0] : WithUserData(PlainList(s_Pieces, out _), (ulong)p_Part);
    }

    private static HkRootLevelContainer.NamedVariant PhysicsContainer(params HkpShape[] p_Shapes)
    {
        var s_Container = new HavokPhysicsContainer { Shapes = [.. p_Shapes] };
        return new HkRootLevelContainer.NamedVariant("PhysicsContainer", s_Container.ClassName, s_Container);
    }

    /// <summary>One container shape from its leaves, as <see cref="Build"/> makes each.</summary>
    public static HkpShape BuildRoot(IReadOnlyList<hkpCollisionShape> p_Leaves) => Root([.. p_Leaves]);

    private static HkpShape Root(List<hkpCollisionShape> p_Leaves)
    {
        if (p_Leaves.Any(p_L => p_L.Instance != null))
            return p_Leaves.All(p_L => p_L.Instance != null)
                ? Instances(p_Leaves)
                : throw new NotSupportedException("A container shape with leaves both under instances and not.");

        var s_Convex = p_Leaves.Where(p_L => p_L.Kind != "mesh").Select(p_L => Convex(p_L, p_L.Placement)).ToList<HkpShape>();
        var s_Meshes = p_Leaves.Where(p_L => p_L.Kind == "mesh" && p_L.Indices.Count > 0).ToList();

        // In a list each child is read as a part, so each part's triangles are a mesh of their own there.
        if (s_Meshes.Count > 0 && s_Convex.Count == 0)
            s_Convex.Add(Mesh(s_Meshes));
        else if (s_Meshes.Count > 0)
            s_Convex.InsertRange(0, s_Meshes.SelectMany(ByPart).GroupBy(p_M => p_M.UserData).OrderBy(p_G => p_G.Key)
                .Select(p_Part => WithUserData(Mesh([.. p_Part]), p_Part.Key)));

        return s_Convex.Count switch
        {
            0 => throw new ArgumentException("A container shape with no leaves under it."),
            1 => s_Convex[0],
            _ => List(s_Convex),
        };
    }

    /// <summary>A mesh as one per part its triangles are in, each with its part as its user data.</summary>
    private static IEnumerable<hkpCollisionShape> ByPart(hkpCollisionShape p_Mesh)
    {
        if (p_Mesh.Triangles.Count == 0)
            return [p_Mesh];

        return Enumerable.Range(0, p_Mesh.Triangles.Count).GroupBy(p_I => p_Mesh.Triangles[p_I].Part).Select(p_Part =>
        {
            var s_Corners = p_Part.SelectMany(p_I => p_Mesh.Indices.GetRange(p_I * 3, 3)).ToList();
            var s_Used = s_Corners.Distinct().ToList();
            var s_IndexOf = s_Used.Select((p_V, p_I) => (p_V, p_I)).ToDictionary(p_P => p_P.p_V, p_P => p_P.p_I);
            return new hkpCollisionShape
            {
                Kind = p_Mesh.Kind, Offset = p_Mesh.Offset, Root = p_Mesh.Root, Radius = p_Mesh.Radius,
                Centre = p_Mesh.Centre, Placement = p_Mesh.Placement, UserData = p_Part.Key,
                Vertices = s_Used.Select(p_V => p_Mesh.Vertices[p_V]).ToList(),
                Indices = s_Corners.Select(p_V => s_IndexOf[p_V]).ToList(),
                Triangles = p_Part.Select(p_I => p_Mesh.Triangles[p_I]).ToList(),
            };
        });
    }

    private static Vector4 Point(Vector3 p_Value) => new(p_Value, 0f);

    private static float LargestScale(hkpPlacement p_Placement) =>
        MathF.Max(MathF.Abs(p_Placement.Scale.X), MathF.Max(MathF.Abs(p_Placement.Scale.Y), MathF.Abs(p_Placement.Scale.Z)));

    /// <summary>A convex leaf as BF3 has it: placed by a wrapper, or with a scaling placement baked into it.</summary>
    private static HkpConvexShape Convex(hkpCollisionShape p_Leaf, hkpPlacement p_Placement)
    {
        var s_Placement = p_Placement;
        switch (p_Leaf.Kind)
        {
            case "box":
            {
                // BF3's boxes keep their smallest half extent in w.
                var s_HalfExtents = Vector3.Abs(p_Leaf.HalfExtents * s_Placement.Scale);
                return Placed(new HkpBoxShape
                {
                    UserData = p_Leaf.UserData,
                    Radius = p_Leaf.Radius,
                    HalfExtents = new Vector4(s_HalfExtents, MathF.Min(s_HalfExtents.X, MathF.Min(s_HalfExtents.Y, s_HalfExtents.Z))),
                }, s_Placement, p_Leaf.UserData);
            }

            case "sphere":
                return Placed(new HkpSphereShape { UserData = p_Leaf.UserData, Radius = p_Leaf.Radius * LargestScale(s_Placement) }, s_Placement, p_Leaf.UserData);

            case "capsule":
            {
                // The ends carry the radius in w, as BF3's do.
                var s_Radius = p_Leaf.Radius * LargestScale(s_Placement);
                return new HkpCapsuleShape
                {
                    UserData = p_Leaf.UserData,
                    Radius = s_Radius,
                    VertexA = new Vector4(s_Placement.Apply(p_Leaf.VertexA), s_Radius),
                    VertexB = new Vector4(s_Placement.Apply(p_Leaf.VertexB), s_Radius),
                };
            }

            case "cylinder":
                return Cylinder(p_Leaf, s_Placement);

            case "convex":
                return Hull(p_Leaf, s_Placement);

            default:
                throw new NotSupportedException($"A {p_Leaf.Kind} shape has no Havok 2010 counterpart.");
        }
    }

    /// <summary>A shape centred on its origin, behind the wrapper that puts it where the placement does.</summary>
    private static HkpConvexShape Placed(HkpConvexShape p_Shape, hkpPlacement p_Placement, uint p_UserData)
    {
        var s_Rotation = Rotation(p_Placement);
        if (s_Rotation == (Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ))
        {
            return p_Placement.Translation == Vector3.Zero
                ? p_Shape
                : new HkpConvexTranslateShape { UserData = p_UserData, Radius = p_Shape.Radius, Child = p_Shape, Translation = Point(p_Placement.Translation) };
        }

        return new HkpConvexTransformShape
        {
            UserData = p_UserData,
            Radius = p_Shape.Radius,
            Child = p_Shape,
            Column0 = Point(s_Rotation.X),
            Column1 = Point(s_Rotation.Y),
            Column2 = Point(s_Rotation.Z),
            Translation = Point(p_Placement.Translation),
        };
    }

    /// <summary>
    /// The placement's rotation alone: its columns with the scale divided out, sign included, so a
    /// mirroring scale leaves a rotation and the symmetric shape it places is unchanged.
    /// </summary>
    private static (Vector3 X, Vector3 Y, Vector3 Z) Rotation(hkpPlacement p_Placement) =>
        (p_Placement.Column0 / p_Placement.Scale.X, p_Placement.Column1 / p_Placement.Scale.Y, p_Placement.Column2 / p_Placement.Scale.Z);

    private static HkpCylinderShape Cylinder(hkpCollisionShape p_Leaf, hkpPlacement p_Placement)
    {
        var s_A = p_Placement.Apply(p_Leaf.VertexA);
        var s_B = p_Placement.Apply(p_Leaf.VertexB);
        var s_CylinderRadius = p_Leaf.CylinderRadius * LargestScale(p_Placement);

        // Two unit vectors at right angles to the axis and to each other, as Havok keeps them.
        var s_Axis = Vector3.Normalize(s_B - s_A);
        var s_Other = MathF.Abs(s_Axis.X) < 0.9f ? Vector3.UnitX : Vector3.UnitY;
        var s_Perpendicular1 = Vector3.Normalize(Vector3.Cross(s_Axis, s_Other));
        var s_Perpendicular2 = Vector3.Cross(s_Axis, s_Perpendicular1);

        return new HkpCylinderShape
        {
            UserData = p_Leaf.UserData,
            Radius = p_Leaf.Radius,
            CylinderRadius = s_CylinderRadius,
            CylinderBaseRadiusFactorForHeightFieldCollisions = 0.8f,
            VertexA = new Vector4(s_A, s_CylinderRadius),
            VertexB = new Vector4(s_B, s_CylinderRadius),
            Perpendicular1 = Point(s_Perpendicular1),
            Perpendicular2 = Point(s_Perpendicular2),
        };
    }

    /// <summary>A convex hull with its placement baked into its vertices and planes.</summary>
    private static HkpConvexVerticesShape Hull(hkpCollisionShape p_Leaf, hkpPlacement p_Placement)
    {
        var s_Vertices = p_Leaf.Vertices.Select(p_Placement.Apply).ToList();
        var (s_Min, s_Max) = (s_Vertices.Aggregate(Vector3.Min), s_Vertices.Aggregate(Vector3.Max));

        // A plane n.p + w = 0 under p' = A p + t has normal A^-T n.
        var s_Determinant = p_Placement.Determinant();
        if (s_Determinant == 0 || !float.IsFinite(s_Determinant))
            throw new ArgumentException("A hull whose placement cannot be inverted.");

        var s_Planes = p_Leaf.Planes.Select(p_Plane =>
        {
            var s_Normal = new Vector3(p_Plane.X, p_Plane.Y, p_Plane.Z);
            var s_OnPlane = p_Placement.Apply(-p_Plane.W * s_Normal / s_Normal.LengthSquared());
            var s_Placed = Vector3.Normalize((s_Normal.X * Vector3.Cross(p_Placement.Column1, p_Placement.Column2) + s_Normal.Y * Vector3.Cross(p_Placement.Column2, p_Placement.Column0) +
                                                 s_Normal.Z * Vector3.Cross(p_Placement.Column0, p_Placement.Column1)) / s_Determinant);
            return new Vector4(s_Placed, -Vector3.Dot(s_Placed, s_OnPlane));
        }).ToList();

        // Four vertices per entry, transposed; the last one repeats to fill the last entry.
        var s_Four = new List<HkpConvexVerticesShape.FourVectors>();
        for (var i = 0; i < s_Vertices.Count; i += 4)
        {
            var s_Group = Enumerable.Range(i, 4).Select(p_J => s_Vertices[System.Math.Min(p_J, s_Vertices.Count - 1)]).ToArray();
            s_Four.Add(new HkpConvexVerticesShape.FourVectors(
                new Vector4(s_Group[0].X, s_Group[1].X, s_Group[2].X, s_Group[3].X),
                new Vector4(s_Group[0].Y, s_Group[1].Y, s_Group[2].Y, s_Group[3].Y),
                new Vector4(s_Group[0].Z, s_Group[1].Z, s_Group[2].Z, s_Group[3].Z)));
        }

        return new HkpConvexVerticesShape
        {
            UserData = p_Leaf.UserData,
            Radius = p_Leaf.Radius,
            AabbHalfExtents = Point((s_Max - s_Min) / 2),
            AabbCenter = Point((s_Max + s_Min) / 2),
            RotatedVertices = s_Four,
            VertexCount = s_Vertices.Count,
            PlaneEquations = s_Planes,
        };
    }

    /// <summary>The bits of an extended mesh's shape keys, below the top one, that number the subpart, as in BF3's.</summary>
    private const int c_SubpartIndexBits = 16;

    /// <summary>
    /// Havok's flags for a shape subpart whose translation and rotation are both set, kept in the
    /// translation's w as the integer bits of 0x3F000000 | flags.
    /// </summary>
    private const int c_SubpartPlacementSet = 0x3F000003;

    /// <summary>
    /// Leaves under instances as an extended mesh behind a MOPP: a shape subpart per instance, in
    /// the instance's rigid placement and keeping its first part, over the leaves placed within it.
    /// A leaf placed alike in two instances is one child shape; an instance's scale, which a
    /// subpart cannot hold, goes into its children.
    /// </summary>
    private static HkpShape Instances(List<hkpCollisionShape> p_Leaves)
    {
        var s_Shared = new Dictionary<(long, Vector3, Vector3, Vector3, Vector3), HkpConvexShape>();
        var s_Mesh = new HkpExtendedMeshShape
        {
            CollectionType = 1,
            NumBitsForSubpartIndex = c_SubpartIndexBits,
            WeldingType = 6,
            TriangleRadius = 0.05f,
            EmbeddedTrianglesSubpart = new HkpExtendedMeshShape.TrianglesSubpart
            {
                MaterialIndexStridingType = 1, NumMaterials = 1, NumTriangleShapes = -1, NumVertices = -1, TriangleOffset = -1,
                Rotation = new Vector4(0, 0, 0, 1), Scale = Vector4.One,
            },
        };

        var s_Scales = new List<Vector3> { Vector3.One };
        foreach (var s_Group in p_Leaves.GroupBy(p_L => p_L.Instance!).OrderBy(p_G => p_G.Key.Index))
        {
            var s_Instance = s_Group.Key;
            var s_Rotation = s_Instance.Placement.Rotation ?? Quaternion.CreateFromRotationMatrix(RotationMatrix(s_Instance.Placement));
            var s_Scale = hkpPlacement.FromQsTransform(Vector3.Zero, Quaternion.Identity, Snapped(s_Instance.Placement.Scale, s_Scales));

            var s_Children = new List<HkpConvexShape>();
            foreach (var s_Leaf in s_Group)
            {
                var s_Placement = s_Scale.Compose(s_Leaf.LocalPlacement);
                var s_Key = (s_Leaf.Offset, s_Placement.Column0, s_Placement.Column1, s_Placement.Column2, s_Placement.Translation);
                if (!s_Shared.TryGetValue(s_Key, out var s_Child))
                    s_Shared[s_Key] = s_Child = Convex(s_Leaf, s_Placement);
                s_Children.Add(s_Child);
            }

            s_Mesh.ShapesSubparts.Add(new HkpExtendedMeshShape.ShapesSubpart
            {
                Type = 1,
                MaterialIndexStridingType = 1,
                NumMaterials = 1,
                UserData = (ulong)s_Instance.FirstPart,
                ChildShapes = s_Children,
                Rotation = new Vector4(s_Rotation.X, s_Rotation.Y, s_Rotation.Z, s_Rotation.W),
                Translation = new Vector4(s_Instance.Placement.Translation, BitConverter.Int32BitsToSingle(c_SubpartPlacementSet)),
            });
        }

        if (s_Mesh.ShapesSubparts.Count >= 1 << (31 - c_SubpartIndexBits))
            throw new NotSupportedException($"{s_Mesh.ShapesSubparts.Count} instances, more than an extended mesh's shape keys number.");

        var s_Primitives = HkShapeBounds.OfShapesSubparts(s_Mesh);
        var (s_Min, s_Max) = (s_Primitives.Select(p_P => p_P.Min).Aggregate(Vector3.Min), s_Primitives.Select(p_P => p_P.Max).Aggregate(Vector3.Max));
        s_Mesh.AabbHalfExtents = Point((s_Max - s_Min) / 2);
        s_Mesh.AabbCenter = Point((s_Max + s_Min) / 2);
        s_Mesh.CachedNumChildShapes = s_Primitives.Count;
        return Mopp(s_Mesh, s_Primitives);
    }

    /// <summary>
    /// How far apart, relative to their size, two scales are still the same one with other rounding, which would otherwise
    /// keep instances from sharing children: 293 rocks of 294 hulls in about 80 sizes would be 76,000 shapes.
    /// </summary>
    private const float c_ScaleTolerance = 1e-4f;

    /// <summary>The scale that an earlier instance has with other rounding, or the scale itself, which is added.</summary>
    private static Vector3 Snapped(Vector3 p_Scale, List<Vector3> p_Known)
    {
        foreach (var s_Known in p_Known)
        {
            var s_Difference = Vector3.Abs(p_Scale - s_Known);
            var s_Allowed = Vector3.Abs(s_Known) * c_ScaleTolerance;
            if (s_Difference.X <= s_Allowed.X && s_Difference.Y <= s_Allowed.Y && s_Difference.Z <= s_Allowed.Z)
                return s_Known;
        }

        p_Known.Add(p_Scale);
        return p_Scale;
    }

    /// <summary>The rotation of a placement given by its columns, for one that carries no quaternion.</summary>
    private static Matrix4x4 RotationMatrix(hkpPlacement p_Placement)
    {
        var (s_X, s_Y, s_Z) = Rotation(p_Placement);
        return new Matrix4x4(s_X.X, s_X.Y, s_X.Z, 0, s_Y.X, s_Y.Y, s_Y.Z, 0, s_Z.X, s_Z.Y, s_Z.Z, 0, 0, 0, 0, 1);
    }

    /// <summary>
    /// The physics of a breakable shape's children as BF3 builds it: every child's convex pieces as
    /// the one shapes subpart of an extended mesh behind a MOPP, which the compound shape, its rigid
    /// body and the physics container share; each child's pieces again, as the one piece or a list
    /// of them; and the keys the MOPP gives each child's pieces. A child's leaves are in its own
    /// space, which its placement puts in the compound's: an unplaced child's pieces are its own
    /// physics' too, a placed child's are copies in the compound's space. A piece keeps its child's
    /// index in its user data, as the shapes that hold it do.
    /// </summary>
    public static (HkpMoppBvTreeShape Whole, List<HkpShape> Children, List<List<uint>> Keys) BuildBreakable(
        IReadOnlyList<(IReadOnlyList<hkpCollisionShape> Leaves, hkpPlacement Placement)> p_Children)
    {
        var s_Pieces = new List<HkpConvexShape>();
        var s_Children = new List<HkpShape>();
        var s_Keys = new List<List<uint>>();
        for (var s_Child = 0; s_Child < p_Children.Count; ++s_Child)
        {
            var (s_Leaves, s_Placement) = p_Children[s_Child];
            if (s_Leaves.Any(p_L => p_L.Kind == "mesh"))
                throw new NotSupportedException("A breakable shape whose physics is a mesh, which an extended mesh's shape subpart cannot hold.");

            var s_Own = s_Leaves.Select(p_L => WithUserData(Convex(p_L, p_L.Placement), (ulong)s_Child)).ToList();
            var s_Placed = IsIdentity(s_Placement)
                ? s_Own
                : s_Leaves.Select(p_L => WithUserData(Convex(p_L, s_Placement.Compose(p_L.Placement)), (ulong)s_Child)).ToList();

            s_Keys.Add(Enumerable.Range(s_Pieces.Count, s_Placed.Count).Select(p_I => 0x80000000u | (uint)p_I).ToList());
            s_Pieces.AddRange(s_Placed);
            s_Children.Add(Pieces([.. s_Own], (ulong)s_Child));
        }

        if (s_Pieces.Count == 0)
            throw new ArgumentException("A breakable shape with no physics.");

        var s_Bits = BitOperations.Log2(BitOperations.RoundUpToPowerOf2((uint)s_Pieces.Count)) + 1;
        if (s_Pieces.Count - 1 > (uint.MaxValue >> s_Bits))
            throw new NotSupportedException("Too many collision pieces for one extended mesh subpart.");

        var s_Mesh = new HkpExtendedMeshShape
        {
            CollectionType = 1,
            NumBitsForSubpartIndex = s_Bits,
            WeldingType = 6,
            TriangleRadius = 0.05f,
            EmbeddedTrianglesSubpart = new HkpExtendedMeshShape.TrianglesSubpart
            {
                MaterialIndexStridingType = 1, NumMaterials = 1, NumTriangleShapes = -1, NumVertices = -1, TriangleOffset = -1,
                Rotation = new Vector4(0, 0, 0, 1), Scale = Vector4.One,
            },
            ShapesSubparts =
            [
                new HkpExtendedMeshShape.ShapesSubpart
                {
                    Type = 1,
                    MaterialIndexStridingType = 1,
                    NumMaterials = 1,
                    ChildShapes = s_Pieces,
                    Rotation = new Vector4(0, 0, 0, 1),
                    // An identity placement sets neither flag.
                    Translation = new Vector4(0, 0, 0, BitConverter.Int32BitsToSingle(0x3F000000)),
                },
            ],
        };

        var s_Primitives = HkShapeBounds.OfShapesSubparts(s_Mesh);
        var (s_Min, s_Max) = (s_Primitives.Select(p_P => p_P.Min).Aggregate(Vector3.Min), s_Primitives.Select(p_P => p_P.Max).Aggregate(Vector3.Max));
        s_Mesh.AabbHalfExtents = Point((s_Max - s_Min) / 2);
        s_Mesh.AabbCenter = Point((s_Max + s_Min) / 2);
        s_Mesh.CachedNumChildShapes = s_Pieces.Count;

        var s_Whole = Mopp(s_Mesh, s_Primitives);
        s_Whole.UserData = 0;
        return (s_Whole, s_Children, s_Keys);
    }

    /// <summary>
    /// The physics of a breakable debris cluster as BF3's one has it: the list of its parts, which the
    /// rigid body and the physics container share, and a list of the same parts that is the compound's.
    /// </summary>
    public static (HkpListShape Whole, HkpListShape Compound) BuildBreakableParts(
        IReadOnlyList<(IReadOnlyList<hkpCollisionShape> Leaves, hkpPlacement Placement)> p_Children, int p_PartCount)
    {
        if (p_Children.Count != p_PartCount)
            throw new InvalidDataException($"A breakable debris cluster of {p_PartCount} parts with {p_Children.Count} breakable children.");
        if (p_Children.Any(p_C => !IsIdentity(p_C.Placement)))
            throw new NotSupportedException("A breakable debris cluster whose parts are placed, where BF3's are in the cluster's space.");

        var s_Parts = p_Children.Select((p_C, p_I) => Part(p_C.Leaves, p_I)).ToList();
        return (PartList(s_Parts), WithUserData(PartList(s_Parts), 0));
    }

    /// <summary>
    /// A breakable child's pieces as one shape: the piece alone, a list of them, or of lists of them
    /// where they are more than a list holds. Each level has the child's index, so that a hit is the
    /// child's whichever of the levels its key is read at.
    /// </summary>
    private static HkpShape Pieces(List<HkpShape> p_Pieces, ulong p_Child) => p_Pieces.Count switch
    {
        1 => p_Pieces[0],
        <= c_ListCapacity => WithUserData(PlainList(p_Pieces, out _), p_Child),
        _ => Pieces(p_Pieces.Chunk(c_ListCapacity).Select(p_Chunk => Pieces([.. p_Chunk], p_Child)).ToList(), p_Child),
    };

    private static bool IsIdentity(hkpPlacement p_Placement) =>
        p_Placement.Column0 == Vector3.UnitX && p_Placement.Column1 == Vector3.UnitY && p_Placement.Column2 == Vector3.UnitZ && p_Placement.Translation == Vector3.Zero;

    /// <summary>The shape with the user data, and the shape it wraps with it too.</summary>
    private static T WithUserData<T>(T p_Shape, ulong p_UserData) where T : HkpShape
    {
        p_Shape.UserData = p_UserData;
        if (p_Shape is HkpConvexWrapperShape { Child: { } s_Child })
            s_Child.UserData = p_UserData;
        return p_Shape;
    }

    /// <summary>
    /// The triangles of the meshes, placed, as a compressed mesh of big triangles behind a MOPP, each
    /// with its part and material, which a ray that hits it reads, as in BF3's own.
    /// </summary>
    private static HkpShape Mesh(List<hkpCollisionShape> p_Meshes)
    {
        var s_Vertices = new List<Vector4>();
        var s_Triangles = new List<HkpCompressedMeshShape.BigTriangle>();
        foreach (var s_Leaf in p_Meshes)
        {
            var s_Base = s_Vertices.Count;
            if (s_Base + s_Leaf.Vertices.Count > ushort.MaxValue || s_Triangles.Count + s_Leaf.Indices.Count / 3 > (1 << 17))
                throw new NotSupportedException("Split triangle collision into smaller meshes (65535 vertices, 131072 triangles).");
            if (s_Leaf.Indices.Count % 3 != 0 || s_Leaf.Indices.Any(i => i < 0 || i >= s_Leaf.Vertices.Count))
                throw new ArgumentException("Invalid collision triangle indices.");

            s_Vertices.AddRange(s_Leaf.Vertices.Select(p_V => Point(s_Leaf.Placement.Apply(p_V))));
            for (var i = 0; i + 2 < s_Leaf.Indices.Count; i += 3)
            {
                var (s_Part, s_Material) = s_Leaf.Triangles.Count > 0 ? s_Leaf.Triangles[i / 3] : (s_Leaf.UserData, s_Leaf.Material);
                s_Triangles.Add(new HkpCompressedMeshShape.BigTriangle(
                    (ushort)(s_Base + s_Leaf.Indices[i]), (ushort)(s_Base + s_Leaf.Indices[i + 1]), (ushort)(s_Base + s_Leaf.Indices[i + 2]),
                    s_Part, s_Material, 0, 0xFFFF));
            }
        }

        var s_Mesh = new HkpCompressedMeshShape
        {
            // A soldier on a triangle looks its part up by this without a check, so it has to be one of the object's.
            UserData = s_Triangles.Min(p_T => p_T.UserData),
            CollectionType = 6,
            BitsPerIndex = 17,
            BitsPerWIndex = 18,
            WIndexMask = 0x3FFFF,
            IndexMask = 0x1FFFF,
            Radius = p_Meshes.Max(p_M => p_M.Radius),
            WeldingType = 6,
            MaterialType = 1,
            BigVertices = s_Vertices,
            BigTriangles = s_Triangles,
            Error = c_QuantisationError,
            BoundsMin = s_Vertices.Aggregate(Vector4.Min),
            BoundsMax = s_Vertices.Aggregate(Vector4.Max),
            MaterialStriding = 4,
        };

        return Mopp(s_Mesh, HkShapeBounds.OfBigTriangles(s_Mesh));
    }

    /// <summary>
    /// Several shapes in a list, behind a MOPP over them where there are many; more than a list
    /// holds go into lists of their own first, a list per part where that makes fewer, each behind
    /// a MOPP: Frostbite reads a hit list child that is a list again at the hit's key, which only
    /// the outer list numbers. Each such MOPP keeps its part, or the first of its parts.
    /// </summary>
    private static HkpShape List(List<HkpShape> p_Children, bool p_Mopp = false)
    {
        if (p_Children.Count > c_ListCapacity)
        {
            var s_Parts = p_Children.GroupBy(p_C => p_C.UserData).OrderBy(p_P => p_P.Key).ToList();
            var s_Groups = s_Parts.Count > 1 && s_Parts.Count < p_Children.Count
                ? s_Parts.Select(p_P => p_P.ToArray())
                : p_Children.OrderBy(p_C => p_C.UserData).Chunk(c_ListCapacity);
            return List(s_Groups.Select(p_Group => p_Group.Length == 1 ? p_Group[0] : WithUserData(List([.. p_Group], true), p_Group.Min(p_C => p_C.UserData))).ToList(), p_Mopp);
        }

        var s_List = PlainList(p_Children, out var s_Bounds);
        return p_Mopp || p_Children.Count > c_ListMoppThreshold
            ? Mopp(s_List, s_Bounds.Select((p_B, p_Key) => new MoppPrimitive((uint)p_Key, p_B.Min, p_B.Max)).ToList())
            : s_List;
    }

    /// <summary>A list of the shapes, no more than a list holds, with no MOPP over it, and the shapes' bounds.</summary>
    private static HkpListShape PlainList(List<HkpShape> p_Children, out List<(Vector3 Min, Vector3 Max)> p_Bounds)
    {
        var s_Bounds = p_Children.Select(p_C => HkShapeBounds.Of(p_C)
            ?? throw new NotSupportedException($"A {p_C.ClassName} in a list cannot be bounded.")).ToList();
        var (s_Min, s_Max) = (s_Bounds.Select(p_B => p_B.Min).Aggregate(Vector3.Min), s_Bounds.Select(p_B => p_B.Max).Aggregate(Vector3.Max));
        p_Bounds = s_Bounds;

        return new HkpListShape
        {
            UserData = c_ContainerUserData,
            Children = p_Children.Select(p_C => new HkpListShape.ChildInfo(p_C, 0, 0, 0)).ToList(),
            // BF3's lists keep the largest convex radius of their children in w, and 1 in the centre's.
            AabbHalfExtents = new Vector4((s_Max - s_Min) / 2, p_Children.Max(p_C => p_C is HkpConvexShape s_Convex ? s_Convex.Radius : 0f)),
            AabbCenter = new Vector4((s_Max + s_Min) / 2, 1f),
            EnabledChildren = Enumerable.Repeat(0xFFFFFFFFu, c_ListCapacity / 32).ToArray(),
        };
    }

    private static HkpMoppBvTreeShape Mopp(HkpShape p_Child, List<MoppPrimitive> p_Primitives)
    {
        var (s_Offset, s_Code) = MoppBuilder.Build(p_Primitives);
        return new HkpMoppBvTreeShape
        {
            UserData = c_ContainerUserData,
            Code = new HkpMoppCode { Offset = s_Offset, Instructions = s_Code, BuildType = 1 },
            Child = p_Child,
        };
    }
}
