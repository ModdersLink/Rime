using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// A bundle of nothing but converted content: build_bundle, add_dependency_bundle, reference_converted_partition,
    /// collect_drawn_shaders and build.
    /// </summary>
    [CommandDescription("Builds a bundle that holds only converted partitions and their closure, such as a level's sub-world.")]
    public class ConvertBundleCommand : Command
    {
        [CommandArgument(Description = "The bundle to build, e.g. Win32/Levels/MP_Prison/CONTENT.")]
        public string? Bundle { get; set; }

        [CommandArgument(Description = "Comma-separated bundles loaded before it, e.g. the level's main bundle.")]
        public string? After { get; set; }

        [CommandArgument(Description = "The partitions to convert, as reference_converted_partition takes them.")]
        public string? Partitions { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game to convert from.")]
        public int Id { get; set; }

        [CommandArgument(Description = "The name prefixes to leave out, as reference_converted_partition takes them.", Optional = true)]
        public string? SkipPrefixes { get; set; }

        [CommandArgument(Description = "The names to move, as reference_converted_partition takes them.", Optional = true)]
        public string? MoveNames { get; set; }

        [CommandArgument(Description = "How many entries to list per kind of loss.", Optional = true)]
        public int Top { get; set; } = 10;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Bundle) || string.IsNullOrWhiteSpace(Partitions))
            {
                p_Writer.WriteLine("usage: convert_bundle <bundle> <after> <partitions> <id> [skip_prefixes] [move_names] [top]");
                return false;
            }

            var s_Sb = (SbBuildingContext)p_Context;
            if (s_Sb.Target is not var (s_Target, _))
            {
                p_Writer.WriteLine($"Mount a {s_Sb.EngineType} game first.");
                return false;
            }

            var s_Building = new BundleBuildingContext(s_Sb, Bundle);
            foreach (var s_Before in (After ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                s_Building.AddDependencyBundle(s_Before, false);

            ExecutionContext s_Context = s_Building;
            return new ReferenceConvertedPartitionCommand { Name = Partitions, Id = Id, SkipPrefixes = SkipPrefixes, MoveNames = MoveNames, Top = Top }.Execute(ref s_Context, p_Writer)
                && new CollectDrawnShadersCommand { Id = s_Target }.Execute(ref s_Context, p_Writer)
                && new BundleBuilding.BuildCommand().Execute(ref s_Context, p_Writer);
        }
    }
}
