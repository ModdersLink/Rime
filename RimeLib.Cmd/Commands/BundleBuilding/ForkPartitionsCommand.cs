using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Gives partitions the bundle carries fresh guids and a new name, and repoints every reference the bundle's
    /// partitions make to them. A blueprint the bundle carries that a bundle the level loads carries too is the same
    /// partition guid twice; a custom level whose registry lists such a carried blueprint (a vehicle wreck XP3_Shield's
    /// ConquestLarge0 ships too) never finished loading on the server, while the same build with the blueprint forked
    /// loaded and a client joined. A fork is the same content under guids of its own. Only the forked partitions' own
    /// guids change: what they reference outside the fork keeps pointing at the game's partitions. The guids derive
    /// from the name and the old guid, so a rebuild gives the same ones.
    /// </summary>
    [CommandDescription("Gives partitions of this bundle fresh guids and a new name, repointing the bundle's references to them, and prints each guid it replaced.")]
    public class ForkPartitionsCommand : Command
    {
        [CommandArgument(Description = "The partitions to fork, separated by ';', or @file with one per line.")]
        public string? Partitions { get; set; }

        [CommandArgument(Description = "Appended to each forked partition's name.", Optional = true)]
        public string Suffix { get; set; } = "_fork";

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Partitions))
            {
                p_Writer.WriteLine("usage: fork_partitions <partition;...|@file> [suffix]");
                return false;
            }

            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Sb = (SbBuildingContext)s_Bundle.Parent!;
            var s_Names = (Partitions!.StartsWith('@') ? File.ReadAllLines(Partitions[1..]) : Partitions.Split(';'))
                .Select(p_N => p_N.Trim().ToLowerInvariant()).Where(p_N => p_N.Length > 0).Distinct().ToList();
            var s_Variants = BundlePartitionVariant.All(s_Bundle);
            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Sb.EngineType);

            var s_Remaps = new List<(byte[] Old, byte[] New)>();
            var s_Forked = new List<(string Name, byte[] Bytes)>();
            foreach (var s_Name in s_Names)
            {
                // a partition the closure did not carry after all (a dependency covers it) is no duplicate to fork
                if (!s_Variants.TryGetValue(s_Name, out var s_Variant))
                {
                    p_Writer.WriteLine($"FORK {s_Name}: not carried; nothing to fork");
                    continue;
                }

                var s_Db = s_Converter.FromPartitionObject(s_Name, s_Variant);
                var s_Guids = new List<GUID> { s_Db.PartitionGuid };
                s_Guids.AddRange(s_Db.Instances.Select(p_I => p_I.InstanceId).OfType<DataContainerId.Guid>().Select(p_I => p_I.Id));
                var s_Seen = new HashSet<string>();
                foreach (var s_Old in s_Guids)
                {
                    var s_Hex = Convert.ToHexString(s_Old.Id);
                    if (!s_Seen.Add(s_Hex))
                        continue;
                    var s_New = new GUID(new Guid(System.Security.Cryptography.MD5.HashData(Encoding.UTF8.GetBytes($"fork {s_Name} {s_Hex}"))));
                    s_Remaps.Add((s_Old.Id, s_New.Id));
                    p_Writer.WriteLine($"FORKGUID {s_Old} {s_New} {s_Name}");
                }

                using var s_Reader = s_Variant.GetReader();
                s_Forked.Add((s_Name, s_Reader.ReadBytes((int)s_Reader.Length)));
            }

            // Every partition of the bundle that references a forked one now references the fork. The bundle is
            // rebuilt in its own order, a fork in the place of its original: a partition loads after what it
            // references (a dictionary refills a removed entry's slot, so remove and add would reorder it).
            var s_Partitions = s_Bundle.Builder.GetPartitions();
            var s_Order = s_Partitions.ToList();
            var s_ForkedBytes = s_Forked.ToDictionary(p_F => p_F.Name, p_F => p_F.Bytes);
            var s_Repointed = 0;
            s_Partitions.Clear();
            foreach (var (s_Name, s_Object) in s_Order)
            {
                if (s_ForkedBytes.TryGetValue(s_Name, out var s_Own))
                {
                    var s_Replaced = s_Remaps.Sum(p_R => ReplaceAll(s_Own, p_R.Old, p_R.New));
                    s_Partitions[s_Name + Suffix] = new SbBuildingContext.MemoryReader(s_Own);
                    p_Writer.WriteLine($"FORK {s_Name} as {s_Name + Suffix}: {s_Replaced} guid(s) replaced");
                    continue;
                }

                byte[] s_Bytes;
                using (var s_Reader = s_Object.GetReader())
                    s_Bytes = s_Reader.ReadBytes((int)s_Reader.Length);
                if (s_Remaps.Sum(p_R => ReplaceAll(s_Bytes, p_R.Old, p_R.New)) == 0)
                {
                    s_Partitions[s_Name] = s_Object;
                    continue;
                }
                s_Partitions[s_Name] = new SbBuildingContext.MemoryReader(s_Bytes);
                s_Repointed++;
            }

            p_Writer.WriteLine($"Forked {s_Forked.Count} partition(s) ({s_Remaps.Count} guids); {s_Repointed} other partition(s) of the bundle repointed.");
            return true;
        }

        private static int ReplaceAll(byte[] p_Data, byte[] p_Find, byte[] p_Repl)
        {
            var s_Count = 0;
            var s_Span = p_Data.AsSpan();
            for (var i = s_Span[0..].IndexOf(p_Find); i >= 0;)
            {
                p_Repl.CopyTo(s_Span[i..]);
                s_Count++;
                var s_Next = s_Span[(i + p_Find.Length)..].IndexOf(p_Find);
                i = s_Next < 0 ? -1 : i + p_Find.Length + s_Next;
            }
            return s_Count;
        }
    }
}
