using System.Numerics;
using fb;
using RimeLib.Animation;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Mesh;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Toolkit.Authoring;
using SharpGLTF.Transforms;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public sealed class WeaponReferenceExporter : IWeaponReferenceExporter
{
    const string c_CameraJoint = "CameraJoint";

    sealed record View(string Skeleton, string[] Soldier, Func<WeaponStateData, CtrRef<SkinnedMeshAsset>> WeaponMesh);

    // The render skeletons that MpSoldier's animatable components use and the appearance of the first US kit.
    static readonly Dictionary<string, View> s_Views = new()
    {
        ["firstPerson"] = new View("animations/skeletons/venice1pske01",
            ["characters/arms/arms1p_bareglove03/arms1p_bareglove03_mesh"], p_State => p_State.Mesh1p),
        ["thirdPerson"] = new View("animations/skeletons/veniceantske01",
        [
            "characters/headgear/us_helmet09/us_helmet09_mesh", "characters/heads/sp_cole/head_cole_mp_mesh",
            "characters/upperbody/us_upperbody04/us_upperbody04_mesh", "characters/lowerbody/us_lowerbody03/us_lb03_mesh",
        ], p_State => p_State.Mesh3p),
    };

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public WeaponReference Export(IEngineMounter p_Mounter, WeaponReferenceRequest p_Request)
    {
        if (!s_Views.TryGetValue(p_Request.View, out var s_View))
            throw new BuildException(BuildError.InvalidInput, "The view is firstPerson or thirdPerson.", Field: "view");

        var s_Animation = EngineInterfaceRegistry.Create<IAnimationInspector>(EngineType.Frostbite2_0);
        var s_Inspect = new AnimationInspectionRequest(p_Request.Level, p_Request.Subject, 0, null, p_Request.Configuration, p_Request.Character);
        var s_Pose = s_Animation.ReadWeaponPose(p_Mounter, s_Inspect, p_Request.View, p_Request.Clips ?? [], out var s_Inspection, out var s_Problem)
            ?? throw new BuildException(BuildError.NotFound, s_Problem ?? "The weapon has no animations.");

        var s_Partition = Partition(p_Mounter, p_Request.Subject);
        var s_Weapon = s_Partition.Instances.OfType<SoldierWeaponData>().FirstOrDefault()
            ?? throw new BuildException(BuildError.InvalidInput, $"{p_Request.Subject} holds no soldier weapon.", Field: "subject");

        var s_State = s_Weapon.WeaponStates[0];
        var s_Notes = new List<string>();
        var s_Model = p_Request.Clips == null ? Model(p_Mounter, s_View, s_Pose, MeshName(p_Mounter, s_View.WeaponMesh(s_State)), s_Notes) : null;

        return new WeaponReference(WeaponReference.CurrentVersion, p_Request.Subject, p_Request.View,
            new WeaponReferenceCamera(c_CameraJoint, s_Weapon.RenderFov, s_Weapon.ZoomRenderFov, s_Pose.AimedCamera?.ToSample()), s_Pose.ClipJoints,
            Clips(s_Inspection!, p_Request.View, s_Pose), s_Inspection!.WeaponWords!, s_Notes, s_Model, Stances(s_Pose));
    }

    static WeaponReferenceStances? Stances(WeaponPose p_Pose) => p_Pose.Stances == null ? null
        : new WeaponReferenceStances(p_Pose.Joints.Select(p_Joint => p_Joint.Name).ToList(), p_Pose.Stances.ToDictionary(p_Stance => p_Stance.Key,
            p_Stance => new WeaponReferenceStance(Samples(p_Stance.Value.Below), Samples(p_Stance.Value.Ready))));

    static List<float> Samples(IEnumerable<JointTransform> p_Pose) => p_Pose.SelectMany(p_Joint => p_Joint.ToSample()).ToList();

    static byte[] Model(IEngineMounter p_Mounter, View p_View, WeaponPose p_Pose, string p_WeaponMesh, List<string> p_Notes)
    {
        MountChunks(p_Mounter);

        var s_WeaponJoints = EngineInterfaceRegistry.Create<IAssetPartitions>(EngineType.Frostbite2_0).WeaponSkeleton(p_Mounter).Joints;
        var s_SoldierJoints = AssetPartitions.Joints(Partition(p_Mounter, p_View.Skeleton).Instances.OfType<SkeletonAsset>().First());
        var s_Joints = Joints(p_Pose, s_SoldierJoints, s_WeaponJoints);
        var s_JointIndex = s_Joints.Select((p_Joint, i) => (p_Joint.Name, i)).ToDictionary(p_Pair => p_Pair.Name, p_Pair => p_Pair.i);
        var s_Meshes = new List<SkinnedMesh>();

        foreach (var s_Name in p_View.Soldier.Append(p_WeaponMesh))
        {
            if (Mesh(p_Mounter, s_Name, s_Name == p_WeaponMesh ? s_WeaponJoints : s_SoldierJoints, s_JointIndex) is { } s_Mesh)
                s_Meshes.Add(s_Mesh);
            else
                p_Notes.Add($"The level has no data for the mesh {s_Name}.");
        }

        if (s_Meshes.Count == 0)
            throw new BuildException(BuildError.NotFound, "The level has no data for the soldier and the weapon.");

        return MeshExporter.ToSkinnedModel(s_Joints, s_Meshes).WriteGLB().ToArray();
    }

    /// <summary>
    /// Mounts the superbundles that hold only chunks (win32/chunks0, win32/xp1chunks). The first LODs of the
    /// soldier and of third-person weapons are in them, and a level target does not mount them.
    /// </summary>
    internal static void MountChunks(IEngineMounter p_Mounter)
    {
        var s_Chunks = p_Mounter.GetAvailableSuperbundles()
            .Where(p_Name => p_Name.Split('/')[^1].Contains("chunks", StringComparison.OrdinalIgnoreCase))
            .Except(p_Mounter.GetMountedSuperbundles(), StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var s_Name in s_Chunks)
            p_Mounter.MountSuperbundle(s_Name, false).Wait();
    }

    internal static DatabasePartitionBase Partition(IEngineMounter p_Mounter, string p_Name)
    {
        if (!p_Mounter.TryGetPartition(p_Name, out var s_Object))
            throw new BuildException(BuildError.DependencyMissing, $"{p_Name} is not in the mounted game.");

        return EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2_0).FromPartitionObject(p_Name, s_Object.FirstVariant);
    }

    /// <summary>
    /// The rig's joints in the pose, bound for both kinds of meshes. A soldier mesh is in the space of the soldier. A
    /// weapon mesh is in the space of the weapon, where the weapon's own skeleton binds its joints
    /// (Animatable::getSubsetSkeletonDeltaPose).
    /// </summary>
    static List<SkinJoint> Joints(WeaponPose p_Pose, IReadOnlyList<Joint> p_Soldier, IReadOnlyList<Joint> p_Weapon)
    {
        var s_Binds = new Dictionary<string, Matrix4x4>();

        // The first joint of the weapon skeleton stands for the root and moves nothing.
        foreach (var s_Joint in p_Soldier.Concat(p_Weapon.Skip(1)))
            s_Binds[s_Joint.Name] = s_Joint.BindMatrix();

        var s_Joints = new List<SkinJoint>();

        foreach (var s_Joint in p_Pose.Joints)
        {
            // Only the foot targets of the animation rig are not in the render skeleton.
            if (!s_Binds.TryGetValue(s_Joint.Name, out var s_Bind))
                s_Bind = Affine(s_Joint.Pose).Matrix * (s_Joint.Parent < 0 ? Matrix4x4.Identity : s_Joints[s_Joint.Parent].Bind);

            s_Joints.Add(new SkinJoint(s_Joint.Name, s_Joint.Parent, s_Bind, Affine(s_Joint.Pose)));
        }

        return s_Joints;
    }

    static AffineTransform Affine(JointTransform p_Pose) => new(p_Pose.Scale, p_Pose.Rotation, p_Pose.Translation);

    static string MeshName(IEngineMounter p_Mounter, CtrRef<SkinnedMeshAsset> p_Mesh)
    {
        if (!p_Mounter.TryGetPartitionByGuid(p_Mesh.PartitionGuid, out var s_Name, out _))
            throw new BuildException(BuildError.NotFound, "The weapon's mesh is not in the mounted game.");

        return s_Name;
    }

    /// <summary>The first LOD of a mesh. None when the mounted game does not have the mesh or its data.</summary>
    static SkinnedMesh? Mesh(IEngineMounter p_Mounter, string p_Name, IReadOnlyList<Joint> p_Bones, Dictionary<string, int> p_Joints)
    {
        if (FirstLod(p_Mounter, p_Name) is not { } s_Lod)
            return null;

        // The first joint of the weapon skeleton has another name in the rig, where joint 0 is the root.
        return new SkinnedMesh(p_Name, s_Lod, p_Bones.Select(p_Bone => p_Joints.GetValueOrDefault(p_Bone.Name, 0)).ToList());
    }

    internal static MeshLodData? FirstLod(IEngineMounter p_Mounter, string p_Name)
    {
        if (!p_Mounter.TryGetResource(p_Name, out var s_Resource) || s_Resource.FirstVariant is not { } s_Variant)
            return null;

        return MeshExporter.FirstLod(EngineInterfaceRegistry.Create<IMeshSetCodec>(EngineType.Frostbite2_0).Decode(MeshSetPayload.Read(s_Variant)), p_Mounter);
    }

    static List<WeaponReferenceClip> Clips(AnimationInspection p_Inspection, string p_View, WeaponPose p_Pose)
    {
        var s_Clips = new List<WeaponReferenceClip>();

        foreach (var (s_Clip, s_Label) in p_Inspection.WeaponWords!.Labels(p_Inspection, p_View))
        {
            var s_Controller = p_Inspection.Nodes[s_Clip.Controller];
            var s_Data = s_Controller.Refs.Where(p_Link => p_Link.Field == "Anim" && p_Link.Resolution.Nodes.Count == 1)
                .Select(p_Link => p_Inspection.Nodes.GetValueOrDefault(p_Link.Resolution.Nodes[0])?.Clip).FirstOrDefault();

            // The artist can only copy a motion that Rime can read.
            if (s_Data?.Payload != "decoded")
                continue;

            var s_Exported = p_Pose.Clips.FirstOrDefault(p_Exported => p_Exported.Controller == s_Clip.Controller);
            var s_Motion = s_Exported == null ? null : new WeaponReferenceMotion(s_Exported.Rate, s_Exported.Frames.Length, s_Exported.Joints,
                s_Exported.Frames.SelectMany(Samples).ToList(),
                s_Exported.Base is { } s_Base ? Samples(s_Base) : null);

            s_Clips.Add(new WeaponReferenceClip(s_Clip.Controller, s_Clip.AssetId, s_Label, s_Controller.Name, s_Clip.Seconds, s_Data.Additive,
                s_Clip.Action, s_Clip.Attachment, s_Clip.Sequences, s_Motion, s_Clip.Stance, p_Pose.StanceClips.Contains(s_Clip.Controller)));
        }

        return s_Clips;
    }
}
