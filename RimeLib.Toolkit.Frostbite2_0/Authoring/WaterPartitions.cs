using fb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Texture.Frostbite2_0;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public class WaterPartitions : IWaterPartitions
{
    const ushort c_NoIndex = ushort.MaxValue;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public string PhysicsName(string p_Name) => p_Name + "_physics_win32";

    public string MeshName(string p_Name) => p_Name + "_mesh";

    static GUID Id(string p_Name, string p_Key) => AssetIds.For(p_Name, p_Key);

    static DatabasePartition Partition(string p_Name, DataContainer p_Root)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = Id(p_Name, "partition"), PrimaryInstanceGuid = Id(p_Name, "root") };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, p_Root);
        return s_Partition;
    }

    static CtrRef<T> Add<T>(DatabasePartition p_Partition, string p_Key, T p_Instance) where T : DataContainer
    {
        var s_Id = Id(p_Partition.Name, p_Key);
        p_Partition.InstanceMap.Add(s_Id, p_Instance);
        return new CtrRef<T>(p_Partition.PartitionGuid, s_Id);
    }

    public PartitionData Look(string p_Name) =>
        AssetPartitions.Encode(Partition(p_Name, new ShaderGraph { Name = p_Name, MaxSubMaterialCount = 1, GammaCorrectionEnable = true }));

    public TextureData CopyTexture(IEngineMounter p_Mounter, string p_Texture, string p_Name)
    {
        if (!p_Mounter.TryGetResource(p_Texture, out var s_Header) ||
            p_Mounter.ReadChunk(new TextureConverter().GetTextureChunkId(s_Header.FirstVariant)) is not { } s_Chunk)
            throw new BuildException(BuildError.DependencyMissing, $"The game has no texture {p_Texture}.", Field: "waterLook");

        var s_Image = new TextureCodec().Decode(p_Texture, s_Header.FirstVariant.ReadAll(), s_Chunk);
        s_Image.ChunkId = Id(p_Name, "chunk");
        return AssetPartitions.Texture(Partition(p_Name, new TextureAsset { Name = p_Name }), s_Image);
    }

    public IReadOnlyList<PartitionData> Water(string p_Name, IReadOnlyList<string> p_Looks)
    {
        var s_Root = new SubWorldData { Name = p_Name };
        var s_Partition = Partition(p_Name, s_Root);

        // The engine finds the physics resource by the name of the asset.
        var s_Asset = Add(s_Partition, "asset", new WaterAsset { Name = PhysicsName(p_Name) });
        s_Root.Objects.Add(Object("physics", new WaterEntityData { Transform = LevelComposer.Identity(), Enabled = true, Asset = s_Asset }));

        if (p_Looks.Count == 0)
            return [AssetPartitions.Encode(s_Partition)];

        var s_MeshName = MeshName(p_Name);
        var s_Mesh = new RigidMeshAsset { Name = s_MeshName, NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_MeshName), LodScale = 1, CullScale = 1 };
        var s_MeshPartition = Partition(s_MeshName, s_Mesh);
        // The values that a new group has in the game. The mesh has one level of detail, so only CullScreenArea counts.
        s_Mesh.LodGroup = Add(s_MeshPartition, "lodGroup", new MeshLodGroup
        {
            Name = s_MeshName + "/lodgroup",
            Lod1Distance = 50,
            Lod2Distance = 100,
            Lod3Distance = 150,
            Lod4Distance = 200,
            Lod5Distance = 250,
            CullScreenArea = 0.02f
        });
        var s_MeshReference = new CtrRef<MeshAsset>(s_MeshPartition.PartitionGuid, s_MeshPartition.PrimaryInstanceGuid);
        var s_Variation = new MeshVariationDatabaseEntry { Mesh = s_MeshReference };

        foreach (var s_Look in p_Looks)
        {
            var s_Material = new MeshMaterial();
            s_Material.Shader.Shader = new(Id(s_Look, "partition"), Id(s_Look, "root"));
            var s_Reference = Add(s_MeshPartition, "material/" + s_Look, s_Material);
            s_Mesh.Materials.Add(s_Reference);
            s_Variation.Materials.Add(new MeshVariationDatabaseMaterial { Material = s_Reference });
        }

        var s_Variations = new MeshVariationDatabase { Name = p_Name + "/meshvariationdb_win32" };
        var s_VariationPartition = Partition(s_Variations.Name, s_Variations);
        s_Variations.Entries.Add(Add(s_VariationPartition, "entry", s_Variation));
        s_Root.Objects.Add(Object("model", new MeshProxyEntityData { Transform = LevelComposer.Identity(), Mesh = s_MeshReference }));

        return [AssetPartitions.Encode(s_Partition), AssetPartitions.Encode(s_MeshPartition), AssetPartitions.Encode(s_VariationPartition)];

        CtrRef<GameObjectData> Object(string p_Key, GameObjectData p_Object)
        {
            p_Object.IndexInBlueprint = c_NoIndex;
            p_Object.IsEventConnectionTarget = 3;
            p_Object.IsPropertyConnectionTarget = 3;
            return Add(s_Partition, p_Key, p_Object);
        }
    }
}
