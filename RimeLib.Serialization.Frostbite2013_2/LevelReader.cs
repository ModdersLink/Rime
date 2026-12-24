using System;
using System.Collections.Generic;
using System.Linq;
using fb.Ant;
using fb.Audio;
using fb.Core;
using fb.Emitter;
using fb.Entity;
using fb.GameShared;
using fb.Render;
using fb.SoldierShared;
using fb.VeniceShared;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

public class LevelReader : ILevelSource
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public string Prefix => "BF4_";

    public LevelOutline? Outline(DatabasePartitionBase p_Level)
    {
        if (p_Level.PrimaryInstance is not LevelData s_Level)
            return null;

        var s_Screen = p_Level.Instances.OfType<UILevelDescriptionComponent>().FirstOrDefault();
        var s_Loads = s_Screen == null || s_Screen.LevelLoadData.IsNull() ? null : p_Level.FindInstance(s_Screen.LevelLoadData.InstanceId) as UILevelLoadData;
        return new LevelOutline(s_Level.Name)
        {
            VoiceOverSystem = s_Level.VoiceOverSystem,
            Animations = s_Level.AntProjectAsset,
            LoadingMusic = s_Screen?.LoadingMusicPath,
            // A mode's sub-worlds are numbered, as the identifiers here are.
            LoadingPictures = (s_Loads?.GameModeData ?? []).SelectMany(p_M => p_M.BackgroundImagesPath.Select(p_P => ((string?)p_M.GameModeIdentifier.TrimEnd('0'), p_P))).ToList(),
        };
    }

    public IReadOnlyList<LevelWorld> SubWorlds(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<SubWorldReferenceObjectData>().Where(p_R => p_R.BundleName.Length > 0 && p_R.IsWin32SubLevel).Select(p_R => World(p_World, p_R)).ToList();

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

    public string NameOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance is fb.Core.Asset s_Asset ? s_Asset.Name : p_Partition.Name;

    public LevelContent ContentOf(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance switch
    {
        MeshAsset => LevelContent.Mesh,
        MeshVariationDatabase => LevelContent.MeshVariations,
        EmitterAsset => LevelContent.Emitter,
        SoundWaveAsset => LevelContent.SoundWave,
        fb.Terrain.TerrainData => LevelContent.Terrain,
        SubWorldData or WorldPartData => LevelContent.Other,
        PrefabBlueprint => LevelContent.Prefab,
        _ => LevelContent.Other,
    };

    /// <summary>
    /// The world links the reference to the mode's sub-world to the mode's objects, nearly all of one layer. In some levels the
    /// flags and bases are in the world instead, for all of its modes, and the mode's sub-world only has what it adds.
    /// </summary>
    public LevelMode? Mode(DatabasePartitionBase p_World, string p_Bundle, DatabasePartitionBase? p_Mode, DatabasePartitionBase? p_Around)
    {
        if (p_World.PrimaryInstance is not SubWorldData s_World
            || p_World.Instances.OfType<SubWorldReferenceObjectData>().FirstOrDefault(p_R => p_R.BundleName == p_Bundle) is not { } s_Mode)
            return null;

        var s_Layer = s_World.LinkConnections.Where(p_L => p_L.Source.InstanceId.Equals(s_Mode.InstanceId) && !p_L.Target.IsNull())
            .GroupBy(p_L => p_L.Target.PartitionGuid).MaxBy(p_G => p_G.Count());
        // A mode of flags and bases has some of their objects itself.
        var s_Own = ((p_Mode?.PrimaryInstance as SubWorldData)?.LinkConnections ?? []).Where(p_L => !p_L.Target.IsNull()).Select(p_L => p_L.Target.PartitionGuid)
            .Where(p_G => p_G != p_Mode!.PartitionGuid && p_G != GUID.Empty && (s_Layer == null || p_G != s_Layer.Key)).Distinct();
        var s_Parts = p_World.Instances.OfType<WorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()).Select(p_R => p_R.Blueprint.PartitionGuid).ToList();
        if (s_Layer != null)
            return new LevelMode(s_Own.Prepend(s_Layer.Key).ToList(), s_Parts);

        IEnumerable<GUID> Targets(DatabasePartitionBase? p_Of, Func<LinkConnection, bool> p_Is) => ((p_Of?.PrimaryInstance as SubWorldData)?.LinkConnections ?? [])
            .Where(p_L => !p_L.Source.IsNull() && !p_L.Target.IsNull() && p_L.Target.PartitionGuid != p_Of!.PartitionGuid && p_Is(p_L)).GroupBy(p_L => p_L.Target.PartitionGuid).OrderByDescending(p_G => p_G.Count()).Select(p_G => p_G.Key);
        var s_Shared = Targets(p_World, _ => true).ToList();
        var s_Reference = p_Around?.Instances.OfType<SubWorldReferenceObjectData>().FirstOrDefault(p_R => p_R.BundleName.Equals(s_World.Name, StringComparison.OrdinalIgnoreCase));
        return s_Shared.Count == 0 ? null : new LevelMode(s_Shared.Concat(s_Own).Concat(Targets(p_Around, p_L => s_Reference != null && p_L.Source.InstanceId.Equals(s_Reference.InstanceId))).Distinct().ToList(), s_Parts);
    }

    public CtrRefBase? Minimap(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.OfType<Minimap2DEntityData>().FirstOrDefault(p_M => !p_M.IsPatch && !p_M.Minimap2DTextureAsset.IsNull())?.Minimap2DTextureAsset;

    public bool IsGames(DatabasePartitionBase p_Partition, string p_Folder) => p_Partition.PrimaryInstance switch
    {
        AudioSystemAsset or SoundMasterPatchAsset or MixerSystemAsset or MixerAsset or StreamPoolAsset or VoiceOverSystemAsset or VoiceOverLogicAsset or AntProjectAsset => true,
        SoldierBlueprint or SoldierWeaponBlueprint or SoldierWeaponUnlockAsset or VehicleBlueprint => true,
        WorldPartInclusion or MaterialGridData or Minimap2DTextureAsset => true,
        VisualEnvironmentBlueprint => p_Partition.Name.StartsWith("levels/", StringComparison.OrdinalIgnoreCase) && !p_Partition.Name.StartsWith(p_Folder, StringComparison.OrdinalIgnoreCase),
        // Something to pick a weapon up from.
        _ => p_Partition.Instances.OfType<WeaponUnlockPickupEntityData>().Any(),
    };
}
