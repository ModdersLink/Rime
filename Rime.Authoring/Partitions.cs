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

    static GUID Id(Asset p_Asset, string p_Key)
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
        var s_Mesh = new RigidMeshAsset
        {
            Name = p_Mesh.Name,
            NameHash = p_Mesh.NameHash,
            LodGroup = new(new GUID("64991a4a-4c5e-11de-b1f5-fe435f0a1d8f"), new GUID("6f61313b-c996-c1cb-ce6f-34392f6cc1e1")),
            LodScale = 1,
            CullScale = 1
        };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, s_Mesh);
        foreach (var s_Material in p_Asset.Materials)
        {
            var s_Id = Id(p_Asset, "material/" + s_Material.Id);
            var s_Color = p_Asset.Editor?.Colors?.GetValueOrDefault(s_Material.Id) ?? s_Material.Color;
            if (s_Color.Length < 3)
                throw new InvalidDataException($"Missing color for {s_Material.Name}.");

            var s_Instance = new MeshMaterial();
            s_Instance.Shader.Shader = new(new GUID("03b9c9cf-65c3-11e0-8e8e-a8167079b429"), new GUID("6c70f451-129e-f3fd-4afb-82e81388d5a8"));
            s_Instance.Shader.VectorParameters.Add(new VectorShaderParameter
            {
                ParameterName = "Color",
                ParameterType = ShaderParameterType.ShaderParameterType_Color,
                Value = new Vec4 { x = s_Color[0], y = s_Color[1], z = s_Color[2], w = s_Color.Length > 3 ? s_Color[3] : 1 }
            });
            s_Partition.InstanceMap.Add(s_Id, s_Instance);
            s_Mesh.Materials.Add(new CtrRef<MeshMaterial>(s_Partition.PartitionGuid, s_Id));
        }
        return s_Partition;
    }

    static LinearTransform Identity() => new()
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

        var s_Entity = new StaticModelEntityData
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
        s_Entity.NetworkInfo.PartNetworkIdRanges.Add(new IndexRange { First = uint.MaxValue, Last = uint.MaxValue });
        s_Object.Object = Add<GameObjectData>("entity", s_Entity);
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

        if (p_Asset.Colliders.Length != 0)
        {
            var s_Physics = new PhysicsEntityData
            {
                IndexInBlueprint = ushort.MaxValue,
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
