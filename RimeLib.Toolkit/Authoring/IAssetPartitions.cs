using RimeLib.Animation.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Havok.Authoring;
using RimeLib.Mesh.Authoring;
using RimeLib.Shader.Authoring;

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

/// <summary>
/// Parts of a vehicle of the game that an own model also draws. The materials stay in the mesh of the game, and
/// Dependencies are the partitions that these need.
/// </summary>
public abstract record KeptParts(IReadOnlyList<KeptSubset> Subsets, IReadOnlyList<ReportDependency> Dependencies);

/// <summary>
/// The level of detail group that a mesh gets as a record of its own, because the one of the game can load after the mesh.
/// Source is the group of the game with these values.
/// </summary>
public abstract record OwnLodGroup(ReportDependency Source);

/// <summary>
/// An aiming model of the game without its reticle: a mesh asset with the geometry of the game and some own materials.
/// Dependencies are the partitions of the game that it needs. Edge is null when the lens has no dark edge.
/// </summary>
public sealed record ScopeModel(AssetReference Mesh, IReadOnlyList<PartitionData> Partitions, IReadOnlyList<ReportDependency> Dependencies, LensEdge? Edge);

/// <summary>The bone collision and ragdoll partitions of a rig physics build, and the ragdoll resource.</summary>
public sealed record RigPhysicsData(RigPhysicsSummary Summary, IReadOnlyList<PartitionData> Partitions, ResourceData? Ragdoll);

/// <summary>The joints of the skeleton of every held weapon, in the engine's order. Geometry without weights follows the joint Root.</summary>
public sealed record WeaponSkeleton(IReadOnlyList<Joint> Joints, int Root);

/// <summary>
/// The engine's objects for an authored asset: the references it resolves in the target, the partitions that connect
/// the domain outputs, and the readback of the written bundle.
/// </summary>
public interface IAssetPartitions : IEngineInterface
{
    /// <summary>The target bundles the mounter has not mounted.</summary>
    IReadOnlyList<string> MissingBundles(IEngineMounter p_Mounter, AssetTarget p_Target);

    /// <summary>The level of detail group of an ordinary prop: the "lodGroup" override, else the engine's named choice.</summary>
    OwnLodGroup LodGroup(IEngineMounter p_Mounter, AssetTarget p_Target);

    /// <summary>The level of detail group of a weapon in a soldier's hands: the "lodGroup" override, else the engine's named choice.</summary>
    OwnLodGroup WeaponLodGroup(IEngineMounter p_Mounter, AssetTarget p_Target);

    /// <summary>The skeleton that moves every weapon in a soldier's hands.</summary>
    WeaponSkeleton WeaponSkeleton(IEngineMounter p_Mounter);

    /// <summary>
    /// The joints for parts of a weapon that neither the models nor the attachments of the soldier weapon in this partition
    /// follow. None when the partition holds no soldier weapon.
    /// </summary>
    IReadOnlySet<string> UnusedWeaponJoints(IEngineMounter p_Mounter, string p_Weapon);

    /// <summary>The surface shader asset an override names for a slot.</summary>
    ReportDependency Surface(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Slot, string p_Name);

    /// <summary>
    /// The color texture of private surface slots from a PNG, read back from its native header and chunk. It is compressed
    /// when its sides are multiples of 4. The same image gives the same texture of the asset. Throws InvalidDataException
    /// for an image the engine cannot take.
    /// </summary>
    TextureData Texture(AssetDocument p_Asset, byte[] p_Png);

    /// <summary>
    /// A texture that the ground repeats, from a PNG or a compressed DDS with its mip levels. Its name ends in _n for a
    /// normal map. Throws InvalidDataException for an image the engine cannot take.
    /// </summary>
    TextureData GroundTexture(Guid p_Id, string p_Name, byte[] p_File);

    /// <summary>A texture of one mip level with one byte for each texel, as the pictures of the minimap have it.</summary>
    /// <param name="p_IsOnDemand">The game loads it when it shows it, and frees it later.</param>
    TextureData GreyTexture(Guid p_Id, string p_Name, int p_Width, int p_Height, byte[] p_Texels, bool p_IsOnDemand = false);

    /// <summary>The asset through which the minimap uses a picture of distances.</summary>
    (PartitionData Partition, AssetReference Reference) DistanceField(Guid p_Id, string p_Name, TextureData p_Texture);

    /// <summary>The asset that shows a combat area on the minimap. Its partition has the identifier.</summary>
    /// <param name="p_Instance">The identifier of the asset itself. It derives from the partition's when absent.</param>
    (PartitionData Partition, AssetReference Reference) CombatArea(Guid p_Id, Guid? p_Instance, string p_Name, AssetReference p_DistanceField);

    /// <summary>
    /// Compresses the raw color textures of a bundle and keeps one copy of equal ones, which every material of the bundle
    /// then uses. The textures get names of the superbundle, so they are not the textures of another bundle. A texture that
    /// not only materials use stays as it is, because surfaces find it by its name and edits by its identifier.
    /// </summary>
    void ShareTextures(BundleBuilder p_Bundle, string p_Superbundle);

    /// <summary>
    /// The interface textures of a weapon's picture from a PNG, in the sizes the interface shows. The interface finds each
    /// by the name of its resource. Throws InvalidDataException for an image the engine cannot take.
    /// </summary>
    IReadOnlyList<(ResourceData Resource, ChunkData Chunk)> MenuPictures(string p_Name, byte[] p_Png);

    /// <summary>The shader database resource of the asset's private surfaces.</summary>
    ResourceData ShaderDatabase(AssetDocument p_Asset, byte[] p_Data);

    /// <summary>The partitions of the materials step: the private surfaces and the mesh variation database.</summary>
    IReadOnlyList<PartitionData> Materials(AssetDocument p_Asset, IReadOnlyList<MaterialBinding> p_Materials, KeptParts? p_Kept = null);

    /// <summary>The skeleton and animation set partitions of an animation build, and its bank resource.</summary>
    AnimationData Animation(AssetDocument p_Asset, AnimationBuild p_Build);

    /// <summary>The physical material of a part as a physics resource stores it. Breaks is whether weapons can break the part.</summary>
    uint PhysicalMaterial(MadeOf p_MadeOf, bool p_Breaks);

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
        IReadOnlyList<MaterialBinding> p_Materials, OwnLodGroup p_LodGroup);

    /// <summary>
    /// The physics resource of a vehicle or a wreck, the LOD group of its mesh, and the bundles for
    /// <see cref="AssetDocument.Beside"/>. Name is the partition of its blueprint.
    /// </summary>
    (string Physics, OwnLodGroup LodGroup, IReadOnlyList<string> Beside) VehicleBase(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Name);

    /// <summary>
    /// The parts of a vehicle under the numbers that they get in the own model. Their materials follow the first p_Slots ones
    /// of the own model. Name is the partition of the blueprint.
    /// </summary>
    KeptParts Keep(IEngineMounter p_Mounter, string p_Name, IReadOnlyList<(int Part, int Number)> p_Parts, int p_Slots);

    /// <summary>The HavokAsset that names a physics resource, for a record that refers to it.</summary>
    (PartitionData Partition, AssetReference Reference) Physics(AssetDocument p_Asset, string p_Resource);

    /// <summary>The blueprint with which a vehicle refers to the mesh of its inside view.</summary>
    (PartitionData Partition, AssetReference Reference) InsideView(AssetDocument p_Asset);

    /// <summary>The mesh asset with its materials alone, for a record that refers to the mesh.</summary>
    (PartitionData Partition, AssetReference Reference) Mesh(AssetDocument p_Asset, MeshSummary p_Mesh, IReadOnlyList<MaterialBinding> p_Materials, OwnLodGroup p_LodGroup,
        KeptParts? p_Kept = null);

    /// <summary>The aiming model in a partition without its own reticle. Null when it shows none.</summary>
    ScopeModel? ScopeWithoutReticle(IEngineMounter p_Mounter, AssetDocument p_Asset, Guid p_Scope);

    /// <summary>The animation package asset that names a bank of a bundle, and the bank itself. Id names the partition.</summary>
    (PartitionData Partition, AssetReference Reference, ResourceData Bank) AnimationPackage(string p_Id, string p_Name, byte[] p_Bank);

    /// <summary>
    /// Reads the written superbundle (path without extension) back and compares every entry with the bundle it was
    /// built from, and checks the cross-references: the mesh has its level of detail group and references exactly the resolved surfaces, the blueprint the
    /// physics resource, the animation entity the animation set and the model, the set its skeleton, the ragdoll asset
    /// its resource, every import a partition of the bundle or a dependency, and every texture header and its chunk are
    /// in the bundle. Each resource was checked by its writer. Throws when anything differs.
    /// </summary>
    void Verify(IEngineMounter p_Mounter, string p_Path, BundleBuilder p_Expected, PhysicsSummary? p_Physics, RigPhysicsSummary? p_Rig,
        AnimationSummary? p_Animation, IReadOnlyList<TextureSummary> p_Textures, IReadOnlyList<ReportDependency> p_References);

    /// <summary>
    /// Adds a written superbundle (path without extension) to another superbundle. Everything in the bundle with the name of
    /// the written superbundle goes into p_Target. Its other bundles stay bundles of their own. Throws when an entry with the
    /// same name and other content is already there.
    /// </summary>
    void CopyBundles(IEngineMounter p_Mounter, string p_Path, BundleBuilder p_Target, SuperbundleBuilder p_Superbundle);
}
