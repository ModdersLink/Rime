using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Exports a stock vehicle for Blender and writes reference.json, with a glb that has a node for each part, and the components with their places. The request: {\"subject\": VehicleBlueprint partition}.")]
    public class ExportVehicleReferenceCommand : JsonCommand<VehicleReferenceRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "reference.json");

        protected override object Run(GameContext p_Game, VehicleReferenceRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.Subject))
                throw new BuildException(BuildError.InvalidInput, "The request needs a vehicle.", Field: "subject");

            var s_Mounter = p_Game.GetMounter();
            return Require<IVehicleReferenceExporter>(s_Mounter).Export(s_Mounter, p_Request);
        }
    }
}
