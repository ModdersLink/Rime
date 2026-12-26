using System.Numerics;
using fb;
using RimeLib.Content.Building;
using RimeLib.Frostbite.Core;
using RimeLib.Math;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>Plays effects and sounds of the game where an imported level has some of the same kind.</summary>
public static class Ambience
{
    /// <summary>The field of a sound area with the shapes it is in: the hash of Geometry.</summary>
    const int c_Geometry = 838548383;

    /// <summary>Metres around the area of the game mode in which small effects are still seen.</summary>
    const float c_Seen = 300;

    /// <summary>From this size an effect is seen from anywhere.</summary>
    const int c_Large = 3;

    const string c_Sand = "fx/ambient/generic/wind/sand/fx_generic_sandmist_01_";
    const string c_Fire = "fx/ambient/generic/firesmoke/fire/generic/";
    const string c_FarFire = "fx/ambient/generic/firesmoke/fire/background/fx_amb_generic_fire_background_";
    const string c_Smoke = "fx/ambient/generic/firesmoke/smoke/smokepillars/";
    const string c_Litter = "fx/ambient/generic/debris/flyingtrash/";
    // Spread over 20 m with a tenth of the opacity. The game's soft mist is a dense white cloud of 4 m that glares on a dark level.
    const string c_Mist = "fx/ambient/levelspecific/mp_03/fx_amb_mp03_dustfog_m";
    const string c_Snow = "fx/ambient/generic/mist/fx_amb_mist_softmist_m";
    const string c_GroundSmoke = "fx/ambient/levelspecific/sp_03/fx_amb_sp03_dustfog_m";
    const string c_Leaves = "fx/ambient/generic/wind/vegitation/fx_tree_leafs_blowinginwind";
    const string c_BigSand = "fx/ambient/levelspecific/mp_12/fx_amb_mp12_sandmist_01_xl";

    /// <summary>The effects of each kind by their size. The last one stands for all that are larger.</summary>
    static readonly Dictionary<EffectKind, string[]> s_Effects = new()
    {
        [EffectKind.Dust] = [c_Sand + "s", c_Sand + "m", c_Sand + "l", c_BigSand],
        [EffectKind.Mist] = [c_Mist],
        [EffectKind.Snow] = [c_Snow],
        [EffectKind.GroundSmoke] = [c_GroundSmoke],
        [EffectKind.Litter] = [c_Litter + "fx_amb_generic_flyingtrash_01_looping", c_Litter + "fx_amb_generic_flyingtrash_01_looping", c_Litter + "fx_amb_generic_flyingtrash_l_01_looping"],
        [EffectKind.Leaves] = [c_Leaves, c_Leaves, c_Leaves + "_l"],
        [EffectKind.Embers] = [c_Fire + "fx_amb_generic_embers_s_01", c_Fire + "fx_amb_generic_embers_m_01", c_Fire + "fx_amb_generic_embers_l_01"],
        [EffectKind.Fire] = [c_Fire + "fx_amb_generic_fire_s_01", c_Fire + "fx_amb_generic_fire_m_01", c_Fire + "fx_amb_generic_fire_l_01"],
        [EffectKind.Flames] = [c_Fire + "fx_amb_generic_fire_s_01", c_Fire + "fx_amb_generic_fire_m_01", c_Fire + "fx_amb_generic_fire_l_01"],
        [EffectKind.Smoke] = [c_Smoke + "generic/fx_dark_smoke_01_m", c_Smoke + "generic/fx_dark_smoke_01_m", c_Smoke + "generic/fx_dark_smoke_01_l"],
        [EffectKind.SmokeColumn] = [c_Smoke + "background/fx_amb_generic_background_smokepillar_s_01", c_Smoke + "background/fx_amb_generic_background_smokepillar_m_01",
            c_Smoke + "background/fx_amb_generic_background_smokepillar_l_01"],
    };

    static readonly (float Reach, string Effect)[] s_Smoke =
    [
        (10, c_Smoke + "generic/fx_dark_smoke_01_m"), (140, c_Smoke + "generic/fx_dark_smoke_01_l"), (180, c_Smoke + "background/fx_amb_generic_background_smokepillar_s_01"),
        (600, c_Smoke + "background/fx_amb_generic_background_smokepillar_m_01"), (1600, c_Smoke + "background/fx_amb_generic_background_smokepillar_l_01"),
    ];

    /// <summary>The effects of the kinds of which the sizes are far apart, with the largest size of a puff in metres times its seconds.</summary>
    static readonly Dictionary<EffectKind, (float Reach, string Effect)[]> s_ByReach = new()
    {
        [EffectKind.Smoke] = s_Smoke,
        [EffectKind.SmokeColumn] = s_Smoke,
        [EffectKind.Fire] =
        [
            (3, c_Fire + "fx_amb_generic_fire_s_01"), (30, c_Fire + "fx_amb_generic_fire_m_01"), (96, c_Fire + "fx_amb_generic_fire_l_01"),
            (200, c_FarFire + "s_01"), (600, c_FarFire + "m_01"), (1600, c_FarFire + "l_01"),
        ],
        // The smoke of the same effects reaches many times farther than their flames.
        [EffectKind.Flames] =
        [
            (0.85f, c_Fire + "fx_amb_generic_fire_s_01"), (2.5f, c_Fire + "fx_amb_generic_fire_m_01"), (10, c_Fire + "fx_amb_generic_fire_l_01"),
            (30, c_FarFire + "s_01"), (75, c_FarFire + "m_01"), (240, c_FarFire + "l_01"),
        ],
    };

    const string c_Coast = "sound/levels/mp18/ambients/mp18_ambients_irancoast_";
    const string c_CoastFar = "sound/levels/mp18/ambients/mp18_bigworld_coastal_01";
    const string c_WarFar = "sound/levels/mp03/ambients/mp03_bigworld_distant_war_01";

    /// <summary>The sound of each kind of area, and that of what is far away.</summary>
    static readonly Dictionary<SoundscapeKind, (string Near, string? Far)> s_Sounds = new()
    {
        [SoundscapeKind.Field] = (c_Coast + "field_01", c_CoastFar),
        [SoundscapeKind.Shore] = (c_Coast + "field_shore_01", c_CoastFar),
        [SoundscapeKind.Harbour] = (c_Coast + "harbour_01", c_CoastFar),
        [SoundscapeKind.Industry] = (c_Coast + "harbour_industry_01", c_CoastFar),
        [SoundscapeKind.Town] = ("sound/levels/mp03/ambients/mp03_ambients_highway_city_downtown_s_01", c_WarFar),
        [SoundscapeKind.Forest] = ("sound/levels/mp07/ambients/mp07_ambient_forest_01", null),
        [SoundscapeKind.River] = ("sound/levels/mp07/ambients/mp07_ambient_river_01", null),
        [SoundscapeKind.Mountain] = ("sound/levels/mp13/ambients/mp13_ambients_mountaintop_field_01", null),
    };

    /// <summary>The effect of the game for one of another game. None for a kind that is not known.</summary>
    public static string? Effect(ImportedEffect p_Effect)
    {
        if (p_Effect.Kind is not { } s_Kind)
            return null;

        return p_Effect.Reach is { } s_Reach && s_ByReach.TryGetValue(s_Kind, out var s_Choices)
            ? s_Choices.MinBy(p_E => System.Math.Max(p_E.Reach / s_Reach, s_Reach / p_E.Reach)).Effect
            : s_Effects[s_Kind][System.Math.Min(p_Effect.Size, s_Effects[s_Kind].Length - 1)];
    }

    /// <param name="p_Reference">Finds the primary instance of a partition of the game.</param>
    public static IEnumerable<LevelPlacement> Place(ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle, Func<string, (GUID Partition, GUID Instance)> p_Reference, TextWriter p_Log)
    {
        var s_Placements = new List<LevelPlacement>();
        var s_Area = p_Level.Setup.Area;
        var (s_MinX, s_MaxX) = (s_Area.Min(p_C => p_C[0]) - c_Seen, s_Area.Max(p_C => p_C[0]) + c_Seen);
        var (s_MinZ, s_MaxZ) = (s_Area.Min(p_C => p_C[1]) - c_Seen, s_Area.Max(p_C => p_C[1]) + c_Seen);
        foreach (var s_Group in p_Level.Ambience.Effects.GroupBy(p_E => (p_E.Name, Effect(p_E))))
        {
            if (s_Group.Key.Item2 is not { } s_Effect)
            {
                p_Log.WriteLine($"Left out {s_Group.Count()} effects: {s_Group.Key.Name}");
                continue;
            }

            var (s_Partition, s_Instance) = p_Reference(s_Effect);
            var s_Seen = s_Group.Where(p_E => p_E.Size >= c_Large || p_E.At.X > s_MinX && p_E.At.X < s_MaxX && p_E.At.Z > s_MinZ && p_E.At.Z < s_MaxZ).ToList();
            p_Log.WriteLine($"{s_Effect} takes the place of {s_Seen.Count} of {s_Group.Count()} {s_Group.Key.Name}");
            s_Placements.AddRange(s_Seen.Select(p_E => new LevelPlacement
            {
                Id = p_E.Id,
                Blueprint = new LevelBlueprint { Partition = s_Partition.ToString(), Instance = s_Instance.ToString(), Type = nameof(EffectBlueprint) },
                // The effects of the game stand upright, whatever the wind did to those of the other.
                Transform = LevelImport.Rows(StableMath.Placement(p_E.Turn, p_E.At)),
            }));
        }

        if (Sounds(p_Level.Ambience.Soundscapes, p_Folder + "/Ambience", p_Reference, p_Log) is not { } s_Sounds)
            return s_Placements;

        p_Bundle.WithPartition(AssetPartitions.Encode(s_Sounds));
        s_Placements.Add(new LevelPlacement
        {
            Id = p_Folder + "/Ambience",
            Blueprint = new LevelBlueprint { Partition = s_Sounds.PartitionGuid.ToString(), Instance = s_Sounds.PrimaryInstanceGuid.ToString(), Type = nameof(PrefabBlueprint) },
            Transform = LevelImport.Rows(Matrix4x4.Identity),
        });
        return s_Placements;
    }

    /// <summary>A prefab with an area for each sound. None without one that is known.</summary>
    public static DatabasePartition? Sounds(IEnumerable<ImportedSoundscape> p_Soundscapes, string p_Name, Func<string, (GUID Partition, GUID Instance)> p_Reference, TextWriter p_Log)
    {
        GUID Id(string p_Key) => AssetIds.For(p_Name.ToLowerInvariant(), p_Key);

        var s_Prefab = new PrefabBlueprint { Name = p_Name };
        var s_Partition = new DatabasePartition { Name = p_Name.ToLowerInvariant(), PartitionGuid = Id("partition"), PrimaryInstanceGuid = Id("prefab") };
        s_Partition.InstanceMap.Add(s_Partition.PrimaryInstanceGuid, s_Prefab);

        CtrRef<T> Add<T>(string p_Key, GameObjectData p_Object, Realm p_Links) where T : DataContainer
        {
            p_Object.IndexInBlueprint = (ushort)s_Prefab.Objects.Count;
            p_Object.IsEventConnectionTarget = (sbyte)p_Links;
            p_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
            s_Partition.InstanceMap.Add(Id(p_Key), p_Object);
            s_Prefab.Objects.Add(new CtrRef<GameObjectData>(s_Partition.PartitionGuid, Id(p_Key)));
            return new CtrRef<T>(s_Partition.PartitionGuid, Id(p_Key));
        }

        foreach (var s_Soundscape in p_Soundscapes)
        {
            if (s_Soundscape.Kind is not { } s_Kind)
            {
                p_Log.WriteLine($"Left out the sound {s_Soundscape.Name}");
                continue;
            }

            var (s_Near, s_Far) = s_Sounds[s_Kind];
            var s_Sound = p_Reference(s_Near);
            var s_Area = new SoundAreaEntityData
            {
                Sound = new CtrRef<SoundAsset>(s_Sound.Partition, s_Sound.Instance),
                FadeWidth = s_Soundscape.Fade,
                ProximityMultiplier = 1,
                FadeCurve = FadeCurveType.FadeCurveType_SineAmplitude,
            };
            if (s_Far != null)
            {
                var s_World = p_Reference(s_Far);
                s_Area.BigWorld = new CtrRef<BigWorldSettingsAsset>(s_World.Partition, s_World.Instance);
            }

            s_Prefab.LinkConnections.Add(new LinkConnection
            {
                Source = Add<DataContainer>(s_Soundscape.Id + "/sound", s_Area, Realm.Realm_None),
                SourceFieldId = c_Geometry,
                Target = Add<DataContainer>(s_Soundscape.Id + "/area", new VolumeVectorShapeData
                {
                    Height = s_Soundscape.Height,
                    Points = [..s_Soundscape.Corners.Select(p_C => new Vec3 { x = p_C.X, y = p_C.Y, z = p_C.Z })],
                    Normals = [..s_Soundscape.Corners.Select(_ => new Vec3 { y = 1 })],
                    IsClosed = true,
                }, Realm.Realm_Client),
            });
            p_Log.WriteLine($"{s_Near} takes the place of the sound {s_Soundscape.Name}");
        }

        return s_Prefab.Objects.Count == 0 ? null : s_Partition;
    }
}
