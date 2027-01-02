using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Rime.Serialization.Types;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.Frostbite2_0.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Havok.Authoring;
using RimeLib.Havok.Frostbite2_0;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Mesh;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Shader.Authoring;
using RimeLib.Texture.Frostbite2_0;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public class AssetPartitions : IAssetPartitions
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    // BF3 profile: the skeleton of every held weapon.
    const string c_WeaponSkeleton = "animations/skeletons/weapon/weaponske01";
    const string c_WeaponRoot = "Wep_Root";

    // The game reads these joints itself, for the aim and for the hands. No part of a weapon follows them.
    static readonly string[] s_ControlJoints = ["Wep_Aim", "IK_Joint_LeftHand", "IK_Joint_RightHand"];

    // The interface's pictures of a weapon: in the deployment screen, in lists and at the end of the round.
    static readonly (string Suffix, int Width, int Height)[] s_MenuPictures = [("", 256, 64), ("_small", 64, 16), ("_unlock", 256, 256)];

    // The link a model animation entity drives its skinned model through, by the schema's field name.
    static readonly int s_SkinnedModelField = unchecked((int)RimeLib.Frostbite.Utils.HashQuick("SkinnedModel"));

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    static ISurfaceCodec Codec => EngineInterfaceRegistry.Create<ISurfaceCodec>(EngineType.Frostbite2_0);

    public IReadOnlyList<string> MissingBundles(IEngineMounter p_Mounter, AssetTarget p_Target)
    {
        var s_Mounted = p_Mounter.GetMountedBundles().ToHashSet(StringComparer.OrdinalIgnoreCase);
        return p_Target.Bundles.Where(p_Bundle => !s_Mounted.Contains(p_Bundle)).ToList();
    }

    public OwnLodGroup LodGroup(IEngineMounter p_Mounter, AssetTarget p_Target, string? p_Name)
    {
        var (s_Source, s_Group) = Resolve<IMeshLodGroup>(p_Mounter, p_Target, "lodGroup",
            p_Name ?? throw new BuildException(BuildError.InvalidInput, "Name the level of detail group.", Field: "lodGroup"),
            null, "level of detail", BuildError.DependencyMissing, "lodGroup", null);
        return new LodGroupValues(s_Source with { Copied = true }, s_Group);
    }

    sealed record LodGroupValues(ReportDependency Source, IMeshLodGroup Group) : OwnLodGroup(Source);

    /// <summary>Puts the group into the partition of a mesh, under a name of its own.</summary>
    static ICtrRef<IMeshLodGroup> AddLodGroup(DatabasePartition p_Partition, GUID p_Id, IMeshLodGroup p_Group)
    {
        p_Group.Name = p_Partition.Name + "/lodgroup";
        p_Partition.InstanceMap.Add(new DataContainerId.Guid(p_Id), (DataContainerBase)p_Group);
        return new SharedRef<IMeshLodGroup>(p_Partition.PartitionGuid, new DataContainerId.Guid(p_Id));
    }

    public (string Physics, OwnLodGroup LodGroup, IReadOnlyList<string> Beside) VehicleBase(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Name)
    {
        var (s_Partition, s_Entity, s_Mesh) = VehicleRecords(p_Mounter, p_Name);
        var s_Physics = Get<IPhysicsEntityData>(p_Mounter, (CtrRefBase)s_Entity.PhysicsData, p_Name, "physics").Instance;
        var s_Collision = (CtrRefBase)(s_Physics.ScaledAssets.Count > 0 ? s_Physics.ScaledAssets[0] : s_Physics.Asset);

        var s_Bundles = AssetIds.BundlesWith(s_Partition, p_Target.Bundles);
        if (s_Bundles.Count == 0)
            throw new BuildException(BuildError.DependencyMissing, $"{p_Name} is not in the target bundles {string.Join(", ", p_Target.Bundles)}.", Field: "vehicle.base");
        return (Get<IHavokAsset>(p_Mounter, s_Collision, p_Name, "collision").Instance.Name,
            LodGroup(p_Mounter, p_Target, Get<IMeshLodGroup>(p_Mounter, (CtrRefBase)s_Mesh.LodGroup, p_Name, "level of detail").Partition),
            AssetIds.Beside(s_Bundles, p_Target.Bundles));
    }

    static BuildException MissingInVehicle(string p_Name, string p_What) =>
        new(BuildError.DependencyMissing, $"{p_Name} has no {p_What} in the mounted game.", Field: "vehicle.base");

    static (T Instance, string Partition) Get<T>(IEngineMounter p_Mounter, CtrRefBase? p_Reference, string p_Name, string p_What) where T : class =>
        Find<T>(p_Mounter, p_Reference) ?? throw MissingInVehicle(p_Name, p_What);

    static (T Instance, string Partition)? Find<T>(IEngineMounter p_Mounter, CtrRefBase? p_Reference) where T : class
    {
        using var s_Reader = new EbxReader(s_Types);
        return p_Reference != null && p_Mounter.TryGetPartitionByGuid(p_Reference.PartitionGuid, out var s_Found, out var s_Object) &&
            s_Reader.ParsePartition(s_Found, s_Object.FirstVariant).FindInstance(p_Reference.InstanceId) is T s_Instance
            ? (s_Instance, s_Found) : null;
    }

    /// <summary>The partition of a vehicle or of the wreck of one, its entity and its mesh.</summary>
    static (IMountedObject Partition, IGamePhysicsEntityData Entity, IMeshAsset Mesh) VehicleRecords(IEngineMounter p_Mounter, string p_Name)
    {
        if (!p_Mounter.TryGetPartition(p_Name, out var s_Partition))
            throw MissingInVehicle(p_Name, "blueprint");

        using var s_Reader = new EbxReader(s_Types);
        var s_Entity = s_Reader.ParsePartition(s_Partition.OriginalName, s_Partition.FirstVariant).Instances.OfType<IGamePhysicsEntityData>()
            .FirstOrDefault(p_I => p_I is IVehicleEntityData or IBangerEntityData) ?? throw MissingInVehicle(p_Name, "vehicle or wreck");
        return (s_Partition, s_Entity, Get<IMeshAsset>(p_Mounter, MeshOf(s_Entity), p_Name, "mesh").Instance);
    }

    static CtrRefBase MeshOf(IGamePhysicsEntityData p_Entity) =>
        (CtrRefBase)(p_Entity is IVehicleEntityData s_Vehicle ? s_Vehicle.Mesh : ((IBangerEntityData)p_Entity).Mesh);

    /// <summary>Materials has for each kept slot the material of the game and what the level gives to it.</summary>
    sealed record VehicleKeptParts(IReadOnlyList<KeptSubset> Subsets, IReadOnlyList<ReportDependency> Dependencies,
        IReadOnlyList<(ICtrRef<IMeshMaterial> Material, IMeshVariationDatabaseMaterial Row)> Materials) : KeptParts(Subsets, Dependencies);

    public KeptParts Keep(IEngineMounter p_Mounter, string p_Name, IReadOnlyList<(int Part, int Number)> p_Parts, int p_Slots)
    {
        var (s_Partition, s_Entity, s_Mesh) = VehicleRecords(p_Mounter, p_Name);
        var s_Reference = MeshOf(s_Entity);
        p_Mounter.MountChunkSuperbundles();
        if (!p_Mounter.TryGetResource(s_Mesh.Name, out var s_Resource))
            throw MissingInVehicle(p_Name, "model");

        var s_Model = EngineInterfaceRegistry.Create<IMeshSetCodec>(EngineType.Frostbite2_0).Decode(MeshSetPayload.Read(s_Resource.FirstVariant));
        var s_Subsets = KeptSubset.Of(s_Model, MeshExporter.FirstLod(s_Model, p_Mounter) ?? throw MissingInVehicle(p_Name, "model"), p_Parts, p_Slots);

        var s_Entry = VariationOf(p_Mounter, s_Partition, s_Reference) ?? throw MissingInVehicle(p_Name, "materials");
        var s_Materials = s_Subsets.DistinctBy(p_K => p_K.Material).OrderBy(p_K => p_K.Geometry.MaterialIndex)
            .Select(p_K => (s_Mesh.Materials[p_K.Material], s_Entry.Materials[p_K.Material])).ToList();
        var s_Imports = s_Materials.SelectMany(p_M => p_M.Item2.TextureParameters.Select(p_T => p_T.Value.PartitionGuid)
            .Append(p_M.Item2.MaterialVariation.PartitionGuid).Append(p_M.Item1.PartitionGuid)).OfType<GUID>().Distinct();
        return new VehicleKeptParts(s_Subsets, s_Imports.Select(p_I => KeptDependency(p_Mounter, p_I, "part of the original vehicle")).OfType<ReportDependency>().ToList(), s_Materials);
    }

    /// <summary>
    /// What the game gives to the materials of the plain mesh. Every bundle that has the mesh says the same, so the ones with
    /// the owner are only the first to look at.
    /// </summary>
    static IMeshVariationDatabaseEntry? VariationOf(IEngineMounter p_Mounter, IMountedObject p_Owner, CtrRefBase p_Mesh)
    {
        var s_Bundles = p_Owner.Variants.Select(p_V => p_V.GetContainedBundle()?.ToLowerInvariant()).ToHashSet();
        using var s_Reader = new EbxReader(s_Types);
        return p_Mounter.GetPartitions().Where(p_P => p_P.Key.EndsWith("/meshvariationdb_win32", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p_P => p_P.Value.Variants.Any(p_V => s_Bundles.Contains(p_V.GetContainedBundle()?.ToLowerInvariant())))
            .Where(p_P => EbxFile.ReadPartitionImports(p_P.Value.FirstVariant).Imports.Contains(p_Mesh.PartitionGuid))
            .SelectMany(p_P => s_Reader.ParsePartition(p_P.Value.OriginalName, p_P.Value.FirstVariant).Instances.OfType<IMeshVariationDatabaseEntry>())
            .FirstOrDefault(p_E => p_E.VariationAssetNameHash == 0 && p_E.Mesh.PartitionGuid == p_Mesh.PartitionGuid && p_E.Mesh.InstanceId == p_Mesh.InstanceId);
    }

    static ReportDependency? KeptDependency(IEngineMounter p_Mounter, GUID p_Partition, string p_Reason) =>
        p_Mounter.TryGetPartitionByGuid(p_Partition, out var s_Name, out var s_Object)
            ? new ReportDependency("kept", null, s_Object.OriginalName, s_Object.FirstVariant.GetContainedSuperbundle(), s_Object.FirstVariant.GetContainedBundle() ?? "",
                new Guid(p_Partition.Id), Guid.Empty, p_Reason)
            : null;

    public ScopeModel? ScopeWithoutReticle(IEngineMounter p_Mounter, AssetDocument p_Asset, ScopeRequest p_Scope)
    {
        BuildException Missing(string p_What) => new(BuildError.DependencyMissing, $"The scope {p_Scope.Partition} has no {p_What} in the mounted game.", Field: "model.scope");

        if (!p_Mounter.TryGetPartitionByGuid(AssetIds.Reference(p_Scope.Partition), out var s_Name, out var s_Object))
            throw Missing("model");

        using var s_Reader = new EbxReader(s_Types);
        var s_Stock = s_Reader.ParsePartition(s_Name, s_Object.FirstVariant);
        if (s_Stock.PrimaryInstance is not IRigidMeshAsset s_Mesh)
            throw Missing("rigid model");

        var s_Shaders = s_Mesh.Materials.Select(p_M => ((IMeshMaterial)s_Stock.InstanceMap[new DataContainerId.Guid(Key((CtrRefBase)p_M))]).Shader.Shader).ToList();
        List<int> SlotsWith(string p_Surface) => Enumerable.Range(0, s_Shaders.Count)
            .Where(i => s_Shaders[i].PartitionGuid is { } s_Id && p_Mounter.TryGetPartitionByGuid(s_Id, out var s_Found, out _) &&
                s_Found.Equals(p_Surface, StringComparison.OrdinalIgnoreCase)).ToList();

        var s_Marks = SlotsWith(p_Scope.Marks);
        var s_Edges = SlotsWith(p_Scope.Edge);
        if (s_Marks.Count == 0 && s_Edges.Count == 0)
            return null;

        var s_Entry = VariationOf(p_Mounter, s_Object, new SharedRef<IMeshAsset>(s_Stock.PartitionGuid, new DataContainerId.Guid(s_Stock.PrimaryInstanceGuid))) ?? throw Missing("materials");

        // The mesh asset keeps its name, by which the game finds the geometry. The materials go by the hash.
        var s_Model = new DatabasePartition { Name = p_Asset.Name + "/scope", PartitionGuid = Id(p_Asset, "scope"), PrimaryInstanceGuid = Id(p_Asset, "scope/mesh") };
        s_Mesh.NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Model.Name);
        s_Mesh.LodGroup = AddLodGroup(s_Model, Id(p_Asset, "scope/lodGroup"), (Find<IMeshLodGroup>(p_Mounter, (CtrRefBase)s_Mesh.LodGroup) ?? throw Missing("level of detail")).Instance);
        s_Model.InstanceMap.Add(new DataContainerId.Guid(s_Model.PrimaryInstanceGuid), (DataContainerBase)s_Mesh);

        s_Entry.Mesh = new SharedRef<IMeshAsset>(s_Model.PartitionGuid, new DataContainerId.Guid(s_Model.PrimaryInstanceGuid));

        void Replace(IEnumerable<int> p_Slots, string p_Key, IMeshMaterial p_Material)
        {
            var s_Id = Id(p_Asset, "scope/" + p_Key);
            s_Model.InstanceMap.Add(new DataContainerId.Guid(s_Id), (DataContainerBase)p_Material);
            foreach (var s_Slot in p_Slots)
            {
                s_Mesh.Materials[s_Slot] = new SharedRef<IMeshMaterial>(s_Model.PartitionGuid, new DataContainerId.Guid(s_Id));
                s_Entry.Materials[s_Slot] = s_Types.CreateEmpty<IMeshVariationDatabaseMaterial>(p_New => p_New.Material = new SharedRef<IMeshMaterial>(s_Model.PartitionGuid, new DataContainerId.Guid(s_Id)));
            }
        }

        if (s_Marks.Count > 0)
        {
            var s_Hidden = s_Types.CreateEmpty<IMeshMaterial>();
            s_Hidden.Shader.Shader = s_Shaders[s_Marks[0]];
            s_Hidden.Shader.VectorParameters.AddRange(p_Scope.Opacity.Select(p_Name => s_Types.CreateEmpty<IVectorShaderParameter>(p_New =>
            {
                p_New.ParameterName = p_Name;
                p_New.ParameterType = ShaderParameterType.ShaderParameterType_Scalar;
                p_New.Value = new Vec4();
            })));
            Replace(s_Marks, "marks", s_Hidden);
        }

        List<PartitionData> s_Partitions = [];
        List<ReportDependency> s_Dependencies = [];
        LensEdge? s_Edge = null;
        if (s_Edges.Count > 0)
        {
            var s_Surface = Partition(p_Asset.Id, "scope/edge", s_Types.CreateEmpty<IShaderGraph>(p_New => { p_New.Name = p_Asset.Name + "/scope/edge"; p_New.MaxSubMaterialCount = 1; p_New.GammaCorrectionEnable = true; }));
            s_Partitions.Add(Encode(s_Surface));
            s_Edge = new LensEdge(s_Surface.Name, s_Mesh.Name, s_Edges);
            var s_Reference = ReferenceOf(s_Surface);
            var s_Bundle = AssetIds.Bundle(p_Asset);
            s_Dependencies.Add(new ReportDependency("surface/edge", null, s_Reference.Name, s_Bundle, s_Bundle, s_Reference.Partition, s_Reference.Instance,
                "dark edge of the scope", Copied: true));

            var s_Material = s_Types.CreateEmpty<IMeshMaterial>();
            s_Material.Shader.Shader = new SharedRef<ISurfaceShaderBaseAsset>(s_Surface.PartitionGuid, new DataContainerId.Guid(s_Surface.PrimaryInstanceGuid));
            Replace(s_Edges, "dark", s_Material);
        }

        s_Partitions.Add(Encode(s_Model));
        s_Partitions.Add(Encode(Variations(p_Asset, "scope/variations", AssetIds.Bundle(p_Asset) + "/scope/meshvariationdb_win32", s_Entry)));
        var s_Own = s_Partitions.Select(p_P => p_P.Partition).ToHashSet();
        var s_Imports = s_Partitions.SelectMany(p_P => EbxFile.ReadPartitionImports(new MemoryPartition(p_P.Data)).Imports).Distinct().Where(p_I => !s_Own.Contains(new Guid(p_I.Id)));
        s_Dependencies.AddRange(s_Imports.Select(p_I => KeptDependency(p_Mounter, p_I, "part of the original scope")).OfType<ReportDependency>());
        return new ScopeModel(ReferenceOf(s_Model), s_Partitions, s_Dependencies, s_Edge);
    }

    public WeaponSkeleton WeaponSkeleton(IEngineMounter p_Mounter)
    {
        if (!p_Mounter.TryGetPartition(c_WeaponSkeleton, out var s_Object))
            throw new BuildException(BuildError.DependencyMissing, $"The weapon skeleton {c_WeaponSkeleton} is not in the mounted game.");

        using var s_Reader = new EbxReader(s_Types);
        var s_Joints = Joints((ISkeletonAsset)s_Reader.ParsePartition(s_Object.OriginalName, s_Object.FirstVariant).PrimaryInstance);
        return new WeaponSkeleton(s_Joints, s_Joints.FindIndex(p_J => p_J.Name == c_WeaponRoot));
    }

    public IReadOnlySet<string> UnusedWeaponJoints(IEngineMounter p_Mounter, string p_Weapon)
    {
        if (!p_Mounter.TryGetPartition(p_Weapon, out var s_Object))
            return new HashSet<string>();

        using var s_Reader = new EbxReader(s_Types);
        var s_Instances = s_Reader.ParsePartition(s_Object.OriginalName, s_Object.FirstVariant).Instances;
        if (s_Instances.OfType<ISoldierWeaponData>().FirstOrDefault() is not { } s_Weapon)
            return new HashSet<string>();

        var s_Joints = WeaponSkeleton(p_Mounter).Joints.ToList();
        var s_Used = s_Instances.OfType<ISocketData>().Select(p_Socket => p_Socket.BoneName).Concat(s_ControlJoints)
            .Select(p_Name => s_Joints.FindIndex(p_Joint => p_Joint.Name == p_Name)).ToHashSet();

        foreach (var s_Mesh in s_Weapon.WeaponStates.SelectMany(p_State => new[] { p_State.Mesh1p, p_State.MeshZoom1p, p_State.Mesh3p }).Where(p_Mesh => !p_Mesh.IsNull()))
        {
            // Without the model nobody knows which joints it uses.
            if (MeshJoints(p_Mounter, s_Mesh.PartitionGuid) is not { } s_MeshJoints)
                return new HashSet<string>();

            s_Used.UnionWith(s_MeshJoints);
        }

        // An attachment such as a bipod is a model of its own on the same joints. The level does not have every attachment.
        foreach (var s_Mesh in s_Instances.OfType<IWeaponSkinnedSocketObjectData>().SelectMany(p_Object => new[] { p_Object.Asset1p, p_Object.Asset1pzoom, p_Object.Asset3p })
                     .Where(p_Mesh => !p_Mesh.IsNull()))
            s_Used.UnionWith(MeshJoints(p_Mounter, s_Mesh.PartitionGuid) ?? []);

        // A part follows its joint and every joint above it.
        for (var i = s_Joints.Count - 1; i > 0; i--)
        {
            if (s_Used.Contains(i))
                s_Used.Add(s_Joints[i].Parent);
        }

        return s_Joints.Where((_, i) => i > 0 && !s_Used.Contains(i)).Select(p_Joint => p_Joint.Name).ToHashSet();
    }

    /// <summary>The joints that the vertices of a mesh follow, in every LOD. Null when the mounted game does not have the mesh.</summary>
    static IEnumerable<int>? MeshJoints(IEngineMounter p_Mounter, GUID p_Mesh)
    {
        if (!p_Mounter.TryGetPartitionByGuid(p_Mesh, out var s_Name, out _) || !p_Mounter.TryGetResource(s_Name, out var s_Resource) || s_Resource.FirstVariant is not { } s_Variant)
            return null;

        return new MeshSetCodec().Decode(MeshSetPayload.Read(s_Variant)).Lods.SelectMany(p_Lod => p_Lod.Subsets
            .SelectMany(p_Subset => p_Subset.BoneIndices?.Select(p_Bone => (int)p_Bone) ?? p_Lod.Bones.Select(p_Bone => (int)p_Bone)));
    }

    internal static List<Joint> Joints(ISkeletonAsset p_Skeleton) =>
        p_Skeleton.BoneNames.Select((p_Name, i) => new Joint(p_Name, p_Skeleton.Hierarchy[i], Matrix(p_Skeleton.ModelPose[i]))).ToList();

    static float[] Matrix(ILinearTransform p_Transform) =>
    [
        p_Transform.right.x, p_Transform.right.y, p_Transform.right.z, 0,
        p_Transform.up.x, p_Transform.up.y, p_Transform.up.z, 0,
        p_Transform.forward.x, p_Transform.forward.y, p_Transform.forward.z, 0,
        p_Transform.trans.x, p_Transform.trans.y, p_Transform.trans.z, 1
    ];

    public ReportDependency Surface(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Slot, string p_Name) =>
        Resolve<ISurfaceShaderBaseAsset>(p_Mounter, p_Target, "surface/" + p_Slot, p_Name, p_Name, "named override", BuildError.OverrideInvalid,
            "target.overrides.surface/" + p_Slot, p_Slot).Dependency;

    public ReportDependency Effect(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Name) =>
        Resolve<IEffectBlueprint>(p_Mounter, p_Target, "effect", p_Name, p_Name, "effect of a part that breaks", BuildError.DependencyMissing, "parts", null).Dependency;

    /// <summary>
    /// The partition a name selects among the target bundles, with the bundle that supplies it. Variants outside the
    /// target are ignored, and differing variants inside it make the choice ambiguous.
    /// </summary>
    static (ReportDependency Dependency, T Asset) Resolve<T>(IEngineMounter p_Mounter, AssetTarget p_Target, string p_Role, string p_Name, string? p_Requested,
        string p_Reason, string p_Code, string? p_Field, string? p_Slot) where T : IAsset
    {
        if (!p_Mounter.TryGetPartition(p_Name, out var s_Object))
            throw new BuildException(p_Code, $"{p_Role} {p_Name} is not in the mounted game.", p_Slot, p_Field);

        var s_Variants = s_Object.Variants.Where(p_V => p_Target.Bundles.Any(p_V.IsInBundle)).ToList();
        if (s_Variants.Count == 0)
            throw new BuildException(p_Code, $"{p_Role} {p_Name} is not in the target bundles {string.Join(", ", p_Target.Bundles)}. " +
                $"Found in {string.Join(", ", s_Object.Variants.Select(p_V => p_V.GetContainedBundle()))}.", p_Slot, p_Field);

        var s_Data = s_Variants.Select(p_V => p_V.ReadAll()).ToList();
        if (s_Data.Skip(1).Any(p_D => !p_D.AsSpan().SequenceEqual(s_Data[0])))
            throw new BuildException(BuildError.DependencyAmbiguous, $"{p_Role} {p_Name} differs between the target bundles " +
                $"{string.Join(", ", s_Variants.Select(p_V => p_V.GetContainedBundle()))}.", p_Slot, p_Field);

        using var s_Reader = new EbxReader(s_Types);
        var s_Partition = s_Reader.ParsePartition(s_Object.OriginalName, s_Variants[0]);
        if (s_Partition.PrimaryInstance is not T s_Asset)
            throw new BuildException(p_Code, $"{p_Role} {p_Name} is a {s_Partition.PrimaryInstance.GetType().Name}.", p_Slot, p_Field);

        return (new ReportDependency(p_Role, p_Requested, s_Asset.Name ?? s_Object.OriginalName,
            s_Variants[0].GetContainedSuperbundle(), s_Variants[0].GetContainedBundle()!,
            new Guid(s_Partition.PartitionGuid.Id), new Guid(s_Partition.PrimaryInstanceGuid.Id), p_Reason), s_Asset);
    }

    static GUID Id(AssetDocument p_Asset, string p_Key) => AssetIds.For(p_Asset.Id, p_Key);

    internal static PartitionData Encode(DatabasePartition p_Partition) =>
        new(p_Partition.Name, new Guid(p_Partition.PartitionGuid.Id), new PartitionGenerator().ToBytes(p_Partition));

    const int c_KeptImages = 8;

    /// <summary>
    /// The compressed images used last, by the hash of their file and whether they are for a reticle. The models of a weapon
    /// often share an image, and are often built again with the same ones.
    /// </summary>
    static readonly List<(string Key, Lazy<TextureImage> Image)> s_LastImages = [];

    public TextureData Texture(AssetDocument p_Asset, byte[] p_Png)
    {
        var s_Key = $"{p_Asset.IsReticle}/{Convert.ToHexString(SHA256.HashData(p_Png))}";
        Lazy<TextureImage> s_Image;
        lock (s_LastImages)
        {
            s_Image = s_LastImages.Find(p_Last => p_Last.Key == s_Key).Image ?? new Lazy<TextureImage>(() => ColorImage(p_Png, p_Asset.IsReticle));
            s_LastImages.RemoveAll(p_Last => p_Last.Key == s_Key);
            s_LastImages.Add((s_Key, s_Image));
            if (s_LastImages.Count > c_KeptImages)
                s_LastImages.RemoveAt(0);
        }

        return Texture(p_Asset.Id, p_Asset.Name, s_Image.Value.Copy());
    }

    static TextureImage ColorImage(byte[] p_Png, bool p_IsReticle)
    {
        // The texture is stored whole in the asset's bundle. A color is read through the sRGB view. How solid a texel is
        // is no color, and the view would make a half solid texel a fifth solid.
        var s_Image = ImageImport.Decode(p_Png);
        s_Image.Options = TextureOptions.NoSkipMip;
        if (p_IsReticle)
            KeepSolid(s_Image.Data);
        else
            s_Image.Options |= TextureOptions.SrgbGamma;

        ImageImport.GenerateMips(s_Image);
        if (ImageImport.CanCompress(s_Image))
            ImageImport.Compress(s_Image);

        return s_Image;
    }

    /// <summary>Turns a picture into how solid each texel is: its brightest channel times its alpha.</summary>
    static void KeepSolid(byte[] p_Texels)
    {
        for (var i = 0; i < p_Texels.Length; i += 4)
        {
            var s_Solid = System.Math.Max(p_Texels[i], System.Math.Max(p_Texels[i + 1], p_Texels[i + 2])) * p_Texels[i + 3] / 255;
            p_Texels.AsSpan(i, 3).Fill((byte)s_Solid);
            p_Texels[i + 3] = 255;
        }
    }

    public TextureData GroundTexture(Guid p_Id, string p_Name, byte[] p_File)
    {
        var s_Image = ImageImport.IsDds(p_File) ? GroundDds(p_File) : ImageImport.Decode(p_File);
        s_Image.Options = TextureOptions.NoSkipMip;
        if (!p_Name.EndsWith("_n", StringComparison.OrdinalIgnoreCase))
            s_Image.Options |= TextureOptions.SrgbGamma;

        if (s_Image.Format == TexturePixelFormat.Argb8888)
        {
            ImageImport.GenerateMips(s_Image);
            if (ImageImport.CanCompress(s_Image))
                ImageImport.Compress(s_Image);
        }

        return Texture(p_Id, p_Name, s_Image);
    }

    public TextureData GreyTexture(Guid p_Id, string p_Name, int p_Width, int p_Height, byte[] p_Texels, bool p_IsOnDemand = false) =>
        Texture(p_Id, p_Name, new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.L8,
            Options = p_IsOnDemand ? TextureOptions.Streaming | TextureOptions.OnDemandLoaded : TextureOptions.None,
            Width = p_Width,
            Height = p_Height,
            Data = p_Texels,
        });

    /// <summary>A texture in the partition with this identifier.</summary>
    static TextureData Texture(Guid p_Id, string p_Name, TextureImage p_Image)
    {
        var s_Key = p_Id.ToString();
        p_Image.ChunkId = AssetIds.For(s_Key, "chunk");
        var s_Partition = Partition(s_Key, "texture", s_Types.CreateEmpty<ITextureAsset>(p_New => p_New.Name = p_Name));
        s_Partition.PartitionGuid = AssetIds.Reference(p_Id);

        return Texture(s_Partition, p_Image);
    }

    public (PartitionData Partition, AssetReference Reference) DistanceField(Guid p_Id, string p_Name, TextureData p_Texture)
    {
        var s_Partition = Partition(p_Id.ToString(), "field", s_Types.CreateEmpty<IUIDistanceFieldAsset>(p_New =>
        {
            p_New.Name = p_Name;
            p_New.DistanceFieldTexture = AssetIds.Reference<ITextureAsset>(p_Texture.Summary.Partition, p_Texture.Summary.Instance);
        }));

        return (Encode(s_Partition), ReferenceOf(s_Partition));
    }

    public (PartitionData Partition, AssetReference Reference) CombatArea(Guid p_Id, Guid? p_Instance, string p_Name, AssetReference p_DistanceField)
    {
        var s_Asset = s_Types.CreateEmpty<IVeniceUICombatAreaAsset>(p_New =>
        {
            p_New.Name = p_Name;
            p_New.DistanceField = AssetIds.Reference<IUIDistanceFieldAsset>(p_DistanceField);
        });
        var s_Partition = Partition(p_Id.ToString(), "area", s_Asset, p_Instance);
        s_Partition.PartitionGuid = AssetIds.Reference(p_Id);

        return (Encode(s_Partition), ReferenceOf(s_Partition));
    }

    /// <summary>A DDS whose blocks the game can use as they are.</summary>
    static TextureImage GroundDds(byte[] p_File)
    {
        var s_Image = ImageImport.DecodeDds(p_File);
        var s_IsCompressed = s_Image.Format is TexturePixelFormat.Dxt1 or TexturePixelFormat.Dxt3 or TexturePixelFormat.Dxt5 or TexturePixelFormat.Dxn;
        if (s_Image.Kind != TextureKind.Texture2D || !s_IsCompressed || s_Image.MipCount == 1 || !ImageImport.CanCompress(s_Image))
            throw new InvalidDataException("Save the DDS as one picture in BC1, BC2, BC3 or BC5 with mip levels. Its sides must be multiples of 4.");

        return s_Image;
    }

    /// <summary>A texture whose name and identifiers come from its content and from the asset or superbundle that owns it.</summary>
    static TextureData Texture(string p_OwnerId, string p_OwnerName, TextureImage p_Image)
    {
        var s_Content = ContentKey(p_Image);
        var s_Name = $"{p_OwnerName}/textures/{s_Content}_d".ToLowerInvariant();
        p_Image.ChunkId = AssetIds.For(p_OwnerId, "chunk/" + s_Content);

        return Texture(Partition(p_OwnerId, "texture/" + s_Content, s_Types.CreateEmpty<ITextureAsset>(p_New => p_New.Name = s_Name)), p_Image);
    }

    /// <summary>The texture of a partition, whose name its resource has.</summary>
    internal static TextureData Texture(DatabasePartition p_Partition, TextureImage p_Image)
    {
        var (s_Resource, s_Chunk, s_Decoded) = Encode(p_Image, p_Partition.Name, null);
        var s_Summary = new TextureSummary(p_Partition.Name, Codec.DiffuseParameter, new Guid(p_Partition.PartitionGuid.Id), new Guid(p_Partition.PrimaryInstanceGuid.Id),
            s_Chunk.Id, s_Decoded.Width, s_Decoded.Height, s_Decoded.MipCount, s_Decoded.Format.ToString(), s_Decoded.Options.ToString());
        return new TextureData(s_Summary, Encode(p_Partition), s_Resource, s_Chunk);
    }

    /// <summary>Equal for textures with the same texels that the engine loads in the same way.</summary>
    static string ContentKey(TextureImage p_Image)
    {
        using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        s_Hash.AppendData(Encoding.UTF8.GetBytes(
            $"{p_Image.Kind}/{p_Image.Format}/{p_Image.Options}/{p_Image.Group}/{p_Image.Width}x{p_Image.Height}x{p_Image.Depth}/{p_Image.MipCount}/{p_Image.MipBaseIndex}/"));
        s_Hash.AppendData(p_Image.Data);
        return Convert.ToHexStringLower(s_Hash.GetHashAndReset().AsSpan(0, 16));
    }

    public void ShareTextures(BundleBuilder p_Bundle, string p_Superbundle)
    {
        var s_Codec = new TextureCodec();
        var s_Shared = new Dictionary<string, TextureSummary>();
        var s_Moved = new Dictionary<GUID, TextureSummary>();
        var s_InMaterials = new HashSet<GUID>();
        // Such as the picture of a lamp in a prefab, which edits of the project can name too.
        var s_InOthers = new HashSet<GUID>();

        foreach (var s_Object in p_Bundle.GetPartitions().Values)
        {
            var s_Variant = new MemoryPartition(s_Object.ReadAll());
            var s_HasMaterials = EbxFile.ReadPrimaryTypeName(s_Variant) is { } s_Type && (s_Type == "MeshVariationDatabase" || s_Type.EndsWith("MeshAsset"));
            (s_HasMaterials ? s_InMaterials : s_InOthers).UnionWith(EbxFile.ReadPartitionImports(s_Variant).Imports);
        }

        s_InMaterials.ExceptWith(s_InOthers);

        foreach (var (s_Name, s_Partition) in p_Bundle.GetPartitions().ToList())
        {
            var (s_Id, s_Type, _) = EbxFile.ReadIdentity(new MemoryPartition(s_Partition.ReadAll()));
            if (s_Type != "TextureAsset" || !s_InMaterials.Contains(s_Id) || !p_Bundle.GetResources().TryGetValue(s_Name, out var s_Resource) ||
                s_Resource.GetResourceType() != Content.Frostbite.ResourceType.DxTexture)
                continue;

            var s_Header = s_Resource.ReadAll();
            var s_ChunkId = s_Codec.Decode(s_Name, s_Header, []).ChunkId;
            if (!p_Bundle.GetChunks().TryGetValue(s_ChunkId, out var s_Chunk))
                continue;

            var s_Image = s_Codec.Decode(s_Name, s_Header, s_Chunk.ReadAll());
            var s_Stored = ContentKey(s_Image);
            if (!s_Shared.TryGetValue(s_Stored, out var s_Texture))
            {
                // Models that were stored before textures were compressed have them as raw texels.
                if (s_Image is { Kind: TextureKind.Texture2D, Format: TexturePixelFormat.Argb8888 } && ImageImport.CanCompress(s_Image))
                    ImageImport.Compress(s_Image);

                var s_Data = Texture(p_Superbundle, p_Superbundle, s_Image);
                p_Bundle.WithPartition(s_Data.Partition).WithResource(s_Data.Resource).WithChunk(s_Data.Chunk);
                s_Shared[s_Stored] = s_Texture = s_Data.Summary;
            }

            p_Bundle.RemovePartition(s_Name);
            p_Bundle.RemoveResource(s_Name);
            p_Bundle.RemoveChunk(s_ChunkId);
            s_Moved[s_Id] = s_Texture;
        }

        if (s_Moved.Count > 0)
            MoveTextureReferences(p_Bundle, s_Moved);
    }

    /// <summary>Points the materials of a bundle to other textures. The keys are the partitions of the textures they use now.</summary>
    static void MoveTextureReferences(BundleBuilder p_Bundle, IReadOnlyDictionary<GUID, TextureSummary> p_Moved)
    {
        foreach (var (s_Name, s_Object) in p_Bundle.GetPartitions().ToList())
        {
            var s_Variant = new MemoryPartition(s_Object.ReadAll());
            var s_Left = EbxFile.ReadPartitionImports(s_Variant).Imports.Where(p_Moved.ContainsKey).ToHashSet();
            if (s_Left.Count == 0)
                continue;

            using var s_Reader = new EbxReader(s_Types);
            var s_Partition = s_Reader.ParsePartition(s_Name, s_Variant);
            foreach (var s_Instance in s_Partition.InstanceMap.Values)
            {
                IEnumerable<ITextureShaderParameter> s_Parameters = s_Instance switch
                {
                    IMeshMaterial s_Material => s_Material.Shader.TextureParameters,
                    IMeshVariationDatabaseEntry s_Entry => s_Entry.Materials.SelectMany(p_M => p_M.TextureParameters),
                    _ => []
                };

                foreach (var s_Parameter in s_Parameters)
                {
                    if (s_Parameter.Value.PartitionGuid is not { } s_Old || !p_Moved.TryGetValue(s_Old, out var s_Texture))
                        continue;

                    s_Parameter.Value = new SharedRef<ITextureBaseAsset>(s_Texture.Partition, new DataContainerId.Guid(s_Texture.Instance));
                    s_Left.Remove(s_Old);
                }
            }

            if (s_Left.Count > 0)
                throw new BuildException(BuildError.Unsupported, $"{s_Name} uses the texture {s_Left.First()} in a way that the build cannot change.");

            p_Bundle.WithPartition(Encode(s_Partition));
        }
    }

    public IReadOnlyList<(ResourceData Resource, ChunkData Chunk)> MenuPictures(string p_Name, byte[] p_Png)
    {
        var s_Picture = ImageImport.Decode(p_Png);
        return s_MenuPictures.Select(p_P => InterfaceTexture(p_Name + p_P.Suffix, s_Picture, p_P.Width, p_P.Height)).ToList();
    }

    /// <summary>A texture of the game's interface from a picture, which is scaled to the given size.</summary>
    static (ResourceData Resource, ChunkData Chunk) InterfaceTexture(string p_Name, TextureImage p_Picture, int p_Width, int p_Height)
    {
        // The interface loads its pictures on demand and refuses a texture without that flag.
        var s_Image = ImageImport.Fit(p_Picture, p_Width, p_Height);
        s_Image.Data = Bc3.Encode(p_Width, p_Height, s_Image.Data);
        s_Image.Format = TexturePixelFormat.Dxt5;
        s_Image.Options = TextureOptions.Streaming | TextureOptions.OnDemandLoaded;
        s_Image.Group = "UI";
        s_Image.ChunkId = AssetIds.For(p_Name, "chunk");

        var (s_Resource, s_Chunk, _) = Encode(s_Image, p_Name, null);
        return (s_Resource, s_Chunk);
    }

    static (ResourceData Resource, ChunkData Chunk, TextureImage Decoded) Encode(TextureImage p_Image, string p_Name, string? p_Slot)
    {
        var s_Codec = new TextureCodec();
        var s_Encoded = s_Codec.Encode(p_Image, p_Name);
        var s_Decoded = s_Codec.Decode(p_Name, s_Encoded.Header, s_Encoded.Chunk);
        if (!s_Decoded.Data.AsSpan().SequenceEqual(p_Image.Data) || !s_Decoded.ChunkId.Equals(p_Image.ChunkId))
            throw new BuildException(BuildError.ReadbackFailed, $"The texture {p_Name} reads back differently.", p_Slot);

        return (new ResourceData(p_Name, Content.Frostbite.ResourceType.DxTexture, s_Encoded.Header, s_Encoded.Meta ?? new byte[16]),
            new ChunkData(new Guid(p_Image.ChunkId.Id), s_Encoded.Chunk, unchecked((int)RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name))),
            s_Decoded);
    }

    public ResourceData ShaderDatabase(AssetDocument p_Asset, byte[] p_Data) =>
        new(AssetIds.Bundle(p_Asset) + "/shaderdb", Content.Frostbite.ResourceType.IShaderDatabase, p_Data, new byte[16]);

    static ITextureShaderParameter TextureParameter(MaterialBinding p_Binding) => s_Types.CreateEmpty<ITextureShaderParameter>(p_New =>
    {
        p_New.ParameterName = p_Binding.Texture!.Parameter;
        p_New.Value = AssetIds.Reference<ITextureBaseAsset>(p_Binding.Texture.Partition, p_Binding.Texture.Instance);
    });

    static LinearTransform Transform(Matrix4x4 p_Matrix) => new()
    {
        right = new Vec3 { x = p_Matrix.M11, y = p_Matrix.M12, z = p_Matrix.M13 },
        up = new Vec3 { x = p_Matrix.M21, y = p_Matrix.M22, z = p_Matrix.M23 },
        forward = new Vec3 { x = p_Matrix.M31, y = p_Matrix.M32, z = p_Matrix.M33 },
        trans = new Vec3 { x = p_Matrix.M41, y = p_Matrix.M42, z = p_Matrix.M43 }
    };

    /// <summary>
    /// The skeleton and the animation set, each the primary instance of its own partition, as the existing writer
    /// keyed them. The bank resource has the set partition's name.
    /// </summary>
    public AnimationData Animation(AssetDocument p_Asset, AnimationBuild p_Build)
    {
        var s_SkeletonAsset = s_Types.CreateEmpty<ISkeletonAsset>(p_New =>
        {
            p_New.Name = p_Build.Skeleton.Name;
            p_New.BoneNames = [..p_Build.Joints.Names];
            p_New.Hierarchy = [..p_Build.Skeleton.Parents];
            p_New.ModelPose = [..p_Build.Skeleton.ModelPose.Select(Transform)];
            p_New.LocalPose = [..p_Build.Skeleton.LocalPose.Select(Transform)];
        });
        var s_Selectors = p_Build.Selectors;
        var s_SetAsset = s_Types.CreateEmpty<IAntAnimationSetAsset>(p_New =>
        {
            p_New.Name = p_Asset.Name + "_Anim";
            p_New.ActorAssetIndex = s_Selectors.Actor;
            p_New.SceneOpMatrixAssetIndex = s_Selectors.SceneOpMatrix;
            p_New.ClipAssetIndices = [..s_Selectors.Clips];
            p_New.LoopingClipAssetIndices = [..s_Selectors.Looping];
        });

        var s_Skeleton = Partition(p_Asset.Id, "Skeleton", s_SkeletonAsset);
        s_SetAsset.SkeletonAsset = new SharedRef<ISkeletonAsset>(s_Skeleton.PartitionGuid, new DataContainerId.Guid(s_Skeleton.PrimaryInstanceGuid));
        var s_Set = Partition(p_Asset.Id, "Anim", s_SetAsset);

        var s_Summary = new AnimationSummary(ReferenceOf(s_Skeleton), ReferenceOf(s_Set), s_Set.Name, p_Build.Joints, s_Selectors);
        return new AnimationData(s_Summary, Encode(s_Skeleton), Encode(s_Set),
            new ResourceData(s_Set.Name, Content.Frostbite.ResourceType.AssetBank, p_Build.Bank, new byte[16]),
            new RuntimeAnimation(p_Build.Slots.Graph, p_Build.Slots.Clips, p_Build.Conditions));
    }

    public (PartitionData Partition, AssetReference Reference, ResourceData Bank) AnimationPackage(string p_Id, string p_Name, byte[] p_Bank)
    {
        // The engine finds the bank by the name of the package asset.
        var s_Partition = Partition(p_Id, "Package", s_Types.CreateEmpty<IAntPackageAsset>(p_New =>
        {
            p_New.Name = p_Name.ToLowerInvariant();
            p_New.PackagingType = AntPackagingType.AntPackagingType_AnimationSet;
        }));
        return (Encode(s_Partition), ReferenceOf(s_Partition),
            new ResourceData(s_Partition.Name, Content.Frostbite.ResourceType.AssetBank, p_Bank, new byte[16]));
    }

    /// <summary>A partition of one asset, which has the partition's name.</summary>
    static DatabasePartition Partition(string p_Id, string p_Key, IAsset p_Root, Guid? p_RootId = null)
    {
        var s_Partition = new DatabasePartition
        {
            Name = p_Root.Name.ToLowerInvariant(),
            PartitionGuid = AssetIds.For(p_Id, p_Key),
            PrimaryInstanceGuid = p_RootId is { } s_RootId ? AssetIds.Reference(s_RootId) : AssetIds.For(p_Id, p_Key + "/root")
        };
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)p_Root);
        return s_Partition;
    }

    static AssetReference ReferenceOf(DatabasePartition p_Partition) =>
        new(p_Partition.Name, new Guid(p_Partition.PartitionGuid.Id), new Guid(p_Partition.PrimaryInstanceGuid.Id));

    /// <summary>
    /// The bone collision partition (an asset wrapping the capsules, which reference the asset's skeleton) and the
    /// ragdoll asset partition, as the existing writer keyed them. The bone collision partition is read back before it
    /// is returned. The ragdoll builder checks its resource.
    /// </summary>
    public RigPhysicsData RigPhysics(AssetDocument p_Asset, RigPhysicsBuild p_Build)
    {
        var s_Partitions = new List<PartitionData>();
        BoneCollisionSummary? s_BoneCollision = null;
        if (p_Build.BoneCollision.Count > 0)
        {
            var s_Data = s_Types.CreateEmpty<ISkeletonCollisionData>();
            s_Data.BoneCollisionData.AddRange(p_Build.BoneCollision.Select(BoneCollision));
            var s_Partition = new DatabasePartition
            {
                Name = (p_Asset.Name + "_BoneCollision").ToLowerInvariant(),
                PartitionGuid = Id(p_Asset, "bonecollision"),
                PrimaryInstanceGuid = Id(p_Asset, "bonecollision/asset")
            };
            var s_DataId = Id(p_Asset, "bonecollision/data");
            s_Data.SkeletonAsset = new SharedRef<ISkeletonAsset>(Id(p_Asset, "Skeleton"), new DataContainerId.Guid(Id(p_Asset, "Skeleton/root")));
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_DataId), (DataContainerBase)s_Data);
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Types.CreateEmpty<IDataContainerAsset>(p_New =>
            {
                p_New.Name = s_Partition.Name;
                p_New.Data = new SharedRef<IDataContainer>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_DataId));
            }));
            s_Partitions.Add(Encode(s_Partition));
            s_BoneCollision = new BoneCollisionSummary(ReferenceOf(s_Partition), new Guid(Id(p_Asset, "Skeleton").Id),
                new Guid(Id(p_Asset, "Skeleton/root").Id), p_Build.BoneCollision.Select(BoneCapsuleSummary.Of).ToArray());
        }

        RagdollSummary? s_Ragdoll = null;
        ResourceData? s_Resource = null;
        if (p_Build.Ragdoll is { } s_RagdollBuild)
        {
            var s_Partition = new DatabasePartition
            {
                Name = s_RagdollBuild.ResourceName,
                PartitionGuid = Id(p_Asset, "ragdoll"),
                PrimaryInstanceGuid = Id(p_Asset, "ragdoll/asset")
            };
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Types.CreateEmpty<IRagdollAsset>(p_New => { p_New.Name = s_RagdollBuild.ResourceName; p_New.UseServerRagdoll = true; }));
            s_Partitions.Add(Encode(s_Partition));
            s_Resource = new ResourceData(s_RagdollBuild.ResourceName, s_RagdollBuild.Type, s_RagdollBuild.Data, s_RagdollBuild.Meta);
            s_Ragdoll = new RagdollSummary(ReferenceOf(s_Partition), s_Resource.Name);
        }

        if (s_BoneCollision != null &&
            JsonSerializer.Serialize(ReadBoneCollision(s_Partitions[0])) != JsonSerializer.Serialize(s_BoneCollision))
            throw new BuildException(BuildError.ReadbackFailed, $"Bone collision {s_BoneCollision.Asset.Name} reads back differently.");

        return new RigPhysicsData(new RigPhysicsSummary(s_BoneCollision, s_Ragdoll), s_Partitions, s_Resource);
    }

    static IBoneCollisionData BoneCollision(BoneCapsule p_Capsule) => s_Types.CreateEmpty<IBoneCollisionData>(p_New =>
    {
        p_New.BoneName = p_Capsule.Bone;
        p_New.BoneAxis = p_Capsule.Axis;
        p_New.CapsuleLength = p_Capsule.Length;
        p_New.CapsuleRadius = p_Capsule.Radius;
        p_New.CapsuleOffset = new Vec3 { x = p_Capsule.Offset.X, y = p_Capsule.Offset.Y, z = p_Capsule.Offset.Z };
        p_New.ValidInHiLod = true;
        p_New.ValidInLowLod = true;
        p_New.DebugDrawColor = new Vec4 { x = 1, y = 0.6f, z = 0.2f, w = 1 };
    });

    static BoneCollisionSummary? ReadBoneCollision(PartitionData p_Data)
    {
        using var s_Reader = new EbxReader(s_Types);
        var s_Partition = s_Reader.ParsePartition(p_Data.Name, new MemoryPartition(p_Data.Data));
        if (s_Partition.PrimaryInstance is not IDataContainerAsset s_Asset ||
            s_Partition.InstanceMap.GetValueOrDefault(new DataContainerId.Guid(Key((CtrRefBase)s_Asset.Data))) is not ISkeletonCollisionData s_Collision)
            return null;

        return new BoneCollisionSummary(ReferenceOf(s_Partition), Guid.Parse(s_Collision.SkeletonAsset.PartitionGuid.ToString()!),
            Guid.Parse(s_Collision.SkeletonAsset.InstanceId.ToString()!),
            s_Collision.BoneCollisionData.Select(p_B => new BoneCapsuleSummary(p_B.BoneName, p_B.BoneAxis,
                [p_B.CapsuleOffset.x, p_B.CapsuleOffset.y, p_B.CapsuleOffset.z], p_B.CapsuleLength, p_B.CapsuleRadius)).ToArray());
    }

    public IReadOnlyList<PartitionData> Materials(AssetDocument p_Asset, IReadOnlyList<MaterialBinding> p_Materials, KeptParts? p_Kept = null)
    {
        var s_Result = new List<PartitionData>();
        foreach (var s_Binding in p_Materials.Where(p_B => p_B.Private))
        {
            var s_Surface = new DatabasePartition
            {
                Name = s_Binding.Surface.Selected,
                PartitionGuid = s_Binding.Surface.Partition,
                PrimaryInstanceGuid = s_Binding.Surface.Instance
            };
            s_Surface.InstanceMap.Add(new DataContainerId.Guid(s_Surface.PrimaryInstanceGuid),
                (DataContainerBase)s_Types.CreateEmpty<IShaderGraph>(p_New => { p_New.Name = s_Binding.Surface.Selected; p_New.MaxSubMaterialCount = 1; p_New.GammaCorrectionEnable = true; }));
            s_Result.Add(Encode(s_Surface));
        }

        var s_Entry = s_Types.CreateEmpty<IMeshVariationDatabaseEntry>(p_New => p_New.Mesh = new SharedRef<IMeshAsset>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "rigid"))));
        foreach (var s_Material in p_Materials)
        {
            var s_Row = s_Types.CreateEmpty<IMeshVariationDatabaseMaterial>(p_New =>
            {
                p_New.Material = new SharedRef<IMeshMaterial>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "material/" + s_Material.Slot)));
            });
            if (s_Material.Texture != null)
                s_Row.TextureParameters.Add(TextureParameter(s_Material));
            s_Entry.Materials.Add(s_Row);
        }

        s_Entry.Materials.AddRange((p_Kept as VehicleKeptParts)?.Materials.Select(p_M => p_M.Row) ?? []);
        s_Result.Add(Encode(Variations(p_Asset, "variations", AssetIds.Bundle(p_Asset) + "/meshvariationdb_win32", s_Entry)));
        return s_Result;
    }

    /// <summary>A partition with what a level gives to the materials of one mesh.</summary>
    static DatabasePartition Variations(AssetDocument p_Asset, string p_Key, string p_Name, IMeshVariationDatabaseEntry p_Entry)
    {
        var s_Database = s_Types.CreateEmpty<IMeshVariationDatabase>(p_New => p_New.Name = p_Name);
        var s_Partition = Partition(p_Asset.Id, p_Key, s_Database);
        var s_EntryId = Id(p_Asset, p_Key + "/entry");
        ((IList<ICtrRef<IMeshVariationDatabaseEntry>>)s_Database.Entries.Value!).Add(new SharedRef<IMeshVariationDatabaseEntry>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_EntryId)));
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_EntryId), (DataContainerBase)p_Entry);
        return s_Partition;
    }

    public IReadOnlyList<PartitionData> Model(AssetDocument p_Asset, MeshSummary p_Mesh, PhysicsSummary? p_Physics, AnimationSummary? p_Animation,
        IReadOnlyList<MaterialBinding> p_Materials, OwnLodGroup p_LodGroup, IReadOnlyDictionary<string, ReportDependency> p_Effects)
    {
        var s_Kind = p_Animation != null ? MeshKind.Skinned : p_Physics?.PartCount > 1 ? MeshKind.Composite : MeshKind.Rigid;
        if (p_Mesh.Kind != s_Kind.ToString())
            throw new BuildException(BuildError.Unsupported, $"A {p_Mesh.Kind} mesh is not written into a model that needs a {s_Kind} mesh.");

        // Only the collision role is defined for an ordinary model. Other roots need their rigid body types chosen.
        if (p_Physics is { RootCount: not 1 })
            throw new BuildException(BuildError.Unsupported, $"The physics resource has {p_Physics.RootCount} roots. An ordinary model takes one.",
                Field: "colliders");

        return [Encode(IBlueprint(p_Asset, p_Physics, p_Animation, p_Effects)), Encode(MeshPartition(p_Asset, p_Mesh, p_Materials, p_LodGroup))];
    }

    public (PartitionData Partition, AssetReference Reference) Mesh(AssetDocument p_Asset, MeshSummary p_Mesh, IReadOnlyList<MaterialBinding> p_Materials,
        OwnLodGroup p_LodGroup, KeptParts? p_Kept = null)
    {
        var s_Partition = MeshPartition(p_Asset, p_Mesh, p_Materials, p_LodGroup, p_Kept);
        return (Encode(s_Partition), ReferenceOf(s_Partition));
    }

    public (PartitionData Partition, AssetReference Reference) Physics(AssetDocument p_Asset, string p_Resource)
    {
        var s_Partition = Partition(p_Asset.Id, "havok", s_Types.CreateEmpty<IHavokAsset>(p_New => { p_New.Name = p_Resource; p_New.Scale = 1; }));
        return (Encode(s_Partition), ReferenceOf(s_Partition));
    }

    public (PartitionData Partition, AssetReference Reference) InsideView(AssetDocument p_Asset)
    {
        var s_Partition = new DatabasePartition
        {
            Name = p_Asset.Name.ToLowerInvariant(),
            PartitionGuid = Id(p_Asset, "model"),
            PrimaryInstanceGuid = Id(p_Asset, "blueprint")
        };
        var s_Entity = Id(p_Asset, "entity");
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Types.CreateEmpty<IObjectBlueprint>(p_New => { p_New.Name = p_Asset.Name; p_New.Object = new SharedRef<IGameObjectData>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_Entity)); }));
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Entity), (DataContainerBase)s_Types.CreateEmpty<IMeshProxyEntityData>(p_New => { p_New.Mesh = new SharedRef<IMeshAsset>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "rigid"))); p_New.Transform = Identity(); }));
        return (Encode(s_Partition), ReferenceOf(s_Partition));
    }

    static DatabasePartition MeshPartition(AssetDocument p_Asset, MeshSummary p_Mesh, IReadOnlyList<MaterialBinding> p_Materials,
        OwnLodGroup p_LodGroup, KeptParts? p_Kept = null)
    {
        var s_Partition = new DatabasePartition
        {
            Name = p_Mesh.Name.ToLowerInvariant(),
            PartitionGuid = Id(p_Asset, "mesh"),
            PrimaryInstanceGuid = Id(p_Asset, "rigid")
        };
        IMeshAsset s_Mesh = p_Mesh.Kind switch
        {
            nameof(MeshKind.Skinned) => s_Types.CreateEmpty<ISkinnedMeshAsset>(),
            nameof(MeshKind.Composite) => s_Types.CreateEmpty<ICompositeMeshAsset>(),
            _ => s_Types.CreateEmpty<IRigidMeshAsset>()
        };
        s_Mesh.Name = p_Mesh.Name;
        s_Mesh.NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Mesh.Name);
        s_Mesh.LodGroup = AddLodGroup(s_Partition, Id(p_Asset, "lodGroup"), ((LodGroupValues)p_LodGroup).Group);
        s_Mesh.LodScale = 1;
        s_Mesh.CullScale = 1;
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Mesh);

        foreach (var s_Binding in p_Materials)
        {
            var s_Id = Id(p_Asset, "material/" + s_Binding.Slot);
            var s_Color = new Vector3(s_Binding.Color) * p_Asset.Brightness;
            var s_Material = s_Types.CreateEmpty<IMeshMaterial>();
            s_Material.Shader.Shader = new SharedRef<ISurfaceShaderBaseAsset>(AssetIds.Reference(s_Binding.Surface.Partition), new DataContainerId.Guid(AssetIds.Reference(s_Binding.Surface.Instance)));
            s_Material.Shader.VectorParameters.Add(s_Types.CreateEmpty<IVectorShaderParameter>(p_New =>
            {
                p_New.ParameterName = Codec.ColorParameter;
                p_New.ParameterType = ShaderParameterType.ShaderParameterType_Color;
                p_New.Value = new Vec4 { x = s_Color.X, y = s_Color.Y, z = s_Color.Z, w = s_Binding.Color[3] };
            }));
            if (s_Binding.Texture != null)
                s_Material.Shader.TextureParameters.Add(TextureParameter(s_Binding));
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Id), (DataContainerBase)s_Material);
            s_Mesh.Materials.Add(new SharedRef<IMeshMaterial>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_Id)));
        }

        s_Mesh.Materials.AddRange((p_Kept as VehicleKeptParts)?.Materials.Select(p_M => p_M.Material) ?? []);
        return s_Partition;
    }

    static LinearTransform Identity() => new()
    {
        right = new Vec3 { x = 1 },
        up = new Vec3 { y = 1 },
        forward = new Vec3 { z = 1 }
    };

    /// <summary>
    /// A static model with an intact part for each physics part, and fixed collision when the asset has a physics
    /// resource. An animated model gets a pose for each native joint and is placed by a prefab together with the client
    /// animation entity that drives it, as the existing writer did. A connected breakable model is a breakable model
    /// entity with a part component for each physics child and a controller, as the existing writer wrote it. A loose
    /// model is a banger, which the server moves and damages for all players.
    /// </summary>
    static DatabasePartition IBlueprint(AssetDocument p_Asset, PhysicsSummary? p_Physics, AnimationSummary? p_Animation,
        IReadOnlyDictionary<string, ReportDependency> p_Effects)
    {
        var s_Object = s_Types.CreateEmpty<IObjectBlueprint>(p_New => p_New.Name = p_Asset.Name);
        var s_Partition = new DatabasePartition
        {
            Name = p_Asset.Name.ToLowerInvariant(),
            PartitionGuid = Id(p_Asset, "model"),
            PrimaryInstanceGuid = Id(p_Asset, "blueprint")
        };
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Object);

        SharedRef<T> Add<T>(string p_Key, IDataContainer p_Instance) where T : class
        {
            var s_Id = Id(p_Asset, p_Key);
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Id), (DataContainerBase)p_Instance);
            return new SharedRef<T>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_Id));
        }

        IGamePhysicsEntityData s_Entity;
        var s_Breakable = p_Physics?.Breakable;
        if (s_Breakable != null)
        {
            s_Object.NeedNetworkId = true;
            var s_Count = s_Breakable.Parts.Length;
            s_Entity = s_Types.CreateEmpty<IBreakableModelEntityData>(p_New =>
            {
                p_New.Mesh = new SharedRef<IMeshAsset>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "rigid")));
                p_New.Transform = Identity();
                ((IGameEntityData)p_New).Enabled = true;
                p_New.IsEventConnectionTarget = 2;
                p_New.IsPropertyConnectionTarget = 2;
                p_New.RuntimeComponentCount = checked((sbyte)(s_Count + 1));
                p_New.DecalVolumeScaleFactor = 2;
            });
            for (var i = 0; i < s_Count; i++)
            {
                var s_Fixed = s_Breakable.Children[i].Fixed;
                ((IGameEntityData)s_Entity).Components.Add(Add<IGameObjectData>("part/" + s_Breakable.Parts[i], s_Types.CreateEmpty<IBreakablePartComponentData>(p_New =>
                {
                    p_New.Transform = Identity();
                    p_New.IndexInBlueprint = (ushort)(i + 1);
                    p_New.IsEventConnectionTarget = 3;
                    p_New.IsPropertyConnectionTarget = 3;
                    p_New.PartIndex = (uint)i;
                    p_New.ConnectivityType = DestructionConnectivityType.DestructionConnectivityType_Full;
                    p_New.Fixed = s_Fixed;
                    p_New.HealthPercentage = 100;
                    p_New.Collapsable = !s_Fixed;
                })));
            }

            // The controller numbers the model's network ids: two of its own and two for each part.
            ((IGameEntityData)s_Entity).Components.Add(Add<IGameObjectData>("controller", s_Types.CreateEmpty<IBreakableControllerComponentData>(p_New =>
            {
                p_New.Transform = Identity();
                p_New.IndexInBlueprint = (ushort)(s_Count + 1);
                p_New.IsEventConnectionTarget = 3;
                p_New.IsPropertyConnectionTarget = 3;
                p_New.BreakablePartCount = (uint)s_Count;
                p_New.NetworkIdCount = (uint)(2 + 2 * s_Count);
            })));
        }
        else if (p_Asset.Loose != null)
        {
            s_Object.NeedNetworkId = true;
            // Without an interface of its own, the game sends a placed object that an event reaches to nobody.
            s_Object.Descriptor.SetValue(new CtrRefBase(s_Partition.PartitionGuid, new DataContainerId.Guid(Id(p_Asset, "interface"))));
            Add<IInterfaceDescriptorData>("interface", s_Types.CreateEmpty<IInterfaceDescriptorData>());
            var s_Shown = p_Asset.Breaks.Select(p_B => p_B?.Broken).OfType<string>().ToHashSet();
            var s_Parts = Enumerable.Range(0, p_Asset.Parts.Length).Where(i => !s_Shown.Contains(p_Asset.Parts[i].Id)).ToList();
            s_Entity = s_Types.CreateEmpty<IBangerEntityData>(p_New =>
            {
                p_New.Mesh = new SharedRef<IMeshAsset>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "rigid")));
                p_New.Transform = Identity();
                ((IGameEntityData)p_New).Enabled = true;
                p_New.IsEventConnectionTarget = 2;
                p_New.IsPropertyConnectionTarget = 2;
                // The game reads this as an unsigned byte.
                p_New.RuntimeComponentCount = unchecked((sbyte)s_Parts.Count);
                p_New.UseVariableNetworkFrequency = true;
                // The object goes once this many parts are in their last state, even when that still shows something.
                p_New.DestructiblePartCount = s_Parts.All(i => p_Asset.Breaks[i] is { Broken: null }) ? (uint)s_Parts.Count : 0;
            });

            foreach (var (s_Index, i) in s_Parts.Index())
            {
                var s_Part = s_Types.CreateEmpty<IPartComponentData>(p_New =>
                {
                    p_New.Transform = Identity();
                    p_New.IndexInBlueprint = (ushort)(s_Index + 1);
                    p_New.IsEventConnectionTarget = 3;
                    p_New.IsPropertyConnectionTarget = 3;
                    p_New.IsNetworkable = true;
                });
                ((IGameEntityData)s_Entity).Components.Add(Add<IGameObjectData>($"component/{i}", s_Part));

                var s_Break = p_Asset.Breaks[i];
                s_Part.HealthStates.Add(Add<IHealthStateData>($"health/{i}", HealthState(s_Break?.Health ?? 100, (uint)i)));
                if (s_Break == null)
                    continue;

                var s_Broken = s_Break.Broken is { } s_Id ? (uint)p_Physics!.PartMap[s_Id] : uint.MaxValue;
                var s_State = HealthState(0, s_Broken);
                s_Part.HealthStates.Add(Add<IHealthStateData>($"broken/{i}", s_State));
                if (s_Break.Effect == null || !p_Effects.TryGetValue(s_Break.Effect, out var s_Effect))
                    continue;

                var b = p_Physics!.Readback!.PartBounds[i];
                s_State.Objects.Add(Add<IGameObjectData>($"effect/{i}", s_Types.CreateEmpty<IReferenceObjectData>(p_New =>
                {
                    p_New.BlueprintTransform = Identity();
                    p_New.BlueprintTransform.trans = new Vec3 { x = (b[0] + b[3]) / 2, y = (b[1] + b[4]) / 2, z = (b[2] + b[5]) / 2 };
                    p_New.Blueprint = new SharedRef<IBlueprint>(AssetIds.Reference(s_Effect.Partition), new DataContainerId.Guid(AssetIds.Reference(s_Effect.Instance)));
                    p_New.StreamRealm = StreamRealm.StreamRealm_None;
                    p_New.CastSunShadowEnable = true;
                    p_New.IndexInBlueprint = ushort.MaxValue;
                    p_New.IsEventConnectionTarget = 3;
                    p_New.IsPropertyConnectionTarget = 3;
                })));
            }
        }
        else
        {
            var s_Count = p_Physics?.PartCount ?? 1;
            var s_Static = s_Types.CreateEmpty<IStaticModelEntityData>(p_New =>
            {
                p_New.Mesh = new SharedRef<IMeshAsset>(Id(p_Asset, "mesh"), new DataContainerId.Guid(Id(p_Asset, "rigid")));
                p_New.Transform = Identity();
                ((IGameEntityData)p_New).Enabled = true;
                p_New.Visible = true;
                p_New.IsEventConnectionTarget = 2;
                p_New.IsPropertyConnectionTarget = 2;
                p_New.RuntimeComponentCount = checked((sbyte)s_Count);
            });
            for (var i = 0; i < s_Count; i++)
            {
                s_Static.PhysicsPartInfos.Add(s_Types.CreateEmpty<IPhysicsPartInfo>(p_New => p_New.PartComponentIndex = (uint)i));
                s_Static.NetworkInfo.PartNetworkIdRanges.Add(s_Types.CreateEmpty<IIndexRange>(p_New => { p_New.First = uint.MaxValue; p_New.Last = uint.MaxValue; }));
                var s_Part = s_Types.CreateEmpty<IPartComponentData>(p_New =>
                {
                    p_New.Transform = Identity();
                    p_New.IndexInBlueprint = (ushort)(i + 1);
                    p_New.IsEventConnectionTarget = 3;
                    p_New.IsPropertyConnectionTarget = 3;
                    p_New.IsNetworkable = true;
                });
                ((IGameEntityData)s_Static).Components.Add(Add<IGameObjectData>($"component/{i}", s_Part));
                s_Part.HealthStates.Add(Add<IHealthStateData>($"health/{i}", HealthState(100, (uint)i)));
            }

            s_Entity = s_Static;
        }

        s_Object.Object = Add<IGameObjectData>("entity", s_Entity);
        if (p_Animation != null)
            Animate(p_Asset, s_Partition, (IStaticModelEntityData)s_Entity, p_Animation);

        if (p_Physics == null)
            return s_Partition;

        // The settings of a fixed body, as the existing writer and docs/formats/collisions.md give them. Those of a loose one
        // are the same but for its mass and motion, as in BF3's own. The game derives its inertia from the shapes.
        var s_Physics = s_Types.CreateEmpty<IPhysicsEntityData>(p_New =>
        {
            p_New.IndexInBlueprint = ushort.MaxValue;
            p_New.EncapsulatePartsInLists = s_Breakable != null;
            p_New.IsEventConnectionTarget = 3;
            p_New.IsPropertyConnectionTarget = 3;
            p_New.InertiaModifier = new Vec3 { x = 1, y = 1, z = 1 };
            p_New.Mass = -1;
            p_New.Restitution = -1;
            p_New.Friction = -1;
            p_New.AngularVelocityDamping = -1;
            p_New.LinearVelocityDamping = -1;
        });
        s_Physics.ScaledAssets.Add(Add<IHavokAsset>("havok", s_Types.CreateEmpty<IHavokAsset>(p_New => { p_New.Name = p_Physics.Name; p_New.Scale = 1; })));
        s_Physics.RigidBodies.Add(Add<IRigidBodyData>("body", s_Types.CreateEmpty<IRigidBodyData>(p_New =>
        {
            p_New.RigidBodyType = RigidBodyType.RBTypeCollision;
            p_New.MotionType = p_Asset.Loose == null ? RigidBodyMotionType.RigidBodyMotionType_Fixed : RigidBodyMotionType.RigidBodyMotionType_Dynamic;
            p_New.Mass = p_Asset.Loose?.Mass ?? 0;
            p_New.Friction = 0.5f;
            p_New.Restitution = 0.4f;
            p_New.InertiaModifier = new Vec3 { x = 1, y = 1, z = 1 };
            p_New.AngularVelocityDamping = -1;
            p_New.LinearVelocityDamping = -1;
        })));
        s_Entity.PhysicsData = Add<IPhysicsEntityData>("physics", s_Physics);
        return s_Partition;
    }

    /// <summary>A state that a part is in down to this health. It shows a part of the mesh, or none for the largest number.</summary>
    static IHealthStateData HealthState(float p_Health, uint p_Part) => s_Types.CreateEmpty<IHealthStateData>(p_New =>
    {
        p_New.Health = p_Health;
        p_New.PartIndex = p_Part;
        p_New.PhysicsEnabled = true;
        p_New.CanSupportOtherParts = true;
    });

    /// <summary>
    /// Replaces the blueprint with a prefab of the model and an animation entity that plays the animation set on the
    /// model's skeleton through the SkinnedModel link. Both are kept on the bus the mod initializes and destroys.
    /// </summary>
    static void Animate(AssetDocument p_Asset, DatabasePartition p_Partition, IStaticModelEntityData p_Model, AnimationSummary p_Animation)
    {
        var s_Joints = p_Animation.Joints;
        p_Model.BoneCount = (uint)s_Joints.Names.Count;
        for (var i = 0; i < s_Joints.Names.Count; i++)
            p_Model.BasePoseTransforms.Add(Identity());

        var s_Object = (IObjectBlueprint)p_Partition.InstanceMap[new DataContainerId.Guid(p_Partition.PrimaryInstanceGuid)];
        var s_Prefab = s_Types.CreateEmpty<ISpatialPrefabBlueprint>(p_New => p_New.Name = s_Object.Name);
        p_Partition.InstanceMap[new DataContainerId.Guid(p_Partition.PrimaryInstanceGuid)] = (DataContainerBase)s_Prefab;

        var s_AnimationId = Id(p_Asset, "Prefab/animation");
        p_Partition.InstanceMap.Add(new DataContainerId.Guid(s_AnimationId), (DataContainerBase)s_Types.CreateEmpty<IModelAnimationEntityData>(p_New =>
        {
            p_New.IndexInBlueprint = 1;
            p_New.IsPropertyConnectionTarget = 3;
            p_New.AnimationSet = new SharedRef<IAntAnimationSetAsset>(AssetIds.Reference(p_Animation.Set.Partition), new DataContainerId.Guid(AssetIds.Reference(p_Animation.Set.Instance)));
            p_New.Realm = Realm.Realm_Client;
            p_New.AnimationEntitySpace = Identity();
            p_New.TrajectoryBoneName = s_Joints.Names[s_Joints.Trajectory];
            p_New.RootMeshBoneName = s_Joints.Names[s_Joints.Native[0]];
            p_New.ExternalTime = -1;
            p_New.AutoStart = true;
            p_New.Looping = true;
            p_New.ResetAfterStop = true;
            p_New.DisableCulling = true;
        }));

        s_Prefab.Objects.Add(s_Object.Object);
        s_Prefab.Objects.Add(new SharedRef<IGameObjectData>(p_Partition.PartitionGuid, new DataContainerId.Guid(s_AnimationId)));
        s_Prefab.LinkConnections.Add(s_Types.CreateEmpty<ILinkConnection>(p_New =>
        {
            p_New.Source = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, new DataContainerId.Guid(s_AnimationId));
            p_New.Target = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, new DataContainerId.Guid(Id(p_Asset, "entity")));
            p_New.SourceFieldId = s_SkinnedModelField;
        }));
    }

    /// <summary>The level of detail group of a written mesh is beside it, and every material surface is the resolved object.</summary>
    static void CheckMeshReferences(IMeshAsset p_Mesh, DatabasePartition p_Partition, IReadOnlyList<ReportDependency> p_Dependencies)
    {
        bool Matches(CtrRefBase p_Ref, string p_Role) => p_Dependencies.Any(p_D => p_D.Role == p_Role &&
            p_Ref.PartitionGuid.ToString() == p_D.Partition.ToString("D") && p_Ref.InstanceId.ToString() == p_D.Instance.ToString("D"));

        bool IsKept(CtrRefBase p_Ref) => p_Dependencies.Any(p_D => p_D.Role == "kept" && p_Ref.PartitionGuid.ToString() == p_D.Partition.ToString("D"));

        if (p_Mesh.LodGroup.PartitionGuid != p_Partition.PartitionGuid || p_Partition.FindInstance(p_Mesh.LodGroup.InstanceId) is not IMeshLodGroup)
            throw new BuildException(BuildError.ReadbackFailed, $"Mesh {p_Mesh.Name} has no level of detail group in its partition.");

        foreach (var s_Ref in p_Mesh.Materials.Where(p_M => !IsKept((CtrRefBase)p_M)))
        {
            var s_Material = (IMeshMaterial)p_Partition.InstanceMap[new DataContainerId.Guid(new GUID(s_Ref.InstanceId.ToString()!))];
            if (!IsKept((CtrRefBase)s_Material.Shader.Shader) && !p_Dependencies.Any(p_D => p_D.Role.StartsWith("surface/") && Matches((CtrRefBase)s_Material.Shader.Shader, p_D.Role)))
                throw new BuildException(BuildError.ReadbackFailed, $"A material of mesh {p_Mesh.Name} references another surface than the resolved ones.");
        }
    }

    static GUID Key(CtrRefBase p_Ref) => new(p_Ref.InstanceId.ToString()!);

    static bool Is(CtrRefBase p_Ref, AssetReference p_Target) =>
        p_Ref.PartitionGuid.ToString() == p_Target.Partition.ToString("D") && p_Ref.InstanceId.ToString() == p_Target.Instance.ToString("D");

    /// <summary>
    /// The written blueprint holds the model, its physics and, for an animated asset, the animation entity, and they
    /// reference the asset's own outputs. A connected breakable model has a part component for each physics child and a
    /// controller for all of them.
    /// </summary>
    static void CheckBlueprint(IBlueprint p_Blueprint, DatabasePartition p_Partition, PhysicsSummary? p_Physics, AnimationSummary? p_Animation)
    {
        T Get<T>(CtrRefBase p_Ref) where T : class => (T)(object)p_Partition.InstanceMap[new DataContainerId.Guid(Key(p_Ref))];

        IGamePhysicsEntityData s_Model;
        if (p_Animation == null)
        {
            if (p_Blueprint is not IObjectBlueprint s_Object)
                throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} is a {p_Blueprint.GetType().Name}, not an object blueprint.");

            s_Model = Get<IGamePhysicsEntityData>((CtrRefBase)s_Object.Object);
            if (p_Physics?.Breakable is { } s_Breakable)
                CheckBreakable(p_Blueprint, s_Object, s_Model, Get<IGameObjectData>, s_Breakable);
            else if (p_Physics?.Mass != null)
            {
                if (!s_Object.NeedNetworkId || s_Model is not IBangerEntityData || unchecked((byte)s_Model.RuntimeComponentCount) != ((IGameEntityData)s_Model).Components.Count)
                    throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} is not a networked banger with a component for each part.");
            }
            else if (s_Model is not IStaticModelEntityData { BoneCount: 0 })
                throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} is not a static model without bones.");
        }
        else
        {
            if (p_Blueprint is not ISpatialPrefabBlueprint { Objects.Count: 2, LinkConnections.Count: 1 } s_Prefab)
                throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} is not a prefab of the model and its animation entity.");

            var s_Static = Get<IStaticModelEntityData>((CtrRefBase)s_Prefab.Objects[0]);
            s_Model = s_Static;
            var s_Animation = Get<IModelAnimationEntityData>((CtrRefBase)s_Prefab.Objects[1]);
            var s_Link = s_Prefab.LinkConnections[0];
            var s_Joints = p_Animation.Joints;
            if (!Is((CtrRefBase)s_Animation.AnimationSet, p_Animation.Set) || s_Animation.TrajectoryBoneName != s_Joints.Names[s_Joints.Trajectory] ||
                s_Animation.RootMeshBoneName != s_Joints.Names[s_Joints.Native[0]])
                throw new BuildException(BuildError.ReadbackFailed, $"The animation entity of {p_Blueprint.Name} does not play set {p_Animation.Set.Name} on its joints.");

            if (Key((CtrRefBase)s_Link.Source) != Key((CtrRefBase)s_Prefab.Objects[1]) || Key((CtrRefBase)s_Link.Target) != Key((CtrRefBase)s_Prefab.Objects[0]) ||
                s_Link.SourceFieldId != s_SkinnedModelField)
                throw new BuildException(BuildError.ReadbackFailed, $"The animation entity of {p_Blueprint.Name} is not linked to the model as its SkinnedModel.");

            if (s_Static.BoneCount != s_Joints.Names.Count || s_Static.BasePoseTransforms.Count != s_Joints.Names.Count)
                throw new BuildException(BuildError.ReadbackFailed, $"The model of {p_Blueprint.Name} has {s_Static.BoneCount} bones, the skeleton {s_Joints.Names.Count}.");
        }

        if (s_Model is IStaticModelEntityData { PhysicsPartInfos.Count: var s_Infos } && ((IGameEntityData)s_Model).Components.Count is var s_Components &&
            (s_Infos != (p_Physics?.PartCount ?? 1) || s_Components != s_Infos))
            throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} has {s_Infos} physics parts and {s_Components} components.");

        if (p_Physics == null)
        {
            if (p_Partition.InstanceMap.ContainsKey(new DataContainerId.Guid(Key((CtrRefBase)s_Model.PhysicsData))))
                throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} has physics, but the asset has none.");
            return;
        }

        var s_Physics = Get<IPhysicsEntityData>((CtrRefBase)s_Model.PhysicsData);
        if (s_Physics.ScaledAssets.Count != 1 || Get<IHavokAsset>((CtrRefBase)s_Physics.ScaledAssets[0]).Name != p_Physics.Name ||
            s_Physics.RigidBodies.Count != p_Physics.RootCount || s_Physics.EncapsulatePartsInLists != (p_Physics.Breakable != null) ||
            s_Physics.RigidBodies.Select(p_R => Get<IRigidBodyData>((CtrRefBase)p_R)).First() is var s_Body &&
            (s_Body.RigidBodyType != RigidBodyType.RBTypeCollision || s_Body.Mass != (p_Physics.Mass ?? 0)))
            throw new BuildException(BuildError.ReadbackFailed, $"The physics of blueprint {p_Blueprint.Name} does not match resource {p_Physics.Name}.");
    }

    /// <summary>
    /// The breakable model entity has one part component per physics child, in child order, with the child's support
    /// flag, then a controller that counts the parts and their network ids. The blueprint asks for a network id.
    /// </summary>
    static void CheckBreakable(IBlueprint p_Blueprint, IObjectBlueprint p_Object, IGamePhysicsEntityData p_Model, Func<CtrRefBase, IGameObjectData> p_Get,
        BreakableSummary p_Breakable)
    {
        var s_Count = p_Breakable.Parts.Length;
        if (!p_Object.NeedNetworkId || p_Model is not IBreakableModelEntityData s_Entity || s_Entity.RuntimeComponentCount != s_Count + 1 ||
            ((IGameEntityData)s_Entity).Components.Count != s_Count + 1)
            throw new BuildException(BuildError.ReadbackFailed, $"Blueprint {p_Blueprint.Name} is not a networked breakable model with {s_Count} parts and a controller.");

        for (var i = 0; i < s_Count; i++)
        {
            var s_Fixed = p_Breakable.Children[i].Fixed;
            if (p_Get((CtrRefBase)((IGameEntityData)s_Entity).Components[i]) is not IBreakablePartComponentData s_Part || s_Part.PartIndex != i || s_Part.IndexInBlueprint != i + 1 ||
                s_Part.Fixed != s_Fixed || s_Part.Collapsable == s_Fixed)
                throw new BuildException(BuildError.ReadbackFailed, $"Component {i} of blueprint {p_Blueprint.Name} is not the part component of part {p_Breakable.Parts[i]}.");
        }

        if (p_Get((CtrRefBase)((IGameEntityData)s_Entity).Components[s_Count]) is not IBreakableControllerComponentData s_Controller || s_Controller.BreakablePartCount != s_Count ||
            s_Controller.NetworkIdCount != 2 + 2 * s_Count || s_Controller.IndexInBlueprint != s_Count + 1)
            throw new BuildException(BuildError.ReadbackFailed, $"The last component of blueprint {p_Blueprint.Name} is not the controller of its {s_Count} parts.");
    }

    /// <summary>
    /// The chunk meta table holds the name hash of every chunk and of every texture, in any order: the engine looks chunks
    /// up by this hash, not by their position.
    /// </summary>
    static void CheckChunkNameHashes(IReadOnlyList<int> p_Written, IReadOnlyList<int?> p_Expected, IReadOnlyList<TextureSummary> p_Textures)
    {
        if (!p_Written.Order().SequenceEqual(p_Expected.Select(p_H => p_H ?? 0).Order()))
            throw new BuildException(BuildError.ReadbackFailed,
                $"The bundle's chunk name hashes [{string.Join(", ", p_Written)}] are not the expected [{string.Join(", ", p_Expected)}].");

        foreach (var s_Texture in p_Textures)
        {
            if (!p_Written.Contains(unchecked((int)RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Texture.Name))))
                throw new BuildException(BuildError.ReadbackFailed, $"The bundle has no chunk name hash for texture {s_Texture.Name}.");
        }
    }

    internal static TableOfContents<SuperbundleLayout> ReadToc(string p_Path)
    {
        using var s_Reader = new RimeReader(File.OpenRead(p_Path + ".toc"));
        return new TableOfContents<SuperbundleLayout>(s_Reader);
    }

    static CasBundle ReadBundle(string p_Path, BundleInfo p_Info)
    {
        using var s_Reader = new RimeReader(File.OpenRead(p_Path + ".sb"));
        s_Reader.Seek(p_Info.Offset, SeekOrigin.Begin);
        return DbObjectConverter.FromDbObjectReader<CasBundle>(s_Reader, p_Info.Size);
    }

    static byte[] Read(IEngineMounter p_Mounter, CasBundle p_Bundle, CasBundle.IEntry p_Entry) =>
        ((EngineMounter)p_Mounter).GetReadable(p_Bundle, p_Entry).ReadAll();

    public void CopyBundles(IEngineMounter p_Mounter, string p_Path, BundleBuilder p_Target, SuperbundleBuilder p_Superbundle)
    {
        var s_Toc = ReadToc(p_Path);
        var s_Name = s_Toc.Layout.Name;

        // Two bundles can hold the same content, such as one recording that two sounds play.
        void Add(IReadableObject? p_Existing, byte[] p_Data, string p_What, System.Action p_Add)
        {
            if (p_Existing == null)
                p_Add();
            else if (!p_Existing.ReadAll().AsSpan().SequenceEqual(p_Data))
                throw new BuildException(BuildError.IncompatibleReports, $"The {p_What} of {s_Name} is already in the bundle with other content.");
        }

        foreach (var s_Info in s_Toc.Layout.Bundles)
        {
            var s_IsMain = s_Info.Id.Equals(s_Name, StringComparison.OrdinalIgnoreCase);
            var s_Target = s_IsMain ? p_Target : BundleBuilder.Create(s_Info.Id);
            var s_Bundle = ReadBundle(p_Path, s_Info);

            foreach (var s_Partition in s_Bundle.EbxEntries)
            {
                var s_Data = Read(p_Mounter, s_Bundle, s_Partition);
                Add(s_Target.GetPartitions().GetValueOrDefault(s_Partition.Name), s_Data, $"partition {s_Partition.Name}",
                    () => s_Target.WithPartition(s_Partition.Name, new MemoryObject(s_Data)));
            }

            foreach (var s_Resource in s_Bundle.ResourceEntries)
            {
                var s_Data = Read(p_Mounter, s_Bundle, s_Resource);
                Add(s_Target.GetResources().GetValueOrDefault(s_Resource.Name), s_Data, $"resource {s_Resource.Name}",
                    () => s_Target.WithResource(s_Resource.Name, new MemoryResource(s_Resource.Name, s_Data,
                        (Content.Frostbite.ResourceType)s_Resource.ResourceType, s_Resource.Meta)));
            }

            foreach (var (s_Chunk, s_Meta) in (s_Bundle.ChunkEntries ?? []).Zip(s_Bundle.ChunkMeta ?? []))
            {
                var s_Data = Read(p_Mounter, s_Bundle, s_Chunk);
                Add(s_Target.GetChunks().GetValueOrDefault(s_Chunk.Id), s_Data, $"chunk {s_Chunk.Id}",
                    () => s_Target.WithChunk(s_Chunk.Id, new MemoryChunk(s_Data, null, s_Meta.AssetNameHash)));
            }

            if (!s_IsMain)
                p_Superbundle.WithBundle(s_Target.Build());
        }

        using var s_Reader = new RimeReader(File.OpenRead(p_Path + ".sb"));
        foreach (var s_Chunk in s_Toc.Layout.Chunks)
        {
            s_Reader.Seek(s_Chunk.Offset!.Value, SeekOrigin.Begin);
            var s_Data = s_Reader.ReadBytes((int)s_Chunk.Size!.Value);
            Add(p_Superbundle.GetChunks().GetValueOrDefault(s_Chunk.Id), s_Data, $"chunk {s_Chunk.Id}",
                () => p_Superbundle.WithChunk(s_Chunk.Id, new MemoryChunk(s_Data, null, null)));
        }
    }

    public void Verify(IEngineMounter p_Mounter, string p_Path, BundleBuilder p_Expected, PhysicsSummary? p_Physics, RigPhysicsSummary? p_Rig,
        AnimationSummary? p_Animation, IReadOnlyList<TextureSummary> p_Textures, IReadOnlyList<ReportDependency> p_References)
    {
        var s_BundleName = p_Expected.Build().BundleName;
        var s_Toc = ReadToc(p_Path);
        var s_Bundle = ReadBundle(p_Path, s_Toc.Layout.Bundles.Single(p_Bundle => p_Bundle.Id == s_BundleName));
        var s_Chunks = s_Bundle.ChunkEntries ?? [];

        if (s_Bundle.EbxEntries.Length != p_Expected.GetPartitions().Count || s_Bundle.ResourceEntries.Length != p_Expected.GetResources().Count ||
            s_Chunks.Length != p_Expected.GetChunks().Count)
            throw new BuildException(BuildError.ReadbackFailed, "The written bundle does not hold every output.");

        var s_Own = new HashSet<Guid>();
        var s_Imports = new List<(string Name, List<Guid> Imports)>();
        foreach (var s_Partition in s_Bundle.EbxEntries)
        {
            var s_Data = Read(p_Mounter, s_Bundle, s_Partition);
            if (!p_Expected.GetPartitions().TryGetValue(s_Partition.Name, out var s_Source) || !s_Data.AsSpan().SequenceEqual(s_Source.ReadAll()))
                throw new BuildException(BuildError.ReadbackFailed, $"Partition {s_Partition.Name} reads back differently.");

            var s_Variant = new MemoryPartition(s_Data, s_BundleName);
            using var s_Ebx = new EbxReader(s_Types);
            var s_Decoded = s_Ebx.ParsePartition(s_Partition.Name, s_Variant);
            if (!s_Decoded.InstanceMap.ContainsKey(new DataContainerId.Guid(s_Decoded.PrimaryInstanceGuid)))
                throw new BuildException(BuildError.ReadbackFailed, $"Partition {s_Partition.Name} has no primary instance.");

            s_Own.Add(new Guid(s_Decoded.PartitionGuid.Id));
            s_Imports.Add((s_Partition.Name, EbxFile.ReadPartitionImports(s_Variant).Imports.Select(p_G => new Guid(p_G.Id)).ToList()));
            if (s_Decoded.PrimaryInstance is IMeshAsset s_MeshAsset)
                CheckMeshReferences(s_MeshAsset, s_Decoded, p_References);
            // The blueprint of an inside view only refers to the mesh.
            if (s_Decoded.PrimaryInstance is IBlueprint s_Blueprint && !s_Decoded.Instances.OfType<IMeshProxyEntityData>().Any())
                CheckBlueprint(s_Blueprint, s_Decoded, p_Physics, p_Animation);
            if (s_Decoded.PrimaryInstance is IRagdollAsset s_Ragdoll && s_Ragdoll.Name != p_Rig?.Ragdoll?.Resource)
                throw new BuildException(BuildError.ReadbackFailed, $"Ragdoll asset {s_Ragdoll.Name} names no ragdoll resource of the asset.");
            if (s_Decoded.PrimaryInstance is IAntAnimationSetAsset s_Set &&
                (p_Animation == null || !Is((CtrRefBase)s_Set.SkeletonAsset, p_Animation.Skeleton)))
                throw new BuildException(BuildError.ReadbackFailed, $"Animation set {s_Set.Name} does not use the asset's skeleton.");
        }

        // Every partition a written partition imports is in the bundle or is a dependency the target supplies.
        var s_Known = s_Own.Concat(p_References.Select(p_D => p_D.Partition)).ToHashSet();
        foreach (var (s_Name, s_PartitionImports) in s_Imports)
        foreach (var s_Import in s_PartitionImports.Where(p_I => !s_Known.Contains(p_I)))
            throw new BuildException(BuildError.ReadbackFailed, $"Partition {s_Name} imports {s_Import}, which is neither in the bundle nor a dependency.");

        foreach (var s_Resource in s_Bundle.ResourceEntries)
        {
            var s_Data = Read(p_Mounter, s_Bundle, s_Resource);
            if (!p_Expected.GetResources().TryGetValue(s_Resource.Name, out var s_Source) || !s_Source.TryGetMeta(out var s_Meta) ||
                !s_Meta.AsSpan().SequenceEqual(s_Resource.Meta) || !s_Data.AsSpan().SequenceEqual(s_Source.ReadAll()) ||
                s_Resource.ResourceType != (int)s_Source.GetResourceType())
                throw new BuildException(BuildError.ReadbackFailed, $"Resource {s_Resource.Name} reads back differently.");
        }

        CheckChunkNameHashes((s_Bundle.ChunkMeta ?? []).Select(p_M => p_M.AssetNameHash).ToList(),
            p_Expected.GetChunks().Values.Select(p_C => p_C.GetAssetNameHash()).ToList(), p_Textures);

        foreach (var s_Chunk in s_Chunks)
        {
            if (!p_Expected.GetChunks().TryGetValue(s_Chunk.Id, out var s_Source) || !Read(p_Mounter, s_Bundle, s_Chunk).AsSpan().SequenceEqual(s_Source.ReadAll()))
                throw new BuildException(BuildError.ReadbackFailed, $"Chunk {s_Chunk.Id} reads back differently.");
        }

        // Each texture header and the chunk it names are in the bundle. The texture writer decoded both.
        foreach (var s_Texture in p_Textures)
        {
            if (s_Bundle.ResourceEntries.All(p_R => p_R.Name != s_Texture.Name.ToLowerInvariant()))
                throw new BuildException(BuildError.ReadbackFailed, $"Texture {s_Texture.Name} is not in the bundle.");
            if (s_Chunks.All(p_C => p_C.Id != AssetIds.Reference(s_Texture.Chunk)))
                throw new BuildException(BuildError.ReadbackFailed, $"The chunk of texture {s_Texture.Name} is not in the bundle.");
        }
    }
}
