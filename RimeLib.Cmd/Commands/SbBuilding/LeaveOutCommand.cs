using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Names what every converted closure of the superbundle leaves out, such as what the target game has its own of. A
    /// bundle may hold a part of such an asset without the asset, so it is not up to a single closure.
    /// </summary>
    [CommandDescription("Has converted closures leave out the partitions whose names start with one of the prefixes given.")]
    public class LeaveOutCommand : Command
    {
        [CommandArgument(Description = "Comma-separated partition name prefixes of the source.")]
        public string? Prefixes { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Prefixes = (Prefixes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (s_Prefixes.Length == 0)
            {
                p_Writer.WriteLine("usage: leave_out <prefixes>");
                return false;
            }

            ((SbBuildingContext)p_Context).LeftOut.UnionWith(s_Prefixes);
            p_Writer.WriteLine($"{s_Prefixes.Length} prefix(es) are left out of what is converted.");
            return true;
        }
    }
}
