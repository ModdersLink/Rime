using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Frostbite.Core;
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
        [CommandArgument(Description = "The level partition (LevelData or SubWorldData), or several roots separated by ';' (e.g. every vehicle blueprint of an asset bundle): their keys are united and the database is named after the first. Default: the bundle name without its platform prefix.", Optional = true)]
        public string? Partition { get; set; }

        [CommandArgument(Description = "The id of the mounted game to resolve everything outside the bundle with.", Optional = true)]
        public int Id { get; set; } = 1;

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
            var s_Roots = (Partition ?? (s_BundleName.StartsWith("win32/") ? s_BundleName["win32/".Length..] : s_BundleName)).ToLowerInvariant()
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var s_Root = s_Roots[0];
            var s_Name = $"{s_Root}/meshvariationdb_win32";


            // A cached build for the same inputs: this bundle's partitions and the meshes other bundles' databases took.
            // "plain-v2": a plainly used mesh no game database has gets the engine's plain entry (MeshVariationDeriver)
            var s_CacheKey = BuildCache.Key("mvdb", new[] { "plain-v2" }.Concat(s_Roots).Append("--")
                .Concat(s_BundleContext.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => p_N != s_Name).OrderBy(p_N => p_N, StringComparer.Ordinal))
                .Append("--")
                .Concat(s_SbContext.DerivedMeshes.Where(p_D => !string.Equals(p_D.Key, s_Root, StringComparison.OrdinalIgnoreCase))
                    .SelectMany(p_D => p_D.Value.Select(p_M => p_D.Key.ToLowerInvariant() + "|" + p_M)).OrderBy(p_N => p_N, StringComparer.Ordinal)));
            if (BuildCache.Has(s_CacheKey, "meshes", "needed", "ids", "data"))
            {
                s_SbContext.DerivedMeshes[s_Root] = BuildCache.ReadLines(s_CacheKey!, "meshes").ToHashSet(StringComparer.Ordinal);
                var s_CachedBytes = BuildCache.ReadBytes(s_CacheKey!, "data");
                s_BundleContext.RemovePartition(s_Name);
                if (s_CachedBytes.Length == 0)
                {
                    p_Writer.WriteLine($"No entries (build cache); '{s_Name}' is left out.");
                    return true;
                }
                s_BundleContext.AddRawPartitionBytes(s_Name, s_CachedBytes);
                var s_Ids = BuildCache.ReadLines(s_CacheKey!, "ids");
                if (s_Ids.Length == 2)
                    s_BundleContext.AddMeshVariationDbRegistryRef(new GUID(s_Ids[0]), new GUID(s_Ids[1]));
                var s_CachedNeeded = BuildCache.ReadLines(s_CacheKey!, "needed").Where(p_N => !s_BundleContext.GetPartitions().ContainsKey(p_N)).ToList();
                if (PartitionClosure.Create((BundleBuildingContext)p_Context, Id, [], TextWriter.Null) is not { } s_CachedAdder)
                {
                    p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                    return false;
                }
                s_CachedAdder.AddAll(s_CachedNeeded, p_Writer);
                p_Writer.WriteLine($"'{s_Name}' from the build cache ({s_CachedBytes.Length} bytes); added {s_CachedNeeded.Count} partition(s) the entries bind, with their closure.");
                return true;
            }

            var s_Partitions = BundlePartitionVariant.All(s_BundleContext);
            var s_Deriver = new RegistryDeriver(s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, p_N => s_Partitions.GetValueOrDefault(p_N), s_Partitions.Keys);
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
            var s_Result = s_MeshDeriver.Derive(s_Root, s_Partitions.Keys.Where(p_N => p_N != s_Name), p_Writer, s_SbContext.DerivedMeshes.GetValueOrDefault);
            foreach (var s_R in s_Roots.Skip(1))
                s_Result.Keys.UnionWith(s_MeshDeriver.Derive(s_R, s_Partitions.Keys.Where(p_N => p_N != s_Name), TextWriter.Null, s_SbContext.DerivedMeshes.GetValueOrDefault).Keys);
            if (s_Roots.Length > 1)
                p_Writer.WriteLine($"{s_Roots.Length} roots: {s_Result.Keys.Count} keys together.");
            s_SbContext.DerivedMeshes[s_Root] = s_Result.Keys.Select(p_K => p_K.Mesh).ToHashSet();
            var s_Entries = s_MeshDeriver.EntriesFor(s_Result.Keys);
            if (s_Entries.Count == 0 && s_MeshDeriver.Rules.OmitsEmptyDatabase)
            {
                BuildCache.Write(s_CacheKey, "meshes", s_SbContext.DerivedMeshes[s_Root]);
                BuildCache.Write(s_CacheKey, "needed", Array.Empty<string>());
                BuildCache.Write(s_CacheKey, "ids", Array.Empty<string>());
                BuildCache.Write(s_CacheKey, "data", Array.Empty<byte>());
                s_BundleContext.RemovePartition(s_Name);
                p_Writer.WriteLine($"No entries; '{s_Name}' is left out, as the engine ships no empty database.");
                return true;
            }

            // The bundle's own database, or the game's of that name, keeps its guids; any other one
            // serves as a template under a new partition guid.
            var s_Template = s_Deriver.ParseCopy(s_Name);
            if (s_Template == null)
            {
                var s_Any = s_MeshDeriver.Pool.Values.First();
                s_Template = s_Deriver.ParseCopy(s_Any)!;
                // from the database's name, so the same build makes the same bytes (a cached and a fresh build agree)
                s_Template.PartitionGuid = new GUID(new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes("meshvariationdb:" + s_Name))));
            }

            s_Template.Name = s_Name;
            s_MeshDeriver.Rules.SetEntries(s_Template, s_Entries);

            var s_Generator = s_BaseContext.PartitionsOf(s_Mounter).Writer;
            var s_Bytes = s_Generator.ToBytes(s_Template);

            // Read it back, so a database that doesn't parse never reaches the bundle.
            var s_Converter = s_BaseContext.PartitionsOf(s_Mounter).Reader;
            var s_Reread = s_Converter.FromPartitionObject(s_Name, new BundlePartitionVariant(new MemoryObject(s_Bytes), s_BundleName));
            var s_RereadCount = s_MeshDeriver.Rules.ReadEntries(s_Reread).Count();
            if (s_RereadCount != s_Entries.Count)
            {
                p_Writer.WriteLine($"The built database reads back with {s_RereadCount} entries instead of {s_Entries.Count}; not added.");
                return false;
            }

            s_BundleContext.ReplacePartition(s_Name, s_Bytes);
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
            BuildCache.Write(s_CacheKey, "meshes", s_SbContext.DerivedMeshes[s_Root]);
            BuildCache.Write(s_CacheKey, "needed", s_Needed!);
            BuildCache.Write(s_CacheKey, "ids", s_Template.PrimaryInstance.InstanceId is DataContainerId.Guid s_CachePrimary
                ? new[] { s_Template.PartitionGuid.ToString(), s_CachePrimary.Id.ToString() } : Array.Empty<string>());
            BuildCache.Write(s_CacheKey, "data", s_Bytes);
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
