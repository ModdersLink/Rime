using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Havok.Authoring;
using RimeLib.Havok.Frostbite2_0.Packfile;

namespace RimeLib.Havok.Frostbite2_0;

/// <summary>
/// Bone capsules and a ragdoll (its standalone packfiles) from colliders bound to bones. The rules are those of
/// docs/formats/ragdolls.md.
/// </summary>
public class RigPhysicsBuilder : IRigPhysicsBuilder
{
    // RagdollEntity's MaxNumberOfBones sizes its per-body storage.
    const int c_MaxBodies = 15;

    const string c_BodyPrefix = "r_";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public RigPhysicsBuild Build(RigPhysicsInput p_Input)
    {
        if (p_Input.Colliders.Count == 0)
            throw new InvalidDataException("No bone collision shapes.");

        var s_Joints = p_Input.Joints;
        for (var i = 0; i < s_Joints.Count; i++)
        {
            if (s_Joints[i].Parent >= i || s_Joints[i].Parent < -1)
                throw new InvalidDataException($"Joint {s_Joints[i].Name} must come after its parent.");

            if (s_Joints[i].Bind is not { Length: 16 })
                throw new InvalidDataException($"Joint {s_Joints[i].Name} needs a 4x4 bind matrix.");
        }

        foreach (var s_Collider in p_Input.Colliders)
        {
            if (s_Collider.Bone is not { } s_Bone || s_Bone < 0 || s_Bone >= s_Joints.Count)
                throw new InvalidDataException($"Unknown or out-of-range joint on {s_Collider.Part}.");

            if (s_Collider.Kind is "convex" or "mesh")
                throw new InvalidDataException($"A {s_Collider.Kind} on {s_Collider.Part} cannot follow a bone. Use a primitive.");

            if (!s_Collider.BoneCollision && s_Collider.Ragdoll == null)
                throw new InvalidDataException($"The proxy on {s_Collider.Part} for {s_Joints[s_Bone].Name} has neither bone collision nor a ragdoll body.");
        }

        var s_Capsules = p_Input.Colliders.Where(p_C => p_C.BoneCollision).Select(p_C => Capsule(p_C, s_Joints[p_C.Bone!.Value].Name)).ToList();
        return new RigPhysicsBuild(s_Capsules, p_Input.Colliders.Any(p_C => p_C.Ragdoll != null) ? Write(Ragdoll.Of(p_Input), p_Input.Name) : null);
    }

    static BoneCapsule Capsule(Collider p_Collider, string p_Bone)
    {
        var s_Box = Collider.Box(Collider.Local(p_Collider));
        var (s_Axis, s_Radius, s_Length) = Collider.Capsule(s_Box);
        if (s_Length <= 1.1920929e-7f)
            throw new InvalidDataException($"Elongate the proxy for {p_Bone} or disable Bone collision.");

        // BoneCollisionComponent permutes the bone basis by the axis code before it applies the offset.
        var a = s_Box.Center;
        a[s_Axis] -= s_Length / 2;
        var s_Offset = s_Axis switch
        {
            0 => new Vector3(-a.Y, a.X, a.Z),
            1 => a,
            _ => new Vector3(a.X, a.Z, -a.Y)
        };
        return new BoneCapsule(p_Bone, s_Axis, s_Offset, s_Length, s_Radius);
    }

    static HkpRigidBody Body(RagdollBody p_Body)
    {
        // The shape's centre and half length, exact for the capsule and the placed sphere Ragdoll.Of makes.
        var s_Leaf = p_Body.Shape;
        var s_Center = s_Leaf.Placement.Apply((s_Leaf.VertexA + s_Leaf.VertexB) / 2);
        var s_Extents = Vector3.Abs(s_Leaf.VertexB - s_Leaf.VertexA) / 2 + new Vector3(s_Leaf.Radius);

        var s_Body = HkpRigidBody.ForBreakableBody(HkPhysicsBuilder.BuildRoot([s_Leaf]), s_Extents.Length(), p_Body.MotionType);
        s_Body.Name = c_BodyPrefix + p_Body.Name;
        s_Body.ObjectQualityType = 4;
        s_Body.Restitution = 0;
        s_Body.DeactivationClass = 2;
        s_Body.NumShapeKeysInContactPointProperties = 0;
        s_Body.AllowedPenetrationDepth = 0.4f * s_Leaf.Radius;

        var s_Rest = p_Body.Rest;
        var s_Motion = s_Body.MotionStateVectors;
        s_Motion[0] = new Vector4(s_Rest.M11, s_Rest.M12, s_Rest.M13, 0);
        s_Motion[1] = new Vector4(s_Rest.M21, s_Rest.M22, s_Rest.M23, 0);
        s_Motion[2] = new Vector4(s_Rest.M31, s_Rest.M32, s_Rest.M33, 0);
        s_Motion[3] = new Vector4(s_Rest.Translation, 1);
        s_Motion[4] = s_Motion[5] = new Vector4(Vector3.Transform(s_Center, s_Rest), 0);
        var q = Quaternion.CreateFromRotationMatrix(s_Rest);
        s_Motion[6] = s_Motion[7] = new Vector4(q.X, q.Y, q.Z, q.W);
        s_Motion[8] = new Vector4(s_Center, 0);

        // RagdollEntity replaces the local inertia from the shape bounds and the mass, so a box inertia is enough.
        var h = s_Extents * s_Extents;
        var m = p_Body.Mass;
        s_Body.InertiaAndMassInv = new Vector4(3 / (m * (h.Y + h.Z)), 3 / (m * (h.X + h.Z)), 3 / (m * (h.X + h.Y)), 1 / m);
        return s_Body;
    }

    static Vector4[] Columns(Matrix4x4 m) =>
        [new(m.M11, m.M12, m.M13, 0), new(m.M21, m.M22, m.M23, 0), new(m.M31, m.M32, m.M33, 0), new(m.Translation, 0)];

    static HkpConstraintData Data(RagdollConstraint p_Joint) => p_Joint.Type == "hinge"
        ? new HkpLimitedHingeConstraintData
        {
            Transforms = new HkpSetLocalTransformsAtom { TransformA = Columns(p_Joint.ChildFrame), TransformB = Columns(p_Joint.ParentFrame) },
            MinAngle = p_Joint.Twist.X,
            MaxAngle = p_Joint.Twist.Y,
            MaxFrictionTorque = 2,
            SetupStabilization = new HkpSetupStabilizationAtom { Enabled = true, PaddingLow = 0 },
            BallSocket = new HkpBallSocketAtom { SolvingMethod = 0 },
        }
        : new HkpRagdollConstraintData
        {
            ChildFrame = p_Joint.ChildFrame,
            ParentFrame = p_Joint.ParentFrame,
            Twist = p_Joint.Twist,
            Cone = p_Joint.Cone,
            Plane = p_Joint.Plane,
        };

    static RagdollBuild Write(Ragdoll p_Ragdoll, string p_Name)
    {
        if (p_Ragdoll.Bodies.Count > c_MaxBodies)
            throw new InvalidDataException($"A ragdoll can have at most {c_MaxBodies} bodies, this one has {p_Ragdoll.Bodies.Count}.");

        // RagdollEntity reads the first body's shape as a capsule without checking its type.
        if (p_Ragdoll.Bodies[0].Shape.Kind != "capsule")
            throw new InvalidDataException($"The ragdoll root {p_Ragdoll.Bodies[0].Name} needs a capsule. Elongate its proxy.");

        var s_System = new HkpPhysicsSystem();
        s_System.Bodies.AddRange(p_Ragdoll.Bodies.Select(Body));
        var s_ByName = s_System.Bodies.ToDictionary(p_B => p_B.Name!);
        s_System.Constraints.AddRange(p_Ragdoll.Joints.Select(p_Joint => new HkpConstraintInstance
        {
            Name = c_BodyPrefix + p_Joint.Name,
            EntityA = s_ByName[c_BodyPrefix + p_Joint.Child],
            EntityB = s_ByName[c_BodyPrefix + p_Joint.Parent],
            Data = Data(p_Joint),
        }));

        var s_Data = new HkpPhysicsData { Systems = [s_System] };
        var s_Root = new HkRootLevelContainer { NamedVariants = [new("Physics Data", s_Data.ClassName, s_Data)] };
        var s_32 = HkPackfile.WriteStandalone(s_Root, 4);
        var s_64 = HkPackfile.WriteStandalone(s_Root, 8);
        var s_Cookie = new RagdollResourceCookie { Size32 = (uint)s_32.Length, Size64 = (uint)s_64.Length };
        byte[] s_Resource = [.. s_32, .. s_64];
        var s_Meta = s_Cookie.ToArray();

        var s_Read = Read(s_Resource, s_Meta);
        var s_WrittenKey = Key(Decode(s_System)).Split('\n');
        var s_ReadKey = Key(s_Read).Split('\n');
        if (!s_WrittenKey.SequenceEqual(s_ReadKey))
            throw new InvalidDataException($"The ragdoll does not read back as written: {s_WrittenKey.Except(s_ReadKey).FirstOrDefault()} " +
                                           $"reads as {s_ReadKey.Except(s_WrittenKey).FirstOrDefault()}.");

        return new RagdollBuild((p_Name + "_Ragdoll").ToLowerInvariant(), ResourceType.RagdollResource, s_Resource, s_Meta, s_Read);
    }

    public Ragdoll ReadRagdoll(byte[] p_Data, byte[] p_Meta) => Read(p_Data, p_Meta);

    static Ragdoll Read(byte[] p_Data, byte[] p_Meta)
    {
        if (p_Meta.Length != 16)
            throw new InvalidDataException("A ragdoll resource has 16 bytes of metadata.");

        var s_Size32 = BitConverter.ToUInt32(p_Meta, 0);
        var s_Size64 = BitConverter.ToUInt32(p_Meta, 4);
        if ((long)s_Size32 + s_Size64 != p_Data.Length)
            throw new InvalidDataException($"The ragdoll metadata gives {s_Size32} + {s_Size64} bytes for {p_Data.Length}.");

        var s_32 = Decode(System(HkPackfile.ReadStandalone(p_Data[..(int)s_Size32])));
        var s_64 = Decode(System(HkPackfile.ReadStandalone(p_Data[(int)s_Size32..])));
        if (Key(s_32) != Key(s_64))
            throw new InvalidDataException("The 32-bit and 64-bit ragdoll packfiles differ.");

        return s_32;
    }

    static HkpPhysicsSystem System(HkRootLevelContainer p_Root)
    {
        if (p_Root.NamedVariants is not [{ Variant: HkpPhysicsData { Systems: [var s_System] } }])
            throw new InvalidDataException("A ragdoll packfile holds one physics data object with one system.");

        return s_System;
    }

    static string Unprefixed(string? p_Name) => p_Name?.StartsWith(c_BodyPrefix) == true
        ? p_Name[c_BodyPrefix.Length..]
        : throw new InvalidDataException($"Ragdoll body or constraint {p_Name} lacks the {c_BodyPrefix} prefix.");

    static Ragdoll Decode(HkpPhysicsSystem p_System)
    {
        var s_Bodies = p_System.Bodies.Select(p_Body =>
        {
            var v = p_Body.MotionStateVectors;
            var s_Rest = new Matrix4x4(v[0].X, v[0].Y, v[0].Z, 0, v[1].X, v[1].Y, v[1].Z, 0, v[2].X, v[2].Y, v[2].Z, 0,
                v[3].X, v[3].Y, v[3].Z, 1);
            var s_Leaves = new List<hkpCollisionShape>();
            HkShapeLeaves.Visit(p_Body.Shape ?? throw new InvalidDataException($"Ragdoll body {p_Body.Name} has no shape."),
                hkpPlacement.Identity, 0, 0, s_Leaves);
            if (s_Leaves is not [{ Kind: "capsule" or "sphere" } s_Shape])
                throw new InvalidDataException($"Ragdoll body {p_Body.Name} has a shape other than one capsule or sphere.");

            return new RagdollBody(Unprefixed(p_Body.Name), 1 / p_Body.InertiaAndMassInv.W, s_Rest, s_Shape, p_Body.MotionType);
        }).ToList();

        var s_Joints = p_System.Constraints.Select(p_Constraint =>
        {
            var (s_Name, s_Child, s_Parent) = (Unprefixed(p_Constraint.Name), Unprefixed(p_Constraint.EntityA?.Name), Unprefixed(p_Constraint.EntityB?.Name));
            return p_Constraint.Data switch
            {
                HkpRagdollConstraintData s_Data => new RagdollConstraint(s_Name, s_Child, s_Parent, "ragdoll", s_Data.ChildFrame, s_Data.ParentFrame,
                    s_Data.Twist, s_Data.Cone, s_Data.Plane),
                HkpLimitedHingeConstraintData s_Hinge => new RagdollConstraint(s_Name, s_Child, s_Parent, "hinge", Matrix(s_Hinge.Transforms.TransformA),
                    Matrix(s_Hinge.Transforms.TransformB), new Vector2(s_Hinge.MinAngle, s_Hinge.MaxAngle), 0, default),
                _ => throw new InvalidDataException($"Ragdoll constraint {p_Constraint.Name} has no joint data."),
            };
        }).ToList();

        return new Ragdoll(s_Bodies, s_Joints);
    }

    static Matrix4x4 Matrix(Vector4[] p_Transform)
    {
        var (a, b, c, t) = (p_Transform[0], p_Transform[1], p_Transform[2], p_Transform[3]);
        return new Matrix4x4(a.X, a.Y, a.Z, 0, b.X, b.Y, b.Z, 0, c.X, c.Y, c.Z, 0, t.X, t.Y, t.Z, 1);
    }

    // float and the System.Numerics types print round-trippable values, so equal keys mean equal ragdolls.
    static string Key(Ragdoll p_Ragdoll) => string.Join("\n",
        p_Ragdoll.Bodies.Select(p_B => $"{p_B.Name} {p_B.Mass} {p_B.Rest} {p_B.MotionType} {HkShapeLeaves.Describe(p_B.Shape)}")
            .Concat(p_Ragdoll.Joints.Select(p_J => $"{p_J.Name} {p_J.Child} {p_J.Parent} {p_J.Type} {Frame(p_J.ChildFrame)} {Frame(p_J.ParentFrame)} " +
                                                   $"{p_J.Twist} {p_J.Cone} {p_J.Plane}")));

    // A constraint frame stores three rotation columns and the translation, not the fourth matrix column.
    static string Frame(Matrix4x4 m) => $"{m.M11} {m.M12} {m.M13} {m.M21} {m.M22} {m.M23} {m.M31} {m.M32} {m.M33} {m.M41} {m.M42} {m.M43}";
}
