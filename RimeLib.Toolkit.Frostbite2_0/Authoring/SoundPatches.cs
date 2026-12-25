using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using fb;
using RimeLib.Audio;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public class SoundPatches : ISoundPatches
{
    const string c_ShotFired = "ShotFired";
    const uint c_NoSeekTable = 0xFFFFFFFF;
    const double c_SilenceSeconds = 0.1;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public SoundReport Inspect(IEngineMounter p_Mounter, Guid p_Sound)
    {
        var s_Partition = Load(p_Mounter, AssetIds.Reference(p_Sound));
        var s_Graph = new SoundGraph(s_Partition);
        return new SoundReport(Patch(s_Partition).Name, p_Sound, new Guid(s_Partition.PrimaryInstanceGuid.Id),
            s_Graph.Layers().Select(p_L => Describe(p_Mounter, p_L)).ToList());
    }

    public SoundData Copy(IEngineMounter p_Mounter, Guid p_Sound, IReadOnlyList<SoundLayerChange> p_Changes, IReadOnlyList<string> p_HeardByOthers)
    {
        var s_Source = Load(p_Mounter, AssetIds.Reference(p_Sound));
        var s_Key = p_Sound + JsonSerializer.Serialize(p_Changes.OrderBy(p_C => p_C.Layer, StringComparer.Ordinal).Select(p_C => new { p_C.Layer, p_C.RecordingId, p_C.Wave }));
        var s_ForOthers = p_HeardByOthers.Distinct().Order(StringComparer.Ordinal).ToList();
        if (s_ForOthers.Count > 0)
            s_Key += JsonSerializer.Serialize(s_ForOthers);

        // MapEditor tells records apart by their instance identifier, so the patch gets its own. The other instances keep
        // theirs, so the layers of the copy have the source's.
        var s_Id = (GUID)AssetIds.For(s_Key, "sound");
        var s_Root = (GUID)AssetIds.For(s_Key, "sound/root");
        var s_Copy = DatabasePartition.FromJsonString(s_Source.ToJsonString()
            .Replace(s_Source.PartitionGuid.ToString()!, s_Id.ToString())
            .Replace(s_Source.PrimaryInstanceGuid.ToString()!, s_Root.ToString()));
        var s_Patch = Patch(s_Copy);
        s_Patch.Name = "Sound/Authored/" + new Guid(s_Id.Id).ToString("N");
        s_Copy.Name = s_Patch.Name.ToLowerInvariant();

        var s_Graph = new SoundGraph(s_Copy);
        var s_Layers = s_Graph.Layers().ToDictionary(p_L => p_L.Id);
        var s_Partitions = new Dictionary<string, PartitionData>();
        var s_Chunks = new Dictionary<Guid, ChunkData>();

        GraphLayer Layer(string p_Id) => s_Layers.TryGetValue(p_Id, out var s_Layer)
            ? s_Layer
            : throw new BuildException(BuildError.NotFound, $"The sound {Patch(s_Source).Name} has no part {p_Id}.", Field: "layers");

        foreach (var s_Change in p_Changes)
        {
            var s_Layer = Layer(s_Change.Layer);
            var s_Replaced = LoadWave(p_Mounter, s_Layer.Waves[0]).Wave;
            if (s_Change.Wave is { } s_Other)
            {
                var (s_Wave, s_Partition) = LoadWave(p_Mounter, AssetIds.Reference(s_Other));
                if (s_Wave.ChannelCount != s_Replaced.ChannelCount)
                    throw new BuildException(BuildError.InvalidInput, $"{s_Wave.Name} has {s_Wave.ChannelCount} channels and the replaced recording has {s_Replaced.ChannelCount}.", Field: "layers");

                s_Graph.Play(s_Layer, new CtrRef<SoundWaveAsset>(s_Partition.PartitionGuid, s_Partition.PrimaryInstanceGuid), Loops(s_Wave, s_Partition));
            }
            else if (s_Change.Recordings == null && s_Layer.Switcher == null)
            {
                s_Layer.Sampler.Trigger = Constant(0);
            }
            else
            {
                // The sampler reads the channel count of the wave that its parameter picks, so an emptied layer needs one that is silent.
                var s_Recordings = s_Change.Recordings ?? [Silence(s_Replaced.ChannelCount, 48000)];
                var (s_Wave, s_Data, s_Chunk) = Wave(s_Recordings, s_Change.RecordingId ?? "silence", s_Replaced, KeepsLooping(s_Layer));
                s_Partitions[s_Data.Name] = s_Data;
                s_Chunks[s_Chunk.Id] = s_Chunk;
                s_Graph.Play(s_Layer, s_Wave, s_Recordings[0].Loop != null);
            }
        }

        foreach (var s_Sampler in s_ForOthers.Select(Layer).GroupBy(p_L => p_L.Sampler))
            s_Graph.PlayForOthers(s_Sampler.ToList(), Patch(s_Source).Name);

        var s_Sound = new AssetReference(s_Patch.Name, new Guid(s_Id.Id), new Guid(s_Copy.PrimaryInstanceGuid.Id));
        return new SoundData(s_Sound, [AssetPartitions.Encode(s_Copy), ..s_Partitions.Values], [..s_Chunks.Values]);
    }

    public WaveData CreateWave(IEngineMounter? p_Mounter, string p_Name, IReadOnlyList<Recording> p_Recordings)
    {
        if (p_Recordings.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "A wave needs a recording.");
        if (p_Recordings.DistinctBy(p_R => p_R.Loop != null).Count() > 1)
            throw new BuildException(BuildError.InvalidInput, "Either all recordings of a wave repeat a part or none.");

        // References go by the partition, so it stays the same when the recordings change. The game keeps data by chunk, so
        // the chunk follows from them.
        var s_Partition = new DatabasePartition { PartitionGuid = AssetIds.For(p_Name.ToLowerInvariant(), "wave"), PrimaryInstanceGuid = AssetIds.For(p_Name.ToLowerInvariant(), "wave/root") };
        var s_Settings = new SoundWaveAsset
        {
            Name = p_Name,
            ChannelCount = (sbyte)p_Recordings.Max(p_R => p_R.Channels),
            Selection = SoundWaveVariationSelection.SwvsRandom,
            VoicePriority = 4
        };
        var s_Replaces = false;
        if (p_Mounter != null && p_Mounter.TryGetPartition(p_Name.ToLowerInvariant(), out var s_Object))
        {
            s_Replaces = true;
            using var s_Reader = new EbxReader();
            var s_Shipped = s_Reader.ParsePartition(p_Name.ToLowerInvariant(), s_Object.FirstVariant);
            s_Settings = s_Shipped.PrimaryInstanceCtr as SoundWaveAsset
                ?? throw new BuildException(BuildError.InvalidInput, $"The game's {p_Name} is a {s_Shipped.PrimaryInstanceCtr.GetType().Name} and not a SoundWaveAsset.");
            s_Partition.PartitionGuid = s_Shipped.PartitionGuid;
            s_Partition.PrimaryInstanceGuid = s_Shipped.PrimaryInstanceGuid;
            if (s_Settings.ChannelCount > 2)
                throw new BuildException(BuildError.Unsupported, $"The game's {p_Name} has {s_Settings.ChannelCount} channels, and a recording is mono or stereo.");
        }

        using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var s_Recording in p_Recordings)
        {
            s_Hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new { s_Recording.Channels, s_Recording.SampleRate, s_Recording.Length, Start = s_Recording.Loop?.Start, End = s_Recording.Loop?.End }));
            s_Hash.AppendData(MemoryMarshal.AsBytes<short>(s_Recording.Samples));
        }

        var s_Chunk = FillWave(s_Partition, s_Settings.Name, $"{Convert.ToHexStringLower(s_Hash.GetHashAndReset())}/{p_Name.ToLowerInvariant()}/{s_Settings.ChannelCount}", p_Recordings, s_Settings, false);
        // A wave plays from the memory of its pool.
        ((SoundWaveAsset)s_Partition.PrimaryInstanceCtr).StreamPool = s_Settings.StreamPool;
        return new WaveData(new AssetReference(s_Settings.Name, new Guid(s_Partition.PartitionGuid.Id), new Guid(s_Partition.PrimaryInstanceGuid.Id)),
            AssetPartitions.Encode(s_Partition), s_Chunk, s_Replaces);
    }

    /// <summary>
    /// Whether the layer's sampler goes on looping until it is released. Its other choices need that, so a recording
    /// without a loop ends in a silent one.
    /// </summary>
    static bool KeepsLooping(GraphLayer p_Layer) => p_Layer.Switcher != null && p_Layer.Sampler.Loop != LoopType.LtNone;

    static (CtrRef<SoundWaveAsset> Wave, PartitionData Partition, ChunkData Chunk) Wave(IReadOnlyList<Recording> p_Recordings, string p_Id, SoundWaveAsset p_Replaced, bool p_KeepsLooping)
    {
        var s_Selection = Selection(p_Recordings, p_Replaced);

        // The engine keeps waves by the hash of their name and data by chunk, so both follow from the content.
        var s_Key = $"{p_Id}/{p_Replaced.ChannelCount}/{p_KeepsLooping}/{s_Selection}/{p_Replaced.VoicePriority}/{p_Replaced.PrimePriority}/{p_Replaced.RequestPriority}";
        var s_Partition = new DatabasePartition { PartitionGuid = AssetIds.For(s_Key, "wave"), PrimaryInstanceGuid = AssetIds.For(s_Key, "wave/root") };
        var s_Name = "Sound/Authored/" + new Guid(s_Partition.PartitionGuid.Id).ToString("N") + "_Wave";
        var s_Chunk = FillWave(s_Partition, s_Name, s_Key, p_Recordings, p_Replaced, p_KeepsLooping);
        return (new CtrRef<SoundWaveAsset>(s_Partition.PartitionGuid, s_Partition.PrimaryInstanceGuid), AssetPartitions.Encode(s_Partition), s_Chunk);
    }

    static SoundWaveVariationSelection Selection(IReadOnlyList<Recording> p_Recordings, SoundWaveAsset p_Replaced) =>
        p_Recordings.Count > 1 ? SoundWaveVariationSelection.SwvsRandom : p_Replaced.Selection;

    /// <summary>
    /// Puts a wave of the recordings into the partition, with the settings of another. The other identifiers follow from
    /// <paramref name="p_Key"/>. Returns the chunk with the sound.
    /// </summary>
    static ChunkData FillWave(DatabasePartition p_Partition, string p_Name, string p_Key, IReadOnlyList<Recording> p_Recordings, SoundWaveAsset p_Settings, bool p_KeepsLooping)
    {
        using var s_Data = new MemoryStream();
        var s_Variations = p_Recordings.Select(p_R => Variation(p_R.WithChannels(p_Settings.ChannelCount), p_KeepsLooping, s_Data)).ToList();
        var s_Chunk = new ChunkData(AssetIds.For(p_Key, "wave/chunk"), s_Data.ToArray(), unchecked((int)RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name)));
        p_Partition.Name = p_Name.ToLowerInvariant();

        var s_Wave = new SoundWaveAsset
        {
            Name = p_Name,
            NameHash = RimeLib.Frostbite.Utils.HashQuick(p_Name),
            Chunks = [new SoundDataChunk { ChunkId = s_Chunk.Id, ChunkSize = (uint)s_Chunk.Data.Length }],
            Selection = Selection(p_Recordings, p_Settings),
            PreferAvailableVariations = true,
            ChannelCount = p_Settings.ChannelCount,
            VoicePriority = p_Settings.VoicePriority,
            PrimePriority = p_Settings.PrimePriority,
            RequestPriority = p_Settings.RequestPriority
        };

        for (var i = 0; i < s_Variations.Count; i++)
        {
            GUID s_VariationId = AssetIds.For(p_Key, i == 0 ? "wave/variation" : $"wave/variation/{i}");
            p_Partition.InstanceMap.Add(s_VariationId, s_Variations[i]);
            s_Wave.Variations.Add(new CtrRef<SoundWaveVariation>(p_Partition.PartitionGuid, s_VariationId));
        }

        p_Partition.InstanceMap.Add(p_Partition.PrimaryInstanceGuid, s_Wave);
        return s_Chunk;
    }

    /// <summary>Adds a recording to the data of a chunk, as the segments that the sampler plays and loops.</summary>
    static SoundWaveVariation Variation(Recording p_Recording, bool p_KeepsLooping, MemoryStream p_Data)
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

        var s_Variation = new SoundWaveVariation { FirstLoopSegmentIndex = (sbyte)s_Loop, LastLoopSegmentIndex = (sbyte)s_Loop };
        foreach (var s_Part in s_Parts)
        {
            p_Data.SetLength(p_Data.Position = (p_Data.Length + 3) / 4 * 4);
            s_Variation.Segments.Add(new SoundWaveVariationSegment
            {
                SamplesOffset = (uint)p_Data.Position,
                SeekTableOffset = c_NoSeekTable,
                SegmentLength = (float)s_Part.Seconds
            });
            p_Data.Write(SoundBuild.Encode(s_Part));
        }

        return s_Variation;
    }

    static Recording Silence(int p_Channels, int p_SampleRate) => new(p_Channels, p_SampleRate, new short[(int)(p_SampleRate * c_SilenceSeconds) * p_Channels]);

    static SoundLayer Describe(IEngineMounter p_Mounter, GraphLayer p_Layer)
    {
        var s_Waves = p_Layer.Waves.Select(p_W => LoadWave(p_Mounter, p_W)).ToList();
        return new SoundLayer(p_Layer.Id, p_Layer.Start.Events.Order(StringComparer.Ordinal).ToList(), p_Layer.Start.WhenStopped, p_Layer.Start.Near,
            float.IsPositiveInfinity(p_Layer.Start.Far) ? null : p_Layer.Start.Far, p_Layer.Start.FirstPerson, p_Layer.Parameter, p_Layer.Value,
            p_Layer.Sampler.Loop != LoopType.LtNone, s_Waves[0].Wave.ChannelCount, p_Layer.Picks,
            s_Waves.Select(p_W => new SoundWave(p_W.Wave.Name, new Guid(p_W.Partition.PartitionGuid.Id), Seconds(p_W.Wave, p_W.Partition))).ToList());
    }

    static SoundWaveVariation Variation(SoundWaveAsset p_Wave, DatabasePartition p_Partition) =>
        (SoundWaveVariation)p_Partition.FindInstance(p_Wave.Variations[0].InstanceId)!;

    static double Seconds(SoundWaveAsset p_Wave, DatabasePartition p_Partition) => Variation(p_Wave, p_Partition).Segments.Sum(p_S => p_S.SegmentLength);

    // A recording that plays once has loop indices too, but only one segment.
    static bool Loops(SoundWaveAsset p_Wave, DatabasePartition p_Partition) => Variation(p_Wave, p_Partition).Segments.Count > 1;

    static (SoundWaveAsset Wave, DatabasePartition Partition) LoadWave(IEngineMounter p_Mounter, CtrRefBase p_Wave) => LoadWave(p_Mounter, p_Wave.PartitionGuid);

    static (SoundWaveAsset Wave, DatabasePartition Partition) LoadWave(IEngineMounter p_Mounter, GUID p_Partition)
    {
        var s_Partition = Load(p_Mounter, p_Partition);
        return s_Partition.PrimaryInstanceCtr is SoundWaveAsset s_Wave
            ? (s_Wave, s_Partition)
            : throw new BuildException(BuildError.InvalidInput, $"{s_Partition.Name} is not a recording.");
    }

    static SoundPatchAsset Patch(DatabasePartition p_Partition) => p_Partition.PrimaryInstanceCtr as SoundPatchAsset
        ?? throw new BuildException(BuildError.Unsupported, $"{p_Partition.Name} is a {p_Partition.PrimaryInstanceCtr.GetType().Name}, which has no parts to change.", Field: "sound");

    static DatabasePartition Load(IEngineMounter p_Mounter, GUID p_Partition)
    {
        if (!p_Mounter.TryGetPartitionByGuid(p_Partition, out var s_Name, out var s_Object))
            throw new BuildException(BuildError.NotFound, $"The sound {p_Partition} is not in the mounted game.", Field: "sound");

        using var s_Reader = new EbxReader();
        return s_Reader.ParsePartition(s_Name, s_Object.FirstVariant);
    }

    static AudioGraphNodePort Constant(float p_Value) => new() { UnconnectedValue = p_Value };

    /// <summary>What a value of the graph depends on.</summary>
    sealed record Source
    {
        public IReadOnlySet<string> Events { get; init; } = new HashSet<string>();

        /// <summary>The parameters, "Distance" for the distance to the listener and "random".</summary>
        public IReadOnlySet<string> Values { get; init; } = new HashSet<string>();

        public float Near { get; init; }
        public float Far { get; init; } = float.PositiveInfinity;
        public bool WhenStopped { get; init; }
        public bool? FirstPerson { get; init; }

        public Source With(Source p_Other) => this with { Events = Events.Union(p_Other.Events).ToHashSet(), Values = Values.Union(p_Other.Values).ToHashSet() };
    }

    /// <param name="Switcher">The node whose <paramref name="Value"/>-th wave this layer is, when a parameter picks it.</param>
    sealed record GraphLayer(string Id, SamplerNodeData Sampler, Source Start, WaveSwitcherNodeData? Switcher, string? Parameter, int? Value,
        IReadOnlyList<string> Picks, IReadOnlyList<CtrRef<SoundWaveAsset>> Waves);

    /// <summary>
    /// Follows a sound graph from its samplers back to the events that start them. Every value of a graph has one node
    /// that writes it.
    /// </summary>
    sealed class SoundGraph
    {
        const string c_Distance = "Distance";
        const string c_Random = "random";
        const string c_FirstPerson = "IsFirstPerson";

        // Parameters that tell separate actions apart. Any other choice stays inside one layer.
        static readonly string[] s_ActionParameters = ["ActionType", "IsShortReload"];

        // The names the engine sends to weapon sounds.
        static readonly Dictionary<uint, string> s_Names = new[]
        {
            "Fire", c_ShotFired, "FireStopped", "Reload", "ReloadEnd", "Bolt", "Action", "Melee", "LockOn", "Deactivated", "Start", "Stop",
            "ActionType", "IsShortReload", c_FirstPerson, "FireLogicType", "ZoomLevel", "OverheatLevel", "LockAmount", "DetonatorActive"
        }.ToDictionary(RimeLib.Frostbite.Utils.HashQuick);

        readonly DatabasePartition m_Partition;
        readonly SoundGraphData m_Graph;
        readonly Dictionary<ushort, Func<Source>> m_Writers = [];
        readonly Dictionary<ushort, Source> m_Sources = [];
        readonly Dictionary<ushort, WaveSwitcherNodeData> m_Switchers = [];

        public SoundGraph(DatabasePartition p_Partition)
        {
            m_Partition = p_Partition;
            m_Graph = (SoundGraphData)Instance(Patch(p_Partition).Graph)!;
            foreach (var s_Instance in p_Partition.InstanceMap.Values)
                AddWriters(s_Instance);
        }

        public IEnumerable<GraphLayer> Layers()
        {
            var s_Seen = new HashSet<WaveSwitcherNodeData>();
            foreach (var (s_Id, s_Instance) in m_Partition.InstanceMap)
            {
                // A sampler that nothing starts never plays.
                if (s_Instance is not SamplerNodeData { Trigger.IsConnected: true } s_Sampler)
                    continue;

                var s_Start = Of(s_Sampler.Trigger);
                if (!s_Sampler.ExternalWave.IsConnected)
                {
                    if (!s_Sampler.Wave.IsNull())
                        yield return new GraphLayer(s_Id.ToString()!, s_Sampler, s_Start, null, null, null, [], [s_Sampler.Wave]);
                    continue;
                }

                if (!m_Switchers.TryGetValue(s_Sampler.ExternalWave.ValueIndex, out var s_Switcher) || s_Switcher.Waves.Count == 0)
                    continue;

                var s_Picks = s_Switcher.IsRandom ? [c_Random] : Of(s_Switcher.Index).Values.Order(StringComparer.Ordinal).ToArray();
                if (s_Picks is not [var s_Parameter] || !s_ActionParameters.Contains(s_Parameter))
                {
                    yield return new GraphLayer(s_Id.ToString()!, s_Sampler, s_Start, null, null, null, s_Picks, s_Switcher.Waves);
                    continue;
                }

                if (!s_Seen.Add(s_Switcher))
                    continue;

                for (var i = 0; i < s_Switcher.Waves.Count; i++)
                    yield return new GraphLayer($"{s_Id}:{i}", s_Sampler, s_Start, s_Switcher, s_Parameter, i, [], [s_Switcher.Waves[i]]);
            }
        }

        public void Play(GraphLayer p_Layer, CtrRef<SoundWaveAsset> p_Wave, bool p_Loops)
        {
            if (p_Layer.Switcher != null)
            {
                p_Layer.Switcher.Waves[p_Layer.Value!.Value] = p_Wave;
                return;
            }

            var s_Sampler = p_Layer.Sampler;
            s_Sampler.Wave = p_Wave;
            s_Sampler.BasePitch = 1;
            s_Sampler.ExternalWave = Constant(0);
            s_Sampler.Variation = Constant(0);
            s_Sampler.Offset = Constant(0);
            s_Sampler.Step = Constant(0);
            s_Sampler.EnableStep = Constant(0);
            s_Sampler.ShuffleSegments = false;
            if (p_Loops || s_Sampler.Loop == LoopType.LtNone)
                return;

            // An automatic weapon starts a loop with the trigger. A single recording has to start with every shot.
            s_Sampler.Loop = LoopType.LtNone;
            s_Sampler.Release = Constant(0);
            if (p_Layer.Start.WhenStopped || p_Layer.Start.Events.Contains(c_ShotFired) || !p_Layer.Start.Events.Contains("Fire") || Received(c_ShotFired) is not { } s_Shot)
                return;

            // Other views hear every shot too, so the volume does what the trigger did for them.
            if (p_Layer.Start.FirstPerson == true && Received(c_FirstPerson) is { } s_FirstPerson)
                s_Sampler.Amplitude = new AudioGraphNodePort { UnconnectedValue = s_Sampler.Amplitude.UnconnectedValue, ValueIndex = s_FirstPerson.ValueIndex, IsConnected = true };
            s_Sampler.Trigger = s_Shot;
        }

        /// <summary>Starts these layers of one sampler only for the players who do not hold the weapon.</summary>
        public void PlayForOthers(List<GraphLayer> p_Layers, string p_Sound)
        {
            if (Received(c_FirstPerson) is not { } s_FirstPerson)
                throw new BuildException(BuildError.InvalidInput, $"The sound {p_Sound} is the same for all players. It cannot have a part for other players only.", Field: "heardByOthers");

            var (s_Id, s_Sampler, s_Switcher) = (p_Layers[0].Id, p_Layers[0].Sampler, p_Layers[0].Switcher);
            var s_Silent = s_FirstPerson;
            if (s_Switcher != null)
            {
                // The switcher plays its default wave for an index without a wave, and the selector takes its last value.
                var s_Choices = Enumerable.Range(0, s_Switcher.Waves.Count).Append((int)s_Switcher.DefaultIndex);
                var s_Selector = new SimpleValueSelectorNodeData
                {
                    Index = s_Switcher.Index,
                    OutValues = s_Choices.Select(p_Choice => p_Layers.Any(p_L => p_L.Value == p_Choice) ? 1f : 0f).ToList(),
                    Out = NewValue()
                };
                AddNode(s_Sampler, s_Selector, s_Id + "/selector");

                s_Silent = NewValue();
                AddNode(s_Sampler, new SimpleTransformNodeData
                {
                    X = s_Selector.Out,
                    Y = s_FirstPerson,
                    Operation = SimpleTransformOperation.SimpleTransformOperation_Multiply,
                    Z = s_Silent
                }, s_Id + "/silent");
            }

            // Without another default, the case would start for every value.
            var s_Case = new SwitcherEntry { CaseTrigger = NewValue(), CaseValue = 0 };
            AddNode(s_Sampler, new SwitcherNodeData
            {
                Trigger = s_Sampler.Trigger,
                Value = s_Silent,
                DefaultCaseValue = -1,
                Outputs = [Add(s_Case, s_Id + "/others")]
            }, s_Id + "/switcher");
            s_Sampler.Trigger = s_Case.CaseTrigger;
        }

        AudioGraphNodePort NewValue() => new() { ValueIndex = m_Graph.ValueCount++, IsConnected = true };

        /// <summary>Adds a node before a sampler. The engine updates the nodes in the order of the graph.</summary>
        void AddNode(SamplerNodeData p_Sampler, AudioGraphNodeData p_Node, string p_Name) =>
            m_Graph.Nodes.Insert(m_Graph.Nodes.FindIndex(p_N => Instance(p_N) == p_Sampler), Add(p_Node, p_Name));

        CtrRef<T> Add<T>(T p_Instance, string p_Name) where T : DataContainer
        {
            GUID s_Id = AssetIds.For(m_Partition.PartitionGuid.ToString()!, p_Name);
            m_Partition.InstanceMap.Add(s_Id, p_Instance);
            return new CtrRef<T>(m_Partition.PartitionGuid, s_Id);
        }

        /// <summary>The value of an event or parameter that the graph receives.</summary>
        AudioGraphNodePort? Received(string p_Name) => m_Partition.InstanceMap.Values.OfType<ReceiveEntry>()
            .FirstOrDefault(p_E => p_E.Out.IsConnected && Instance(p_E.Source) is { } s_Source && Name(s_Source) == p_Name)?.Out;

        Source Of(AudioGraphNodePort p_Port)
        {
            if (!p_Port.IsConnected)
                return new Source();
            if (m_Sources.TryGetValue(p_Port.ValueIndex, out var s_Known))
                return s_Known;

            // A graph can feed a value back into itself, which adds nothing to what it depends on.
            m_Sources[p_Port.ValueIndex] = new Source();
            return m_Sources[p_Port.ValueIndex] = m_Writers.TryGetValue(p_Port.ValueIndex, out var s_Writer) ? s_Writer() : new Source();
        }

        void Add(AudioGraphNodePort p_Out, Func<Source> p_Source)
        {
            if (p_Out.IsConnected)
                m_Writers.TryAdd(p_Out.ValueIndex, p_Source);
        }

        void AddWriters(DataContainer p_Node)
        {
            switch (p_Node)
            {
                case ReceiveEntry s_Receive:
                    Add(s_Receive.Out, () => Instance(s_Receive.Source) switch
                    {
                        AudioGraphEvent s_Event => new Source { Events = new HashSet<string> { Name(s_Event) } },
                        { } s_Parameter => Value(Name(s_Parameter)),
                        _ => new Source()
                    });
                    break;

                case MixerReceiveEntry s_Mixer:
                    Add(s_Mixer.Out, () => Value("surroundings"));
                    break;

                case PhysicsNodeData s_Physics:
                    Add(s_Physics.Distance, () => Value(c_Distance));
                    break;

                case NumberGeneratorNodeData s_Number:
                    Add(s_Number.Y, () => Value(c_Random));
                    break;

                case WaveSwitcherNodeData { Wave.IsConnected: true } s_Waves:
                    m_Switchers.TryAdd(s_Waves.Wave.ValueIndex, s_Waves);
                    break;

                case MultiCrossfaderNodeData s_Crossfader:
                    AddCrossfader(s_Crossfader);
                    break;

                case SwitcherNodeData s_Switcher:
                    foreach (var s_Case in s_Switcher.Outputs.Select(Instance).OfType<SwitcherEntry>())
                        Add(s_Case.CaseTrigger, () => Chosen(s_Switcher.Trigger, s_Switcher.Value, s_Case.CaseValue));
                    break;

                case DeMuxNodeData s_DeMux:
                    for (var i = 0; i < s_DeMux.Outputs.Count; i++)
                    {
                        var s_Value = i;
                        if (Instance(s_DeMux.Outputs[i]) is DeMuxOutput s_Output)
                            Add(s_Output.Trigger, () => Chosen(s_DeMux.Trigger, s_DeMux.Value, s_Value));
                    }
                    break;

                case LogicalExpressionNodeData s_Logic:
                    Add(s_Logic.Trigger, () => Any(s_Logic.Inputs.Select(Instance).OfType<LogicalExpressionEntry>().Select(p_E => p_E.Trigger)));
                    break;

                case ValueSelectorNodeData s_Selector:
                    Add(s_Selector.Out, () => Any(s_Selector.Inputs.Select(Instance).OfType<ValueSelectorEntry>().Select(p_E => p_E.Input).Append(s_Selector.Value)));
                    break;

                case SimpleValueSelectorNodeData s_Selector:
                    Add(s_Selector.Out, () => Of(s_Selector.Index));
                    break;

                case SimpleTransformNodeData s_Transform:
                    Add(s_Transform.Z, () => Any([s_Transform.X, s_Transform.Y]));
                    break;

                case ScaleClampNodeData s_Scale:
                    Add(s_Scale.Out, () => Of(s_Scale.In));
                    break;

                case ParameterFilterLinearNodeData s_Filter:
                    Add(s_Filter.Out, () => Of(s_Filter.In));
                    break;

                case EventGateNodeData s_Gate:
                    Add(s_Gate.Out, () => Of(s_Gate.In));
                    break;

                case AdsrNodeData s_Envelope:
                    Add(s_Envelope.Value, () => Of(s_Envelope.Trigger));
                    Add(s_Envelope.Finished, () => Of(s_Envelope.Release));
                    break;

                case ConditionGroup s_Condition:
                    Add(s_Condition.True, () => Any([s_Condition.X, s_Condition.Y]));
                    break;

                case TimerNodeData s_Timer:
                    Add(s_Timer.Tick, () => Of(s_Timer.Start));
                    break;

                case SamplerNodeData s_Sampler:
                    Add(s_Sampler.Finished, () => Of(s_Sampler.Trigger));
                    break;
            }
        }

        /// <summary>A group fades in where the one before it fades out.</summary>
        void AddCrossfader(MultiCrossfaderNodeData p_Node)
        {
            var s_Begin = 0f;
            foreach (var s_Group in p_Node.CrossfaderGroups.Select(Instance).OfType<MultiCrossfaderGroup>())
            {
                var s_Near = s_Begin;
                s_Begin = s_Group.FadeBegin;

                Add(s_Group.Start, () =>
                {
                    var s_Start = Of(p_Node.Start);
                    return Of(p_Node.Control).Values.Contains(c_Distance)
                        ? s_Start with { Near = MathF.Max(s_Start.Near, s_Near), Far = MathF.Min(s_Start.Far, s_Group.FadeEnd) }
                        : s_Start;
                });
                Add(s_Group.Stop, () => Of(p_Node.Stop) with { WhenStopped = true });
                Add(s_Group.Amplitude, () => Of(p_Node.Control));
            }
        }

        Source Chosen(AudioGraphNodePort p_Trigger, AudioGraphNodePort p_Value, float p_Case)
        {
            var s_Source = Of(p_Trigger);
            return Of(p_Value).Values.Contains(c_FirstPerson) ? s_Source with { FirstPerson = p_Case != 0 } : s_Source;
        }

        Source Any(IEnumerable<AudioGraphNodePort> p_Ports) => p_Ports.Select(Of).Aggregate((p_A, p_B) => p_A.With(p_B));

        DataContainerBase? Instance(CtrRefBase p_Reference) => m_Partition.FindInstance(p_Reference.InstanceId);

        static Source Value(string p_Name) => new() { Values = new HashSet<string> { p_Name } };

        static string Name(DataContainerBase p_Value)
        {
            var s_Hash = ((AudioGraphParameter)p_Value).NameHash;
            return s_Names.GetValueOrDefault(s_Hash, s_Hash.ToString());
        }
    }
}
