using System.Collections.Generic;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds the complete shader database of an authored asset's private surfaces, without a superbundle.")]
    public class BuildShadersCommand : JsonCommand<(AssetDocument Asset, IReadOnlyList<SubsetDeclaration> Declarations)>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, BuildReport.FileName);

        protected override (AssetDocument Asset, IReadOnlyList<SubsetDeclaration> Declarations) Read(string p_Input) => AssetBuild.ShaderInput(p_Input);

        protected override object Run(GameContext p_Game, (AssetDocument Asset, IReadOnlyList<SubsetDeclaration> Declarations) p_Request, string p_Output, TextWriter p_Writer) =>
            AssetBuild.Shaders(p_Request, p_Game.GetMounter(), p_Output);
    }
}
