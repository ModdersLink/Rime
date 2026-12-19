using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Builds the bundle's mesh variation database from what its level partition reaches (see
    /// derive_mesh_variation_db): the keys come from the content, the entries from the databases of
    /// the mounted game. Replaces the bundle's database partition if it has one.
    /// </summary>
    [CommandDescription("Builds the bundle's mesh variation database from its level partition's content and the mounted game's databases.")]
    public class BuildMeshVariationDbCommand : Command
    {
        [CommandArgument(Description = "The level partition (LevelData or SubWorldData), or several roots separated by ';' (names or partition GUIDs) (e.g. every vehicle blueprint of an asset bundle): their keys are united and the database is named after the first. '-': no roots, only the placed variations (named after the first). Default: the bundle name without its platform prefix.", Optional = true)]
        public string? Partition { get; set; }

        [CommandArgument(Description = "The id of the mounted game to resolve everything outside the bundle with.", Optional = true)]
        public int Id { get; set; } = 1;

        [CommandArgument(Description = "Object variations placements use, as root@hash pairs separated by ';' (root: a name or partition GUID, as above; hash: the placement's variation hash, decimal). Each adds only the keys the root's meshes have with that variation, from whichever game database binds them, so a root the level already ships keeps its own appearance; a pair no database in the game binds fails the build.", Optional = true)]
        public string? Variations { get; set; }

        /// <summary>The root of the first placed variation, which names a variations-only database.</summary>
        private string FirstVariationRoot()
        {
            var s_First = (Variations ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault() ?? "";
            var s_At = s_First.LastIndexOf('@');
            return s_At > 0 ? s_First[..s_At] : "";
        }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_BundleContext = (BundleBuildingContext)p_Context;
            var s_SbContext = (SbBuildingContext)s_BundleContext.Parent!;
            var s_BaseContext = (BaseContext)s_SbContext.Parent!;

            if (!s_BaseContext.GetMounters().TryGetValue(Id, out var s_Mounter))
            {
                p_Writer.WriteLine($"Id ({Id}) is not valid, ensure you mounted a game first.");
                return false;
            }

            if (s_Mounter.GetEngineType() != s_SbContext.EngineType)
            {
                p_Writer.WriteLine($"Cross-engine support has not been added, ({s_Mounter.GetEngineType()} != {s_SbContext.EngineType})");
                return false;
            }

            var s_BundleName = s_BundleContext.BundleName.ToLowerInvariant();
            // "-": no roots, only the placed variations (a bundle whose placements reuse meshes the level ships)
            var s_VariationsOnly = Partition == "-";
            var s_Roots = (s_VariationsOnly ? FirstVariationRoot() : Partition ?? (s_BundleName.StartsWith("win32/") ? s_BundleName["win32/".Length..] : s_BundleName)).ToLowerInvariant()
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                // A partition GUID (what a level save records per placed blueprint) names its partition.
                .Select(p_R => System.Guid.TryParse(p_R, out _) && !s_Mounter.TryGetPartition(p_R, out _)
                    && s_Mounter.TryGetPartitionByGuid(new GUID(p_R), out var s_ByGuid, out _) ? s_ByGuid.ToLowerInvariant() : p_R)
                .Distinct().ToArray();
            // A GUID that names no partition is a placement whose blueprint is gone: the closure reports it, and it
            // has no meshes to look up.
            foreach (var s_Gone in s_Roots.Where(p_R => System.Guid.TryParse(p_R, out _)))
                p_Writer.WriteLine($"Root {s_Gone} names no partition; left out.");
            s_Roots = s_Roots.Where(p_R => !System.Guid.TryParse(p_R, out _)).ToArray();
            if (s_Roots.Length == 0)
            {
                p_Writer.WriteLine("No roots name a partition; no database built.");
                return true;
            }

            var s_Root = s_Roots[0];
            var s_Name = $"{s_Root}/meshvariationdb_win32";

            var s_Partitions = BundlePartitionVariant.All(s_BundleContext);
            var s_Deriver = new RegistryDeriver(s_Mounter, p_N => s_Partitions.GetValueOrDefault(p_N), s_Partitions.Keys);
            foreach (var s_R in s_Roots)
            {
                if (s_Deriver.GetVariant(s_R) == null)
                {
                    p_Writer.WriteLine($"No partition named '{s_R}' in the bundle or the mounted game.");
                    return false;
                }
            }

            var s_MeshDeriver = new MeshVariationDeriver(s_Deriver);
            // Each root's placements decide which variation its meshes are looked up with; a root only adds a plain
            // entry for the bundle's other meshes, so an asset bundle needs every root's keys, not the first's.
            var s_Result = s_VariationsOnly ? new MeshVariationDeriver.Result() : s_MeshDeriver.Derive(s_Root, s_Partitions.Keys.Where(p_N => p_N != s_Name), p_Writer, s_SbContext.DerivedMeshes.GetValueOrDefault);
            foreach (var s_R in s_Roots.Skip(1).Where(_ => !s_VariationsOnly))
                s_Result.Keys.UnionWith(s_MeshDeriver.Derive(s_R, s_Partitions.Keys.Where(p_N => p_N != s_Name), TextWriter.Null, s_SbContext.DerivedMeshes.GetValueOrDefault).Keys);
            if (s_Roots.Length > 1)
                p_Writer.WriteLine($"{s_Roots.Length} roots: {s_Result.Keys.Count} keys together.");
            s_SbContext.DerivedMeshes[s_Root] = s_Result.Keys.Select(p_K => p_K.Mesh).ToHashSet();
            // The variations placements use (a level save records one per placement), which the roots' own content
            // never reaches: the client draws a placed mesh only through its (mesh, variation) entry, and a missing
            // one is a null read once the mesh is in view.
            var s_Unbound = new List<string>();
            var s_Aliases = new Dictionary<(string Mesh, uint Hash), object>();
            foreach (var s_Pair in (Variations ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var s_At = s_Pair.LastIndexOf('@');
                if (s_At <= 0 || !uint.TryParse(s_Pair[(s_At + 1)..], out var s_Hash))
                {
                    p_Writer.WriteLine($"Variation '{s_Pair}' is not root@hash.");
                    return false;
                }

                var s_VRoot = s_Pair[..s_At].ToLowerInvariant();
                if (System.Guid.TryParse(s_VRoot, out _) && !s_Mounter.TryGetPartition(s_VRoot, out _))
                    s_VRoot = s_Mounter.TryGetPartitionByGuid(new GUID(s_VRoot), out var s_ByGuid, out _) ? s_ByGuid.ToLowerInvariant() : s_VRoot;
                if (s_Deriver.GetVariant(s_VRoot) == null)
                {
                    p_Writer.WriteLine($"Variation {s_Hash} of '{s_VRoot}': no partition of that name; left out.");
                    continue;
                }

                var s_VKeys = s_MeshDeriver.DeriveVariationKeys(s_VRoot, s_Hash, out var s_Meshes, out var s_RedirectOnly);
                // A key only a redirect binds draws the mesh's variation-0 set. The redirect itself would need that
                // entry registered before this database (an unchecked lookup on the client), so the database carries
                // a plain entry with the variation-0 materials under the placed hash: the same look, nothing to order.
                var s_Aliased = 0;
                foreach (var s_Key in s_RedirectOnly)
                {
                    var s_Plain = (s_Key.Mesh, 0u);
                    if (!s_MeshDeriver.Pool.TryGetValue(s_Plain, out var s_PlainEntries))
                    {
                        s_Unbound.Add($"{s_VRoot} with variation {s_Hash} (a redirect in {string.Join(", ", s_MeshDeriver.Redirects[s_Key])} aliases {s_Deriver.PartitionName(s_Key.Mesh) ?? s_Key.Mesh}'s plain entry, which no database binds)");
                        continue;
                    }

                    var s_Holders = s_MeshDeriver.Redirects[s_Key];
                    var s_From = s_PlainEntries.FirstOrDefault(p_E => s_Holders.Contains(p_E.Database));
                    if (s_From.Entry == null)
                        s_From = s_PlainEntries[0];
                    var s_Guid = new GUID(new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"alias {s_Key.Mesh}@{s_Key.Hash}"))));
                    if (s_Aliases.TryAdd(s_Key, s_MeshDeriver.Rules.AliasEntry(s_From.Entry, s_Key.Hash, s_Guid)))
                        s_Aliased++;
                }

                if (s_RedirectOnly.Count > 0)
                    p_Writer.WriteLine($"Variation {s_Hash} of {s_VRoot}: {s_RedirectOnly.Count} key(s) only a redirect binds, {s_Aliased} new, carried as the plain entry's materials from {string.Join(", ", s_RedirectOnly.SelectMany(p_K => s_MeshDeriver.Redirects[p_K]).Distinct())}.");
                if (s_VKeys.Count == 0 && s_RedirectOnly.Count > 0)
                    continue;

                if (s_Meshes == 0)
                {
                    p_Writer.WriteLine($"Variation {s_Hash} of {s_VRoot}: it draws no mesh; nothing to bind.");
                    continue;
                }

                if (s_VKeys.Count == 0)
                {
                    s_Unbound.Add($"{s_VRoot} with variation {s_Hash}");
                    continue;
                }

                var s_New = s_VKeys.Count(p_K => s_Result.Keys.Add(p_K));
                p_Writer.WriteLine($"Variation {s_Hash} of {s_VRoot}: {s_VKeys.Count} key(s), {s_New} new, from {string.Join(", ", s_VKeys.Select(p_K => s_MeshDeriver.Pool[p_K][0].Database).Distinct())}.");
            }

            if (s_Unbound.Count > 0)
            {
                foreach (var s_U in s_Unbound)
                    p_Writer.WriteLine($"UNBOUND {s_U}: no mesh variation database in the game binds its meshes with it; the client would draw them with no variation set.");
                p_Writer.WriteLine($"{s_Unbound.Count} placed variation(s) no database binds; not built.");
                return false;
            }

            var s_Entries = s_MeshDeriver.EntriesFor(s_Result.Keys);
            s_Entries.AddRange(s_Aliases.Where(p_A => !s_Result.Keys.Contains(p_A.Key))
                .OrderBy(p_A => p_A.Key.Mesh, StringComparer.Ordinal).ThenBy(p_A => p_A.Key.Hash).Select(p_A => p_A.Value));
            if (s_Entries.Count == 0 && s_MeshDeriver.Rules.OmitsEmptyDatabase)
            {
                s_BundleContext.RemovePartition(s_Name);
                p_Writer.WriteLine($"No entries; '{s_Name}' is left out, as the engine ships no empty database.");
                return true;
            }

            // The bundle's own database, or the game's of that name, keeps its guids; any other one
            // serves as a template under a new partition guid.
            var s_Template = s_Deriver.ParseCopy(s_Name);
            if (s_Template == null)
            {
                var s_Any = s_MeshDeriver.Pool.Values.First()[0].Database;
                s_Template = s_Deriver.ParseCopy(s_Any)!;
                // Named after the database, so a rebuild gives the same guid (a random one made every build differ).
                s_Template.PartitionGuid = new GUID(new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes(s_Name))));
            }

            s_Template.Name = s_Name;
            s_MeshDeriver.Rules.SetEntries(s_Template, s_Entries);

            var s_Generator = EngineInterfaceRegistry.Create<IPartitionGenerator>(s_SbContext.EngineType);
            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream))
                s_Generator.Generate(s_Template, s_Writer);

            var s_Bytes = s_Stream.ToArray();

            // Read it back, so a database that doesn't parse never reaches the bundle.
            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_SbContext.EngineType);
            var s_Reread = s_Converter.FromPartitionObject(s_Name, new BundlePartitionVariant(new SbBuildingContext.MemoryReader(s_Bytes), s_BundleName));
            var s_RereadCount = s_MeshDeriver.Rules.ReadEntries(s_Reread).Count();
            if (s_RereadCount != s_Entries.Count)
            {
                p_Writer.WriteLine($"The built database reads back with {s_RereadCount} entries instead of {s_Entries.Count}; not added.");
                return false;
            }

            s_BundleContext.RemovePartition(s_Name);
            s_BundleContext.AddRawPartitionBytes(s_Name, s_Bytes);
            if (s_Template.PrimaryInstance.InstanceId is DataContainerId.Guid s_Primary)
                s_BundleContext.AddMeshVariationDbRegistryRef(s_Template.PartitionGuid, s_Primary.Id);

            // What the entries bind (textures above all) has to ship too, with its own closure;
            // whatever the bundle or its dependencies already carry is skipped there.
            var s_Needed = s_Entries
                .SelectMany(p_E => Game.AnalyzeRegistryCommand.References(p_E, p_E.GetType().Name, 0))
                .Select(p_R => p_R.Ref.PartitionGuid).Distinct()
                .Select(p_G => s_Mounter.TryGetPartitionByGuid(p_G, out var s_N, out _) ? s_N.ToLowerInvariant() : null)
                .Where(p_N => p_N != null && !s_BundleContext.GetPartitions().ContainsKey(p_N!))
                .OrderBy(p_N => p_N, StringComparer.Ordinal).ToList();
            if (PartitionClosure.Create((BundleBuildingContext)p_Context, Id, [], TextWriter.Null) is not { } s_Adder)
            {
                p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                return false;
            }

            s_Adder.AddAll(s_Needed, p_Writer);
            if (s_Needed.Count > 0)
                p_Writer.WriteLine($"Added {s_Needed.Count} partition(s) the entries bind, with their closure.");

            p_Writer.WriteLine($"Built '{s_Name}' with {s_Entries.Count} entries ({s_Bytes.Length} bytes).");

            // Against the game's database of that name, when there is one.
            if (s_Mounter.TryGetPartition(s_Name, out var s_Retail))
            {
                var s_Shipped = s_Converter.FromPartitionObject(s_Name, s_Retail.FirstVariant);
                var s_ShippedKeys = s_MeshDeriver.Rules.ReadEntries(s_Shipped).Select(p_E => (s_Deriver.Key(p_E.Mesh.PartitionGuid, p_E.Mesh.InstanceId), p_E.VariationHash)).ToHashSet();
                p_Writer.WriteLine($"The game's '{s_Name}': {s_ShippedKeys.Count} entries, {s_ShippedKeys.Count(s_Result.Keys.Contains)} of them built, {s_Result.Keys.Count(p_K => !s_ShippedKeys.Contains(p_K))} built that it lacks.");
                foreach (var (s_Key, s_Hash) in s_ShippedKeys.Where(p_K => !s_Result.Keys.Contains(p_K)))
                    p_Writer.WriteLine($"  MISSING {s_Deriver.PartitionName(s_Key) ?? s_Key} variation {s_Hash}");
            }
            return true;
        }
    }
}
