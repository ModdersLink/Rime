using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds the mesh with movable parts, the materials and the physics of a vehicle into a verified superbundle.")]
    public class BuildVehicleModelCommand : JsonCommand<AssetRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, BuildReport.FileName);

        protected override AssetRequest Read(string p_Input) => AssetDocument.ReadRequest(p_Input);

        protected override object Run(GameContext p_Game, AssetRequest p_Request, string p_Output, TextWriter p_Writer) =>
            AssetBuild.VehicleModel(p_Request, p_Game.GetMounter(), p_Output);
    }
}
