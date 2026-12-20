using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Checks an asset and writes asset.json with summary, editor and effective. Set import to true to merge Blender support edits. The effective editor includes shared material edits from library.")]
    public class InspectAssetCommand : JsonCommand<AssetRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "asset.json");

        protected override AssetRequest Read(string p_Input) => AssetDocument.ReadRequest(p_Input);

        protected override object Run(GameContext p_Game, AssetRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Document = AssetDocument.ReadDocument(p_Request);
            var s_Editor = p_Request.Editor;
            if (p_Request.Import && s_Editor != null)
                s_Editor = AssetEditor.MergeBlender(s_Document, s_Editor);
            return new
            {
                Summary = AssetEditor.Summary(s_Document),
                Editor = s_Editor,
                Effective = s_Editor == null ? null : AssetEditor.Effective(s_Document, s_Editor, p_Request.Library)
            };
        }
    }
}
