using System.IO;
using RimeLib.Animation.Authoring;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes reference.json with the poses of soldiers in the seats of the mounted vehicles, for Blender: the name, the view, the place in the vehicle and the joints of each. The request: {\"configuration\": the bundle of the game configuration}.")]
    public class ExportSeatPosesCommand : JsonCommand<SeatPosesRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "reference.json");

        protected override object Run(GameContext p_Game, SeatPosesRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            return AssetBuild.SeatPoses(p_Request, Require<ISeatPoseBuilder>(s_Mounter), s_Mounter);
        }
    }
}
