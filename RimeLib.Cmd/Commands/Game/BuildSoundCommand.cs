using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds copies of weapon sounds with other recordings into a superbundle. The request: {\"superbundle\", \"folder\", \"sounds\"}, see SoundRequest.")]
    public class BuildSoundCommand : JsonCommand<SoundRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "sounds.json");

        protected override object Run(GameContext p_Game, SoundRequest p_Request, string p_Output, TextWriter p_Writer) =>
            SoundBuild.Build(p_Game.GetMounter(), p_Request, p_Output);
    }
}
