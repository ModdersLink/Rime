using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Has the converted closures translate their shaders instead of only standing them in: a converted mesh
    /// shader whose g-buffer pixel shader the translator re-emits for every g-buffer solution of its stand-in keeps
    /// its own shader and parameters, drawn with the stand-in's solutions and its own translated pixel shaders
    /// (add_translated_shaders); the others stand in as before.
    /// </summary>
    [CommandDescription("Has converted closures translate converted shaders' g-buffer pixel shaders onto their stand-ins. Finish with add_translated_shaders.")]
    public class TranslateShadersCommand : Command
    {
        [CommandArgument(Description = "False to only stand in.", Optional = true)]
        public bool Enabled { get; set; } = true;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((SbBuildingContext)p_Context).TranslateShaders = Enabled;
            p_Writer.WriteLine(Enabled ? "Converted shaders are translated." : "Converted shaders stand in only.");
            return true;
        }
    }
}
