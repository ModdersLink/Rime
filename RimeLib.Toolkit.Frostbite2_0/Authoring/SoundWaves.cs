using System.Security.Cryptography;
using Rime.Serialization.Types;
using RimeLib.Audio;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public class SoundWaves : ISoundWaves
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    const uint c_NoSeekTable = 0xFFFFFFFF;
    const double c_SilenceSeconds = 0.1;

    /// <summary>
    /// The largest data in bytes of a recording that loads with the level, about 5 seconds of stereo. It stays in memory for the
    /// whole level, and a level whose recordings do not fit there never finishes loading.
    /// </summary>
    const int c_LargestLoaded = 1 << 20;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public WaveData Build(IEngineMounter p_Mounter, WaveRequest p_Request, IReadOnlyList<Recording> p_Recordings)
    {
        var s_Replaced = Load(p_Mounter, p_Request.Replaces);
        IReadOnlyList<Recording> s_Recordings = p_Recordings.Count > 0 ? p_Recordings : [Silence(s_Replaced.ChannelCount, 48000)];

        using var s_Data = new MemoryStream();
        var s_Variations = s_Recordings.Select(p_R => Variation(p_R.WithChannels(s_Replaced.ChannelCount), p_Request.KeepsLooping, s_Data)).ToList();

        // The engine keeps data by its chunk, so waves with the same recordings share it.
        var s_Bytes = s_Data.ToArray();
        var s_Loaded = s_Bytes.Length <= c_LargestLoaded ? System.Math.Min(s_Replaced.PersistentVariationCount, s_Variations.Count) : 0;
        var s_Chunk = new ChunkData(AssetIds.For(Convert.ToHexStringLower(SHA256.HashData(s_Bytes)), "wave/chunk"), s_Bytes, null);

        var s_Partition = new DatabasePartition { Name = p_Request.Name.ToLowerInvariant(), PartitionGuid = AssetIds.Reference(p_Request.Id), PrimaryInstanceGuid = AssetIds.Reference(p_Request.Instance) };
        var s_Wave = s_Types.CreateEmpty<ISoundWaveAsset>(p_New =>
        {
            p_New.Name = p_Request.Name;
            p_New.NameHash = RimeLib.Frostbite.Utils.HashQuick(p_Request.Name);
            p_New.Chunks = [s_Types.CreateEmpty<ISoundDataChunk>(p_SoundDataChunk => { p_SoundDataChunk.ChunkId = s_Chunk.Id; p_SoundDataChunk.ChunkSize = (uint)s_Chunk.Data.Length; })];
            p_New.Selection = s_Variations.Count > 1 ? SoundWaveVariationSelection.SwvsRandom : s_Replaced.Selection;
            p_New.PersistentVariationCount = (sbyte)s_Loaded;
            p_New.PreferAvailableVariations = true;
            p_New.ChannelCount = s_Replaced.ChannelCount;
            p_New.VoicePriority = s_Replaced.VoicePriority;
            p_New.PrimePriority = s_Replaced.PrimePriority;
            p_New.RequestPriority = s_Replaced.RequestPriority;
        });

        for (var i = 0; i < s_Variations.Count; i++)
        {
            GUID s_VariationId = AssetIds.For(p_Request.Id.ToString(), $"variation/{i}");
            s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_VariationId), (DataContainerBase)s_Variations[i]);
            s_Wave.Variations.Add(new SharedRef<ISoundWaveVariation>(s_Partition.PartitionGuid, new DataContainerId.Guid(s_VariationId)));
        }

        s_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid), (DataContainerBase)s_Wave);
        return new WaveData(AssetPartitions.Encode(s_Partition), s_Chunk, s_Loaded > 0);
    }

    /// <summary>Adds a recording to the data of a chunk, as the segments that the sampler plays and loops.</summary>
    static ISoundWaveVariation Variation(Recording p_Recording, bool p_KeepsLooping, MemoryStream p_Data)
    {
        List<Recording> s_Parts = [p_Recording];
        var s_Loop = 0;
        if (p_Recording.Loop is var (s_Start, s_End))
        {
            s_Parts = [p_Recording.Part(0, s_Start), p_Recording.Part(s_Start, s_End), p_Recording.Part(s_End, p_Recording.Length)];
            s_Loop = s_Start > 0 ? 1 : 0;
            s_Parts.RemoveAll(p_P => p_P.Length == 0);
        }
        else if (p_KeepsLooping)
        {
            s_Parts.Add(Silence(p_Recording.Channels, p_Recording.SampleRate));
            s_Loop = 1;
        }

        var s_Variation = s_Types.CreateEmpty<ISoundWaveVariation>(p_New => { p_New.FirstLoopSegmentIndex = (sbyte)s_Loop; p_New.LastLoopSegmentIndex = (sbyte)s_Loop; });
        foreach (var s_Part in s_Parts)
        {
            p_Data.SetLength(p_Data.Position = (p_Data.Length + 3) / 4 * 4);
            s_Variation.Segments.Add(s_Types.CreateEmpty<ISoundWaveVariationSegment>(p_New =>
            {
                p_New.SamplesOffset = (uint)p_Data.Position;
                p_New.SeekTableOffset = c_NoSeekTable;
                p_New.SegmentLength = (float)s_Part.Seconds;
            }));
            p_Data.Write(SoundBuild.Encode(s_Part));
        }

        return s_Variation;
    }

    static Recording Silence(int p_Channels, int p_SampleRate) => new(p_Channels, p_SampleRate, new short[(int)(p_SampleRate * c_SilenceSeconds) * p_Channels]);

    static ISoundWaveAsset Load(IEngineMounter p_Mounter, Guid p_Partition)
    {
        if (!p_Mounter.TryGetPartitionByGuid(AssetIds.Reference(p_Partition), out var s_Name, out var s_Object))
            throw new BuildException(BuildError.NotFound, $"The recording {p_Partition} is not in the mounted game.", Field: "waves");

        using var s_Reader = new EbxReader(s_Types);
        return s_Reader.ParsePartition(s_Name, s_Object.FirstVariant).PrimaryInstance as ISoundWaveAsset
            ?? throw new BuildException(BuildError.InvalidInput, $"{s_Name} is not a recording.", Field: "waves");
    }
}
