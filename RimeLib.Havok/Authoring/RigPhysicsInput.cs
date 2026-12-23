using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Frostbite;

namespace RimeLib.Havok.Authoring;

/// <summary>
/// The joint of a ragdoll body and its parent. Type is "ragdoll" (twist, cone and plane limits) or "hinge" (twist
/// limits about the first axis). Angles are in radians, mass in kilograms.
/// </summary>
public sealed record RagdollLimits(float Mass, string Type, float[] Twist, float Cone, float[] Plane);

/// <summary>
/// Name is the asset name. Joints are the source joints, each named by its native joint name from the animation joint
/// map. Colliders all have a bone, an index into Joints.
/// </summary>
public sealed record RigPhysicsInput(string Name, IReadOnlyList<Joint> Joints, IReadOnlyList<Collider> Colliders);

/// <summary>
/// One bone capsule as written. Axis is the engine's bone axis code and Offset the first cap centre in the basis that
/// code selects. Length is the distance between the cap centres.
/// </summary>
public sealed record BoneCapsule(string Bone, int Axis, Vector3 Offset, float Length, float Radius);

/// <summary>
/// A ragdoll body named by its joint. Rest is its model-space rest transform. Shape is a capsule, or a sphere placed at
/// its centre, in body space. MotionType is the Havok motion type whose inertia the shape takes.
/// </summary>
public sealed record RagdollBody(string Name, float Mass, Matrix4x4 Rest, hkpCollisionShape Shape, byte MotionType);

/// <summary>A ragdoll constraint. Name, Child and Parent are body names, Type "ragdoll" or "hinge".</summary>
public sealed record RagdollConstraint(string Name, string Child, string Parent, string Type, Matrix4x4 ChildFrame,
    Matrix4x4 ParentFrame, Vector2 Twist, float Cone, Vector2 Plane);

/// <summary>The bodies, parents before children, and the constraints of a ragdoll.</summary>
public sealed record Ragdoll(IReadOnlyList<RagdollBody> Bodies, IReadOnlyList<RagdollConstraint> Joints)
{
    const byte c_MotionSphereInertia = 2;
    const byte c_MotionBoxInertia = 3;

    /// <summary>
    /// The ragdoll of the colliders with ragdoll limits, one body per joint, each constrained to the nearest ancestor
    /// with a body. Throws InvalidDataException naming the part or joint for invalid input.
    /// </summary>
    public static Ragdoll Of(RigPhysicsInput p_Input)
    {
        var s_Joints = p_Input.Joints;
        var s_Colliders = new Dictionary<int, Collider>();
        foreach (var s_Collider in p_Input.Colliders.Where(p_C => p_C.Ragdoll != null))
        {
            if (!s_Colliders.TryAdd(s_Collider.Bone!.Value, s_Collider))
                throw new InvalidDataException($"Assign one simulated body per joint on {s_Collider.Part}.");
        }

        var s_Depth = new int[s_Joints.Count];
        for (var i = 0; i < s_Joints.Count; i++)
            s_Depth[i] = s_Joints[i].Parent == -1 ? 0 : s_Depth[s_Joints[i].Parent] + 1;

        // Havok's ragdoll utilities expect parents before children. Within a depth the bone order is kept.
        var s_Bodies = new List<RagdollBody>();
        var s_Constraints = new List<RagdollConstraint>();
        var s_Rests = new Dictionary<int, Matrix4x4>();
        foreach (var i in s_Colliders.Keys.OrderBy(p_I => s_Depth[p_I]).ThenBy(p_I => p_I))
        {
            var s_Limits = s_Colliders[i].Ragdoll!;
            var s_Name = s_Joints[i].Name;
            if (!(s_Limits.Mass > 0) || float.IsInfinity(s_Limits.Mass))
                throw new InvalidDataException($"Ragdoll mass must be positive for {s_Name}.");

            var s_Rest = Rest(s_Joints[i]);
            var s_Shape = Collider.Shape(Collider.Local(s_Colliders[i]) with { Kind = "capsule" });
            s_Rests.Add(i, s_Rest);
            s_Bodies.Add(new RagdollBody(s_Name, s_Limits.Mass, s_Rest, s_Shape, s_Shape.Kind == "capsule" ? c_MotionBoxInertia : c_MotionSphereInertia));

            var s_Parent = s_Joints[i].Parent;
            while (s_Parent >= 0 && !s_Rests.ContainsKey(s_Parent))
                s_Parent = s_Joints[s_Parent].Parent;

            if (s_Parent < 0)
            {
                if (s_Rests.Count != 1)
                    throw new InvalidDataException("Connect the ragdoll bodies to one simulated root.");

                continue;
            }

            var s_Hinge = s_Limits.Type == "hinge";
            if ((!s_Hinge && s_Limits.Type != "ragdoll") || s_Limits.Twist is not { Length: 2 } || s_Limits.Twist[0] > s_Limits.Twist[1] ||
                (!s_Hinge && (s_Limits.Plane is not { Length: 2 } || s_Limits.Plane[0] > s_Limits.Plane[1] ||
                    s_Limits.Cone < 0 || s_Limits.Cone >= MathF.PI)))
                throw new InvalidDataException($"Invalid joint or limits on {s_Name}.");

            Matrix4x4.Invert(s_Rests[s_Parent], out var s_Inverse);
            s_Constraints.Add(new RagdollConstraint(s_Name, s_Name, s_Joints[s_Parent].Name, s_Limits.Type, Matrix4x4.Identity,
                s_Rest * s_Inverse, new Vector2(s_Limits.Twist), s_Hinge ? 0 : s_Limits.Cone, s_Hinge ? default : new Vector2(s_Limits.Plane)));
        }

        return new Ragdoll(s_Bodies, s_Constraints);
    }

    static Matrix4x4 Rest(Joint p_Joint)
    {
        var b = p_Joint.Bind;
        var s_Matrix = new Matrix4x4(b[0], b[1], b[2], 0, b[4], b[5], b[6], 0, b[8], b[9], b[10], 0, b[12], b[13], b[14], 1);
        if (!Matrix4x4.Decompose(s_Matrix, out var s_Scale, out var s_Rotation, out var s_Translation) ||
            Vector3.Distance(s_Scale, Vector3.One) > 0.001f)
            throw new InvalidDataException($"Apply scale to the armature before exporting ragdoll bone {p_Joint.Name}.");

        var s_Rest = Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(s_Rotation));
        s_Rest.Translation = s_Translation;
        return s_Rest;
    }
}

/// <summary>ResourceName is what the ragdoll asset and the bundle call the resource.</summary>
public sealed record RagdollBuild(string ResourceName, ResourceType Type, byte[] Data, byte[] Meta, Ragdoll Ragdoll);

/// <summary>The bone capsules in collider order, and the ragdoll. Each is empty or null when no collider asks for it.</summary>
public sealed record RigPhysicsBuild(IReadOnlyList<BoneCapsule> BoneCollision, RagdollBuild? Ragdoll);

public interface IRigPhysicsBuilder : IEngineInterface
{
    /// <summary>
    /// Fits the bone capsules and writes the ragdoll of the bound colliders, then reads the ragdoll back and checks it.
    /// Throws InvalidDataException naming the part or bone for invalid input.
    /// </summary>
    RigPhysicsBuild Build(RigPhysicsInput p_Input);

    /// <summary>Reads a ragdoll resource this builder wrote. Throws InvalidDataException for anything else.</summary>
    Ragdoll ReadRagdoll(byte[] p_Data, byte[] p_Meta);
}
