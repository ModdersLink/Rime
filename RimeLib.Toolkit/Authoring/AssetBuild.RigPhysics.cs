using RimeLib.Animation.Authoring;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Havok.Authoring;

namespace RimeLib.Toolkit.Authoring;

public static partial class AssetBuild
{
    static Collider[] BoundColliders(AssetDocument p_Asset) => p_Asset.Colliders.Where(p_C => p_C.Bone != null).ToArray();

    /// <summary>
    /// The bone capsules and the ragdoll of the colliders bound to bones, or none when no collider has a bone. The
    /// colliders without a bone are ordinary collision, built by <see cref="Physics"/>.
    /// </summary>
    static RigPhysicsData? RigPhysics(AssetDocument p_Asset, EngineType p_Engine, JointMap? p_Joints)
    {
        // The breakable writer refuses a connected breakable model's colliders with a bone, so none is dropped here.
        var s_Bound = BoundColliders(p_Asset);
        if (s_Bound.Length == 0 || p_Asset.Breakable)
            return null;

        for (var i = 0; i < p_Asset.Colliders.Length; i++)
        {
            if (p_Asset.Colliders[i].Bone is { } s_Bone && (s_Bone < 0 || s_Bone >= p_Asset.Bones.Length))
                throw new BuildException(BuildError.InvalidInput,
                    $"The collider on part {p_Asset.Colliders[i].Part} follows bone {s_Bone}, and the asset has {p_Asset.Bones.Length} bones.",
                    Field: $"colliders/{i}/bone");
        }

        var s_Joints = p_Joints!;
        var s_Input = new RigPhysicsInput(p_Asset.Name,
            p_Asset.Bones.Select((p_Bone, i) => p_Bone with { Name = s_Joints.Names[s_Joints.Native[i]] }).ToList(), s_Bound);

        RigPhysicsBuild s_Build;
        try
        {
            s_Build = EngineInterfaceRegistry.Create<IRigPhysicsBuilder>(p_Engine).Build(s_Input);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "colliders");
        }

        return EngineInterfaceRegistry.Create<IAssetPartitions>(p_Engine).RigPhysics(p_Asset, s_Build);
    }

    /// <summary>The bone collision and ragdoll the build emits, which no component of the written model binds.</summary>
    static IEnumerable<string> RigWarnings(RigPhysicsSummary? p_Rig)
    {
        if (p_Rig?.BoneCollision is { } s_BoneCollision)
            yield return $"Bone collision {s_BoneCollision.Asset.Name} is emitted, and no component of the model binds it. " +
                "Its consumer must attach it.";

        if (p_Rig?.Ragdoll is { } s_Ragdoll)
            yield return $"Ragdoll {s_Ragdoll.Asset.Name} is emitted, and no component of the model binds it. " +
                "Its consumer must create its bodies.";
    }
}
