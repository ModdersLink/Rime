using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

public class LevelReader : ILevelSource
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public LevelOutline? Outline(DatabasePartitionBase p_Level)
    {
        if (p_Level.PrimaryInstance is not ILevelData s_Level)
            return null;

        var s_Screen = p_Level.Instances.OfType<IUILevelDescriptionComponent>().FirstOrDefault();
        var s_Loads = s_Screen == null || s_Screen.LevelLoadData.IsNull() ? null : p_Level.FindInstance(s_Screen.LevelLoadData.InstanceId) as IUILevelLoadData;
        return new LevelOutline(s_Level.Name)
        {
            VoiceOverSystem = (CtrRefBase)s_Level.VoiceOverSystem,
            Animations = (CtrRefBase)s_Level.AntProjectAsset,
            LoadingMusic = s_Screen?.LoadingMusicPath,
            // A mode's sub-worlds are numbered, as the identifiers here are.
            LoadingPictures = (s_Loads?.GameModeData ?? []).SelectMany(p_M => p_M.BackgroundImagesPath.Select(p_P => ((string?)p_M.GameModeIdentifier.TrimEnd('0'), p_P))).ToList(),
        };
    }

    public IReadOnlyList<LevelWorld> SubWorlds(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<ISubWorldReferenceObjectData>().Where(p_R => p_R.BundleName.Length > 0 && p_R.IsWin32SubLevel).Select(p_R => World(p_World, p_R)).ToList();

    private static LevelWorld World(DatabasePartitionBase p_World, ISubWorldReferenceObjectData p_Reference)
    {
        var s_Settings = p_Reference.InclusionSettings.IsNull() ? null : p_World.FindInstance(p_Reference.InclusionSettings.InstanceId) as ISubWorldInclusionSettings;
        return new LevelWorld(p_Reference.BundleName, (s_Settings?.Settings ?? []).Select(p_S => p_World.FindInstance(p_S.InstanceId)).OfType<ISubWorldInclusionSetting>().SelectMany(p_S => p_S.EnabledOptions).ToList());
    }

    public ModeSetups Setups(DatabasePartitionBase p_Mode, Func<GUID, DatabasePartitionBase?> p_Open)
    {
        if (p_Mode.PrimaryInstance is not ISubWorldData s_World)
            return new ModeSetups(new Dictionary<int, int>(), 0);

        // What spawns something links objects too, but is placed on the map rather than part of the mode.
        var s_Setups = s_World.LinkConnections.Select(p_L => p_L.Source.PartitionGuid).Distinct()
            .Select(p_G => p_G == p_Mode.PartitionGuid ? p_Mode : p_Open(p_G)).OfType<DatabasePartitionBase>()
            .SelectMany(p_P => p_P.Instances.Where(p_I => p_I.GetType().Name == "ReferenceObjectData").Select(p_I => (p_P.PartitionGuid, p_I.InstanceId))).ToHashSet();
        return new ModeSetups(
            s_World.LinkConnections.Where(p_L => s_Setups.Contains((p_L.Source.PartitionGuid, p_L.Source.InstanceId)))
                .GroupBy(p_L => p_L.SourceFieldId).ToDictionary(p_G => p_G.Key, p_G => p_G.Select(p_L => p_L.Source.InstanceId).Distinct().Count()),
            s_World.LinkConnections.Count + s_World.PropertyConnections.Count + s_World.EventConnections.Count);
    }

    public string NameOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance is IAsset s_Asset ? s_Asset.Name : p_Partition.Name;

    public LevelContent ContentOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance switch
    {
        IMeshAsset => LevelContent.Mesh,
        IMeshVariationDatabase => LevelContent.MeshVariations,
        IEmitterAsset => LevelContent.Emitter,
        ISoundWaveAsset => LevelContent.SoundWave,
        ITerrainData => LevelContent.Terrain,
        ISubWorldData or IWorldPartData => LevelContent.Other,
        IPrefabBlueprint => LevelContent.Prefab,
        _ => LevelContent.Other,
    };

    /// <summary>The world links the reference to the mode's sub-world to the mode's objects, nearly all of one layer.</summary>
    public LevelMode? Mode(DatabasePartitionBase p_World, string p_Bundle, DatabasePartitionBase? p_Mode)
    {
        if (p_World.PartitionGuid == p_Mode?.PartitionGuid)
        {
            var s_Layers = ((p_World.PrimaryInstance as ISubWorldData)?.LinkConnections ?? []).Where(p_L => !p_L.Source.IsNull() && !p_L.Target.IsNull() && p_L.Target.PartitionGuid != p_World.PartitionGuid)
                .GroupBy(p_L => p_L.Target.PartitionGuid).OrderByDescending(p_G => p_G.Count()).Select(p_G => p_G.Key).ToList();
            return s_Layers.Count == 0 ? null : new LevelMode(s_Layers, WorldParts(p_World));
        }

        if (p_World.PrimaryInstance is not ISubWorldData s_World
            || p_World.Instances.OfType<ISubWorldReferenceObjectData>().FirstOrDefault(p_R => p_R.BundleName == p_Bundle) is not { } s_Mode)
            return null;

        var s_Layer = s_World.LinkConnections.Where(p_L => p_L.Source.InstanceId.Equals(((DataContainerBase)s_Mode).InstanceId) && !p_L.Target.IsNull())
            .GroupBy(p_L => p_L.Target.PartitionGuid).MaxBy(p_G => p_G.Count());
        // A mode of flags and bases has some of their objects itself.
        var s_Own = ((p_Mode?.PrimaryInstance as ISubWorldData)?.LinkConnections ?? []).Select(p_L => p_L.Target.PartitionGuid)
            .Where(p_G => p_G != p_Mode!.PartitionGuid && p_G != GUID.Empty && p_G != s_Layer?.Key).Distinct();
        return s_Layer == null ? null : new LevelMode(s_Own.Prepend(s_Layer.Key).ToList(),
            WorldParts(p_World));
    }

    private static List<GUID> WorldParts(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<IWorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()).Select(p_R => p_R.Blueprint.PartitionGuid).ToList();

    public CtrRefBase? Minimap(DatabasePartitionBase p_Partition) =>
        (CtrRefBase)p_Partition.Instances.OfType<IMinimap2DEntityData>().FirstOrDefault(p_M => !p_M.IsPatch && !p_M.Minimap2DTextureAsset.IsNull())?.Minimap2DTextureAsset;

    public bool IsGames(DatabasePartitionBase p_Partition, string p_Folder) => p_Partition.PrimaryInstance switch
    {
        IAudioSystemAsset or ISoundMasterPatchAsset or IMixerSystemAsset or IMixerAsset or IStreamPoolAsset or IVoiceOverSystemAsset or IVoiceOverLogicAsset or IAntProjectAsset => true,
        ISoldierBlueprint or ISoldierWeaponBlueprint or IVehicleBlueprint => true,
        // The kits, teams and all there is to unlock.
        IUnlockAssetBase or ICharacterCustomizationAsset or ITeamAsset => true,
        // A list of teams alone, which says nothing without them: BF3 crashes on an entry whose team is missing.
        IPrefabBlueprint when p_Partition.Instances.OfType<IGameObjectData>().ToList() is { Count: > 0 } s_Objects && s_Objects.TrueForAll(p_O => p_O is ITeamEntityData or IBFTeamEntityData) => true,
        IWorldPartInclusion or IMaterialGridData or IMinimap2DTextureAsset => true,
        // Another level's light. What effects bring for a level is in a folder of theirs, as in fx/levels.
        IVisualEnvironmentBlueprint => p_Partition.Name.StartsWith(LevelsFolder(p_Folder), StringComparison.OrdinalIgnoreCase) && !p_Partition.Name.StartsWith(p_Folder, StringComparison.OrdinalIgnoreCase),
        // Something to pick a weapon up from.
        _ => p_Partition.Instances.OfType<IWeaponUnlockPickupEntityData>().Any(),
    };

    /// <summary>The folder a game has its levels in, of the folder of one: levels/ or havana/levels/.</summary>
    private static string LevelsFolder(string p_Folder)
    {
        const string c_Levels = "levels/";
        var s_At = p_Folder.IndexOf(c_Levels, StringComparison.OrdinalIgnoreCase);
        return s_At < 0 ? c_Levels : p_Folder[..(s_At + c_Levels.Length)];
    }
}
