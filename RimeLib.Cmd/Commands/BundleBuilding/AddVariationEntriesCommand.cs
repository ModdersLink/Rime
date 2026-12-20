using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Copies into a bundle's mesh variation database the entries and redirect entries of a mounted
    /// game's database whose mesh the bundle ships, and that it has no entry for yet. The game draws a mesh only with an entry for it, so a database converted from another
    /// engine gains the entries of the game's own meshes the bundle ships. What the entries bind is
    /// added with its closure.
    /// </summary>
    [CommandDescription("Copies a mounted game's mesh variation database entries for the meshes this bundle ships into a database of the bundle.")]
    public class AddVariationEntriesCommand : Command
    {
        [CommandArgument(Description = "The bundle's mesh variation database, e.g. levels/mp_prison/mp_prison/meshvariationdb_win32.")]
        public string? Partition { get; set; }

        [CommandArgument(Description = "The game's database to copy from, e.g. levels/mp_subway/mp_subway/meshvariationdb_win32, or * for every database of the game, for the meshes no database of the superbundle's bundles has an entry for: run once they are all built.")]
        public string? Source { get; set; }

        [CommandArgument(Description = "The id of the mounted game.", Optional = true)]
        public int Id { get; set; } = 1;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Partition) || string.IsNullOrWhiteSpace(Source))
            {
                p_Writer.WriteLine("usage: add_variation_entries <partition> <source> [id]");
                return false;
            }

            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Sb = (SbBuildingContext)s_Bundle.Parent!;
            if (!((BaseContext)s_Sb.Parent!).GetMounters().TryGetValue(Id, out var s_Game) || s_Game.GetEngineType() != s_Sb.EngineType)
            {
                p_Writer.WriteLine($"Id ({Id}) is not a mounted game of this engine.");
                return false;
            }

            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Sb.EngineType);
            var s_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(s_Sb.EngineType);
            var s_Name = Partition!.ToLowerInvariant();
            var s_Variants = BundlePartitionVariant.All(s_Bundle);
            if (!s_Variants.TryGetValue(s_Name, out var s_Variant))
            {
                p_Writer.WriteLine($"The bundle has no partition '{Partition}'.");
                return false;
            }

            var s_Every = Source == "*";
            if (!s_Every && !s_Game.TryGetPartition(Source!.ToLowerInvariant(), out _))
            {
                p_Writer.WriteLine($"Game {Id} has no partition '{Source}'.");
                return false;
            }

            if (PartitionClosure.Create(s_Bundle, Id, [], TextWriter.Null) is not { } s_Closure)
            {
                p_Writer.WriteLine($"No game {Id} of this bundle's engine is mounted to add their closure from.");
                return false;
            }

            var s_Database = s_Converter.FromPartitionObject(s_Name, s_Variant);
            DatabasePartitionBase Read(string p_Name) => s_Converter.FromPartitionObject(p_Name, s_Game.TryGetPartition(p_Name, out var s_Mounted)
                ? s_Mounted.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null) ?? s_Mounted.FirstVariant
                : throw new InvalidDataException($"Game {Id} has no partition '{p_Name}'."));

            // The meshes the bundle ships itself: a dependency bundle's meshes have their entries
            // there, and a mesh registered twice freezes the client.
            bool Ships(CtrRefBase p_Mesh) => !p_Mesh.IsNull() && s_Game.TryGetPartitionByGuid(p_Mesh.PartitionGuid, out var s_Mesh, out _)
                && s_Variants.ContainsKey(s_Mesh.ToLowerInvariant());

            var s_Known = s_Rules.ReadEntries(s_Database).Select(p_E => (p_E.Mesh.PartitionGuid, p_E.VariationHash))
                .Concat(s_Rules.ReadRedirects(s_Database).Select(p_E => (p_E.Mesh.PartitionGuid, p_E.VariationHash))).ToHashSet();
            List<object> Copied(IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> p_Entries) =>
                p_Entries.Where(p_E => Ships(p_E.Mesh) && s_Known.Add((p_E.Mesh.PartitionGuid, p_E.VariationHash))).Select(p_E => p_E.Entry).ToList();
            var s_Entries = new List<object>();
            var s_Redirects = new List<object>();
            var s_Lacking = new Dictionary<GUID, string>();
            if (s_Every)
            {
                // Every mesh the bundle ships that no database of the superbundle's bundles has an entry for. An entry
                // is the same in every database that has it, so the first by name serves.
                var s_Entered = s_Known.Select(p_K => p_K.PartitionGuid).ToHashSet();
                foreach (var (s_Other, s_OtherVariant) in s_Sb.GetBundles().Where(p_B => !string.Equals(p_B.Key, s_Bundle.BundleName, StringComparison.OrdinalIgnoreCase))
                             .SelectMany(p_B => p_B.Value.Partitions.Select(p_P => (p_P.Key.ToLowerInvariant(), (IObjectVariant)new BundlePartitionVariant(p_P.Value, p_B.Key))))
                             .Concat(s_Variants.Select(p_V => (p_V.Key, p_V.Value))).Where(p_P => p_P.Item1 != s_Name && IsDatabase(p_P.Item1)))
                    s_Entered.UnionWith(s_Rules.ReadEntries(s_Converter.FromPartitionObject(s_Other, s_OtherVariant)).Select(p_E => p_E.Mesh.PartitionGuid));
                foreach (var s_Mesh in s_Bundle.GetResources().Where(p_R => p_R.Value.GetResourceType() == ResourceType.MeshSet).Select(p_R => p_R.Key.ToLowerInvariant()))
                    if (s_Variants.TryGetValue(s_Mesh, out var s_MeshVariant)
                        && s_Converter.FromPartitionObject(s_Mesh, s_MeshVariant).PartitionGuid is var s_Guid && !s_Entered.Contains(s_Guid))
                        s_Lacking[s_Guid] = s_Mesh;

                foreach (var s_Other in s_Game.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(IsDatabase).Distinct().Order(StringComparer.Ordinal))
                {
                    if (s_Lacking.Count == 0)
                        break;
                    var s_Found = s_Rules.ReadEntries(Read(s_Other)).Where(p_E => !p_E.Mesh.IsNull() && p_E.VariationHash == 0 && s_Lacking.ContainsKey(p_E.Mesh.PartitionGuid)).ToList();
                    foreach (var (s_Mesh, _, s_Entry) in s_Found)
                        if (s_Lacking.Remove(s_Mesh.PartitionGuid, out var s_MeshName))
                        {
                            s_Entries.Add(s_Entry);
                            p_Writer.WriteLine($"  {s_MeshName}: its entry from '{s_Other}'");
                        }
                }

                // The game takes the variation of a mesh particle without looking whether it has one, and crashes drawing it.
                foreach (var s_Mesh in s_Lacking.Values.Order(StringComparer.Ordinal))
                    p_Writer.WriteLine($"  {s_Mesh}: no database of the game has an entry for it");
            }
            else
            {
                var s_SourceDb = Read(Source!.ToLowerInvariant());
                s_Entries = Copied(s_Rules.ReadEntries(s_SourceDb));
                s_Redirects = Copied(s_Rules.ReadRedirectEntries(s_SourceDb));
            }

            if (s_Entries.Count + s_Redirects.Count == 0)
            {
                p_Writer.WriteLine($"'{Source}' has no entry for a mesh the bundle ships that '{s_Name}' lacks.");
                return s_Lacking.Count == 0;
            }

            s_Rules.AddEntries(s_Database, s_Entries, s_Redirects);
            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream))
                EngineInterfaceRegistry.Create<IPartitionGenerator>(s_Sb.EngineType).Generate(s_Database, s_Writer);

            // Read it back, so a database that doesn't parse never reaches the bundle.
            var s_Bytes = s_Stream.ToArray();
            var s_Reread = s_Converter.FromPartitionObject(s_Name, new BundlePartitionVariant(new SbBuildingContext.MemoryReader(s_Bytes), s_Bundle.BundleName));
            var s_Expected = s_Rules.ReadEntries(s_Database).Count();
            if (s_Rules.ReadEntries(s_Reread).Count() != s_Expected)
            {
                p_Writer.WriteLine($"The database reads back without its {s_Expected} entries; left as it was.");
                return false;
            }

            s_Bundle.RemovePartition(s_Name);
            s_Bundle.AddRawPartitionBytes(s_Name, s_Bytes);

            var s_Needed = s_Entries.Concat(s_Redirects)
                .SelectMany(p_E => Game.AnalyzeRegistryCommand.References(p_E, p_E.GetType().Name, 0))
                .Select(p_R => p_R.Ref.PartitionGuid).Distinct()
                .Select(p_G => s_Game.TryGetPartitionByGuid(p_G, out var s_N, out _) ? s_N.ToLowerInvariant() : null)
                .OfType<string>().Where(p_N => !s_Bundle.GetPartitions().ContainsKey(p_N))
                .OrderBy(p_N => p_N, StringComparer.Ordinal).ToList();
            s_Closure.AddAll(s_Needed, p_Writer);

            p_Writer.WriteLine($"'{s_Name}' gained {s_Entries.Count} entr(ies) and {s_Redirects.Count} redirect(s) from '{Source}'; " +
                $"{s_Needed.Count} partition(s) they bind added with their closure.");
            return s_Lacking.Count == 0;
        }

        private static bool IsDatabase(string p_Name) => p_Name.Contains("meshvariationdb", StringComparison.OrdinalIgnoreCase);
    }
}
