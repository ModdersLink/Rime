using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Which texture partitions a mesh's MeshVariationDatabase entries bind, over every mounted
    /// database at once.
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
    public static class MeshVariationDbIndex
    {
        // Mesh partition guid -> the texture partition guids its entries bind. Keeping the entries
        // themselves would pin every parsed database in memory for no gain.
        private static readonly Dictionary<GUID, HashSet<GUID>> m_Textures = new();

        // Weak, so that a mounted game goes away with its last user.
        private static readonly WeakReference<IEngineMounter?> m_BuiltFor = new(null);

        /// <summary>
        /// Parses every mounted MeshVariationDatabase once. Cheap to call again, because it rebuilds
        /// only when handed a different mounter.
        /// </summary>
        /// <summary>
        /// A file to keep the index in between runs (null: none). Parsing every database of a fully mounted game takes
        /// minutes; the index only changes with the install, so it is reused while <see cref="CacheStamp"/> matches.
        /// </summary>
        public static string? CachePath { get; set; }

        /// <summary>What identifies the install the cached index was built from (e.g. the layout's size and time).</summary>
        public static string CacheStamp { get; set; } = "";

        public static void Build(IEngineMounter p_Mounter, IPartitionConverter p_Reader, TextWriter p_Writer)
        {
            if (m_BuiltFor.TryGetTarget(out var s_Last) && ReferenceEquals(s_Last, p_Mounter))
                return;

            m_Textures.Clear();

            if (CachePath != null && File.Exists(CachePath))
            {
                using var s_In = new StreamReader(CachePath);
                if (s_In.ReadLine() == CacheStamp)
                {
                    string? s_Line;
                    while ((s_Line = s_In.ReadLine()) != null)
                    {
                        var s_Tab = s_Line.IndexOf('	');
                        if (s_Tab < 0) continue;
                        var s_Set = new HashSet<GUID>();
                        foreach (var s_T in s_Line[(s_Tab + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries))
                            s_Set.Add(new GUID(s_T));
                        m_Textures[new GUID(s_Line[..s_Tab])] = s_Set;
                    }
                    m_BuiltFor.SetTarget(p_Mounter);
                    p_Writer.WriteLine($"MVDB index: textures for {m_Textures.Count} mesh partition(s), from {CachePath}");
                    return;
                }
                m_Textures.Clear();
            }

            var s_Databases = 0;
            var s_Entries = 0;


            // One database per bundle, always named `<bundlePath>/MeshVariationDb_<platform>`. Match
            // on the name, so only a few hundred partitions are parsed instead of the whole game. Parsed in
            // parallel (each worker its own rules), merged after in the order of the names: a closure adds a mesh's
            // textures in the order found, and a build has to write the same file each time.
            var s_Names = p_Mounter.GetPartitions().Where(p_P => p_P.Key.IndexOf("meshvariationdb", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            var s_Found = new List<(GUID Mesh, GUID Texture)>[s_Names.Count];
            var s_Warnings = new System.Collections.Concurrent.ConcurrentBag<string>();
            System.Threading.Tasks.Parallel.For(0, s_Names.Count,
                () => EngineInterfaceRegistry.Create<IMeshVariationRules>(p_Mounter.GetEngineType()),
                (p_Index, _, p_Local) =>
                {
                    var s_Item = s_Names[p_Index];
                    var s_Textures = s_Found[p_Index] = new List<(GUID Mesh, GUID Texture)>();
                    try
                    {
                        var s_Variant = s_Item.Value.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null && p_V.Cas)
                                        ?? s_Item.Value.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null)
                                        ?? s_Item.Value.FirstVariant;
                        var s_Db = p_Reader.FromPartitionObject(s_Item.Key, s_Variant);
                        System.Threading.Interlocked.Increment(ref s_Databases);
                        // Redirect entries alias the mesh's variation-0 set and bind nothing of their own.
                        foreach (var (s_Mesh, _, s_Entry) in p_Local.ReadEntries(s_Db))
                        {
                            if (s_Mesh.IsNull())
                                continue;
                            System.Threading.Interlocked.Increment(ref s_Entries);
                            foreach (var s_Texture in p_Local.GetTextures(s_Entry))
                                s_Textures.Add((s_Mesh.PartitionGuid, s_Texture.PartitionGuid));
                        }
                    }
                    catch (Exception s_Ex)
                    {
                        s_Warnings.Add($"WARN: could not index MVDB '{s_Item.Key}': {s_Ex.Message}");
                    }
                    return p_Local;
                },
                _ => { });
            foreach (var w in s_Warnings) p_Writer.WriteLine(w);
            foreach (var (s_Mesh, s_Texture) in s_Found.SelectMany(p_F => p_F))
            {
                if (!m_Textures.TryGetValue(s_Mesh, out var s_Set))
                {
                    s_Set = new HashSet<GUID>();
                    m_Textures[s_Mesh] = s_Set;
                }
                s_Set.Add(s_Texture);
            }

            m_BuiltFor.SetTarget(p_Mounter);

            p_Writer.WriteLine($"MVDB index: {s_Entries} entr(ies) from {s_Databases} database(s), binding textures for {m_Textures.Count} mesh partition(s).");

            if (CachePath != null)
            {
                using var s_Out = new StreamWriter(CachePath);
                s_Out.WriteLine(CacheStamp);
                foreach (var (s_Mesh, s_Set) in m_Textures)
                    s_Out.WriteLine(s_Mesh + "	" + string.Join(",", s_Set));
            }
        }

        /// <summary>
        /// The texture partitions every mounted database binds for meshes in the given partition.
        /// </summary>
        public static bool TryGetTexturePartitions(GUID p_MeshPartitionGuid, [NotNullWhen(true)] out HashSet<GUID>? p_Textures)
        {
            return m_Textures.TryGetValue(p_MeshPartitionGuid, out p_Textures);
        }
    }
}
