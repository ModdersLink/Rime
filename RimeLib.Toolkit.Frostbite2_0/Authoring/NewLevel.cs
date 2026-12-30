using System.Text;
using Rime.Serialization.Types;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// A new Battlefield 3 level: the settings and the light of a level of the game, without anything that stands on it.
/// </summary>
public class NewLevel : INewLevel
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    const string c_Inclusion = "levellayerinclusion";
    const string c_Environment = "levels/mp_018/lighting/ve_mp018_night";

    /// <summary>Degrees the sky and its sun are turned, so that the sun stands beside the line between the two bases.</summary>
    const float c_SkyTurn = 90;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public NewLevelTemplate Template { get; } = new("levels/mp_012/mp_012", "levels/mp_012/terrain/mp_012",
        Named: ["systems/terrain/grey50percentrgb", "systems/terrain/grey50percentdxt1", "systems/terrain/noisetexture2d", "systems/decalvolume/projectionidlookup"],
        Superbundles: ["win32/globals", "win32/weapons"],
        Weapons: ["animations/antanimations/", "weapon_shaderstateassets/"],
        Bundles: ["Settings_Win32", "GameConfigLight_Win32", "UiPlaying", "UiEndOfRound", "UiPreEndOfRound", "UiLoadingMp", "UiLoadingSp", "Loading_Music"]);

    public GeneratedResource Terrain(string p_Terrain) =>
        new(p_Terrain.ToLowerInvariant(), Encoding.ASCII.GetBytes(p_Terrain + ".StreamingTree\0"), ResourceType.Terrain, null);

    public IReadOnlyList<DatabasePartitionBase> Partitions(NewLevelParts p_Parts)
    {
        var s_Terrain = Partition(p_Parts, "terrain", s_Types.CreateEmpty<ITerrainData>(p_New => p_New.Name = p_Parts.Terrain));
        var s_Ground = Ground(p_Parts, s_Terrain);
        var s_Environment = Moved(p_Parts, "environment", p_Parts.Environment, p_Parts.Open(c_Environment));
        var s_Light = s_Environment.Instances.OfType<IOutdoorLightComponentData>().Single();
        s_Light.SunRotationX += c_SkyTurn;
        // The only light in the shade without Enlighten, black on Kharg Island. A wall in the shade gets 5.5 % of the sun,
        // stock day maps with Enlighten have 4 to 7 %.
        s_Light.SkyColor = new Vec3 { x = 0.095f, y = 0.095f, z = 0.11f };
        s_Light.GroundColor = new Vec3 { x = 0.105f, y = 0.08f, z = 0.06f };
        s_Environment.Instances.OfType<ISkyComponentData>().Single().PanoramicRotation += c_SkyTurn / 360;

        return
        [
            Level(p_Parts, s_Ground, s_Environment),
            s_Ground,
            s_Terrain,
            Partition(p_Parts, "terrain streaming tree", s_Types.CreateEmpty<ITerrainStreamingTreeAsset>(p_New => p_New.Name = p_Parts.Terrain + ".StreamingTree")),
            Partition(p_Parts, "terrain decals", s_Types.CreateEmpty<ITerrainDecalsData>(p_New => p_New.Name = p_Parts.Terrain + ".Decals")),
            s_Environment,
        ];
    }

    /// <summary>The template level with the ground, the light and the sub-worlds as its only objects.</summary>
    DatabasePartitionBase Level(NewLevelParts p_Parts, DatabasePartitionBase p_Ground, DatabasePartitionBase p_Environment)
    {
        var s_Partition = Moved(p_Parts, "level", p_Parts.Name, p_Parts.Open(Template.Level));
        var s_Level = (ILevelData)s_Partition.PrimaryInstance;
        var s_Criterion = ((IWorldPartInclusion)p_Parts.Open(c_Inclusion).PrimaryInstance).Criteria[0];
        var s_Objects = new List<(string Key, IReferenceObjectData Object)>
        {
            ("ground reference", s_Types.CreateEmpty<IWorldPartReferenceObjectData>(p_New => p_New.Blueprint = To<IBlueprint>(p_Ground))),
            ("environment reference", s_Types.CreateEmpty<IVisualEnvironmentReferenceObjectData>(p_New => { p_New.Blueprint = To<IBlueprint>(p_Environment); p_New.Priority = 2001; })),
        };
        var s_Added = new List<DataContainerBase>();

        foreach (var s_Part in p_Parts.World?.Instances.OfType<IWorldPartData>() ?? [])
            s_Objects.Add((s_Part.Name + " reference", s_Types.CreateEmpty<IWorldPartReferenceObjectData>(p_New => p_New.Blueprint = new SharedRef<IBlueprint>(p_Parts.World!.PartitionGuid, ((DataContainerBase)s_Part).InstanceId))));

        foreach (var s_SubWorld in p_Parts.SubWorlds)
        {
            var s_Setting = Named(p_Parts, s_SubWorld.Mode + "/inclusion setting", s_Types.CreateEmpty<ISubWorldInclusionSetting>(p_New =>
            {
                p_New.Criterion = new SharedRef<ISubWorldInclusionCriterion>(s_Criterion.PartitionGuid, s_Criterion.InstanceId);
                p_New.EnabledOptions = [s_SubWorld.Mode!];
            }));
            var s_Settings = Named(p_Parts, s_SubWorld.Mode + "/inclusion settings", s_Types.CreateEmpty<ISubWorldInclusionSettings>(p_New =>
            {
                p_New.Settings = [new SharedRef<ISubWorldInclusionSetting>(s_Partition.PartitionGuid, ((DataContainerBase)s_Setting).InstanceId)];
            }));
            s_Added.AddRange([(DataContainerBase)s_Setting, (DataContainerBase)s_Settings]);

            s_Objects.Add((s_SubWorld.Mode + "/reference", s_Types.CreateEmpty<ISubWorldReferenceObjectData>(p_New =>
            {
                p_New.BundleName = s_SubWorld.Bundle;
                p_New.InclusionSettings = new SharedRef<ISubWorldInclusionSettings>(s_Partition.PartitionGuid, ((DataContainerBase)s_Settings).InstanceId);
                p_New.AutoLoad = true;
                p_New.IsWin32SubLevel = true;
                p_New.IsXenonSubLevel = true;
                p_New.IsPs3SubLevel = true;
                p_New.StreamRealm = StreamRealm.StreamRealm_Both;
            })));
        }

        s_Level.Name = p_Parts.Name;
        s_Level.LevelDescription.Name = p_Parts.Title;
        ClearMinimap(s_Partition.Instances.OfType<IUILevelDescriptionComponent>().Single().MinimapData, p_Parts);
        s_Level.WorldSizeXZ = System.Math.Max(s_Level.WorldSizeXZ, p_Parts.TerrainSize);
        s_Level.EnlightenShaderDatabase = new SharedRef<IEnlightenShaderDatabaseAsset>();
        s_Level.PropertyConnections.Clear();
        s_Level.LinkConnections.Clear();
        s_Level.EventConnections.Clear();
        s_Level.Objects.Clear();

        // The registry of the content is derived when the bundle has it.
        var s_Registry = Named(p_Parts, "registry", s_Types.CreateEmpty<IRegistryContainer>());
        s_Level.RegistryContainer = new SharedRef<IRegistryContainer>(s_Partition.PartitionGuid, ((DataContainerBase)s_Registry).InstanceId);
        s_Added.Add((DataContainerBase)s_Registry);

        foreach (var (s_Key, s_Object) in s_Objects)
        {
            Named(p_Parts, s_Key, s_Object);
            s_Object.BlueprintTransform = LevelComposer.Identity();
            s_Object.CastSunShadowEnable = true;
            s_Object.IndexInBlueprint = (ushort)s_Level.Objects.Count;
            s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
            s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
            s_Level.Objects.Add(new SharedRef<IGameObjectData>(s_Partition.PartitionGuid, ((DataContainerBase)s_Object).InstanceId));
            s_Added.Add((DataContainerBase)s_Object);
        }

        // The objects of the world parts are numbered after the level's own.
        foreach (var (s_Object, i) in p_Ground.Instances.Concat(p_Parts.World?.Instances ?? []).OfType<IGameObjectData>().Select((p_O, i) => (p_O, i)))
            s_Object.IndexInBlueprint = (ushort)(s_Objects.Count + i);

        return Reached(s_Partition, s_Added);
    }

    /// <summary>Takes the pictures of the template's own ground out. The minimap then shows the icons alone.</summary>
    static void ClearMinimap(IUIMinimapData p_Minimap, NewLevelParts p_Parts)
    {
        p_Minimap.WorldCenter = new Vec2();
        p_Minimap.WorldSize = p_Parts.MinimapSize;
        p_Minimap.DetailTexture = AssetIds.Reference<ITextureAsset>(p_Parts.Minimap.Photo);
        p_Minimap.DetailTextureTint = new Vec4();
        p_Minimap.Detail.DistanceField = AssetIds.Reference<IUIDistanceFieldAsset>(p_Parts.Minimap.Houses);
        p_Minimap.Vegetation.DistanceField = AssetIds.Reference<IUIDistanceFieldAsset>(p_Parts.Minimap.Roads);
    }

    static DatabasePartitionBase Ground(NewLevelParts p_Parts, DatabasePartitionBase p_Terrain)
    {
        var s_Terrain = Named(p_Parts, "terrain entity", s_Types.CreateEmpty<ITerrainEntityData>(p_New =>
        {
            p_New.Transform = LevelComposer.Identity();
            ((IGameEntityData)p_New).Enabled = true;
            p_New.Visible = true;
            p_New.TerrainAsset = To<ITerrainData>(p_Terrain);
            p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
            p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
        }));
        var s_Part = s_Types.CreateEmpty<IWorldPartData>(p_New => { p_New.Name = p_Parts.Name + "/Ground"; p_New.Enabled = true; });
        s_Part.Objects.Add(new SharedRef<IGameObjectData>(AssetIds.For(p_Parts.Id, "ground"), ((DataContainerBase)s_Terrain).InstanceId));

        return Partition(p_Parts, "ground", s_Part, (DataContainerBase)s_Terrain);
    }

    /// <summary>A partition with the name of its primary asset. Its identifiers derive from the project's and the key.</summary>
    static DatabasePartitionBase Partition(NewLevelParts p_Parts, string p_Key, IAsset p_Primary, params DataContainerBase[] p_Others)
    {
        Named(p_Parts, p_Key + "/asset", p_Primary);
        return new EbxTypeLibrary().CreatePartition(p_Primary.Name.ToLowerInvariant(), AssetIds.For(p_Parts.Id, p_Key), Id((DataContainerBase)p_Primary), [(DataContainerBase)p_Primary, ..p_Others]);
    }

    /// <summary>A partition of the game as a partition of the level. The instances keep their identifiers.</summary>
    static DatabasePartitionBase Moved(NewLevelParts p_Parts, string p_Key, string p_Name, DatabasePartitionBase p_Partition) =>
        Moved(AssetIds.For(p_Parts.Id, p_Key), p_Name, p_Partition);

    internal static DatabasePartitionBase Moved(GUID p_Guid, string p_Name, DatabasePartitionBase p_Partition)
    {
        foreach (var s_Reference in p_Partition.Instances.SelectMany(PartitionConversion.References).Where(p_R => p_R.PartitionGuid == p_Partition.PartitionGuid))
            s_Reference.SetValue(p_Guid, s_Reference.InstanceId);
        ((IAsset)p_Partition.PrimaryInstance).Name = p_Name;

        return new EbxTypeLibrary().CreatePartition(p_Name.ToLowerInvariant(), p_Guid, Id(p_Partition.PrimaryInstance), p_Partition.Instances.ToList());
    }

    /// <summary>The partition with more instances and without those its primary instance no longer leads to.</summary>
    internal static DatabasePartitionBase Reached(DatabasePartitionBase p_Partition, IEnumerable<DataContainerBase> p_Added)
    {
        var s_Instances = p_Partition.Instances.Concat(p_Added).ToDictionary(p_I => p_I.InstanceId);
        var s_Kept = new List<DataContainerBase>();
        var s_Pending = new Queue<DataContainerBase>([p_Partition.PrimaryInstance]);

        while (s_Pending.TryDequeue(out var s_Instance))
        {
            if (!s_Instances.Remove(s_Instance.InstanceId))
                continue;

            s_Kept.Add(s_Instance);
            foreach (var s_Reference in PartitionConversion.References(s_Instance).Where(p_R => p_R.PartitionGuid == p_Partition.PartitionGuid))
            {
                if (s_Instances.TryGetValue(s_Reference.InstanceId, out var s_Next))
                    s_Pending.Enqueue(s_Next);
            }
        }

        return new EbxTypeLibrary().CreatePartition(p_Partition.Name, p_Partition.PartitionGuid, Id(p_Partition.PrimaryInstance), s_Kept);
    }

    static T Named<T>(NewLevelParts p_Parts, string p_Key, T p_Instance) where T : class
    {
        ((DataContainerBase)(object)p_Instance).InstanceId = new DataContainerId.Guid(AssetIds.For(p_Parts.Id, p_Key));
        return p_Instance;
    }

    static SharedRef<T> To<T>(DatabasePartitionBase p_Partition) where T : class => new(p_Partition.PartitionGuid, p_Partition.PrimaryInstance.InstanceId);

    static GUID Id(DataContainerBase p_Instance) => ((DataContainerId.Guid)p_Instance.InstanceId).Id;
}
