using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Shader;

namespace RimeLib.Cmd
{
    /// <summary>The mounted shader databases and which shaders each holds, read once per mounter.</summary>
    internal sealed class ShaderDatabaseIndex
    {
        // One per mounter: converting reads the source game's and the target game's in turn.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IEngineMounter, ShaderDatabaseIndex> m_Indices = new();

        public IEngineMounter Mounter { get; }
        public IShaderDatabaseBuilder Builder { get; }

        /// <summary>By name, with a loader for the data, the shader keys held and the render paths (null: not known).</summary>
        public List<(string Name, Func<byte[]> Load, ISet<uint> Keys, IReadOnlyCollection<string>? RenderPaths)> Databases { get; } = new();

        public HashSet<uint> AllKeys { get; } = new();

        /// <summary>Shader partition names by key, for the keys a mounted partition has.</summary>
        public Dictionary<uint, string> Names { get; } = new();

        private ShaderDatabaseIndex(IEngineMounter p_Mounter)
        {
            Mounter = p_Mounter;
            Builder = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(p_Mounter.GetEngineType());
            m_Keys = new("shader-keys", Builder.GetType());
            m_KeptDeclarations = new("shader-declarations", Builder.GetType());
            m_Reading = new("shader-textures", Builder.GetType());
            Install = InstallOf(p_Mounter);
            var s_Found = new List<(string Name, Func<byte[]> Load)>();

            foreach (var (s_Name, s_Resource) in p_Mounter.GetResources().OrderBy(p_R => p_R.Key, StringComparer.Ordinal))
            {
                if (s_Resource.FirstVariant.GetResourceType() is not (ResourceType.IShaderDatabase or ResourceType.DxShaderDatabase))
                    continue;

                var s_Variant = s_Resource.FirstVariant;
                // Read out of the game once and kept in the build cache (per install: the game's databases never
                // change): reading one replays its bundle's patch and decompresses it, most of a database build's time.
                var s_Kept = BuildCache.Dir == null ? null
                    : Path.Combine(BuildCache.Dir, "shaderdb-sources", string.Concat(s_Name.ToLowerInvariant().Select(p_C => char.IsLetterOrDigit(p_C) ? p_C : '_'))
                        + "-" + Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(System.Text.Encoding.UTF8.GetBytes(s_Name.ToLowerInvariant())))[..8] + ".bin");
                byte[] Load()
                {
                    var s_Loaded = Read();
                    LeaveRoom(s_Loaded.Length);
                    return s_Loaded;
                }

                byte[] Read()
                {
                    if (s_Kept != null && File.Exists(s_Kept))
                        return File.ReadAllBytes(s_Kept);
                    byte[] s_Data;
                    s_Data = s_Variant.ReadAll();
                    if (s_Kept != null)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(s_Kept)!);
                        File.WriteAllBytes(s_Kept + ".tmp", s_Data);
                        File.Move(s_Kept + ".tmp", s_Kept, true);
                    }
                    return s_Data;
                }

                s_Found.Add((s_Name.ToLowerInvariant(), Load));
            }

            foreach (var (s_Name, s_Load, (s_Keys, s_Paths)) in Each(s_Found, p_D => (p_D.Name, p_D.Load, KeysOf(p_D.Name, p_D.Load))))
            {
                Databases.Add((s_Name, s_Load, s_Keys, s_Paths));
                AllKeys.UnionWith(s_Keys);
            }

            foreach (var s_Key in AllKeys)
            {
                if (p_Mounter.TryGetPartitionByHashLower(s_Key, out var s_Partition))
                    Names[s_Key] = s_Partition.OriginalName.ToLowerInvariant();
            }
        }

        private readonly KeptResults m_Keys, m_KeptDeclarations, m_Reading;

        /// <summary>The game as installed and mounted, which what is read out of its databases is kept for.</summary>
        public string Install { get; }

        /// <summary>
        /// The size and time of the game's archives, and the superbundles mounted in their order: which of a database's
        /// variants comes first is theirs.
        /// </summary>
        private static string InstallOf(IEngineMounter p_Mounter)
        {
            var s_Path = p_Mounter.GetGamePath();
            var s_Files = Directory.Exists(s_Path)
                ? new DirectoryInfo(s_Path).EnumerateFiles("*", new EnumerationOptions { RecurseSubdirectories = true })
                    .Where(p_F => p_F.Extension.ToLowerInvariant() is ".toc" or ".sb" or ".cat").Concat(MountedFiles(p_Mounter))
                : MountedFiles(p_Mounter);
            return string.Join("\n", s_Files.Select(p_F => $"{p_F.FullName}:{p_F.Length}:{p_F.LastWriteTimeUtc.Ticks}").Distinct().Order(StringComparer.Ordinal)
                .Append("--").Concat(p_Mounter.GetMountedSuperbundles()));
        }

        // Those of a mod are not in the game's directory.
        private static IEnumerable<FileInfo> MountedFiles(IEngineMounter p_Mounter) =>
            p_Mounter.GetMountedSuperbundles().SelectMany(p_Mounter.GetSuperbundleFiles).Select(p_P => new FileInfo(p_P)).Where(p_F => p_F.Exists);

        // Parsed, a database takes hundreds of megabytes: a few at a time.
        private static List<TResult> Each<T, TResult>(IEnumerable<T> p_Databases, Func<T, TResult> p_Read) =>
            p_Databases.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(p_Read).ToList();

        private byte[] Kept(KeptResults p_Results, string p_Name, string p_What, Func<byte[]> p_Read) => p_Results.Get(KeptResults.Inputs(p_Writer =>
        {
            p_Writer.Write(Install);
            p_Writer.Write(p_Name);
            p_Writer.Write(p_What);
        }), p_Read);

        private (ISet<uint> Keys, IReadOnlyCollection<string>? RenderPaths) KeysOf(string p_Name, Func<byte[]> p_Load)
        {
            using var s_Reader = new BinaryReader(new MemoryStream(Kept(m_Keys, p_Name, "", () =>
            {
                var (s_Keys, s_Paths) = Builder.GetShaderKeysAndRenderPaths(p_Load());
                return KeptResults.Inputs(p_Writer =>
                {
                    Write(p_Writer, s_Keys);
                    p_Writer.Write(s_Paths?.Count ?? -1);
                    foreach (var s_Path in s_Paths ?? [])
                        p_Writer.Write(s_Path);
                });
            })));
            var s_Read = ReadKeys(s_Reader);
            var s_Count = s_Reader.ReadInt32();
            return (s_Read, s_Count < 0 ? null : Enumerable.Range(0, s_Count).Select(_ => s_Reader.ReadString()).ToList());
        }

        private static void Write(BinaryWriter p_Writer, IEnumerable<uint> p_Keys)
        {
            var s_Keys = p_Keys.ToList();
            p_Writer.Write(s_Keys.Count);
            foreach (var s_Key in s_Keys)
                p_Writer.Write(s_Key);
        }

        private static HashSet<uint> ReadKeys(BinaryReader p_Reader) => Enumerable.Range(0, p_Reader.ReadInt32()).Select(_ => p_Reader.ReadUInt32()).ToHashSet();

        private const long c_CollectEvery = 384L << 20;
        private static long s_SinceCollected;

        /// <summary>
        /// Parsed, a database takes several times its size, and going through all of a game's leaves gigabytes that the
        /// runtime is in no hurry to collect: they are collected every few databases.
        /// </summary>
        private static void LeaveRoom(long p_Size)
        {
            var s_Since = System.Threading.Interlocked.Add(ref s_SinceCollected, p_Size);
            if (s_Since < c_CollectEvery || System.Threading.Interlocked.CompareExchange(ref s_SinceCollected, 0, s_Since) != s_Since)
                return;

            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, false);
        }

        public static ShaderDatabaseIndex Get(IEngineMounter p_Mounter)
        {
            lock (m_Indices)
                return m_Indices.GetValue(p_Mounter, p_M => new ShaderDatabaseIndex(p_M));
        }

        private ShaderDeclarations? m_Declarations;

        /// <summary>The vertex declarations each shader has solutions for, over every mounted database.</summary>
        public ShaderDeclarations Declarations => m_Declarations ??= ShaderDeclarations.Merge(Each(Databases, p_D =>
        {
            using var s_Reader = new BinaryReader(new MemoryStream(Kept(m_KeptDeclarations, p_D.Name, "",
                () => KeptResults.Inputs(Builder.GetDeclarations(p_D.Load()).Write))));
            return ShaderDeclarations.Read(s_Reader);
        }));

        private HashSet<uint>? m_Volumes;

        /// <summary>
        /// The shaders that draw a destruction volume, by key: those that read its distance field. Their vertices carry
        /// which of its materials each part breaks to, which only such a shader's vertex shader passes on.
        /// </summary>
        public HashSet<uint> Volumes => m_Volumes ??= Each(Databases, p_D => ShadersReading(p_D.Name, p_D.Load, "distanceFieldTexture")).SelectMany(p_K => p_K).ToHashSet();

        private HashSet<uint> ShadersReading(string p_Name, Func<byte[]> p_Load, string p_Parameter)
        {
            using var s_Reader = new BinaryReader(new MemoryStream(Kept(m_Reading, p_Name, p_Parameter,
                () => KeptResults.Inputs(p_Writer => Write(p_Writer, Builder.GetShadersReading(p_Load(), p_Parameter))))));
            return ReadKeys(s_Reader);
        }

        private HashSet<string>? m_Imported;

        /// <summary>
        /// The shaders some mounted partition imports. The engine's own shaders are looked up by
        /// name, so nothing imports them.
        /// </summary>
        public HashSet<string> Imported => m_Imported ??= FindImported();

        private HashSet<string> FindImported()
        {
            var s_Reader = EngineInterfaceRegistry.Create<IPartitionImportReader>(Mounter.GetEngineType());
            var s_Partitions = Mounter.GetPartitions().ToList();
            var s_Read = new (GUID Guid, IReadOnlyCollection<GUID> Imports)?[s_Partitions.Count];
            System.Threading.Tasks.Parallel.For(0, s_Partitions.Count, i =>
            {
                try
                {
                    s_Read[i] = s_Reader.ReadImports(s_Partitions[i].Value.FirstVariant);
                }
                catch (Exception)
                {
                    // An unreadable header imports nothing here.
                }
            });

            var s_ImportedGuids = s_Read.Where(p_R => p_R != null).SelectMany(p_R => p_R!.Value.Imports).ToHashSet();
            var s_Imported = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < s_Partitions.Count; i++)
            {
                var s_Name = s_Partitions[i].Key.ToLowerInvariant();
                if (s_Read[i] is { } s_Entry && s_ImportedGuids.Contains(s_Entry.Guid) && IsShader(s_Name))
                    s_Imported.Add(s_Name);
            }

            return s_Imported;
        }

        public bool IsShader(string p_Partition) => AllKeys.Contains(Builder.GetShaderKey(p_Partition));
    }
}
