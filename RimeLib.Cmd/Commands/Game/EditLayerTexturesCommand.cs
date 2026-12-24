using System.IO;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Json;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Reports which textures each layer of a level's ground repeats and the metres that one repeat covers, as <out-dir>/textures.json. " +
                        "With a size, first gives the named textures that size in every surface of the ground and reports these surfaces. " +
                        "Request: {level, surfaces?: [{surfaceKey, programs}], textures?, scale?, size?}.")]
    public class EditLayerTexturesCommand : JsonCommand<LayerTextureEditsRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "textures.json");

        protected override JsonSerializerOptions ReportOptions => CommandJson.WithoutNulls;

        protected override object Run(GameContext p_Game, LayerTextureEditsRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            return LayerTextureEdits.Run(s_Mounter, Require<ISurfaceCodec>(s_Mounter), p_Request, p_Output);
        }
    }
}
