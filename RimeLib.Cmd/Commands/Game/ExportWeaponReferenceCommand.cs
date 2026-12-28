using System.IO;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Json;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Exports the soldier who holds a weapon for Blender and writes reference.json, with a glb of both or with motions of the weapon. The request: {\"level\": level partition, \"subject\": SoldierWeaponBlueprint partition, \"view\": \"firstPerson\" or \"thirdPerson\", \"configuration\": the game configuration bundle to mount, \"clips\": clip controllers to export the motions of in place of the glb}.")]
    public class ExportWeaponReferenceCommand : JsonCommand<WeaponReferenceRequest>
    {
        // The motions are long lists of numbers, which indentation makes twice as large.
        private static readonly JsonSerializerOptions c_ReportOptions = new(CommandJson.Options) { WriteIndented = false };

        protected override JsonSerializerOptions ReportOptions => c_ReportOptions;

        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "reference.json");

        protected override object Run(GameContext p_Game, WeaponReferenceRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.Level) || string.IsNullOrWhiteSpace(p_Request.Subject) || string.IsNullOrWhiteSpace(p_Request.View))
                throw new BuildException(BuildError.InvalidInput, "The request needs a level, a weapon and a view.", Field: "input");

            var s_Mounter = p_Game.GetMounter();
            return Require<IWeaponReferenceExporter>(s_Mounter).Export(s_Mounter, p_Request);
        }
    }
}
