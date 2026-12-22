using System;
using System.Collections.Generic;
using System.Linq;
using fb.Ant;
using fb.Audio;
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

    public IReadOnlyList<string> SubWorlds(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<SubWorldReferenceObjectData>().Where(p_R => p_R.BundleName.Length > 0 && p_R.IsWin32SubLevel).Select(p_R => p_R.BundleName).ToList();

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

    /// <summary>The world links the reference to the mode's sub-world to the mode's objects, nearly all of one layer.</summary>
    public LevelMode? Mode(DatabasePartitionBase p_World, string p_Bundle)
    {
        if (p_World.PrimaryInstance is not SubWorldData s_World
            || p_World.Instances.OfType<SubWorldReferenceObjectData>().FirstOrDefault(p_R => p_R.BundleName == p_Bundle) is not { } s_Mode)
            return null;

        var s_Layer = s_World.LinkConnections.Where(p_L => p_L.Source.InstanceId.Equals(s_Mode.InstanceId) && !p_L.Target.IsNull())
            .GroupBy(p_L => p_L.Target.PartitionGuid).MaxBy(p_G => p_G.Count());
        return s_Layer == null ? null : new LevelMode(s_Layer.Key,
            p_World.Instances.OfType<WorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()).Select(p_R => p_R.Blueprint.PartitionGuid).ToList());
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
