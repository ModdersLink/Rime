using System.IO;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Shader.Authoring;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Writes the material expression operations and the refused ones, with their pins, as the editor palette JSON.")]
    public class ListMaterialNodesCommand : Command
    {
        static readonly JsonSerializerOptions s_Options = new(JsonSerializerOptions.Web) { WriteIndented = true };

        [CommandArgument(Description = "The JSON file to write.")]
        public string? Output { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Output))
            {
                Error = new BuildError(BuildError.InvalidInput, "Usage: list_material_nodes <output.json>", Field: "output");
                p_Writer.WriteLine(Error.Message);
                return false;
            }

            var s_Palette = new { operations = MaterialExpressionSource.Operations, unavailable = MaterialExpressionSource.Unavailable };
            ReportPath = Path.GetFullPath(Output);
            File.WriteAllText(ReportPath, JsonSerializer.Serialize(s_Palette, s_Options));
            p_Writer.WriteLine(ReportPath);
            return true;
        }
    }
}
