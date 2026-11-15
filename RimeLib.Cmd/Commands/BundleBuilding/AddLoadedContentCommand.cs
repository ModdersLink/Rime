using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    [CommandDescription("Declares content the target already has loaded (no mounted or built bundle names it): closures leave it out, as a dependency bundle's.")]
    internal class AddLoadedContentCommand : Command
    {
        [CommandArgument(Description = "A text file: one entry per line, 'p <partition name>' or 'r <resource name>'.")]
        public string? File { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(File) || !System.IO.File.Exists(File))
            {
                p_Writer.WriteLine($"No such file '{File}'.");
                return false;
            }

            var s_Lines = System.IO.File.ReadAllLines(File).Where(l => l.Length > 2).ToList();
            var s_Partitions = s_Lines.Where(l => l.StartsWith("p ", StringComparison.Ordinal)).Select(l => l[2..].Trim()).ToList();
            var s_Resources = s_Lines.Where(l => l.StartsWith("r ", StringComparison.Ordinal)).Select(l => l[2..].Trim()).ToList();
            ((BundleBuildingContext)p_Context).AddLoadedContent(s_Partitions, s_Resources);
            p_Writer.WriteLine($"{s_Partitions.Count} partition(s) and {s_Resources.Count} resource(s) declared loaded.");
            return true;
        }
    }
}
