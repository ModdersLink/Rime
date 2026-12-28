using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Every mounted MeshVariationDatabase, read once per mounted game: which database has an entry for a mesh and
    /// variation, and which texture partitions a mesh's entries bind.
    ///
    /// The build pipeline moves texture bindings out of MeshMaterial and MeshMaterialVariation and
    /// into the MVDB. In shipped data the MVDB is the only place a mesh-to-texture binding exists,
    /// so no EBX walk can find one.
    ///
    /// An entry belongs to the (mesh, variation) pair, not to the level that ships it. Across the
    /// 831 shipped databases the entries for a given pair are byte-identical everywhere they
    /// appear. So the source database does not matter, and one index over everything mounted
    /// answers for any mesh in it.
    /// </summary>
    internal sealed class MeshVariationDbIndex
    {
        /// <summary>
        /// By the first database, which a copy of a mounter shares with its game. The index goes away with the game, and is
        /// made again when other databases are mounted.
        /// </summary>
        private static readonly ConditionalWeakTable<IObjectVariant, KeptIndex> s_Kept = new();

        private sealed record KeptIndex(List<IObjectVariant> Variants, MeshVariationDbIndex Index);

        /// <summary>The index of each mounter until it mounts more. Finding the databases takes a search through all partitions.</summary>
        private static readonly ConditionalWeakTable<IEngineMounter, MeshVariationDbIndex> s_OfMounter = new();

        /// <summary>The one last asked for with <see cref="Build"/>.</summary>
        private static MeshVariationDbIndex? s_Current;

        /// <summary>The first database that has an entry for a key, by key. The mesh is as RegistryDeriver names it.</summary>
        public Dictionary<(string Mesh, uint Hash), string> Databases { get; } = new();

        /// <summary>The first database that draws a mesh with a variation like the plain mesh, by key.</summary>
        public Dictionary<(string Mesh, uint Hash), string> Redirects { get; } = new();

        // Mesh partition guid -> the texture partition guids its entries bind. Keeping the entries
        // themselves would pin every parsed database in memory for no gain.
        private readonly Dictionary<GUID, HashSet<GUID>> m_Textures = new();

        /// <summary>Makes the index of this mounter the one that <see cref="TryGetTexturePartitions"/> answers from.</summary>
        public static void Build(IEngineMounter p_Mounter, IPartitionConverter p_Reader, TextWriter p_Writer) => s_Current = Of(p_Mounter, p_Reader, p_Writer);

        /// <summary>The index of a mounted game, read when it is not kept.</summary>
        public static MeshVariationDbIndex Of(IEngineMounter p_Mounter, IPartitionConverter p_Reader, TextWriter p_Writer)
        {
            if (s_OfMounter.TryGetValue(p_Mounter, out var s_Index))
                return s_Index;

            s_Index = Find(p_Mounter, p_Reader, p_Writer);
            s_OfMounter.AddOrUpdate(p_Mounter, s_Index);
            p_Mounter.Mounted -= Forget;
            p_Mounter.Mounted += Forget;
            return s_Index;
        }

        private static void Forget(object? p_Mounter, MountedEventArgs p_Args) => s_OfMounter.Remove((IEngineMounter)p_Mounter!);

        private static MeshVariationDbIndex Find(IEngineMounter p_Mounter, IPartitionConverter p_Reader, TextWriter p_Writer)
        {
            // One database per bundle, always named `<bundlePath>/MeshVariationDb_<platform>`. Match
            // on the name, so only a few hundred partitions are parsed instead of the whole game.
            var s_Databases = p_Mounter.GetPartitions().Where(p_P => p_P.Key.Contains("meshvariationdb", StringComparison.OrdinalIgnoreCase)).OrderBy(p_P => p_P.Key, StringComparer.Ordinal).ToList();
            var s_Variants = s_Databases.SelectMany(p_D => p_D.Value.Variants).ToList();
            if (s_Variants.Count > 0 && s_Kept.TryGetValue(s_Variants[0], out var s_Found) && s_Found.Variants.SequenceEqual(s_Variants))
                return s_Found.Index;

            var s_Index = new MeshVariationDbIndex();
            s_Index.Read(p_Mounter.GetEngineType(), p_Reader, s_Databases, p_Writer);
            if (s_Variants.Count > 0)
                s_Kept.AddOrUpdate(s_Variants[0], new KeptIndex(s_Variants, s_Index));
            return s_Index;
        }

        /// <summary>
        /// Parses in parallel, and merges after it in the order of the names: a closure adds a mesh's textures in the
        /// order found, and a build has to write the same file each time.
        /// </summary>
        private void Read(EngineType p_Engine, IPartitionConverter p_Reader, List<KeyValuePair<string, IMountedObject>> p_Databases, TextWriter p_Writer)
        {
            var s_Read = new (List<(string Mesh, uint Hash)> Keys, List<(string Mesh, uint Hash)> Redirects, List<(GUID Mesh, GUID Texture)> Textures)[p_Databases.Count];
            var s_Warnings = new ConcurrentBag<string>();
            Parallel.For(0, p_Databases.Count, p_Index =>
            {
                var (s_Name, s_Mounted) = p_Databases[p_Index];
                // Rules may keep state between calls, so each database gets its own.
                var s_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(p_Engine);
                var (s_Keys, s_Redirects, s_Textures) = s_Read[p_Index] = (new(), new(), new());
                try
                {
                    var s_First = s_Mounted.FirstVariant;
                    var s_Shipped = s_Mounted.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null && p_V.Cas)
                                    ?? s_Mounted.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null)
                                    ?? s_First;
                    var s_Database = p_Reader.FromPartitionObject(s_Name, s_Shipped);
                    var s_Entries = s_Rules.ReadEntries(s_Database).ToList();
                    foreach (var (s_Mesh, _, s_Entry) in s_Entries.Where(p_E => !p_E.Mesh.IsNull()))
                        s_Textures.AddRange(s_Rules.GetTextures(s_Entry).Select(p_T => (s_Mesh.PartitionGuid, p_T.PartitionGuid)));

                    if (!s_Name.EndsWith("meshvariationdb_win32", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (!ReferenceEquals(s_First, s_Shipped))
                    {
                        s_Database = p_Reader.FromPartitionObject(s_Name, s_First);
                        s_Entries = s_Rules.ReadEntries(s_Database).ToList();
                    }

                    s_Keys.AddRange(s_Entries.Select(p_E => (RegistryDeriver.KeyText(p_E.Mesh.PartitionGuid, p_E.Mesh.InstanceId), p_E.VariationHash)));
                    s_Redirects.AddRange(s_Rules.ReadRedirects(s_Database).Select(p_E => (RegistryDeriver.KeyText(p_E.Mesh.PartitionGuid, p_E.Mesh.InstanceId), p_E.VariationHash)));
                }
                catch (Exception s_Error)
                {
                    s_Warnings.Add($"WARN: could not index MVDB '{s_Name}': {s_Error.Message}");
                }
            });

            foreach (var s_Warning in s_Warnings)
                p_Writer.WriteLine(s_Warning);

            for (var i = 0; i < s_Read.Length; i++)
            {
                var (s_Keys, s_Redirects, s_Textures) = s_Read[i];
                var s_Database = p_Databases[i].Key.ToLowerInvariant();
                foreach (var s_Key in s_Keys)
                    Databases.TryAdd(s_Key, s_Database);

                foreach (var s_Key in s_Redirects)
                    Redirects.TryAdd(s_Key, s_Database);

                foreach (var (s_Mesh, s_Texture) in s_Textures)
                {
                    if (!m_Textures.TryGetValue(s_Mesh, out var s_Set))
                        m_Textures[s_Mesh] = s_Set = new HashSet<GUID>();
                    s_Set.Add(s_Texture);
                }
            }

            p_Writer.WriteLine($"MVDB index: {p_Databases.Count} database(s) read, binding textures for {m_Textures.Count} mesh partition(s).");
        }

        /// <summary>
        /// The texture partitions every mounted database binds for meshes in the given partition.
        /// </summary>
        public static bool TryGetTexturePartitions(GUID p_MeshPartitionGuid, [NotNullWhen(true)] out HashSet<GUID>? p_Textures)
        {
            p_Textures = null;
            return s_Current != null && s_Current.m_Textures.TryGetValue(p_MeshPartitionGuid, out p_Textures);
        }
    }
}
