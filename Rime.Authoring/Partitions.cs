using System.Security.Cryptography;
using System.Text;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace Rime.Authoring;

internal static class Partitions
{
    internal const string Shader = "Objects/CatwalkSystem_01/CWS_Material_01";

    internal static GUID Id(Asset p_Asset, string p_Key)
    {
        var s_Hash = SHA256.HashData(Encoding.UTF8.GetBytes($"rime/{p_Asset.Id}/{p_Key}"));
        return new Guid(s_Hash.AsSpan(0, 16));
    }

    public static DatabasePartition Mesh(Asset p_Asset, MeshSetModel p_Mesh)
    {
        var s_Partition = new DatabasePartition
        {
            Name = p_Mesh.Name.ToLowerInvariant(),
            PartitionGuid = Id(p_Asset, "mesh"),
            PrimaryInstanceGuid = Id(p_Asset, "rigid")
        };
        MeshAsset s_Mesh = p_Mesh.Kind switch
        {
            MeshKind.Skinned => new SkinnedMeshAsset(),
            MeshKind.Composite => new CompositeMeshAsset(),
            _ => new RigidMeshAsset()
        };
        s_Mesh.Name = p_Mesh.Name;
        s_Mesh.NameHash = p_Mesh.NameHash;
        s_Mesh.LodGroup = new(new GUID("64991a4a-4c5e-11de-b1f5-fe435f0a1d8f"), new GUID("6f61313b-c996-c1cb-ce6f-34392f6cc1e1"));
        s_Mesh.LodScale = 1;
        s_Mesh.CullScale = 1;
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, s_Mesh);
        foreach (var s_Material in p_Asset.Materials)
        {
            var s_Id = Id(p_Asset, "material/" + s_Material.Id);
            var s_Instance = new MeshMaterial();
            Materials.Configure(p_Asset, s_Material, s_Instance);
            s_Partition.InstanceMap.Add(s_Id, s_Instance);
            s_Mesh.Materials.Add(new CtrRef<MeshMaterial>(s_Partition.PartitionGuid, s_Id));
        }
        return s_Partition;
    }

    internal static LinearTransform Identity() => new()
    {
        right = new Vec3 { x = 1 },
        up = new Vec3 { y = 1 },
        forward = new Vec3 { z = 1 }
    };

    public static DatabasePartition Model(Asset p_Asset, DatabasePartition p_Mesh, string p_PhysicsName)
    {
        var s_Object = new ObjectBlueprint { Name = p_Asset.Name };
        var s_Partition = new DatabasePartition
        {
            Name = p_Asset.Name.ToLowerInvariant(),
            PartitionGuid = Id(p_Asset, "model"),
            PrimaryInstanceGuid = Id(p_Asset, "blueprint")
        };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, s_Object);

        CtrRef<T> Add<T>(string p_Key, DataContainer p_Instance) where T : DataContainer
        {
            var s_Id = Id(p_Asset, p_Key);
            s_Partition.InstanceMap.Add(s_Id, p_Instance);
            return new CtrRef<T>(s_Partition.PartitionGuid, s_Id);
        }

        GamePhysicsEntityData s_Entity;
        var s_Breakable = PhysicsAssets.IsBreakable(p_Asset);
        if (s_Breakable)
        {
            s_Object.NeedNetworkId = true;
            var s_Count = p_Asset.Parts.Length;
            s_Entity = new BreakableModelEntityData
            {
                Mesh = new(p_Mesh.PartitionGuid, p_Mesh.PrimaryInstanceGuid),
                Transform = Identity(),
                Enabled = true,
                IsEventConnectionTarget = 2,
                IsPropertyConnectionTarget = 2,
                RuntimeComponentCount = checked((sbyte)(s_Count + 1)),
                DecalVolumeScaleFactor = 2
            };
            for (var i = 0; i < s_Count; i++)
            {
                var s_Part = p_Asset.Parts[i];
                var s_Fixed = PhysicsAssets.IsFixed(p_Asset, s_Part);
                s_Entity.Components.Add(Add<GameObjectData>("part/" + s_Part.Id, new BreakablePartComponentData
                {
                    Transform = Identity(),
                    IndexInBlueprint = (ushort)(i + 1),
                    IsEventConnectionTarget = 3,
                    IsPropertyConnectionTarget = 3,
                    PartIndex = (uint)i,
                    ConnectivityType = DestructionConnectivityType.DestructionConnectivityType_Full,
                    Fixed = s_Fixed,
                    HealthPercentage = 100,
                    Collapsable = !s_Fixed
                }));
            }
            s_Entity.Components.Add(Add<GameObjectData>("controller", new BreakableControllerComponentData
            {
                Transform = Identity(),
                IndexInBlueprint = (ushort)(s_Count + 1),
                IsEventConnectionTarget = 3,
                IsPropertyConnectionTarget = 3,
                BreakablePartCount = (uint)s_Count,
                NetworkIdCount = (uint)(2 + 2 * s_Count)
            }));
        }
        else
        {
            var s_Static = new StaticModelEntityData
            {
                Mesh = new(p_Mesh.PartitionGuid, p_Mesh.PrimaryInstanceGuid),
                Transform = Identity(),
                Enabled = true,
                Visible = true,
                IsEventConnectionTarget = 2,
                IsPropertyConnectionTarget = 2,
                RuntimeComponentCount = 1,
                PhysicsPartInfos = [new PhysicsPartInfo()]
            };
            s_Static.NetworkInfo.PartNetworkIdRanges.Add(new IndexRange { First = uint.MaxValue, Last = uint.MaxValue });
            if (p_Asset.Bones?.Length > 0)
                Animation.Bind(p_Asset, s_Static);
            s_Entity = s_Static;
            var s_Part = new PartComponentData
            {
                Transform = Identity(),
                IndexInBlueprint = 1,
                IsEventConnectionTarget = 3,
                IsPropertyConnectionTarget = 3,
                IsNetworkable = true
            };
            s_Entity.Components.Add(Add<GameObjectData>("component", s_Part));
            s_Part.HealthStates.Add(Add<HealthStateData>("health", new HealthStateData
            {
                Health = 100,
                PhysicsEnabled = true,
                CanSupportOtherParts = true
            }));
        }

        s_Object.Object = Add<GameObjectData>("entity", s_Entity);
        if (PhysicsAssets.HasCollision(p_Asset))
        {
            var s_Physics = new PhysicsEntityData
            {
                IndexInBlueprint = ushort.MaxValue,
                EncapsulatePartsInLists = s_Breakable,
                IsEventConnectionTarget = 3,
                IsPropertyConnectionTarget = 3,
                InertiaModifier = new Vec3 { x = 1, y = 1, z = 1 },
                Mass = -1, Restitution = -1, Friction = -1,
                AngularVelocityDamping = -1, LinearVelocityDamping = -1
            };
            s_Physics.ScaledAssets.Add(Add<HavokAsset>("havok", new HavokAsset { Name = p_PhysicsName, Scale = 1 }));
            s_Physics.RigidBodies.Add(Add<RigidBodyData>("body", new RigidBodyData
            {
                MotionType = RigidBodyMotionType.RigidBodyMotionType_Fixed,
                Friction = 0.5f,
                Restitution = 0.4f,
                InertiaModifier = new Vec3 { x = 1, y = 1, z = 1 },
                AngularVelocityDamping = -1,
                LinearVelocityDamping = -1
            }));
            s_Entity.PhysicsData = Add<PhysicsEntityData>("physics", s_Physics);
        }
        return s_Partition;
    }

    public static byte[] Encode(DatabasePartition p_Partition)
    {
        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        new EbxWriter().Serialize(s_Writer, p_Partition);
        return s_Stream.ToArray();
    }
}
