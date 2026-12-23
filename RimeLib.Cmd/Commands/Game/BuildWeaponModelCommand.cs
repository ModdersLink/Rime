using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds the mesh and materials of an authored asset for the records of a weapon or a projectile into a verified superbundle. The request is an asset request with \"model\": {\"id\": a new name for this build, \"use\": \"Held\", \"Projectile\", \"Attachment\" or \"Reticle\"}. A held model is bound to the game's weapon skeleton by bone name.")]
    public class BuildWeaponModelCommand : JsonCommand<AssetRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, BuildReport.FileName);

        protected override AssetRequest Read(string p_Input) => AssetDocument.ReadRequest(p_Input);

        protected override object Run(GameContext p_Game, AssetRequest p_Request, string p_Output, TextWriter p_Writer) =>
            AssetBuild.WeaponModel(p_Request, p_Game.GetMounter(), p_Output);
    }
}
