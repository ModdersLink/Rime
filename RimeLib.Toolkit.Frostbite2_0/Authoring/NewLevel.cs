using System.Text;
using fb;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// A new Battlefield 3 level: the settings and the light of a level of the game, without anything that stands on it.
/// </summary>
public class NewLevel : INewLevel
{
    const string c_Inclusion = "levellayerinclusion";
    const string c_Environment = "levels/mp_018/lighting/ve_mp018_night";

    /// <summary>The environment of a level that is given its light: that of a clear day, for its bloom, flares and wind.</summary>
    const string c_Daylight = "levels/mp_012/lighting/ve_mp_012";

    /// <summary>Degrees the sky and its sun are turned, so that the sun stands beside the line between the two bases.</summary>
    const float c_SkyTurn = 90;

    /// <summary>
    /// How much brighter the shade is than the sky box of the template, which is meant for light that is baked with its bounces.
    /// Estimated, not measured: upwards the shade then has about a tenth of the sun's light, somewhat less than on a clear day.
    /// </summary>
    const float c_ShadeScale = 3;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public NewLevelTemplate Template { get; } = new("levels/mp_012/mp_012", "levels/mp_012/terrain/mp_012",
        Named: ["systems/terrain/grey50percentrgb", "systems/terrain/grey50percentdxt1", "systems/terrain/noisetexture2d", "systems/decalvolume/projectionidlookup"],
        Superbundles: ["win32/globals", "win32/weapons"],
        Weapons: ["animations/antanimations/", "weapon_shaderstateassets/"],
        // The scenes, faces and voices of the campaign and of co-op take 320 MB, and the game's own multiplayer levels lack them.
        Unused: ["animations/antanimations/b_sp", "animations/antanimations/b_coop", "animations/antanimations/b_faceposer_sp", "animations/antanimations/b_vo_"],
        Bundles: ["Settings_Win32", "GameConfigLight_Win32", "UiPlaying", "UiEndOfRound", "UiPreEndOfRound", "UiLoadingMp", "UiLoadingSp", "Loading_Music"]);

    public GeneratedResource Terrain(string p_Terrain) =>
        new(p_Terrain.ToLowerInvariant(), Encoding.ASCII.GetBytes(p_Terrain + ".StreamingTree\0"), ResourceType.Terrain, null);

    public IReadOnlyList<DatabasePartitionBase> Partitions(NewLevelParts p_Parts)
    {
        var s_Terrain = Partition(p_Parts, "terrain", new TerrainData { Name = p_Parts.Terrain });
        var s_Ground = Ground(p_Parts, s_Terrain);
        var s_Environment = Moved(p_Parts, "environment", p_Parts.Environment, p_Parts.Open(p_Parts.HasLight ? c_Daylight : c_Environment));
        if (!p_Parts.HasLight)
        {
            var s_Light = s_Environment.Instances.OfType<OutdoorLightComponentData>().Single();
            s_Light.SunRotationX += c_SkyTurn;
            // Without baked light the shade is lit by these two colours alone, and the template leaves them black.
            var s_Baked = s_Environment.Instances.OfType<EnlightenComponentData>().Single();
            s_Light.SkyColor = Scaled(s_Baked.SkyBoxSkyColor);
            s_Light.GroundColor = Scaled(s_Baked.SkyBoxGroundColor);
            s_Baked.Enable = false;
            s_Environment.Instances.OfType<SkyComponentData>().Single().PanoramicRotation += c_SkyTurn / 360;
        }

        return
        [
            Level(p_Parts, s_Ground, s_Environment),
            s_Ground,
            s_Terrain,
            Partition(p_Parts, "terrain streaming tree", new TerrainStreamingTreeAsset { Name = p_Parts.Terrain + ".StreamingTree" }),
            Partition(p_Parts, "terrain decals", new TerrainDecalsData { Name = p_Parts.Terrain + ".Decals" }),
            s_Environment,
        ];
    }

    /// <summary>The template level with the ground, the light and the game modes as its only objects.</summary>
    static Vec3 Scaled(Vec3 p_Color) => new() { x = p_Color.x * c_ShadeScale, y = p_Color.y * c_ShadeScale, z = p_Color.z * c_ShadeScale };

    DatabasePartitionBase Level(NewLevelParts p_Parts, DatabasePartitionBase p_Ground, DatabasePartitionBase p_Environment)
    {
        var s_Partition = Moved(p_Parts, "level", p_Parts.Name, p_Parts.Open(Template.Level));
        var s_Level = (LevelData)s_Partition.PrimaryInstance;
        var s_Criterion = ((WorldPartInclusion)p_Parts.Open(c_Inclusion).PrimaryInstance).Criteria[0];
        var s_Objects = new List<(string Key, ReferenceObjectData Object)>
        {
            ("ground reference", new WorldPartReferenceObjectData { Blueprint = To<Blueprint>(p_Ground) }),
            ("environment reference", new VisualEnvironmentReferenceObjectData { Blueprint = To<Blueprint>(p_Environment), Priority = 2001 }),
        };
        var s_Added = new List<DataContainerBase>();

        foreach (var s_Part in p_Parts.World?.Instances.OfType<WorldPartData>() ?? [])
            s_Objects.Add((s_Part.Name + " reference", new WorldPartReferenceObjectData { Blueprint = new CtrRef<Blueprint>(p_Parts.World!.PartitionGuid, s_Part.InstanceId) }));

        foreach (var s_Mode in p_Parts.Modes)
        {
            var s_Setting = Named(p_Parts, s_Mode.Mode + "/inclusion setting", new SubWorldInclusionSetting
            {
                Criterion = new CtrRef<SubWorldInclusionCriterion>(s_Criterion.PartitionGuid, s_Criterion.InstanceId),
                EnabledOptions = [s_Mode.Mode],
            });
            var s_Settings = Named(p_Parts, s_Mode.Mode + "/inclusion settings", new SubWorldInclusionSettings
            {
                Settings = [new CtrRef<SubWorldInclusionSetting>(s_Partition.PartitionGuid, s_Setting.InstanceId)],
            });
            s_Added.AddRange([s_Setting, s_Settings]);

            s_Objects.Add((s_Mode.Mode + "/reference", new SubWorldReferenceObjectData
            {
                BundleName = s_Mode.Bundle,
                InclusionSettings = new CtrRef<SubWorldInclusionSettings>(s_Partition.PartitionGuid, s_Settings.InstanceId),
                AutoLoad = true,
                IsWin32SubLevel = true,
                IsXenonSubLevel = true,
                IsPs3SubLevel = true,
                StreamRealm = StreamRealm.StreamRealm_Both,
            }));
        }

        s_Level.Name = p_Parts.Name;
        s_Level.LevelDescription.Name = p_Parts.Title;
        ClearMinimap(s_Partition.Instances.OfType<UILevelDescriptionComponent>().Single().MinimapData, p_Parts);
        s_Level.WorldSizeXZ = System.Math.Max(s_Level.WorldSizeXZ, p_Parts.TerrainSize);
        s_Level.EnlightenShaderDatabase = new CtrRef<EnlightenShaderDatabaseAsset>();
        s_Level.PropertyConnections.Clear();
        s_Level.LinkConnections.Clear();
        s_Level.EventConnections.Clear();
        s_Level.Objects.Clear();

        // The registry of the content is derived when the bundle has it.
        var s_Registry = Named(p_Parts, "registry", new RegistryContainer());
        s_Level.RegistryContainer = new CtrRef<RegistryContainer>(s_Partition.PartitionGuid, s_Registry.InstanceId);
        s_Added.Add(s_Registry);

        foreach (var (s_Key, s_Object) in s_Objects)
        {
            Named(p_Parts, s_Key, s_Object);
            s_Object.BlueprintTransform = LevelComposer.Identity();
            s_Object.CastSunShadowEnable = true;
            s_Object.IndexInBlueprint = (ushort)s_Level.Objects.Count;
            s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
            s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
            s_Level.Objects.Add(new CtrRef<GameObjectData>(s_Partition.PartitionGuid, s_Object.InstanceId));
            s_Added.Add(s_Object);
        }

        // The objects of the world parts are numbered after the level's own.
        foreach (var (s_Object, i) in p_Ground.Instances.Concat(p_Parts.World?.Instances ?? []).OfType<GameObjectData>().Select((p_O, i) => (p_O, i)))
            s_Object.IndexInBlueprint = (ushort)(s_Objects.Count + i);

        return Reached(s_Partition, s_Added);
    }

    /// <summary>Takes the pictures of the template's own ground out. The minimap then shows the icons alone.</summary>
    static void ClearMinimap(UIMinimapData p_Minimap, NewLevelParts p_Parts)
    {
        p_Minimap.WorldCenter = new Vec2();
        p_Minimap.WorldSize = p_Parts.MinimapSize;
        if (p_Parts.Minimap is not { } s_Pictures)
        {
            p_Minimap.DetailTexture = new CtrRef<TextureAsset>();
            p_Minimap.Detail.DistanceField = new CtrRef<UIDistanceFieldAsset>();
            p_Minimap.Vegetation.DistanceField = new CtrRef<UIDistanceFieldAsset>();
            return;
        }

        p_Minimap.DetailTexture = AssetIds.Reference<TextureAsset>(s_Pictures.Photo);
        p_Minimap.DetailTextureTint = new Vec4();
        p_Minimap.Detail.DistanceField = AssetIds.Reference<UIDistanceFieldAsset>(s_Pictures.Houses);
        p_Minimap.Vegetation.DistanceField = AssetIds.Reference<UIDistanceFieldAsset>(s_Pictures.Roads);
    }

    static DatabasePartitionBase Ground(NewLevelParts p_Parts, DatabasePartitionBase p_Terrain)
    {
        var s_Terrain = Named(p_Parts, "terrain entity", new TerrainEntityData
        {
            Transform = LevelComposer.Identity(),
            Enabled = true,
            Visible = true,
            TerrainAsset = To<TerrainData>(p_Terrain),
            IsEventConnectionTarget = (sbyte)Realm.Realm_None,
            IsPropertyConnectionTarget = (sbyte)Realm.Realm_None,
        });
        var s_Part = new WorldPartData { Name = p_Parts.Name + "/Ground", Enabled = true };
        s_Part.Objects.Add(new CtrRef<GameObjectData>(AssetIds.For(p_Parts.Id, "ground"), s_Terrain.InstanceId));

        return Partition(p_Parts, "ground", s_Part, s_Terrain);
    }

    /// <summary>A partition with the name of its primary asset. Its identifiers derive from the project's and the key.</summary>
    static DatabasePartitionBase Partition(NewLevelParts p_Parts, string p_Key, Asset p_Primary, params DataContainerBase[] p_Others)
    {
        Named(p_Parts, p_Key + "/asset", p_Primary);
        return new EbxTypeLibrary().CreatePartition(p_Primary.Name.ToLowerInvariant(), AssetIds.For(p_Parts.Id, p_Key), Id(p_Primary), [p_Primary, ..p_Others]);
    }

    /// <summary>A partition of the game as a partition of the level. The instances keep their identifiers.</summary>
    static DatabasePartitionBase Moved(NewLevelParts p_Parts, string p_Key, string p_Name, DatabasePartitionBase p_Partition)
    {
        GUID s_Guid = AssetIds.For(p_Parts.Id, p_Key);
        foreach (var s_Reference in p_Partition.Instances.SelectMany(PartitionConversion.References).Where(p_R => p_R.PartitionGuid == p_Partition.PartitionGuid))
            s_Reference.SetValue(s_Guid, s_Reference.InstanceId);
        ((Asset)p_Partition.PrimaryInstance).Name = p_Name;

        return new EbxTypeLibrary().CreatePartition(p_Name.ToLowerInvariant(), s_Guid, Id(p_Partition.PrimaryInstance), p_Partition.Instances.ToList());
    }

    /// <summary>The partition with more instances and without those its primary instance no longer leads to.</summary>
    static DatabasePartitionBase Reached(DatabasePartitionBase p_Partition, IEnumerable<DataContainerBase> p_Added)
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

    static T Named<T>(NewLevelParts p_Parts, string p_Key, T p_Instance) where T : DataContainerBase
    {
        p_Instance.InstanceId = new DataContainerId.Guid(AssetIds.For(p_Parts.Id, p_Key));
        return p_Instance;
    }

    static CtrRef<T> To<T>(DatabasePartitionBase p_Partition) where T : DataContainerBase => new(p_Partition.PartitionGuid, p_Partition.PrimaryInstance.InstanceId);

    static GUID Id(DataContainerBase p_Instance) => ((DataContainerId.Guid)p_Instance.InstanceId).Id;
}
