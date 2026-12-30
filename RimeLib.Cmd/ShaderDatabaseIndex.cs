using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Shader;

namespace RimeLib.Cmd
{
    /// <summary>The mounted shader databases and which shaders each holds, read once per mounter.</summary>
    internal sealed class ShaderDatabaseIndex
    {
        // One per mounter: converting reads the source game's and the target game's in turn.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IEngineMounter, Lazy<ShaderDatabaseIndex>> m_Indices = new();

        public IEngineMounter Mounter { get; }
        public IShaderDatabaseBuilder Builder { get; }

        /// <summary>By name, with the shader keys held and the render paths.</summary>
        public List<(string Name, IReadableObject Data, IReadOnlySet<uint> Keys, IReadOnlyCollection<string> RenderPaths)> Databases { get; } = new();

        public HashSet<uint> AllKeys { get; } = new();

        /// <summary>Shader partition names by key, for the keys a mounted partition has.</summary>
        public Dictionary<uint, string> Names { get; } = new();

        private ShaderDatabaseIndex(IEngineMounter p_Mounter)
        {
            Mounter = p_Mounter;
            Builder = p_Mounter.Create<IShaderDatabaseBuilder>();
            m_Keys = new("shader-keys", Builder.GetType());
            m_KeptDeclarations = new("shader-declarations", Builder.GetType());
            m_Reading = new("shader-textures", Builder.GetType());
            m_Install = new(() => InstallOf(p_Mounter));
            var s_Found = new List<(string Name, IReadableObject Data)>();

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
                s_Found.Add((s_Name.ToLowerInvariant(), s_Kept == null ? s_Variant : new KeptObject(s_Variant, s_Kept)));
            }

            foreach (var (s_Name, s_Data, (s_Keys, s_Paths)) in Each(s_Found, p_D => (p_D.Name, p_D.Data, KeysOf(p_D.Name, p_D.Data))))
            {
                Databases.Add((s_Name, s_Data, s_Keys, s_Paths));
                AllKeys.UnionWith(s_Keys);
            }

            foreach (var s_Key in AllKeys)
            {
                if (p_Mounter.TryGetPartitionByHashLower(s_Key, out var s_Partition))
                    Names[s_Key] = s_Partition.OriginalName.ToLowerInvariant();
            }
        }

        /// <summary>An object read once and kept in a file.</summary>
        private sealed class KeptObject(IReadableObject p_Object, string p_Path) : IReadableObject
        {
            public RimeReader GetReader()
            {
                if (!File.Exists(p_Path))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(p_Path)!);
                    using (var s_Reader = p_Object.GetReader())
                    using (var s_File = File.Create(p_Path + ".tmp"))
                        s_Reader.CopyTo(s_File);
                    File.Move(p_Path + ".tmp", p_Path, true);
                }

                return new RimeReader(File.OpenRead(p_Path));
            }

            public long GetSize() => p_Object.GetSize();
        }

        private readonly KeptResults m_Keys, m_KeptDeclarations, m_Reading;

        /// <summary>
        /// What is read out of a database is kept for the files of its superbundle. The game as a whole would not do: a
        /// level that is being built is mounted as well, and is another one each time.
        /// </summary>
        public string Identity(string p_Database)
        {
            if (!Mounter.TryGetResource(p_Database, out var s_Resource))
                return "";

            var s_Variant = s_Resource.FirstVariant;
            var s_Files = Mounter.GetSuperbundleFiles(s_Variant.GetContainedSuperbundle()).Select(p_P => new FileInfo(p_P)).Where(p_F => p_F.Exists).ToList();
            return s_Files.Count == 0 ? m_Install.Value
                : string.Join("\n", s_Files.Select(Describe).Append(s_Variant.GetContainedSuperbundle()).Append(s_Variant.GetContainedBundle() ?? ""));
        }

        private readonly Lazy<string> m_Install;

        private static string Describe(FileInfo p_File) => $"{p_File.FullName}:{p_File.Length}:{p_File.LastWriteTimeUtc.Ticks}";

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
            return string.Join("\n", s_Files.Select(Describe).Distinct().Order(StringComparer.Ordinal)
                .Append("--").Concat(p_Mounter.GetMountedSuperbundles()));
        }

        // Those of a mod are not in the game's directory.
        private static IEnumerable<FileInfo> MountedFiles(IEngineMounter p_Mounter) =>
            p_Mounter.GetMountedSuperbundles().SelectMany(p_Mounter.GetSuperbundleFiles).Select(p_P => new FileInfo(p_P)).Where(p_F => p_F.Exists);

        /// <summary>
        /// What is read of each database, in their order. Parsed, one takes hundreds of megabytes: a few at a time. Their sizes
        /// differ much, so each thread takes the next one when it is done.
        /// </summary>
        public static List<TResult> Each<T, TResult>(IEnumerable<T> p_Databases, Func<T, TResult> p_Read) =>
            Partitioner.Create(p_Databases, EnumerablePartitionerOptions.NoBuffering).AsParallel().AsOrdered().WithDegreeOfParallelism(8).Select(p_Read).ToList();

        private byte[] Kept(KeptResults p_Results, string p_Name, string p_What, Func<byte[]> p_Read) => p_Results.Get(KeptResults.Inputs(p_Writer =>
        {
            p_Writer.Write(KeptResults.TypesOf(Builder));
            p_Writer.Write(Identity(p_Name));
            p_Writer.Write(p_Name);
            p_Writer.Write(p_What);
        }), p_Read);

        private (IReadOnlySet<uint> Keys, IReadOnlyCollection<string> RenderPaths) KeysOf(string p_Name, IReadableObject p_Data)
        {
            using var s_Reader = new BinaryReader(new MemoryStream(Kept(m_Keys, p_Name, "", () =>
            {
                var s_Contents = Builder.GetContents(p_Data, c_VolumeParameter);
                DeclarationsOf(p_Name, () => s_Contents.Declarations);
                VolumesOf(p_Name, () => s_Contents.Reading);
                return KeptResults.Inputs(p_Writer =>
                {
                    Write(p_Writer, s_Contents.Keys);
                    p_Writer.Write(s_Contents.RenderPaths.Count);
                    foreach (var s_Path in s_Contents.RenderPaths)
                        p_Writer.Write(s_Path);
                });
            })));
            var s_Read = ReadKeys(s_Reader);
            return (s_Read, Enumerable.Range(0, s_Reader.ReadInt32()).Select(_ => s_Reader.ReadString()).ToList());
        }

        private static void Write(BinaryWriter p_Writer, IEnumerable<uint> p_Keys)
        {
            var s_Keys = p_Keys.ToList();
            p_Writer.Write(s_Keys.Count);
            foreach (var s_Key in s_Keys)
                p_Writer.Write(s_Key);
        }

        private static HashSet<uint> ReadKeys(BinaryReader p_Reader) => Enumerable.Range(0, p_Reader.ReadInt32()).Select(_ => p_Reader.ReadUInt32()).ToHashSet();

        public static ShaderDatabaseIndex Get(IEngineMounter p_Mounter) =>
            m_Indices.GetValue(p_Mounter, p_M => new Lazy<ShaderDatabaseIndex>(() => new ShaderDatabaseIndex(p_M))).Value;

        private ShaderDeclarations? m_Declarations;

        /// <summary>The vertex declarations each shader has solutions for, over every mounted database.</summary>
        public ShaderDeclarations Declarations => m_Declarations ??= ShaderDeclarations.Merge(Each(Databases, p_D =>
        {
            using var s_Reader = new BinaryReader(new MemoryStream(DeclarationsOf(p_D.Name, () => Builder.GetDeclarations(p_D.Data))));
            return ShaderDeclarations.Read(s_Reader);
        }));

        private byte[] DeclarationsOf(string p_Name, Func<ShaderDeclarations> p_Read) =>
            Kept(m_KeptDeclarations, p_Name, "", () => KeptResults.Inputs(p_Read().Write));

        private const string c_VolumeParameter = "distanceFieldTexture";

        private HashSet<uint>? m_Volumes;

        /// <summary>
        /// The shaders that draw a destruction volume, by key: those that read its distance field. Their vertices carry
        /// which of its materials each part breaks to, which only such a shader's vertex shader passes on.
        /// </summary>
        public HashSet<uint> Volumes => m_Volumes ??= Each(Databases, p_D =>
        {
            using var s_Reader = new BinaryReader(new MemoryStream(VolumesOf(p_D.Name, () => Builder.GetContents(p_D.Data, c_VolumeParameter).Reading)));
            return ReadKeys(s_Reader);
        }).SelectMany(p_K => p_K).ToHashSet();

        private byte[] VolumesOf(string p_Name, Func<IEnumerable<uint>> p_Read) =>
            Kept(m_Reading, p_Name, c_VolumeParameter, () => KeptResults.Inputs(p_Writer => Write(p_Writer, p_Read())));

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
