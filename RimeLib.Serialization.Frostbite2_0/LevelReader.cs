using System;
using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2_0;

public class LevelReader : ILevelReader
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public LevelOutline? Outline(DatabasePartitionBase p_Level)
    {
        if (p_Level.PrimaryInstance is not LevelData s_Level)
            return null;

        var s_Screen = p_Level.Instances.OfType<UILevelDescriptionComponent>().FirstOrDefault();
        return new LevelOutline(s_Level.Name)
        {
            SoundStates = s_Level.SoundStates,
            VoiceOverSystem = s_Level.VoiceOverSystem,
            AnimatedSkeletons = s_Level.AnimatedSkeletonDatabase,
            Animations = s_Level.AntProjectAssets.FirstOrDefault(p_A => !p_A.IsNull()),
            LoadingMusic = s_Screen?.LoadingMusicPath,
            LoadingPictures = s_Screen is { LoadingImagePath.Length: > 0 } ? [(null, s_Screen.LoadingImagePath)] : [],
        };
    }

    public IReadOnlyList<LevelWorld> SubWorlds(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<SubWorldReferenceObjectData>().Where(p_R => p_R.BundleName.Length > 0 && p_R.IsWin32SubLevel && p_R.AutoLoad).Select(p_R => World(p_World, p_R)).ToList();

    private static LevelWorld World(DatabasePartitionBase p_World, SubWorldReferenceObjectData p_Reference)
    {
        var s_Settings = p_Reference.InclusionSettings.IsNull() ? null : p_World.FindInstance(p_Reference.InclusionSettings.InstanceId) as SubWorldInclusionSettings;
        return new LevelWorld(p_Reference.BundleName, (s_Settings?.Settings ?? []).Select(p_S => p_World.FindInstance(p_S.InstanceId)).OfType<SubWorldInclusionSetting>().SelectMany(p_S => p_S.EnabledOptions).ToList());
    }

    public ModeSetups Setups(DatabasePartitionBase p_Mode, Func<GUID, DatabasePartitionBase?> p_Open)
    {
        if (p_Mode.PrimaryInstance is not SubWorldData s_World)
            return new ModeSetups(new Dictionary<int, int>(), 0);

        // What spawns something links objects too, but is placed on the map rather than part of the mode.
        var s_Setups = s_World.LinkConnections.Select(p_L => p_L.Source.PartitionGuid).Distinct()
            .Select(p_G => p_G == p_Mode.PartitionGuid ? p_Mode : p_Open(p_G)).OfType<DatabasePartitionBase>()
            .SelectMany(p_P => p_P.Instances.Where(p_I => p_I.GetType() == typeof(ReferenceObjectData)).Select(p_I => (p_P.PartitionGuid, p_I.InstanceId))).ToHashSet();
        return new ModeSetups(
            s_World.LinkConnections.Where(p_L => s_Setups.Contains((p_L.Source.PartitionGuid, p_L.Source.InstanceId)))
                .GroupBy(p_L => p_L.SourceFieldId).ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_L => p_L.Source.InstanceId).Distinct().Count()),
            s_World.LinkConnections.Count + s_World.PropertyConnections.Count + s_World.EventConnections.Count);
    }

    public string NameOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance is Asset s_Asset ? s_Asset.Name : p_Partition.Name;

    public LevelContent ContentOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance switch
    {
        MeshAsset => LevelContent.Mesh,
        MeshVariationDatabase => LevelContent.MeshVariations,
        EmitterDocument or EmitterTemplateData => LevelContent.Emitter,
        SoundWaveAsset => LevelContent.SoundWave,
        TerrainData => LevelContent.Terrain,
        SubWorldData or WorldPartData => LevelContent.Other,
        PrefabBlueprint => LevelContent.Prefab,
        _ => LevelContent.Other,
    };
}
