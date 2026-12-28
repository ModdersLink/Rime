using System.IO;
using RimeLib.Animation;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Inspects the animation projects, packages and references of a partition and writes inspection.json. The request: {\"level\": level partition, \"subject\": partition to inspect, \"depth\": levels to follow, default 2, \"packages\": optional package names to list}.")]
    public class InspectAnimationCommand : JsonCommand<AnimationInspectionRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "inspection.json");

        protected override object Run(GameContext p_Game, AnimationInspectionRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.Level) || string.IsNullOrWhiteSpace(p_Request.Subject) || p_Request.Depth < 0)
                throw new BuildException(BuildError.InvalidInput, "The request needs a level, a subject and a depth of 0 or more.", Field: "input");

            var s_Mounter = p_Game.GetMounter();
            return Require<IAnimationInspector>(s_Mounter).Inspect(s_Mounter, p_Request, out var s_Problem)
                ?? throw new BuildException(BuildError.NotFound, s_Problem ?? "Nothing to inspect.");
        }
    }
}
