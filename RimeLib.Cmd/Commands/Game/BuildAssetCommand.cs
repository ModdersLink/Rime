using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds an authored asset into a verified superbundle in one step. The request: {\"asset\": the Blender or effective document's path, \"editor\", \"library\", \"preview\", \"target\"}, see AssetRequest.")]
    public class BuildAssetCommand : JsonCommand<AssetDocument>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, BuildReport.FileName);

        protected override AssetDocument Read(string p_Input) => AssetDocument.Load(p_Input);

        protected override object Run(GameContext p_Game, AssetDocument p_Request, string p_Output, TextWriter p_Writer) =>
            AssetBuild.Asset(p_Request, p_Game.GetMounter(), p_Output);
    }
}
