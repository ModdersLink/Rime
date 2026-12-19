using System;
using System.IO;
using System.Linq;
using RimeLib.Serialization;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Lists the mounted partitions whose primary instance has one of the given types, optionally only those in given superbundles or under given name prefixes: the query behind a level template.")]
    public class FindPartitionsCommand : Command
    {
        [CommandArgument(Description = "Comma-separated primary instance type names; a trailing * matches a prefix, e.g. SoldierWeaponUnlockAsset.")]
        public string? Types { get; set; }

        [CommandArgument(Description = "Comma-separated superbundles that carry them, e.g. win32/xp4weapons, or - for any.", Optional = true)]
        public string? Superbundles { get; set; }

        [CommandArgument(Description = "Comma-separated name prefixes, e.g. persistence/unlocks/, or - for any.", Optional = true)]
        public string? Prefixes { get; set; }

        [CommandArgument(Description = "A file to write the names to, one per line.", Optional = true)]
        public FileInfo? Destination { get; set; }

        [CommandArgument(Description = "asset-names: write each partition's primary instance Name (the game's own casing, e.g. Vehicles/A-10_THUNDERBOLT/A10_THUNDERBOLT) instead of the lowercase partition name; the partition name when it has none.", Optional = true)]
        public string? Output { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Types))
            {
                p_Writer.WriteLine("usage: find_partitions <types> [superbundles|-] [prefixes|-] [destination|-] [asset-names]");
                return false;
            }

            static string[] List(string? p_Value) => p_Value is null or "-"
                ? Array.Empty<string>()
                : p_Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Found = PartitionQuery.Find(s_Mounter, List(Types), List(Superbundles), List(Prefixes));
            if (string.Equals(Output, "asset-names", StringComparison.OrdinalIgnoreCase))
            {
                var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Mounter.GetEngineType());
                s_Found = s_Found.Select(p_Name =>
                {
                    try
                    {
                        if (s_Mounter.TryGetPartition(p_Name, out var s_Mounted)
                            && PartitionCache.Parse(s_Converter, p_Name, s_Mounted.FirstVariant).PrimaryInstance is { } s_Primary
                            && s_Primary.GetType().GetProperty("Name")?.GetValue(s_Primary) is string s_Asset
                            && string.Equals(s_Asset, p_Name, StringComparison.OrdinalIgnoreCase))
                            return s_Asset;
                    }
                    catch (Exception)
                    {
                        // Unparsable: keep the partition name.
                    }
                    return p_Name;
                }).ToList();
            }
            foreach (var s_Name in s_Found)
                p_Writer.WriteLine(s_Name);
            p_Writer.WriteLine($"{s_Found.Count} partition(s).");

            if (Destination != null && Destination.Name != "-")
                File.WriteAllLines(Destination.FullName, s_Found);
            return true;
        }
    }
}
