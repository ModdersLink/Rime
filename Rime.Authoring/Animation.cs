using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal record Bone(string Name, int Parent, float[] Bind)
{
    internal string ExportName => Name.Replace('.', '_');
}

internal record Clip(string Id, string Name, int Frames, float Rate, float[] Samples);
internal record Condition(string Input, string Op, float Value, int Index);

internal sealed record Animation(DatabasePartition Skeleton, DatabasePartition Set,
    byte[] Bank, Condition[] Conditions)
{
    internal const int HelperCount = 2;

    internal static void Bind(Asset p_Asset, StaticModelEntityData p_Model)
    {
        p_Model.BoneCount = (uint)p_Asset.Bones!.Length + HelperCount;
        for (var i = 0; i < p_Model.BoneCount; i++)
            p_Model.BasePoseTransforms.Add(Partitions.Identity());
    }

    internal static Animation Build(Asset p_Asset, DatabasePartition p_Model)
    {
        var s_Skeleton = CreateSkeleton(p_Asset.Bones!);
        var s_SkeletonPartition = Partition(p_Asset, "Skeleton", s_Skeleton);
        var s_Set = new AntAnimationSetAsset
        {
            SkeletonAsset = new(s_SkeletonPartition.PartitionGuid, s_SkeletonPartition.PrimaryInstanceGuid)
        };
        var s_SetPartition = Partition(p_Asset, "Anim", s_Set);
        var s_Bank = new AnimationBank();
        var s_Data = s_Bank.Build(p_Asset, s_Skeleton, s_Set);
        BindPrefab(p_Asset, p_Model, s_SetPartition, s_Skeleton);
        return new Animation(s_SkeletonPartition, s_SetPartition, s_Data, s_Bank.Conditions.ToArray());
    }

    static DatabasePartition Partition(Asset p_Asset, string p_Key, fb.Asset p_Root)
    {
        p_Root.Name = p_Asset.Name + "_" + p_Key;
        var s_Partition = new DatabasePartition
        {
            Name = p_Root.Name.ToLowerInvariant(),
            PartitionGuid = Partitions.Id(p_Asset, p_Key),
            PrimaryInstanceGuid = Partitions.Id(p_Asset, p_Key + "/root")
        };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, p_Root);
        return s_Partition;
    }

    static LinearTransform Transform(Matrix4x4 p_Matrix) => new()
    {
        right = new Vec3 { x = p_Matrix.M11, y = p_Matrix.M12, z = p_Matrix.M13 },
        up = new Vec3 { x = p_Matrix.M21, y = p_Matrix.M22, z = p_Matrix.M23 },
        forward = new Vec3 { x = p_Matrix.M31, y = p_Matrix.M32, z = p_Matrix.M33 },
        trans = new Vec3 { x = p_Matrix.M41, y = p_Matrix.M42, z = p_Matrix.M43 }
    };

    static SkeletonAsset CreateSkeleton(Bone[] p_Bones)
    {
        if (p_Bones.Length + HelperCount > byte.MaxValue)
            throw new InvalidDataException("A model skeleton needs two helper bones and at most 253 user bones.");

        var s_Skeleton = new SkeletonAsset
        {
            BoneNames = ["Reference", "AITrajectory"],
            Hierarchy = [-1, 0],
            LocalPose = [Partitions.Identity(), Partitions.Identity()],
            ModelPose = [Partitions.Identity(), Partitions.Identity()]
        };
        var s_Inverse = new List<Matrix4x4> { Matrix4x4.Identity, Matrix4x4.Identity };
        foreach (var s_Bone in p_Bones)
        {
            var s_Name = s_Bone.ExportName;
            var s_Parent = s_Bone.Parent + HelperCount;
            if (string.IsNullOrEmpty(s_Name) || s_Name.Length > 252 || s_Name.Any(c => !char.IsAscii(c) || c == '\0') ||
                s_Skeleton.BoneNames.Contains(s_Name, StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException($"Invalid or duplicate joint name '{s_Name}'.");
            if (s_Parent < 1 || s_Parent >= s_Inverse.Count || s_Bone.Bind.Length != 16)
                throw new InvalidDataException($"Invalid parent order or bind matrix for {s_Name}.");

            // Blender stores columns. System.Numerics uses row vectors, so multiply in reverse order.
            var b = s_Bone.Bind;
            var s_Model = new Matrix4x4(b[0], b[1], b[2], b[3], b[4], b[5], b[6], b[7],
                b[8], b[9], b[10], b[11], b[12], b[13], b[14], b[15]);
            if (!Matrix4x4.Invert(s_Model, out var s_InverseBind))
                throw new InvalidDataException($"Singular bind matrix for {s_Name}.");
            s_Skeleton.BoneNames.Add(s_Name);
            s_Skeleton.Hierarchy.Add(s_Parent);
            s_Skeleton.ModelPose.Add(Transform(s_Model));
            s_Skeleton.LocalPose.Add(Transform(s_Model * s_Inverse[s_Parent]));
            s_Inverse.Add(s_InverseBind);
        }
        return s_Skeleton;
    }

    static void BindPrefab(Asset p_Asset, DatabasePartition p_Partition, DatabasePartition p_Set,
        SkeletonAsset p_Skeleton)
    {
        // Keep both entities on the bus that the mod initializes and destroys.
        var s_Object = (ObjectBlueprint)p_Partition.InstanceMap[p_Partition.PrimaryInstanceGuid];
        var s_Prefab = new SpatialPrefabBlueprint { Name = s_Object.Name };
        p_Partition.InstanceMap[p_Partition.PrimaryInstanceGuid] = s_Prefab;
        var s_AnimationId = Partitions.Id(p_Asset, "Prefab/animation");
        p_Partition.InstanceMap.Add(s_AnimationId, new ModelAnimationEntityData
        {
            IndexInBlueprint = 1,
            IsPropertyConnectionTarget = 3,
            AnimationSet = new(p_Set.PartitionGuid, p_Set.PrimaryInstanceGuid),
            Realm = Realm.Realm_Client,
            AnimationEntitySpace = Partitions.Identity(),
            TrajectoryBoneName = "AITrajectory",
            RootMeshBoneName = p_Skeleton.BoneNames[HelperCount],
            ExternalTime = -1,
            AutoStart = true,
            Looping = true,
            ResetAfterStop = true,
            DisableCulling = true
        });
        s_Prefab.Objects.Add(s_Object.Object);
        s_Prefab.Objects.Add(new CtrRef<GameObjectData>(p_Partition.PartitionGuid, s_AnimationId));
        s_Prefab.LinkConnections.Add(new LinkConnection
        {
            Source = new(p_Partition.PartitionGuid, s_AnimationId),
            Target = new(p_Partition.PartitionGuid, Partitions.Id(p_Asset, "entity")),
            SourceFieldId = 453968090 // fieldhash_SkinnedModel
        });
    }
}
