using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes what a weapon sound plays to sound.json. The request: {\"sound\": the partition of the sound}.")]
    public class InspectSoundCommand : JsonCommand<SoundInspection>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "sound.json");

        protected override object Run(GameContext p_Game, SoundInspection p_Request, string p_Output, TextWriter p_Writer) =>
            SoundBuild.Inspect(p_Game.GetMounter(), p_Request);
    }
}
