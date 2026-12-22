using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Frostbite;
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

    public IReadOnlyList<string> SubWorlds(DatabasePartitionBase p_World) =>
        p_World.Instances.OfType<SubWorldReferenceObjectData>().Where(p_R => p_R.BundleName.Length > 0).Select(p_R => p_R.BundleName).ToList();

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
