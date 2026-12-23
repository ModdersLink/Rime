using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Checks that each placed (root, object variation) pair draws: the client looks every drawn mesh up by
    /// (mesh, variation) in the mesh variation databases loaded, and draws one with none with no variation set, a
    /// null read once it is in view. A level save records a variation per placement, which no root's own content
    /// reaches, so a mesh the level ships can still be placed with a variation only another level binds.
    /// </summary>
    [CommandDescription("Lists the placed root@variation pairs whose meshes no mesh variation database in the given bundles binds with that variation, and where in the game one does.")]
    public class CheckPlacedVariationsCommand : Command
    {
        [CommandArgument(Description = "The pairs, root@hash separated by ';', or @file with one per line (root: a partition name or GUID; hash: the placement's variation hash, decimal).")]
        public string Pairs { get; set; } = "";

        [CommandArgument(Description = "Prefixes of the bundles whose databases are loaded with the placements, separated by ',' (e.g. win32/levels/xp3_shield/).")]
        public string Bundles { get; set; } = "";

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Mounter.GetEngineType());
            var s_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(s_Mounter.GetEngineType());
            var s_Text = Pairs.StartsWith('@') ? File.ReadAllText(Pairs[1..]) : Pairs;
            var s_Pairs = s_Text.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToList();
            var s_Prefixes = Bundles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var s_Deriver = new RegistryDeriver(s_Mounter);
            var s_MeshDeriver = new MeshVariationDeriver(s_Deriver);

            // The keys the given bundles' databases bind.
            var s_Bound = new HashSet<(string, uint)>();
            var s_Databases = 0;
            foreach (var s_Name in s_Mounter.GetMountedBundles().Where(p_B => s_Prefixes.Any(p_P => p_B.StartsWith(p_P, StringComparison.OrdinalIgnoreCase)))
                         .SelectMany(s_Mounter.GetPartitionsInBundle).Distinct(StringComparer.OrdinalIgnoreCase)
                         .Where(p_N => p_N.EndsWith("meshvariationdb_win32", StringComparison.OrdinalIgnoreCase)))
            {
                if (!s_Mounter.TryGetPartition(s_Name.ToLowerInvariant(), out var s_Partition))
                    continue;

                ++s_Databases;
                var s_Database = s_Converter.FromPartitionObject(s_Name, s_Partition.FirstVariant);
                foreach (var (s_Mesh, s_Hash, _) in s_Rules.ReadEntries(s_Database))
                    s_Bound.Add((s_Deriver.Key(s_Mesh.PartitionGuid, s_Mesh.InstanceId), s_Hash));
                // a redirect aliases the mesh's variation-0 entry: the key is bound
                foreach (var (s_Mesh, s_Hash) in s_Rules.ReadRedirects(s_Database))
                    s_Bound.Add((s_Deriver.Key(s_Mesh.PartitionGuid, s_Mesh.InstanceId), s_Hash));
            }

            int s_Missing = 0, s_Unbound = 0, s_Fine = 0;
            foreach (var s_Pair in s_Pairs)
            {
                var s_At = s_Pair.LastIndexOf('@');
                if (s_At <= 0 || !uint.TryParse(s_Pair[(s_At + 1)..], out var s_Hash))
                {
                    p_Writer.WriteLine($"Pair '{s_Pair}' is not root@hash.");
                    return false;
                }

                var s_Root = s_Pair[..s_At].ToLowerInvariant();
                if (System.Guid.TryParse(s_Root, out _) && !s_Mounter.TryGetPartition(s_Root, out _))
                    s_Root = s_Mounter.TryGetPartitionByGuid(new GUID(s_Root), out var s_ByGuid, out _) ? s_ByGuid.ToLowerInvariant() : s_Root;
                if (s_Deriver.GetVariant(s_Root) == null)
                {
                    p_Writer.WriteLine($"GONE {s_Root}@{s_Hash}: no partition of that name");
                    continue;
                }

                var s_Keys = s_MeshDeriver.DeriveVariationKeys(s_Root, s_Hash, out var s_Meshes, out var s_RedirectOnly);
                s_Keys.UnionWith(s_RedirectOnly);
                if (s_Meshes == 0)
                {
                    ++s_Fine;
                    continue;
                }

                if (s_Keys.Count == 0)
                {
                    if (s_Hash == 0 && s_MeshDeriver.UniqueDefaultReplacement(s_Root) is { } s_Replacement)
                        p_Writer.WriteLine($"UNIQUE {s_Pair}: {s_Root}@{s_Replacement}");
                    ++s_Unbound;
                    p_Writer.WriteLine($"UNBOUND {s_Root}@{s_Hash}: no database in the game binds its meshes with it");
                    continue;
                }

                var s_Lacking = s_Keys.Where(p_K => !s_Bound.Contains(p_K)).ToList();
                if (s_Lacking.Count == 0)
                {
                    ++s_Fine;
                    continue;
                }

                ++s_Missing;
                var s_Where = s_Lacking.SelectMany(p_K => s_MeshDeriver.Pool.TryGetValue(p_K, out var s_E) ? s_E.Select(p_E => p_E.Database)
                    : s_MeshDeriver.Redirects[p_K].Select(p_D => p_D + " (redirect)")).Distinct().OrderBy(p_D => p_D, StringComparer.Ordinal);
                p_Writer.WriteLine($"MISSING {s_Root}@{s_Hash}: {s_Lacking.Count} of {s_Keys.Count} key(s) unbound here; bound in {string.Join(", ", s_Where.Take(3))}");
            }

            p_Writer.WriteLine($"check_placed_variations: {s_Pairs.Count} pair(s) against {s_Databases} database(s); {s_Fine} bound, {s_Missing} missing (another level binds them), {s_Unbound} bound nowhere.");
            return true;
        }
    }
}
