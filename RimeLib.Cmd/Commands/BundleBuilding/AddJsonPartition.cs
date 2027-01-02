using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    [CommandDescription("Adds a new partition generated from a JSON file to this bundle, or replaces an existing one.")]
    public class AddJsonPartitionCommand : Command
    {
        [CommandArgument(Description = "The name of the partition.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The path to the JSON file containing the partition data.")]
        public FileInfo? FilePath { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (!FilePath!.Exists)
            {
                p_Writer.WriteLine("The specified file could not be found.");
                return false;
            }

            using var s_Reader = FilePath.OpenText();
            foreach (var s_LeftOut in ((BundleBuildingContext) p_Context).AddJsonPartition(s_Reader, Name!))
                p_Writer.WriteLine($"WARN: not written, as the game has no field for it: {s_LeftOut}.");

            return true;
        }
    }
}
