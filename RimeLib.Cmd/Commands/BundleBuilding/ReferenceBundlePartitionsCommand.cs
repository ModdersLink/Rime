using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// reference_existing_partition for all partitions a mounted bundle carries under some name prefixes: a level's
    /// weapon animations and weapon shaders, say, which the game leaves to each level's bundle.
    /// </summary>
    [CommandDescription("Adds the partitions a mounted bundle carries under some name prefixes, each with its whole dependency closure.")]
    public class ReferenceBundlePartitionsCommand : Command
    {
        [CommandArgument(Description = "The mounted bundle, e.g. win32/levels/mp_subway/mp_subway.")]
        public string? Bundle { get; set; }

        [CommandArgument(Description = "Comma-separated partition name prefixes, added in this order, e.g. 'animations/antanimations/,weapon_shaderstateassets/'.")]
        public string? Prefixes { get; set; }

        [CommandArgument(Description = "Id returned by mount_game.", Optional = true)]
        public int Id { get; set; } = 1;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Prefixes = (Prefixes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (string.IsNullOrWhiteSpace(Bundle) || s_Prefixes.Length == 0)
            {
                p_Writer.WriteLine("usage: reference_bundle_partitions <bundle> <prefixes> [id]");
                return false;
            }

            var s_Context = (BundleBuildingContext)p_Context;
            if (PartitionClosure.Create(s_Context, Id, [], p_Writer) is not { } s_Closure)
                return false;

            var s_Carried = ((BaseContext)s_Context.Parent!.Parent!).GetMounters()[Id].GetPartitionsInBundle(Bundle).ToList();
            foreach (var s_Prefix in s_Prefixes)
            {
                var s_Names = s_Carried.Where(p_N => p_N.StartsWith(s_Prefix, StringComparison.OrdinalIgnoreCase)).ToList();
                if (s_Names.Count == 0)
                {
                    p_Writer.WriteLine($"'{Bundle}' carries no partition under '{s_Prefix}'.");
                    return false;
                }

                var s_Unresolved = s_Names.SelectMany(p_N => s_Closure.Add(p_N).Unresolved).Distinct().ToList();
                p_Writer.WriteLine($"{s_Names.Count} partition(s) under '{s_Prefix}' with their closure.");
                if (s_Unresolved.Count == 0)
                    continue;

                p_Writer.WriteLine($"{s_Unresolved.Count} unresolved reference(s). Mount the superbundle that holds them:");
                foreach (var s_Line in s_Unresolved)
                    p_Writer.WriteLine($"  {s_Line}");
                return false;
            }

            return true;
        }
    }
}
