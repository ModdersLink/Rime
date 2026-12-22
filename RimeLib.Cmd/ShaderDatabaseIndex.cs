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

                var (s_Keys, s_Paths) = Builder.GetShaderKeysAndRenderPaths(Load());
                Databases.Add((s_Name.ToLowerInvariant(), Load, s_Keys, s_Paths));
                AllKeys.UnionWith(s_Keys);
            }

            foreach (var s_Key in AllKeys)
            {
                if (p_Mounter.TryGetPartitionByHashLower(s_Key, out var s_Partition))
                    Names[s_Key] = s_Partition.OriginalName.ToLowerInvariant();
            }
        }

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
        public ShaderDeclarations Declarations => m_Declarations ??= ShaderDeclarations.Merge(Databases.Select(p_D => Builder.GetDeclarations(p_D.Load())));

        private HashSet<uint>? m_Volumes;

        /// <summary>
        /// The shaders that draw a destruction volume, by key: those that read its distance field. Their vertices carry
        /// which of its materials each part breaks to, which only such a shader's vertex shader passes on.
        /// </summary>
        public HashSet<uint> Volumes => m_Volumes ??= Databases.SelectMany(p_D => Builder.GetShadersReading(p_D.Load(), "distanceFieldTexture")).ToHashSet();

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
