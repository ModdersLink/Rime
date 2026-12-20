using RimeLib.Animation.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Havok.Authoring;

namespace RimeLib.Toolkit.Authoring;

/// <summary>An encoded partition of the asset.</summary>
public sealed record PartitionData(string Name, Guid Partition, byte[] Data);

/// <summary>A resource of the asset with its meta.</summary>
public sealed record ResourceData(string Name, ResourceType Type, byte[] Data, byte[] Meta);

/// <summary>A chunk of the asset with the name hash of the resource that streams it.</summary>
public sealed record ChunkData(Guid Id, byte[] Data, int? NameHash);

/// <summary>A material texture: its asset partition, its header resource and its chunk.</summary>
public sealed record TextureData(TextureSummary Summary, PartitionData Partition, ResourceData Resource, ChunkData Chunk);

/// <summary>The skeleton and animation set partitions of an animation build, the set's bank resource and how a runtime selects its animation.</summary>
public sealed record AnimationData(AnimationSummary Summary, PartitionData Skeleton, PartitionData Set, ResourceData Bank, RuntimeAnimation Runtime);

/// <summary>The bone collision and ragdoll partitions of a rig physics build, and the ragdoll resource.</summary>
public sealed record RigPhysicsData(RigPhysicsSummary Summary, IReadOnlyList<PartitionData> Partitions, ResourceData? Ragdoll);

/// <summary>
/// The engine's objects for an authored asset: the references it resolves in the target, the partitions that connect
/// the domain outputs, and the readback of the written bundle.
/// </summary>
public interface IAssetPartitions : IEngineInterface
{
    /// <summary>The target bundles the mounter has not mounted.</summary>
    IReadOnlyList<string> MissingBundles(IEngineMounter p_Mounter, AssetTarget p_Target);

    /// <summary>The level of detail group of an ordinary prop: the "lodGroup" override, else the engine's named choice.</summary>
    ReportDependency LodGroup(IEngineMounter p_Mounter, AssetTarget p_Target);

    /// <summary>The surface shader asset an override names for a slot.</summary>
    ReportDependency Surface(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Slot, string p_Name);

    /// <summary>
    /// The color texture of a private surface slot from a PNG, read back from its native header and chunk. Throws
    /// InvalidDataException for an image the engine cannot take.
    /// </summary>
    TextureData Texture(AssetDocument p_Asset, MaterialBinding p_Binding, byte[] p_Png);

    /// <summary>The shader database resource of the asset's private surfaces.</summary>
    ResourceData ShaderDatabase(AssetDocument p_Asset, byte[] p_Data);

    /// <summary>The partitions of the materials step: the private surfaces and the mesh variation database.</summary>
    IReadOnlyList<PartitionData> Materials(AssetDocument p_Asset, IReadOnlyList<MaterialBinding> p_Materials);

    /// <summary>The skeleton and animation set partitions of an animation build, and its bank resource.</summary>
    AnimationData Animation(AssetDocument p_Asset, AnimationBuild p_Build);

    /// <summary>
    /// The bone collision and ragdoll asset partitions of a rig physics build, with the ragdoll resource. The capsules
    /// reference the skeleton the animation step writes for the same asset.
    /// </summary>
    RigPhysicsData RigPhysics(AssetDocument p_Asset, RigPhysicsBuild p_Build);

    /// <summary>
    /// The mesh asset with its materials and the blueprint that places it, with its physics when it has any. With an
    /// animation, the blueprint also holds the animation entity that drives the model's skeleton.
    /// </summary>
    IReadOnlyList<PartitionData> Model(AssetDocument p_Asset, MeshSummary p_Mesh, PhysicsSummary? p_Physics, AnimationSummary? p_Animation,
        IReadOnlyList<MaterialBinding> p_Materials, ReportDependency p_LodGroup);

    /// <summary>
    /// Reads the written superbundle (path without extension) back and compares every entry with the bundle it was
    /// built from, and checks the cross-references: the mesh references exactly the resolved objects, the blueprint the
    /// physics resource, the animation entity the animation set and the model, the set its skeleton, the ragdoll asset
    /// its resource, every import a partition of the bundle or a dependency, and every texture header and its chunk are
    /// in the bundle. Each resource was checked by its writer. Throws when anything differs.
    /// </summary>
    void Verify(string p_Path, BundleBuilder p_Expected, PhysicsSummary? p_Physics, RigPhysicsSummary? p_Rig,
        AnimationSummary? p_Animation, IReadOnlyList<TextureSummary> p_Textures, IReadOnlyList<ReportDependency> p_References);
}
