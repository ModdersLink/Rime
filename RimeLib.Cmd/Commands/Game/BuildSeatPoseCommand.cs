using System.IO;
using RimeLib.Animation.Authoring;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds the pose of a soldier in a seat into a verified superbundle and writes pose.json. The request: {\"id\": a new name for this build, \"folder\": the folder of the Actions, \"numbers\": [{\"number\": a pose number of the game, \"motions\": [{\"controller\": name of the clip controller to fill, \"action\": file name of a Blender Action, \"place\": [x, y, z] of the seat in the vehicle}]}]}.")]
    public class BuildSeatPoseCommand : JsonCommand<SeatPoseRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "pose.json");

        protected override object Run(GameContext p_Game, SeatPoseRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            return AssetBuild.SeatPose(p_Request, Require<ISeatPoseBuilder>(s_Mounter), s_Mounter, p_Output);
        }
    }
}
