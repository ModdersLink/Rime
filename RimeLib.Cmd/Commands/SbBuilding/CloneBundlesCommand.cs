using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>build_bundle, clone_bundle and build for several bundles whose names only differ in how they start.</summary>
    [CommandDescription("Clones several bundles as they are, such as another level's settings and UI bundles.")]
    public class CloneBundlesCommand : Command
    {
        [CommandArgument(Description = "What the names of the mounted bundles start with, e.g. win32/levels/mp_subway/mp_subway_.")]
        public string? From { get; set; }

        [CommandArgument(Description = "What the names of the new bundles start with, e.g. Win32/Levels/MP_Prison/MP_Prison_.")]
        public string? To { get; set; }

        [CommandArgument(Description = "Comma-separated rests of the names, as the new bundles spell them, e.g. Settings_Win32,UiPlaying.")]
        public string? Names { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the bundles are in.", Optional = true)]
        public int Id { get; set; } = 1;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Names = (Names ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (string.IsNullOrWhiteSpace(From) || string.IsNullOrWhiteSpace(To) || s_Names.Length == 0)
            {
                p_Writer.WriteLine("usage: clone_bundles <from> <to> <names> [id]");
                return false;
            }

            foreach (var s_Name in s_Names)
            {
                ExecutionContext s_Bundle = new BundleBuildingContext((SbBuildingContext)p_Context, To + s_Name);
                p_Writer.WriteLine($"{From}{s_Name} -> {To}{s_Name}");
                if (!new CloneBundleCommand { Bundle = From + s_Name.ToLowerInvariant(), Id = Id }.Execute(ref s_Bundle, p_Writer)
                    || !new BundleBuilding.BuildCommand().Execute(ref s_Bundle, p_Writer))
                    return false;
            }

            return true;
        }
    }
}
