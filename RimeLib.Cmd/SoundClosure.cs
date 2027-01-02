using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The sounds and movies of a converted closure: which of them are whole, and the chunks with their waves' audio,
    /// which both games store in the same codecs and segment layout, and so as they are.
    /// </summary>
    internal sealed class SoundClosure
    {
        private static readonly HashSet<string> s_DataAssets = ["SoundWaveAsset", "ImpulseResponseAsset"];
        private static readonly HashSet<string> s_SoundAssets = ["SoundPatchAsset", "SoundPatchConfigurationAsset"];

        /// <summary>Fields of sounds the target has none of, so what they refer to is not missed.</summary>
        private static readonly HashSet<string> s_Unused = ["ReferencedData", "Policy"];

        /// <summary>The field that limits how many sounds of a kind play at once: most have none.</summary>
        private const string c_Scope = "Scope";

        private readonly IEngineMounter m_Mounter;
        private readonly IReadOnlyDictionary<(GUID Partition, GUID Instance), (GUID Partition, GUID Instance)> m_Equivalents;
        private readonly Dictionary<GUID, byte[]> m_Data = new();

        public SoundClosure(IEngineMounter p_Mounter, IReadOnlyDictionary<(GUID Partition, GUID Instance), (GUID Partition, GUID Instance)> p_Equivalents)
        {
            m_Mounter = p_Mounter;
            m_Equivalents = p_Equivalents;
        }

        /// <summary>
        /// Takes the sounds out of the parsed partitions that would be converted with something missing, each with
        /// what: the game plays a patch's nodes without checking that their waves are there, so a wave without its
        /// chunks goes with every patch that plays it, and a patch with every configuration of it.
        /// </summary>
        public IReadOnlyList<(string Name, string Reason)> TakeIncomplete(Dictionary<string, DatabasePartitionBase> p_Parsed, IEnumerable<DatabasePartitionBase> p_Earlier)
        {
            var s_Taken = new List<(string, string)>();

            void Take(string p_Name, string p_Reason)
            {
                p_Parsed.Remove(p_Name);
                s_Taken.Add((p_Name, p_Reason));
            }

            foreach (var (s_Name, s_Partition) in p_Parsed.Where(p_P => s_DataAssets.Contains(Type(p_P.Value))).ToList())
                if (Chunks(s_Partition).Select(p_C => Problem(p_C.Id, p_C.Size)).FirstOrDefault(p_P => p_P != null) is { } s_Problem)
                    Take(s_Name, s_Problem);

            var s_Shipped = p_Parsed.Values.Concat(p_Earlier).Select(p_P => p_P.PartitionGuid).ToHashSet();
            var s_Sounds = p_Parsed.Where(p_P => s_SoundAssets.Contains(Type(p_P.Value))).ToDictionary();
            for (var s_Again = true; s_Again;)
            {
                s_Again = false;
                foreach (var (s_Name, s_Partition) in s_Sounds.ToList())
                {
                    if (Needed(s_Partition).FirstOrDefault(p_R => !s_Shipped.Contains(p_R.PartitionGuid) && !Equivalent(p_R)) is not { } s_Missing)
                        continue;

                    Take(s_Name, $"it plays {(m_Mounter.TryGetPartitionByGuid(s_Missing.PartitionGuid, out var s_Wave, out _) ? s_Wave : s_Missing)}, which is not converted");
                    s_Sounds.Remove(s_Name);
                    s_Shipped.Remove(s_Partition.PartitionGuid);
                    s_Again = true;
                }
            }

            return s_Taken;
        }

        /// <summary>
        /// Adds the chunks of the converted partitions' waves. The game reads one by its id from the superbundle, and
        /// the variations it keeps in memory, as it does an impulse response, from the bundle while that loads: a wave
        /// with such variations has its chunks in both.
        /// </summary>
        public void AddChunks(IEnumerable<DatabasePartitionBase> p_Converted, BundleBuildingContext p_Context, TextWriter p_Log)
        {
            var s_SbContext = (SbBuildingContext)p_Context.Parent!;
            var s_Meta = EngineInterfaceRegistry.Create<IChunkMetaWriter>(s_SbContext.EngineType);
            var (s_Waves, s_Streamed, s_Kept, s_Size) = (0, 0, 0, 0L);
            foreach (var s_Partition in p_Converted.Where(p_P => s_DataAssets.Contains(Type(p_P))))
            {
                var s_Asset = s_Partition.PrimaryInstance;
                var s_Hash = (int)RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name);
                var s_Persistent = s_Asset.GetType().GetProperty("PersistentVariationCount") is not { } s_Count || Convert.ToInt32(s_Count.GetValue(s_Asset)) > 0;
                ++s_Waves;
                foreach (var (s_Id, _) in Chunks(s_Partition))
                {
                    var s_Chunk = s_SbContext.MakeChunk(s_Id, m_Data[s_Id], s_Meta.Create(s_Hash, null), s_Hash);
                    if (!s_SbContext.GetChunks().ContainsKey(s_Id))
                        (s_Streamed, s_Size) = (s_Streamed + 1, s_Size + s_Chunk.GetSize());
                    s_SbContext.AddChunk(s_Id, s_Chunk);
                    if (!s_Persistent)
                        continue;
                    p_Context.AddChunk(s_Id, s_Chunk);
                    ++s_Kept;
                }
            }

            if (s_Waves > 0)
                p_Log.WriteLine($"SOUND {s_Waves} wave(s) with {s_Streamed} chunk(s) of {s_Size >> 20} MB in the superbundle, {s_Kept} of them in the bundle too");
        }

        /// <summary>Adds the chunks of the converted partitions' movies, which both games play in the same codec, to the superbundle, where the game reads one by its id.</summary>
        public void AddMovies(IEnumerable<DatabasePartitionBase> p_Converted, BundleBuildingContext p_Context, TextWriter p_Log)
        {
            var s_SbContext = (SbBuildingContext)p_Context.Parent!;
            var s_Meta = EngineInterfaceRegistry.Create<IChunkMetaWriter>(s_SbContext.EngineType);
            foreach (var s_Partition in p_Converted.Where(p_P => Type(p_P) == "MovieTextureAsset"))
            {
                T Of<T>(string p_Field) => (T)s_Partition.PrimaryInstance.GetType().GetProperty(p_Field)!.GetValue(s_Partition.PrimaryInstance)!;
                var s_Hash = (int)RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name);
                foreach (var (s_Id, s_Size) in new[] { (Of<GUID>("ChunkGuid"), Of<uint>("ChunkSize")), (Of<GUID>("SubtitleChunkGuid"), Of<uint>("SubtitleChunkSize")) }.Where(p_C => p_C.Item1 != GUID.Empty))
                {
                    if (Problem(s_Id, s_Size) is { } s_Problem)
                    {
                        p_Log.WriteLine($"MOVIE {s_Partition.Name} will not play: {s_Problem}");
                        continue;
                    }
                    s_SbContext.AddChunk(s_Id, s_SbContext.MakeChunk(s_Id, m_Data[s_Id], s_Meta.Create(s_Hash, null), s_Hash));
                    p_Log.WriteLine($"MOVIE {s_Partition.Name} with its chunk of {s_Size >> 20} MB in the superbundle");
                }
            }
        }

        private static string Type(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance.GetType().Name;

        private static IEnumerable<(GUID Id, uint Size)> Chunks(DatabasePartitionBase p_Data) =>
            ((IEnumerable)p_Data.PrimaryInstance.GetType().GetProperty("Chunks")!.GetValue(p_Data.PrimaryInstance)!).Cast<object>()
            .Select(p_C => ((GUID)p_C.GetType().GetProperty("ChunkId")!.GetValue(p_C)!, (uint)p_C.GetType().GetProperty("ChunkSize")!.GetValue(p_C)!));

        /// <summary>Reads a chunk, or says why its wave cannot be played without it.</summary>
        private string? Problem(GUID p_Id, uint p_Size)
        {
            if (m_Data.ContainsKey(p_Id))
                return null;
            if (!m_Mounter.TryGetChunk(p_Id, out _))
                return $"its chunk {p_Id} is not in the game";
            // The flag says the stored chunk is compressed, which this one would not be.
            if (p_Id.HasCompressionFlag())
                return $"its chunk {p_Id} is compressed";

            var s_Data = MountedTextures.WholeChunk(m_Mounter, p_Id).ReadAll();
            if (s_Data.Length != p_Size)
                s_Data = Unframed(s_Data);
            if (s_Data.Length != p_Size)
                return $"its chunk {p_Id} has {s_Data.Length} bytes where the wave says {p_Size}";

            m_Data[p_Id] = s_Data;
            return null;
        }

        /// <summary>A chunk without the headers a game with codecs of its own splits even uncompressed ones by, which segments' offsets do not count.</summary>
        private static byte[] Unframed(byte[] p_Data)
        {
            try
            {
                using var s_Reader = new CodecRimeReader(new RimeReader(new MemoryStream(p_Data), Endianness.BigEndian));
                return s_Reader.ReadBytes((int)s_Reader.Length);
            }
            catch (InvalidDataException)
            {
                return p_Data;
            }
        }

        /// <summary>What a sound refers to in other partitions and cannot do without.</summary>
        private static IEnumerable<CtrRefBase> Needed(DatabasePartitionBase p_Sound) => p_Sound.Instances
            .SelectMany(p_I => p_I.GetType().GetProperties().Where(p_P => !s_Unused.Contains(p_P.Name) && p_P.Name != c_Scope && p_P.GetIndexParameters().Length == 0)
                .SelectMany(p_P => PartitionConversion.ReferencesIn(p_P.GetValue(p_I))))
            .Where(p_R => !p_R.IsNull() && p_R.PartitionGuid != p_Sound.PartitionGuid);

        private bool Equivalent(CtrRefBase p_Ref) =>
            m_Equivalents.ContainsKey((p_Ref.PartitionGuid, PartitionConversion.InstanceGuid(p_Ref.PartitionGuid, p_Ref.InstanceId)));
    }
}
