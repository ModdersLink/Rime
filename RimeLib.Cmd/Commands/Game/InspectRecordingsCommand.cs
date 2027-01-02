using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes the hash of each stored WAV file and whether it marks a part that repeats to recordings.json. The request: {\"folder\", \"recordings\": [names]}.")]
    public class InspectRecordingsCommand : JsonCommand<RecordingsRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "recordings.json");

        protected override object Run(GameContext p_Game, RecordingsRequest p_Request, string p_Output, TextWriter p_Writer) => SoundBuild.Inspect(p_Request);
    }
}
