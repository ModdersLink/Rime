using System.Numerics;

namespace RimeLib.Havok;

/// <summary>
/// One collision shape read back out of a HavokPhysicsData resource.
///
/// Writing collision was already possible; reading it was not, so the game's own collision could be
/// carried but never EDITED -- you could add a wall, not move one. Both shapes BF3 actually uses are
/// covered: a box, and a convex hull whose vertices are stored four-at-a-time in SIMD order.
/// </summary>
public class hkpCollisionShape
{
    /// <summary>"box", "convex", "cylinder", "sphere", "capsule" or "mesh".</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Where the wrapper chain puts this placement of the shape.</summary>
    public Vector3 Centre { get; set; }

    /// <summary>
    /// The rotation the wrapper chain gives this placement, as Havok stores it: three COLUMNS.
    ///
    /// Identity for an unrotated placement. This is not cosmetic -- BF3 places 52,448 of its shapes
    /// through hkpConvexTransformShape, which carries a full rotation, against 102,842 through the
    /// translation-only hkpConvexTranslateShape.
    /// </summary>
    public hkpPlacement Placement { get; set; } = hkpPlacement.Identity;

    public float Radius { get; set; }

    /// <summary>Box only: half the extent on each axis.</summary>
    public Vector3 HalfExtents { get; set; }

    /// <summary>Convex and mesh, in the shape's own space.</summary>
    public List<Vector3> Vertices { get; set; } = new();

    /// <summary>
    /// Mesh only: three corner indices per triangle, into <see cref="Vertices"/>.
    ///
    /// The fourth index Havok stores per triangle is dropped -- the stride is four and only three
    /// are corners.
    /// </summary>
    public List<int> Indices { get; set; } = new();

    /// <summary>
    /// Each triangle's part, and its index into the resource's MaterialFlagsAndIndices, where the
    /// mesh keeps them per triangle; empty where it does not.
    /// </summary>
    public List<(uint Part, uint Material)> Triangles { get; set; } = new();

    /// <summary>
    /// Convex only: the hull's face planes as n.p + w = 0.
    ///
    /// Carried because the game HAS them and reconstructing a hull from bare vertices needs a
    /// convex-hull solver that is not present anywhere in this toolchain. Extracting what is
    /// already stored is exact and free; deriving it would be neither.
    /// </summary>
    public List<Vector4> Planes { get; set; } = new();

    /// <summary>Cylinder and capsule only: the two ends of the axis, in the shape's own space.</summary>
    public Vector3 VertexA { get; set; }

    public Vector3 VertexB { get; set; }

    /// <summary>
    /// Cylinder only: the barrel radius.
    ///
    /// Separate from <see cref="Radius"/>, which is hkpConvexShape's convex radius -- the small
    /// inflation every convex shape carries. Conflating them would make every cylinder the wrong
    /// size by two orders of magnitude.
    /// </summary>
    public float CylinderRadius { get; set; }

    /// <summary>
    /// Convex only: whether the shape carries an hkpConvexVerticesConnectivity.
    ///
    /// MEASURED: BF3 attaches one to 5,330 of its 36,004 hulls and leaves the pointer null on the
    /// rest, so a rebuild that always emits one adds objects the game does not have -- nine of
    /// them on BigRadioTower alone.
    /// </summary>
    public bool HasConnectivity { get; set; }

    /// <summary>Section-relative offset of the shape itself, for matching against a rebuild.</summary>
    public long Offset { get; set; }

    /// <summary>
    /// Section-relative offset of the wrapper that placed it, or the shape's own offset when it is
    /// placed directly.
    ///
    /// A shape can be INSTANCED -- BigRadioTower has 26 distinct boxes placed 69 times -- so
    /// <see cref="Offset"/> is not unique across a resource's placements and this is what tells two
    /// of them apart.
    /// </summary>
    public long PlacementOffset { get; set; }

    /// <summary>The instance the leaf is under, or none.</summary>
    public hkpShapeInstance? Instance { get; set; }

    /// <summary>Where the instance places the leaf; the same as <see cref="Placement"/> when there is no instance.</summary>
    public hkpPlacement LocalPlacement { get; set; } = hkpPlacement.Identity;

    /// <summary>Which of the physics container's shapes the leaf is under.</summary>
    public int Root { get; set; }

    /// <summary>The leaf's hkpShape user data, as the game stores it.</summary>
    public uint UserData { get; set; }

    public uint Material { get; set; }

    /// <summary>A shape of its own with the same vertices and indices.</summary>
    public hkpCollisionShape Copy() => (hkpCollisionShape)MemberwiseClone();

    /// <summary>
    /// The shape's surface as placed, in triangles whose corners are counterclockwise seen from outside; a round one as eight sides.
    /// A mesh keeps the winding it has.
    /// </summary>
    public IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> Surface()
    {
        var s_Mirrored = Placement.Determinant() < 0;
        foreach (var (a, b, c) in LocalSurface())
            yield return s_Mirrored ? (Placement.Apply(a), Placement.Apply(c), Placement.Apply(b)) : (Placement.Apply(a), Placement.Apply(b), Placement.Apply(c));
    }

    private IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> LocalSurface()
    {
        if (Kind == "mesh")
            return Enumerable.Range(0, Indices.Count / 3).Select(i => (Vertices[Indices[3 * i]], Vertices[Indices[3 * i + 1]], Vertices[Indices[3 * i + 2]]));

        if (Kind == "convex" && Planes.Count > 0)
            return Planes.SelectMany(p_P =>
            {
                // The planes are out by the convex radius in some shapes, so a face is what reaches the farthest.
                var s_Normal = new Vector3(p_P.X, p_P.Y, p_P.Z);
                var s_Farthest = Vertices.Max(p_V => Vector3.Dot(s_Normal, p_V));
                return Face(Vertices.Where(p_V => Vector3.Dot(s_Normal, p_V) > s_Farthest - 0.01f).ToList(), s_Normal);
            });

        if (Kind == "box")
            return new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ }.SelectMany(p_N => new[] { p_N, -p_N }).SelectMany(p_N =>
                Face(Corners().Where(p_C => Vector3.Dot(p_C, p_N) > 0).Select(p_C => p_C * HalfExtents).ToList(), p_N));

        // The ends of a capsule or a sphere are flat, but as far out as the round ones.
        var s_Radius = Kind == "cylinder" ? CylinderRadius : Radius;
        var s_Axis = VertexB - VertexA;
        var s_Up = s_Axis.Length() > 1e-5f ? Vector3.Normalize(s_Axis) : Vector3.UnitY;
        var s_Out = Kind == "cylinder" ? Vector3.Zero : s_Up * s_Radius;
        var s_Side = Vector3.Normalize(Vector3.Cross(s_Up, MathF.Abs(s_Up.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX)) * s_Radius;
        var s_Across = Vector3.Cross(s_Up, s_Side);
        var s_Ring = Enumerable.Range(0, 8).Select(i => s_Side * MathF.Cos(i * MathF.PI / 4) + s_Across * MathF.Sin(i * MathF.PI / 4)).ToList();
        var (s_Bottom, s_Top) = (s_Ring.Select(p_R => VertexA - s_Out + p_R).ToList(), s_Ring.Select(p_R => VertexB + s_Out + p_R).ToList());
        return Face(s_Bottom, -s_Up).Concat(Face(s_Top, s_Up)).Concat(Enumerable.Range(0, 8)
            .SelectMany(i => Face([s_Bottom[i], s_Bottom[(i + 1) % 8], s_Top[i], s_Top[(i + 1) % 8]], s_Ring[i] + s_Ring[(i + 1) % 8])));

        static IEnumerable<Vector3> Corners() => Enumerable.Range(0, 8).Select(i => new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
    }

    /// <summary>A flat face between its corners, which come in any order.</summary>
    private static IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> Face(List<Vector3> p_Corners, Vector3 p_Normal)
    {
        if (p_Corners.Count < 3)
            yield break;

        var s_Middle = p_Corners.Aggregate(Vector3.Add) / p_Corners.Count;
        var s_Side = p_Corners.MaxBy(p_C => (p_C - s_Middle).LengthSquared()) - s_Middle;
        var s_Across = Vector3.Cross(Vector3.Normalize(p_Normal), s_Side);
        var s_Round = p_Corners.OrderBy(p_C => MathF.Atan2(Vector3.Dot(p_C - s_Middle, s_Across), Vector3.Dot(p_C - s_Middle, s_Side))).ToList();
        for (var i = 1; i + 1 < s_Round.Count; ++i)
            yield return (s_Round[0], s_Round[i], s_Round[i + 1]);
    }

    /// <summary>The collision filter word of the nearest list child the leaf is under, zero when it is under none.</summary>
    public uint CollisionFilterInfo { get; set; }

    /// <summary>The shapes of an object that is placed at a scale: each placement, and that of the instance it is under, scaled about the object's origin.</summary>
    public static List<hkpCollisionShape> Scaled(IEnumerable<hkpCollisionShape> p_Shapes, float p_Scale)
    {
        var s_Scale = hkpPlacement.FromQsTransform(Vector3.Zero, Quaternion.Identity, new Vector3(p_Scale));
        var s_Instances = new Dictionary<hkpShapeInstance, hkpShapeInstance>(ReferenceEqualityComparer.Instance);
        return p_Shapes.Select(p_Shape =>
        {
            if (p_Shape.Placement.Rotation == null)
                throw new System.NotSupportedException("A shape placed by a matrix cannot be scaled.");

            var s_Scaled = (hkpCollisionShape)p_Shape.MemberwiseClone();
            s_Scaled.Placement = s_Scale.Compose(p_Shape.Placement);
            s_Scaled.Centre = p_Shape.Centre * p_Scale;
            if (p_Shape.Instance is not { } s_Instance)
            {
                s_Scaled.LocalPlacement = s_Scaled.Placement;
                return s_Scaled;
            }

            if (!s_Instances.TryGetValue(s_Instance, out var s_Placed))
                s_Instances[s_Instance] = s_Placed = new hkpShapeInstance
                {
                    Index = s_Instance.Index, FirstPart = s_Instance.FirstPart, PartCount = s_Instance.PartCount,
                    Placement = s_Scale.Compose(s_Instance.Placement),
                };
            s_Scaled.Instance = s_Placed;
            return s_Scaled;
        }).ToList();
    }
}
