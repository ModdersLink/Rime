using System.Security.Cryptography;
using System.Text.Json;
using RimeLib.Audio;
using RimeLib.Audio.EA.Audio;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>A question about stored WAV files.</summary>
public sealed class RecordingsRequest
{
    /// <summary>The folder of stored files. The server sets it.</summary>
    public string? Folder { get; set; }

    public List<string>? Recordings { get; set; }
}

/// <param name="Hash">Of the content of the file.</param>
/// <param name="Loops">Whether the file marks a part that repeats.</param>
public sealed record RecordingInfo(string Name, string Hash, bool Loops);

public sealed record RecordingsReport(IReadOnlyList<RecordingInfo> Recordings);

/// <summary>Sounds as partitions, and the waves with new recordings that they play.</summary>
public sealed class SoundRequest
{
    /// <summary>
    /// The superbundle to build, including the platform. When only the bundles of game modes have what the sounds use, the
    /// superbundle gets another name, see <see cref="AssetIds.BundleBeside"/>.
    /// </summary>
    public string? Superbundle { get; set; }

    /// <summary>The loaded bundles of the level, first its own.</summary>
    public string[]? Bundles { get; set; }

    /// <summary>The partitions of the game that the sounds use.</summary>
    public Guid[]? Uses { get; set; }

    /// <summary>The folder of stored files. The server sets it.</summary>
    public string? Folder { get; set; }

    /// <summary>Complete partitions.</summary>
    public List<JsonElement>? Partitions { get; set; }

    public List<WaveRequest>? Waves { get; set; }
}

/// <summary>A new wave in place of one of the game.</summary>
/// <param name="Id">Its partition. The engine keeps waves by the hash of their name, so another content needs another name.</param>
/// <param name="Replaces">The partition of the wave whose channels and priorities it gets.</param>
/// <param name="KeepsLooping">Whether the sampler goes on looping until it is released. A recording without a loop then ends in a silent one.</param>
/// <param name="Recordings">The names of stored WAV files. Of several, the game picks another one each time. Without any the wave is silent.</param>
public sealed record WaveRequest(string Name, Guid Id, Guid Instance, Guid Replaces, bool KeepsLooping = false, string[]? Recordings = null);

public sealed record SoundBundleReport(string Superbundle, long Bytes, IReadOnlyList<string> Files, IReadOnlyList<string> Warnings);

/// <param name="IsLoaded">Whether the game loads the data with the level. Otherwise it takes it when it plays.</param>
public sealed record WaveData(PartitionData Partition, ChunkData Chunk, bool IsLoaded);

/// <summary>Writes the engine's waves.</summary>
public interface ISoundWaves : IEngineInterface
{
    WaveData Build(IEngineMounter p_Mounter, WaveRequest p_Request, IReadOnlyList<Recording> p_Recordings);
}

public static class SoundBuild
{
    public static RecordingsReport Inspect(RecordingsRequest p_Request) => new((p_Request.Recordings ?? []).Select(p_Name =>
    {
        var (s_Hash, s_Recording) = Read(p_Request.Folder, p_Name);
        return new RecordingInfo(p_Name, s_Hash, s_Recording.Loop != null);
    }).ToList());

    /// <summary>Builds the sounds into the bundle of one superbundle, which has the superbundle's name.</summary>
    public static SoundBundleReport Build(IEngineMounter p_Mounter, SoundRequest p_Request, IPartitionConverter p_Reader, IPartitionGenerator p_Writer, string p_Output)
    {
        if (string.IsNullOrWhiteSpace(p_Request.Superbundle))
            throw new BuildException(BuildError.InvalidInput, "Name the superbundle to build.", Field: "superbundle");
        if (p_Request.Partitions is not { Count: > 0 })
            throw new BuildException(BuildError.InvalidInput, "There are no sounds to build.", Field: "partitions");

        var s_Waves = Waves(p_Mounter);
        var s_Superbundle = Name(p_Mounter, p_Request);
        var s_Bundle = BundleBuilder.Create(s_Superbundle);
        foreach (var s_Json in p_Request.Partitions)
        {
            var s_Partition = p_Reader.FromJsonString(s_Json.GetRawText());
            s_Bundle.WithPartition(s_Partition.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(s_Partition)));
        }

        var s_Chunks = new Dictionary<Guid, ChunkData>();
        foreach (var s_Request in p_Request.Waves ?? [])
        {
            var s_Recordings = (s_Request.Recordings ?? []).Select(p_Name => Read(p_Request.Folder, p_Name).Recording).ToList();
            if (s_Recordings.DistinctBy(p_R => p_R.Loop != null).Count() > 1)
                throw new BuildException(BuildError.InvalidInput, "Either all recordings of a layer repeat a part or none.", Field: "waves");

            var s_Wave = s_Waves.Build(p_Mounter, s_Request, s_Recordings);
            s_Bundle.WithPartition(s_Wave.Partition);
            s_Chunks[s_Wave.Chunk.Id] = s_Wave.Chunk;
            if (s_Wave.IsLoaded)
                s_Bundle.WithChunk(s_Wave.Chunk);
        }

        // A recording that loads with the level comes from the bundle. One that plays without that is fetched by its chunk's id
        // from the superbundle, also when another wave has it loaded.
        var s_Builder = SuperbundleBuilder.Create(p_Mounter.GetEngineType(), s_Superbundle).WithBundle(s_Bundle.Build());
        foreach (var s_Chunk in s_Chunks.Values)
            s_Builder.WithChunk(s_Chunk);

        var s_Warnings = SuperbundleOutput.Write(s_Builder, p_Output, s_Superbundle, p_Mounter);
        return new SoundBundleReport(s_Superbundle, s_Chunks.Values.Sum(p_C => (long)p_C.Data.Length), [s_Superbundle + ".sb", s_Superbundle + ".toc"], s_Warnings);
    }

    /// <summary>
    /// The sounds refer to recordings of the game. When only game modes have these, they are found in the compartment of
    /// such a mode alone.
    /// </summary>
    static string Name(IEngineMounter p_Mounter, SoundRequest p_Request)
    {
        var s_Superbundle = p_Request.Superbundle!;
        if (p_Request.Bundles is not { Length: > 0 } s_Target)
            return s_Superbundle;

        IReadOnlyList<string>? s_Common = null;
        foreach (var s_Id in p_Request.Uses ?? [])
        {
            if (!p_Mounter.TryGetPartitionByGuid(AssetIds.Reference(s_Id), out _, out var s_Partition))
                continue;

            var s_With = AssetIds.Beside(AssetIds.BundlesWith(s_Partition, s_Target), s_Target);
            if (s_With.Count > 0)
                s_Common = s_Common == null ? s_With : s_Common.Intersect(s_With, StringComparer.OrdinalIgnoreCase).ToList();
        }

        if (s_Common == null)
            return s_Superbundle;
        if (s_Common.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "No game mode of this level has all of these sounds.", Field: "uses");
        return AssetIds.BundleBeside(s_Common, s_Superbundle.Split('/', '_')[^1]);
    }

    /// <summary>The recording as one segment of a chunk, read back to check it.</summary>
    public static byte[] Encode(Recording p_Recording)
    {
        var s_Data = SoundSegment.Encode(p_Recording);
        var s_Decoded = SoundSegment.Decode(s_Data);
        if (s_Decoded.Channels != p_Recording.Channels || s_Decoded.SampleRate != p_Recording.SampleRate || !s_Decoded.Samples.AsSpan().SequenceEqual(p_Recording.Samples))
            throw new BuildException(BuildError.ReadbackFailed, "A recording reads back differently.");
        return s_Data;
    }

    static (string Hash, Recording Recording) Read(string? p_Folder, string p_Name)
    {
        var s_Data = File.ReadAllBytes(StoredFile.Find(p_Folder, p_Name, "recordings", "The request names no recording.",
            "A recording of this project is missing on the server. Choose its WAV file again."));
        try
        {
            return (Convert.ToHexStringLower(SHA256.HashData(s_Data)), Recording.FromWave(new MemoryStream(s_Data)));
        }
        catch (Exception s_Error) when (s_Error is InvalidDataException or EndOfStreamException)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "recordings");
        }
    }

    static ISoundWaves Waves(IEngineMounter p_Mounter) => EngineInterfaceRegistry.IsSupported<ISoundWaves>(p_Mounter.GetEngineType())
        ? EngineInterfaceRegistry.Create<ISoundWaves>(p_Mounter.GetEngineType())
        : throw new BuildException(BuildError.Unsupported, $"Sounds are not supported on {p_Mounter.GetEngineType()}.");
}
