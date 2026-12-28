using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Derives the registry of the bundle being built with the engine's registry rules (see
    /// derive_registry), reading the bundle's own partitions first and the mounted game for the rest.
    /// The result replaces what generate_registry_container would store, for emit_subworld_registry.
    /// </summary>
    [CommandDescription("Derives the bundle's registry from its level partition with the engine's measured registry rules.")]
    public class DeriveRegistryContainerCommand : Command
    {
        [CommandArgument(Description = "The level partition (LevelData or SubWorldData). Default: the bundle name without its platform prefix.", Optional = true)]
        public string? Partition { get; set; }

        [CommandArgument(Description = "The id of the mounted game to resolve everything outside the bundle with.", Optional = true)]
        public int Id { get; set; } = 1;

        [CommandArgument(Description = "Comma-separated names of more partitions in the bundle whose content gets entries, such as a vehicle that only a mod places.", Optional = true)]
        public string? Also { get; set; }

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
            var s_Root = (Partition ?? (s_BundleName.StartsWith("win32/") ? s_BundleName["win32/".Length..] : s_BundleName)).ToLowerInvariant();
            string[] s_Roots = [s_Root, ..(Also ?? "").ToLowerInvariant().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

            var s_Partitions = BundlePartitionVariant.All(s_BundleContext);

            var s_Deriver = new RegistryDeriver(s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, p_N => s_Partitions.GetValueOrDefault(p_N), s_Partitions.Keys);
            if (s_Roots.FirstOrDefault(p_Name => s_Deriver.GetVariant(p_Name) == null) is { } s_Missing)
            {
                p_Writer.WriteLine($"No partition named '{s_Missing}' in the bundle or the mounted game.");
                return false;
            }

            var s_Entries = s_Roots.SelectMany(p_Name => s_Deriver.Derive(p_Name, null, p_Writer).Entries).GroupBy(p_P => p_P.Key)
                .ToDictionary(p_G => p_G.Key, p_G => p_G.SelectMany(p_P => p_P.Value).Distinct().Select(s_Deriver.ToReference).ToList());
            var s_OwnPartition = s_Deriver.Rules.GetRegistryPartitionName(s_Root).ToLowerInvariant();
            if (s_Entries.Values.All(p_E => p_E.Count == 0) && s_Deriver.Rules.OmitsEmptyRegistry && s_OwnPartition != s_Root)
            {
                s_BundleContext.RemovePartition(s_OwnPartition);
                p_Writer.WriteLine($"No entries; '{s_OwnPartition}' is left out, as the engine ships no empty registry.");
                return true;
            }
            AddConverted(s_SbContext, s_Mounter, s_Partitions, s_Deriver, s_Entries, p_Writer);
            s_BundleContext.SetDerivedRegistry(s_Deriver.Rules.CreateRegistry(s_Entries));

            // The partition that holds the registry gets rewritten with it: the level partition
            // itself, or the registry's own partition.
            {
                var s_RegistryName = s_Deriver.Rules.GetRegistryPartitionName(s_Root).ToLowerInvariant();
                var s_Template = s_Deriver.ParseCopy(s_RegistryName);
                if (s_Template == null && s_RegistryName == s_Root)
                {
                    p_Writer.WriteLine($"Could not read '{s_RegistryName}'.");
                    return false;
                }

                if (s_Template == null)
                {
                    var s_Any = s_Mounter.GetPartitions().Keys.Where(p_N => p_N.EndsWith("_networkregistry_win32", StringComparison.OrdinalIgnoreCase)).Min(StringComparer.Ordinal);
                    if (s_Any == null || s_Deriver.ParseCopy(s_Any.ToLowerInvariant()) is not { } s_Found)
                    {
                        p_Writer.WriteLine("No registry partition to start from in the mounted game.");
                        return false;
                    }
                    s_Template = s_Found;
                    s_Template.PartitionGuid = PartitionConversion.Derived(s_Template.PartitionGuid, s_RegistryName);
                }

                s_Template.Name = s_RegistryName;
                s_Deriver.Rules.SetRegistry(s_Template, s_Entries);

                var s_Generator = s_BaseContext.PartitionsOf(s_Mounter).Writer;
                var s_Bytes = s_Generator.ToBytes(s_Template);

                s_BundleContext.ReplacePartition(s_RegistryName, s_Bytes);
                p_Writer.WriteLine($"Wrote '{s_RegistryName}' ({s_Bytes.Length} bytes).");
            }

            p_Writer.WriteLine("Registry derived and stored in context.");
            foreach (var (s_Kind, s_List) in s_Entries)
                p_Writer.WriteLine($"- {s_Kind}: {s_List.Count}");

            return true;
        }

        /// <summary>
        /// Adds what the rules list of the bundle's partitions that the mounted game does not have: the deriver finds a
        /// partition by its id in that game only, so it follows no reference to a converted one, of this bundle or of the level's.
        /// </summary>
        private static void AddConverted(SbBuildingContext p_Sb, IEngineMounter p_Game, Dictionary<string, IObjectVariant> p_Partitions, RegistryDeriver p_Deriver,
            Dictionary<string, List<CtrRefBase>> p_Entries, TextWriter p_Writer)
        {
            if (p_Sb.ConvertedPartitions.Count == 0 || p_Deriver.Rules.CoversBundle)
                return;

            var s_New = p_Partitions.Keys.Where(p_N => !p_Game.TryGetPartition(p_N, out _)).Select(p_Deriver.Parse).OfType<DatabasePartitionBase>().ToList();
            var s_Added = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var s_Listed = p_Entries.ToDictionary(p_E => p_E.Key, p_E => p_E.Value.Select(NetworkedObjects.Key).ToHashSet());
            foreach (var (s_Name, s_Entry) in NetworkedObjects.Of(p_Deriver.Rules, s_New, p_Sb.ConvertedPartitions.Values, NetworkedObjects.Loaded(p_Sb, s_New)))
            {
                var s_Kind = $"{NetworkedObjects.ContainerType}.{s_Name}";
                if (!s_Listed.TryGetValue(s_Kind, out var s_Keys))
                    (p_Entries[s_Kind], s_Listed[s_Kind]) = ([], s_Keys = []);
                if (!s_Keys.Add(NetworkedObjects.Key(s_Entry)))
                    continue;

                p_Entries[s_Kind].Add(s_Entry);
                s_Added[s_Name] = s_Added.GetValueOrDefault(s_Name) + 1;
            }

            if (s_Added.Count > 0)
                p_Writer.WriteLine($"Of what is converted, added: {string.Join(", ", s_Added.Select(p_A => $"{p_A.Value} {p_A.Key}"))}.");
        }
    }
}
