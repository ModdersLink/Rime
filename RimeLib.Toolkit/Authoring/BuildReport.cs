using System.Numerics;
using System.Text.Json;
using RimeLib.Animation.Authoring;
using RimeLib.Havok;
using RimeLib.Havok.Authoring;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// One output of a step. Data and Meta are file paths relative to the report. Kind is "resource", "partition" or "chunk".
/// A chunk is named by its id and carries the name hash the bundle stores with it.
/// </summary>
public sealed record ReportEntry(string Kind, string Name, string? ResourceType, string Data, string? Meta, Guid? Partition = null,
    int? NameHash = null);

/// <summary>
/// A reference the output needs, with where the target supplies it. Copied is false for references left for the
/// game to resolve when it loads the bundle.
/// </summary>
public sealed record ReportDependency(string Role, string? Requested, string Selected, string Superbundle, string Bundle,
    Guid Partition, Guid Instance, string Reason, bool Copied = false);

/// <summary>A texture of the asset as its native header reads back.</summary>
public sealed record TextureSummary(string Name, string Parameter, Guid Partition, Guid Instance, Guid Chunk, int Width, int Height, int MipCount,
    string Format, string Options);

/// <summary>
/// The surface, the effective color and the texture of one material slot. A private surface is generated into the
/// asset's own bundle; any other surface is left for the game to resolve.
/// </summary>
public sealed record MaterialBinding(string Slot, string Name, float[] Color, ReportDependency Surface, IReadOnlyList<string> Databases,
    bool Private = false, TextureSummary? Texture = null);

/// <summary>
/// A mesh resource with the declaration and skinning of each subset of its first level of detail. A composite mesh also
/// has its part count and the part indices each subset's mask draws.
/// </summary>
public sealed record MeshSummary(string Name, string Kind, int Subsets, SubsetDeclaration[] Declarations, int Parts = 0, int[][]? SubsetParts = null)
{
    /// <summary>
    /// The engine skins a rigid subset not at all, a skinned subset with its bones per vertex, and a composite subset by
    /// hiding or moving its parts. Throws for skinning the shader library cannot build: other bone counts.
    /// </summary>
    public static MeshSummary Of(MeshSetModel p_Model, IMeshSetCodec p_Codec)
    {
        var s_Subsets = p_Model.Lods[0].Subsets;
        var s_Declarations = new SubsetDeclaration[s_Subsets.Count];
        for (var i = 0; i < s_Subsets.Count; i++)
        {
            var s_Skinning = p_Model.Kind switch
            {
                MeshKind.Rigid => SubsetSkinning.None,
                MeshKind.Composite when p_Model.Flags.HasFlag(MeshFlags.MovablePartsEnable) => SubsetSkinning.MovableParts,
                MeshKind.Composite => SubsetSkinning.StaticParts,
                _ => s_Subsets[i].BonesPerVertex switch
                {
                    1 => SubsetSkinning.Bones1,
                    2 => SubsetSkinning.Bones2,
                    4 => SubsetSkinning.Bones4,
                    var s_Bones => throw new BuildException(BuildError.Unsupported, $"Subset {i} of mesh {p_Model.Name} blends {s_Bones} bones per vertex.",
                        Field: "parts")
                }
            };
            s_Declarations[i] = new SubsetDeclaration(p_Codec.DeclarationHash(s_Subsets[i]), s_Skinning);
        }

        if (p_Model.Kind != MeshKind.Composite)
            return new MeshSummary(p_Model.Name, p_Model.Kind.ToString(), s_Subsets.Count, s_Declarations);

        var s_Lod = p_Model.Lods[0];
        var s_MaskSize = s_Lod.SubsetPartIndices.Length / s_Subsets.Count;
        var s_SubsetParts = new int[s_Subsets.Count][];
        for (var i = 0; i < s_Subsets.Count; i++)
        {
            var s_Mask = s_Lod.SubsetPartIndices.AsSpan(i * s_MaskSize, s_MaskSize).ToArray();
            s_SubsetParts[i] = Enumerable.Range(0, s_MaskSize * 8).Where(p_Bit => (s_Mask[p_Bit / 8] & (1 << (p_Bit % 8))) != 0).ToArray();
        }

        return new MeshSummary(p_Model.Name, p_Model.Kind.ToString(), s_Subsets.Count, s_Declarations, s_Lod.PartTransforms.Length, s_SubsetParts);
    }

    public bool Same(MeshSummary p_Other) =>
        Name == p_Other.Name && Kind == p_Other.Kind && Subsets == p_Other.Subsets && Declarations.SequenceEqual(p_Other.Declarations) &&
        Parts == p_Other.Parts && JsonSerializer.Serialize(SubsetParts) == JsonSerializer.Serialize(p_Other.SubsetParts);
}

/// <summary>
/// One collision leaf as the physics resource reads back, in the form MapEditor draws. Placement is the three rotation
/// columns and the translation, twelve values, from leaf space to model space. Points are the convex or mesh vertices
/// in leaf space, flat xyz, and Lines index pairs of points: each triangle edge once, or each hull edge.
/// </summary>
public sealed record CollisionLeafSummary(string Kind, int Root, uint UserData, uint Material, uint CollisionFilterInfo,
    float[] Placement, float Radius, float[] HalfExtents, float[] VertexA, float[] VertexB, float CylinderRadius, int Vertices,
    int Triangles, int Planes, float[] Points, int[] Lines)
{
    public static CollisionLeafSummary Of(hkpCollisionShape p_Shape)
    {
        var s_P = p_Shape.Placement;
        return new CollisionLeafSummary(p_Shape.Kind, p_Shape.Root, p_Shape.UserData, p_Shape.Material, p_Shape.CollisionFilterInfo,
            [..Values(s_P.Column0), ..Values(s_P.Column1), ..Values(s_P.Column2), ..Values(s_P.Translation)], p_Shape.Radius,
            Values(p_Shape.HalfExtents), Values(p_Shape.VertexA), Values(p_Shape.VertexB), p_Shape.CylinderRadius,
            p_Shape.Vertices.Count, p_Shape.Indices.Count / 3, p_Shape.Planes.Count, p_Shape.Vertices.SelectMany(Values).ToArray(),
            Edges(p_Shape));
    }

    static int[] Edges(hkpCollisionShape p_Shape)
    {
        var s_Lines = new List<int>();
        if (p_Shape.Kind == "mesh")
        {
            var s_Seen = new HashSet<(int, int)>();
            for (var i = 0; i < p_Shape.Indices.Count; i += 3)
            {
                for (var e = 0; e < 3; e++)
                {
                    var a = p_Shape.Indices[i + e];
                    var b = p_Shape.Indices[i + (e + 1) % 3];
                    if (s_Seen.Add((System.Math.Min(a, b), System.Math.Max(a, b))))
                        s_Lines.AddRange([a, b]);
                }
            }
        }
        else if (p_Shape.Kind == "convex")
        {
            // A hull edge joins two vertices that lie on two common face planes.
            var s_Vertices = p_Shape.Vertices;
            bool On(Vector4 p_Plane, Vector3 p_Point) => MathF.Abs(Vector3.Dot(new Vector3(p_Plane.X, p_Plane.Y, p_Plane.Z), p_Point) + p_Plane.W) < 1e-4f;
            for (var a = 0; a < s_Vertices.Count; a++)
            {
                for (var b = a + 1; b < s_Vertices.Count; b++)
                {
                    if (p_Shape.Planes.Count(p_Plane => On(p_Plane, s_Vertices[a]) && On(p_Plane, s_Vertices[b])) >= 2)
                        s_Lines.AddRange([a, b]);
                }
            }
        }

        return s_Lines.ToArray();
    }

    internal static float[] Values(Vector3 p_Vector) => [p_Vector.X, p_Vector.Y, p_Vector.Z];
}

/// <summary>The part bounds (min then max, six values per part) and the leaves of a physics resource, as read back.</summary>
public sealed record CollisionSummary(float[][] PartBounds, CollisionLeafSummary[] Leaves)
{
    internal static float[][] Bounds(IReadOnlyList<(Vector3 Min, Vector3 Max)> p_Bounds) =>
        p_Bounds.Select(p_B => (float[])[..CollisionLeafSummary.Values(p_B.Min), ..CollisionLeafSummary.Values(p_B.Max)]).ToArray();
}

/// <summary>
/// The physics resource of an asset. PartMap gives the physics part of each asset part, RootCount the rigid bodies the
/// blueprint needs in root order. Ordinary collision reads back as Readback, a connected breakable model as Breakable.
/// Mass is the one of a loose model in kilograms.
/// </summary>
public sealed record PhysicsSummary(string Name, string ResourceType, int PartCount, int RootCount, Dictionary<string, int> PartMap,
    CollisionSummary? Readback, BreakableSummary? Breakable = null, float? Mass = null);

/// <summary>A child of a breakable model's main compound as read back: the part it stands for (its user data), its support flag and its own leaves.</summary>
public sealed record BreakableChildSummary(uint UserData, bool Fixed, CollisionLeafSummary[] Leaves);

/// <summary>
/// The breakable collision of a connected breakable model as read back. Parts are the asset's part ids: part i is
/// physics child i, composite mesh part i and part component i. PartBounds are those of the resource header.
/// </summary>
public sealed record BreakableSummary(string[] Parts, float[][] PartBounds, BreakableChildSummary[] Children)
{
    public static BreakableSummary Of(IReadOnlyList<string> p_Parts, BreakableReadback p_Readback) => new(p_Parts.ToArray(),
        CollisionSummary.Bounds(p_Readback.PartBounds),
        p_Readback.Children.Select(p_C => new BreakableChildSummary(p_C.UserData, p_C.Fixed, p_C.Leaves.Select(CollisionLeafSummary.Of).ToArray()))
            .ToArray());
}

/// <summary>A bone capsule as written: the engine's axis code, the first cap centre in the basis it selects, length and radius.</summary>
public sealed record BoneCapsuleSummary(string Bone, int Axis, float[] Offset, float Length, float Radius)
{
    public static BoneCapsuleSummary Of(BoneCapsule p_Capsule) =>
        new(p_Capsule.Bone, p_Capsule.Axis, CollisionLeafSummary.Values(p_Capsule.Offset), p_Capsule.Length, p_Capsule.Radius);
}

/// <summary>The ragdoll asset partition and the resource it names.</summary>
public sealed record RagdollSummary(AssetReference Asset, string Resource);

/// <summary>The asset wrapping the bone capsules, the skeleton partition and instance they name, and the capsules in collider order.</summary>
public sealed record BoneCollisionSummary(AssetReference Asset, Guid SkeletonPartition, Guid SkeletonInstance, BoneCapsuleSummary[] Capsules);

/// <summary>
/// The bone collision and the ragdoll of the colliders bound to bones, each null when no collider asks for it. Both are
/// serialized data that no component of the model consumes.
/// </summary>
public sealed record RigPhysicsSummary(BoneCollisionSummary? BoneCollision, RagdollSummary? Ragdoll);

/// <summary>A partition the asset writes, by name and the identifiers of the partition and its primary instance.</summary>
public sealed record AssetReference(string Name, Guid Partition, Guid Instance);

/// <summary>
/// The skeleton and animation set partitions of an asset, the AssetBank resource of the set, the native joints the
/// mesh and the bound colliders use, and the bank positions the set selects.
/// </summary>
public sealed record AnimationSummary(AssetReference Skeleton, AssetReference Set, string Bank, JointMap Joints, AnimationSelectors Selectors);

/// <summary>
/// How a runtime selects the animation of the asset. A slot is a position in the animation set's clip and looping clip
/// arrays. Graph is the slot of the state machine, null without one, and Clips the slot of each clip in input order.
/// Conditions bind each transition rule to the bank position of the boolean it tests.
/// </summary>
public sealed record RuntimeAnimation(int? Graph, IReadOnlyList<int> Clips, IReadOnlyList<AnimationCondition> Conditions);

/// <summary>
/// What a runtime needs to place and drive a built asset: its bundle, the blueprint to spawn, the animation selection,
/// and the bone collision and ragdoll assets that no component of the model binds.
/// </summary>
public sealed record RuntimeSummary(string Bundle, AssetReference Blueprint, RuntimeAnimation? Animation, AssetReference? BoneCollision,
    AssetReference? Ragdoll);

/// <summary>
/// The bundle of a weapon model, the mesh asset a weapon or projectile refers to, and the joints that move its geometry.
/// Place is the left, up, forward and trans of a rigid attachment relative to the root joint of the weapon, null for every
/// other model. Scope is the aiming model of <see cref="WeaponModelRequest.Scope"/> without its own reticle, null when it has none.
/// </summary>
public sealed record WeaponModelSummary(string Bundle, AssetReference Mesh, string[] Joints, float[]? Place, AssetReference? Scope = null);

/// <summary>
/// The bundle of a vehicle model, the mesh asset and the HavokAsset that the records of the vehicle refer to, the blueprint
/// of the mesh of an inside view, which has no physics, and how many parts the model has. Turns is for a track: how many
/// times the picture of its material passes for each metre that the vehicle drives forward.
/// </summary>
public sealed record VehicleModelSummary(string Bundle, AssetReference Mesh, AssetReference? Physics, AssetReference? Inside, int Parts, float? Turns = null);

/// <summary>
/// The result of a build step. Kept in memory between the steps of a whole build and written as build.json only by
/// the command that ran the step, after its outputs were read back.
/// </summary>
public sealed record BuildReport(string Step, string Asset, string Name, AssetTarget? Target)
{
    public const string FileName = "build.json";


    public List<ReportEntry> Entries { get; init; } = [];
    public List<ReportDependency> Dependencies { get; init; } = [];
    public List<MaterialBinding> Materials { get; init; } = [];
    public List<SurfaceTemplate> Templates { get; init; } = [];

    public MeshSummary? Mesh { get; set; }

    /// <summary>The mesh declarations and their skinning a shader-only build compiled the surfaces for.</summary>
    public SubsetDeclaration[]? Declarations { get; set; }

    public PhysicsSummary? Physics { get; set; }
    public RigPhysicsSummary? RigPhysics { get; set; }
    public AnimationSummary? Animation { get; set; }
    public RuntimeSummary? Runtime { get; set; }
    public WeaponModelSummary? WeaponModel { get; set; }
    public VehicleModelSummary? VehicleModel { get; set; }
    public List<string> Warnings { get; init; } = [];
    public List<string> Files { get; init; } = [];

}
