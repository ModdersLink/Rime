using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Json;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Inspection;
using System.Text.Json;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Inspects a surface shader's solutions, bindings and programs in the mounted shader databases, read-only. " +
                        "The request: surface or surfaceKey, and optionally database, path, poolIndex, state, stages and recover. Writes inspection.json.")]
    public class InspectShaderCommand : JsonCommand<ShaderInspectionRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "inspection.json");

        protected override JsonSerializerOptions ReportOptions => CommandJson.WithoutNulls;

        protected override object Run(GameContext p_Game, ShaderInspectionRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            var s_Inspection = ShaderInspector.Inspect(s_Mounter, Require<ISurfaceCodec>(s_Mounter), p_Request);

            foreach (var s_Surface in s_Inspection.Surfaces)
                p_Writer.WriteLine($"{s_Surface.Database}: {s_Surface.Variants.Count} variant(s)");
            foreach (var s_Program in s_Inspection.Programs)
            {
                var s_Graph = "";
                if (s_Program is { Graph: { } s_Recovered, Editing: { } s_Editing })
                    s_Graph = $", exact {s_Recovered.Coverage.Exact} read-only {s_Recovered.Coverage.ReadOnly} bytes, {s_Recovered.Groups.Count} group(s), "
                        + (s_Editing.Editable ? "regenerated, editable" : $"not editable ({s_Editing.Problem})");

                p_Writer.WriteLine($"{s_Program.Stage} {s_Program.Profile} {s_Program.Id[..16]}: {s_Program.Variants.Count} variant(s), "
                    + $"{s_Program.Instructions.Count} instruction(s), {s_Program.Covered}/{s_Program.Program?.Size} program bytes decoded{s_Graph}");
            }

            return s_Inspection;
        }
    }
}
