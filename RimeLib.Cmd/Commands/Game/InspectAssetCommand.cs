using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Checks an asset and writes asset.json with summary, editor and effective. Set import to true to merge Blender support edits and, with previous (the materials of the replaced document), to keep the edits of changed slots. Materials then replaces the document's when a slot keeps its last image. The effective editor includes shared material edits from library.")]
    public class InspectAssetCommand : JsonCommand<AssetRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "asset.json");

        protected override AssetRequest Read(string p_Input) => AssetDocument.ReadRequest(p_Input);

        protected override object Run(GameContext p_Game, AssetRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Document = AssetDocument.ReadDocument(p_Request);
            var s_Editor = p_Request.Editor;
            if (p_Request.Import && s_Editor != null)
            {
                s_Editor = AssetEditor.MergeBlender(s_Document, s_Editor);
                if (p_Request.Previous != null)
                    AssetEditor.MergeMaterials(s_Document, s_Editor, p_Request.Library, p_Request.Previous);
            }

            var s_Materials = (JsonArray)s_Document["materials"]!;
            return new
            {
                Summary = AssetEditor.Summary(s_Document),
                Editor = s_Editor,
                Materials = s_Materials.Any(p_M => p_M!["lastTexture"] != null) ? s_Materials : null,
                Effective = s_Editor == null ? null : AssetEditor.Effective(s_Document, s_Editor, p_Request.Library)
            };
        }
    }
}
