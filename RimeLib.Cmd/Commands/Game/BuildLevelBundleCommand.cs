using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds a level's superbundle: JSON partitions and the world of placed objects in the bundle <superbundle>, and " +
                        "optionally the terrain with the project's strokes, its encoded streaming tree and chunks in the bundle <superbundle>_terrain. " +
                        "Request: {superbundle, partitions?, bundles?: [the .sb files of finished superbundles], images?: [{name, file}] (PNG files, the menu pictures in the bundle <superbundle>_menu), world?: {placements: [{id, blueprint: {partition, instance, type}, transform, excluded}], mode?: {placements?, partitions?: [names], bundles?: [indices]} (what needs a game mode, in the bundle <superbundle>_mode)}, " +
                        "terrain?: {level | streamingTree, folder, edits: {strokes}}}. The report is written beside the request.")]
    public class BuildLevelBundleCommand : JsonCommand<LevelRequest>
    {
        // The output directory is the mod's superbundle folder, so the report goes beside the request.
        protected override string GetReportPath(string p_Output) =>
            Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Input!))!, "build_level_bundle.json");

        protected override object Run(GameContext p_Game, LevelRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Base = (BaseContext)p_Game.Parent!;
            var s_Mounter = p_Game.GetMounter();
            // Ready-made objects use assets that the level does not have.
            if (p_Request.World?.Rules is { Length: > 0 } || p_Request.World?.ReadyObjects is { Length: > 0 } || p_Request.World?.Mode?.ReadyObjects is { Length: > 0 })
                s_Mounter = s_Base.WholeGame(s_Mounter);

            var s_Partitions = s_Base.PartitionsOf(s_Mounter);
            return LevelBundle.Build(s_Mounter, p_Request, s_Partitions.Reader, s_Partitions.Writer, p_Output);
        }
    }
}
