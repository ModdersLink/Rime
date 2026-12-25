using System.Security.Cryptography;
using RimeLib.Audio;
using RimeLib.Audio.EA.Audio;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>A request about one weapon sound, by its partition.</summary>
public sealed class SoundInspection
{
    public string? Sound { get; set; }
}

/// <summary>What a weapon sound plays.</summary>
public sealed record SoundReport(string Name, Guid Partition, Guid Instance, IReadOnlyList<SoundLayer> Layers);

/// <summary>One part of a weapon sound: recordings that start together on the same action.</summary>
/// <param name="Id">Names the layer in a <see cref="SoundChange"/>. A copy of the sound keeps it.</param>
/// <param name="Events">The engine's events that start it.</param>
/// <param name="WhenStopped">Whether it plays when the event ends, as the tail of a burst does.</param>
/// <param name="Near">The distance from which it is heard, in meters.</param>
/// <param name="Far">The distance up to which it is heard, when it has a limit.</param>
/// <param name="FirstPerson">Whether only the shooter's own view plays it, or only other views do. Null for both.</param>
/// <param name="Parameter">The parameter that chooses this layer among others, with the value that does.</param>
/// <param name="Picks">What picks one of several recordings: the parameters, or "random".</param>
public sealed record SoundLayer(string Id, IReadOnlyList<string> Events, bool WhenStopped, float Near, float? Far, bool? FirstPerson,
    string? Parameter, int? Value, bool Loops, int Channels, IReadOnlyList<string> Picks, IReadOnlyList<SoundWave> Waves);

public sealed record SoundWave(string Name, Guid Partition, double Seconds);

public sealed class SoundRequest
{
    /// <summary>
    /// The superbundle to build, including the platform. When only the bundles of game modes have a sound, the superbundle
    /// gets another name, see <see cref="AssetIds.BundleBeside"/>.
    /// </summary>
    public string? Superbundle { get; set; }

    /// <summary>The loaded bundles of the level, first its own.</summary>
    public string[]? Bundles { get; set; }

    /// <summary>The folder of stored files. The server sets it.</summary>
    public string? Folder { get; set; }

    public List<SoundCopy>? Sounds { get; set; }
}

/// <summary>A copy of a weapon sound with some of its layers changed.</summary>
public sealed class SoundCopy
{
    /// <summary>The partition of the sound to copy.</summary>
    public string? Sound { get; set; }

    public List<SoundChange>? Layers { get; set; }

    /// <summary>The layers that the player who holds the weapon does not hear.</summary>
    public List<string>? HeardByOthers { get; set; }
}

/// <summary>What a layer plays instead: recordings of the author, another wave of the game, or nothing when neither is given.</summary>
public sealed class SoundChange
{
    public string? Layer { get; set; }

    /// <summary>The names of stored WAV files. Of several, the game picks another one each time.</summary>
    public List<string>? Recordings { get; set; }

    /// <summary>The partition of a wave of the game.</summary>
    public string? Wave { get; set; }
}

/// <summary>A layer's change with its recordings read. RecordingId is made of the hashes of their files.</summary>
public sealed record SoundLayerChange(string Layer, string? RecordingId, IReadOnlyList<Recording>? Recordings, Guid? Wave);

public sealed record SoundBundleReport(string Superbundle, IReadOnlyList<AssetReference> Sounds, long Bytes, IReadOnlyList<string> Files, IReadOnlyList<string> Warnings);

/// <summary>The partitions and chunks of a changed copy of a sound.</summary>
/// <param name="LoadedChunks">The chunks that the game loads with the level. It takes the others when they play.</param>
public sealed record SoundData(AssetReference Sound, IReadOnlyList<PartitionData> Partitions, IReadOnlyList<ChunkData> Chunks, IReadOnlySet<Guid> LoadedChunks);

/// <summary>Reads and copies the engine's weapon sounds.</summary>
public interface ISoundPatches : IEngineInterface
{
    SoundReport Inspect(IEngineMounter p_Mounter, Guid p_Sound);

    /// <summary>
    /// Copies a sound with its layers changed. The player who holds the weapon does not hear the layers of p_HeardByOthers.
    /// The copy's identifiers come from the source and the changes, so the same request gives the same copy.
    /// </summary>
    SoundData Copy(IEngineMounter p_Mounter, Guid p_Sound, IReadOnlyList<SoundLayerChange> p_Changes, IReadOnlyList<string> p_HeardByOthers);
}

public static class SoundBuild
{
    public static SoundReport Inspect(IEngineMounter p_Mounter, SoundInspection p_Request) =>
        Patches(p_Mounter).Inspect(p_Mounter, Id(p_Request.Sound, "sound"));

    /// <summary>Builds the copies into the bundle of one superbundle, which has the superbundle's name.</summary>
    public static SoundBundleReport Build(IEngineMounter p_Mounter, SoundRequest p_Request, string p_Output)
    {
        if (string.IsNullOrWhiteSpace(p_Request.Superbundle))
            throw new BuildException(BuildError.InvalidInput, "Name the superbundle to build.", Field: "superbundle");
        if (p_Request.Sounds is not { Count: > 0 })
            throw new BuildException(BuildError.InvalidInput, "There are no sounds to build.", Field: "sounds");

        var s_Patches = Patches(p_Mounter);
        var s_Superbundle = Name(p_Mounter, p_Request, p_Request.Superbundle);
        var s_Bundle = BundleBuilder.Create(s_Superbundle);
        var s_Chunks = new Dictionary<Guid, ChunkData>();
        var s_Sounds = new List<AssetReference>();
        var s_Recordings = new Dictionary<string, (string Id, Recording Recording)>();
        for (var i = 0; i < p_Request.Sounds.Count; i++)
        {
            var s_Field = $"sounds[{i}]";
            var s_Changes = (p_Request.Sounds[i].Layers ?? []).Select(p_C => Change(p_C, p_Request.Folder, s_Field, s_Recordings)).ToList();
            var s_Copy = s_Patches.Copy(p_Mounter, Id(p_Request.Sounds[i].Sound, s_Field), s_Changes, p_Request.Sounds[i].HeardByOthers ?? []);
            s_Sounds.Add(s_Copy.Sound);

            foreach (var s_Partition in s_Copy.Partitions)
                s_Bundle.WithPartition(s_Partition);
            foreach (var s_Chunk in s_Copy.Chunks)
                s_Chunks[s_Chunk.Id] = s_Chunk;
            foreach (var s_Chunk in s_Copy.Chunks.Where(p_C => s_Copy.LoadedChunks.Contains(p_C.Id)))
                s_Bundle.WithChunk(s_Chunk);
        }

        // A recording that loads with the level comes from the bundle. One that plays without that is fetched by its chunk's id
        // from the superbundle, also when another layer has it loaded.
        var s_Builder = SuperbundleBuilder.Create(p_Mounter.GetEngineType(), s_Superbundle).WithBundle(s_Bundle.Build());
        foreach (var s_Chunk in s_Chunks.Values)
            s_Builder.WithChunk(s_Chunk);

        var s_Warnings = SuperbundleOutput.Write(s_Builder, p_Output, s_Superbundle);
        return new SoundBundleReport(s_Superbundle, s_Sounds, s_Chunks.Values.Sum(p_C => (long)p_C.Data.Length),
            [s_Superbundle + ".sb", s_Superbundle + ".toc"], s_Warnings);
    }

    /// <summary>
    /// The copies refer to recordings of the game. When only game modes have these, they are found in the compartment of
    /// such a mode alone.
    /// </summary>
    static string Name(IEngineMounter p_Mounter, SoundRequest p_Request, string p_Superbundle)
    {
        if (p_Request.Bundles is not { Length: > 0 } s_Target)
            return p_Superbundle;

        var s_Used = p_Request.Sounds!.SelectMany(p_S => (p_S.Layers ?? []).Select(p_L => p_L.Wave).OfType<string>().Append(p_S.Sound!));
        IReadOnlyList<string>? s_Common = null;
        foreach (var s_Id in s_Used.Distinct())
        {
            if (!p_Mounter.TryGetPartitionByGuid(AssetIds.Reference(Id(s_Id, "sounds")), out _, out var s_Partition))
                continue;

            var s_With = AssetIds.BundlesWith(s_Partition, s_Target);
            if (s_With.Count > 0 && !s_With.Contains(s_Target[0], StringComparer.OrdinalIgnoreCase))
                s_Common = s_Common == null ? s_With : s_Common.Intersect(s_With, StringComparer.OrdinalIgnoreCase).ToList();
        }

        if (s_Common == null)
            return p_Superbundle;
        if (s_Common.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "No game mode of this level has all of these sounds.", Field: "sounds");
        return AssetIds.BundleBeside(s_Common, p_Superbundle.Split('/', '_')[^1]);
    }

    /// <summary>Reads what a layer plays instead. Several layers can use one recording, so p_Recordings keeps those read, by file name.</summary>
    static SoundLayerChange Change(SoundChange p_Change, string? p_Folder, string p_Field, Dictionary<string, (string Id, Recording Recording)> p_Recordings)
    {
        if (string.IsNullOrWhiteSpace(p_Change.Layer))
            throw new BuildException(BuildError.InvalidInput, "A change names no layer.", Field: p_Field);

        if (p_Change.Recordings is not { Count: > 0 })
            return new SoundLayerChange(p_Change.Layer, null, null, p_Change.Wave == null ? null : Id(p_Change.Wave, p_Field));

        foreach (var s_Name in p_Change.Recordings.Where(p_Name => !p_Recordings.ContainsKey(p_Name)))
            p_Recordings[s_Name] = Read(p_Folder, s_Name, p_Field);

        var s_Recordings = p_Change.Recordings.Select(p_Name => p_Recordings[p_Name]).ToList();
        if (s_Recordings.DistinctBy(p_R => p_R.Recording.Loop != null).Count() > 1)
            throw new BuildException(BuildError.InvalidInput, "Either all recordings of a layer repeat a part or none.", Field: p_Field);

        return new SoundLayerChange(p_Change.Layer, string.Join('/', s_Recordings.Select(p_R => p_R.Id)), s_Recordings.Select(p_R => p_R.Recording).ToList(), null);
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

    static (string Id, Recording Recording) Read(string? p_Folder, string p_Name, string p_Field)
    {
        var s_Data = File.ReadAllBytes(StoredFile.Find(p_Folder, p_Name, p_Field, "The request names no recording.",
            "A recording of this project is missing on the server. Choose its WAV file again."));
        try
        {
            return (Convert.ToHexStringLower(SHA256.HashData(s_Data)), Recording.FromWave(new MemoryStream(s_Data)));
        }
        catch (Exception s_Error) when (s_Error is InvalidDataException or EndOfStreamException)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: p_Field);
        }
    }

    static Guid Id(string? p_Text, string p_Field) => Guid.TryParse(p_Text, out var s_Id)
        ? s_Id
        : throw new BuildException(BuildError.InvalidInput, "The request names no sound.", Field: p_Field);

    static ISoundPatches Patches(IEngineMounter p_Mounter) => EngineInterfaceRegistry.IsSupported<ISoundPatches>(p_Mounter.GetEngineType())
        ? EngineInterfaceRegistry.Create<ISoundPatches>(p_Mounter.GetEngineType())
        : throw new BuildException(BuildError.Unsupported, $"Weapon sounds are not supported on {p_Mounter.GetEngineType()}.");
}
