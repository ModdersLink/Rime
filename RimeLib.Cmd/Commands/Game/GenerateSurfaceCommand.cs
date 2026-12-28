using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Json;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Generation;
using System.Text.Json;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Makes graph edits of pixel programs in every pixel program of the surface that renders in the same mode, and compiles them. " +
                        "The request: programs (each with program, edits, additions), surface or surfaceKey, and optionally database and seeds. Writes generation.json and the programs.")]
    public class GenerateSurfaceCommand : JsonCommand<SurfaceGenerationRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "generation.json");

        protected override JsonSerializerOptions ReportOptions => CommandJson.WithoutNulls;

        protected override object Run(GameContext p_Game, SurfaceGenerationRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            var s_Generation = SurfaceGenerator.Generate(s_Mounter, Require<ISurfaceCodec>(s_Mounter), p_Request, p_Output);
            if (s_Generation.Refusal != null)
            {
                WriteReport(p_Output, s_Generation);
                throw new BuildException(BuildError.Refused, s_Generation.Refusal);
            }

            foreach (var s_Result in s_Generation.Programs)
                p_Writer.WriteLine($"{s_Result.Program[..16]} {string.Join(",", s_Result.Modes)}: {s_Result.Status}"
                    + (s_Result.MatchingOutputs != null ? $", outputs as edited {s_Result.MatchingOutputs}" : "") + (s_Result.Detail != null ? $" ({s_Result.Detail})" : ""));
            return s_Generation;
        }
    }
}
