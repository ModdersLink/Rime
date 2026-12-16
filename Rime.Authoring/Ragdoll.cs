using System.Numerics;
using fb;
using RimeLib.Havok.Frostbite2_0;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal static partial class PhysicsAssets
{
    private static Bounds LocalBounds(Collider p_Collider)
    {
        if (p_Collider.LocalMin == null || p_Collider.LocalMax == null)
            throw new InvalidDataException($"Missing joint-space bounds on {p_Collider.Part}.");
        return Box(p_Collider with { Min = p_Collider.LocalMin, Max = p_Collider.LocalMax });
    }

    private static (int Axis, float Radius, float Length) Capsule(Bounds p_Box)
    {
        var s_Size = p_Box.Size;
        int s_Axis = s_Size.X >= Math.Max(s_Size.Y, s_Size.Z) ? 0 : s_Size.Y >= s_Size.Z ? 1 : 2;
        float s_Diameter = Math.Min(s_Size[(s_Axis + 1) % 3], s_Size[(s_Axis + 2) % 3]);
        return (s_Axis, s_Diameter / 2, s_Size[s_Axis] - s_Diameter);
    }

    internal static DatabasePartition BoneCollision(Asset p_Asset, DatabasePartition p_Skeleton)
    {
        var s_Partition = new DatabasePartition
        {
            Name = (p_Asset.Name + "_BoneCollision").ToLowerInvariant(),
            PartitionGuid = Partitions.Id(p_Asset, "bonecollision"),
            PrimaryInstanceGuid = Partitions.Id(p_Asset, "bonecollision/asset")
        };
        var s_Id = Partitions.Id(p_Asset, "bonecollision/data");
        var s_Data = new SkeletonCollisionData
        {
            SkeletonAsset = new(p_Skeleton.PartitionGuid, p_Skeleton.PrimaryInstanceGuid)
        };
        foreach (var s_Collider in p_Asset.Colliders)
        {
            if (!s_Collider.BoneCollision || s_Collider.Bone is not int s_Index)
                continue;
            if (p_Asset.Bones == null || s_Index < 0 || s_Index >= p_Asset.Bones.Length || s_Index >= byte.MaxValue)
                throw new InvalidDataException($"Unknown or out-of-range joint on {s_Collider.Part}.");
            var s_Box = LocalBounds(s_Collider);
            var (s_Axis, s_Radius, s_Length) = Capsule(s_Box);
            if (s_Length <= 1.1920929e-7f)
                throw new InvalidDataException($"Elongate the proxy for {p_Asset.Bones[s_Index].Name} or disable Bone collision.");
            // BoneCollisionComponent permutes the basis before applying the capsule offset.
            var a = s_Box.Center;
            a[s_Axis] -= s_Length / 2;
            var s_Offset = s_Axis switch
            {
                0 => new Vec3 { x = -a.Y, y = a.X, z = a.Z },
                1 => new Vec3 { x = a.X, y = a.Y, z = a.Z },
                _ => new Vec3 { x = a.X, y = a.Z, z = -a.Y }
            };
            s_Data.BoneCollisionData.Add(new BoneCollisionData
            {
                BoneName = p_Asset.Bones[s_Index].ExportName,
                BoneAxis = s_Axis,
                CapsuleLength = s_Length,
                CapsuleRadius = s_Radius,
                CapsuleOffset = s_Offset,
                ValidInHiLod = true,
                ValidInLowLod = true,
                DebugDrawColor = new Vec4 { x = 1, y = 0.6f, z = 0.2f, w = 1 }
            });
        }
        s_Partition.InstanceMap.Add(s_Id, s_Data);
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, new DataContainerAsset
        {
            Name = s_Partition.Name,
            Data = new(s_Partition.PartitionGuid, s_Id)
        });
        return s_Partition;
    }

    private static Matrix4x4 Rest(Bone p_Bone)
    {
        var b = p_Bone.Bind;
        var s_Matrix = new Matrix4x4(b[0], b[1], b[2], 0, b[4], b[5], b[6], 0, b[8], b[9], b[10], 0, b[12], b[13], b[14], 1);
        if (!Matrix4x4.Decompose(s_Matrix, out var s_Scale, out var s_Rotation, out var s_Translation) ||
            Vector3.Distance(s_Scale, Vector3.One) > 0.001f)
            throw new InvalidDataException($"Apply scale to the armature before exporting ragdoll bone {p_Bone.Name}.");
        var s_Rest = Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(s_Rotation));
        s_Rest.Translation = s_Translation;
        return s_Rest;
    }

    private static HkpRigidBody Body(string p_Name, Matrix4x4 p_Rest, Bounds p_Box, float p_Mass)
    {
        if (!(p_Mass > 0))
            throw new InvalidDataException($"Ragdoll mass must be positive for {p_Name}.");
        var (s_Axis, s_Radius, s_Length) = Capsule(p_Box);
        var s_End = Vector3.Zero;
        s_End[s_Axis] = s_Length / 2;
        var s_Center = p_Box.Center;
        var s_Extents = s_End + new Vector3(s_Radius);
        var s_Shape = s_Length > 0
            ? (HkpShape)new HkpCapsuleShape
            {
                VertexA = new Vector4(s_Center - s_End, s_Radius),
                VertexB = new Vector4(s_Center + s_End, s_Radius),
                Radius = s_Radius
            }
            : new HkpConvexTranslateShape
            {
                Child = new HkpSphereShape { Radius = s_Radius },
                Translation = new Vector4(s_Center, 0),
                Radius = s_Radius
            };

        var s_Body = HkpRigidBody.ForBreakableBody(s_Shape, s_Extents.Length(), s_Length > 0 ? (byte)3 : (byte)2);
        s_Body.Name = "r_" + p_Name;
        s_Body.ObjectQualityType = 4;
        s_Body.Restitution = 0;
        s_Body.DeactivationClass = 2;
        s_Body.NumShapeKeysInContactPointProperties = 0;
        s_Body.AllowedPenetrationDepth = 0.4f * s_Radius;
        var s_Transform = s_Body.MotionStateVectors;
        s_Transform[0] = new Vector4(p_Rest.M11, p_Rest.M12, p_Rest.M13, 0);
        s_Transform[1] = new Vector4(p_Rest.M21, p_Rest.M22, p_Rest.M23, 0);
        s_Transform[2] = new Vector4(p_Rest.M31, p_Rest.M32, p_Rest.M33, 0);
        s_Transform[3] = new Vector4(p_Rest.Translation, 1);
        s_Transform[4] = s_Transform[5] = new Vector4(Vector3.Transform(s_Center, p_Rest), 0);
        var q = Quaternion.CreateFromRotationMatrix(p_Rest);
        s_Transform[6] = s_Transform[7] = new Vector4(q.X, q.Y, q.Z, q.W);
        s_Transform[8] = new Vector4(s_Center, 0);
        var h = s_Extents * s_Extents;
        s_Body.InertiaAndMassInv = new Vector4(3 / (p_Mass * (h.Y + h.Z)), 3 / (p_Mass * (h.X + h.Z)),
            3 / (p_Mass * (h.X + h.Y)), 1 / p_Mass);
        return s_Body;
    }

    internal static (DatabasePartition Partition, byte[] Data, byte[] Meta) Ragdoll(Asset p_Asset)
    {
        var s_Bones = p_Asset.Bones ?? throw new InvalidDataException("A ragdoll requires a skeleton.");
        var s_Bodies = new Dictionary<int, Collider>();
        foreach (var s_Collider in p_Asset.Colliders.Where(c => c.Ragdoll != null))
        {
            if (s_Collider.Bone is not int i || i < 0 || i >= s_Bones.Length || !s_Bodies.TryAdd(i, s_Collider))
                throw new InvalidDataException($"Assign one simulated body per joint on {s_Collider.Part}.");
        }

        var s_System = new HkpPhysicsSystem();
        var s_ByBone = new Dictionary<int, HkpRigidBody>();
        var s_Depth = new int[s_Bones.Length];
        for (var i = 0; i < s_Bones.Length; i++)
        {
            var s_Parent = s_Bones[i].Parent;
            if (s_Parent >= i || s_Parent < -1)
                throw new InvalidDataException("Ragdoll joints must be in parent-first order.");
            s_Depth[i] = s_Parent == -1 ? 0 : s_Depth[s_Parent] + 1;
        }
        foreach (int i in s_Bodies.Keys.OrderBy(i => s_Depth[i]).ThenBy(i => i))
        {
            var s_Collider = s_Bodies[i];
            var s_Joint = s_Collider.Ragdoll!;
            var s_Rest = Rest(s_Bones[i]);
            var s_Body = Body(s_Bones[i].ExportName, s_Rest, LocalBounds(s_Collider), s_Joint.Mass);
            s_ByBone.Add(i, s_Body);
            s_System.Bodies.Add(s_Body);
            var s_Parent = s_Bones[i].Parent;
            while (s_Parent >= 0 && !s_ByBone.ContainsKey(s_Parent))
                s_Parent = s_Bones[s_Parent].Parent;
            if (s_Parent < 0)
            {
                if (s_ByBone.Count != 1)
                    throw new InvalidDataException("Connect the ragdoll bodies to one simulated root.");
                continue;
            }

            var s_Hinge = s_Joint.Type == "hinge";
            if ((!s_Hinge && s_Joint.Type != "ragdoll") || s_Joint.Twist.Length != 2 || s_Joint.Twist[0] > s_Joint.Twist[1] ||
                (!s_Hinge && (s_Joint.Plane.Length != 2 || s_Joint.Plane[0] > s_Joint.Plane[1] ||
                    s_Joint.Cone < 0 || s_Joint.Cone >= MathF.PI)))
                throw new InvalidDataException($"Invalid joint or limits on {s_Bones[i].Name}.");
            Matrix4x4.Invert(Rest(s_Bones[s_Parent]), out var s_Inverse);
            s_System.Constraints.Add(new HkpConstraintInstance
            {
                Name = s_Body.Name,
                Child = s_Body,
                Parent = s_ByBone[s_Parent],
                Data = new HkpJointData(s_Hinge)
                {
                    ParentFrame = s_Rest * s_Inverse,
                    Twist = new Vector2(s_Joint.Twist),
                    Plane = s_Hinge ? default : new Vector2(s_Joint.Plane),
                    Cone = s_Joint.Cone
                }
            });
        }

        var s_Partition = new DatabasePartition
        {
            Name = (p_Asset.Name + "_Ragdoll").ToLowerInvariant(),
            PartitionGuid = Partitions.Id(p_Asset, "ragdoll"),
            PrimaryInstanceGuid = Partitions.Id(p_Asset, "ragdoll/asset")
        };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, new RagdollAsset
        {
            Name = s_Partition.Name,
            UseServerRagdoll = true
        });
        var s_Data = new HkpPhysicsData { Systems = [s_System] };
        var s_Root = new HkRootLevelContainer { NamedVariants = [new("Physics Data", s_Data.ClassName, s_Data)] };
        var s_32 = HkPackfile.WriteStandalone(s_Root, 4);
        var s_64 = HkPackfile.WriteStandalone(s_Root, 8);
        var s_Cookie = new RagdollResourceCookie { Size32 = (uint)s_32.Length, Size64 = (uint)s_64.Length };
        return (s_Partition, [.. s_32, .. s_64], s_Cookie.ToArray());
    }
}
