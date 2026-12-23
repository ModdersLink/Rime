using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Has objects vanish with a wall that breaks near them, such as a board hanging on it. Frostbite 2's server destroys
    /// what is near a breaking part, but its clients keep showing what has no destroyed state, as Battlefield 4's have not.
    /// Not for what stands near such a wall by itself: the engine takes all within the broken part's radius.
    /// </summary>
    [CommandDescription("Has converted objects vanish with what breaks near them, such as a board on a wall.")]
    public class LetGoCommand : Command
    {
        [CommandArgument(Description = "The source partitions of the objects, separated by commas, e.g. objects/props/messageboard_01/messageboard_01.")]
        public string? Partitions { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Names = (Partitions ?? "").ToLowerInvariant().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            ((SbBuildingContext)p_Context).LetGo.UnionWith(s_Names);
            p_Writer.WriteLine($"{s_Names.Length} object(s) go with what breaks near them.");
            return s_Names.Length > 0;
        }
    }
}
