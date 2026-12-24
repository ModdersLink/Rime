using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Json;
using RimeLib.Shader;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using System.Text.Json;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// What to check: one surface by surface or surfaceKey, or every surface of the mounted databases (or of Database) until
    /// Limit pixel programs are found. Seeds is how many made-up inputs each program runs on.
    /// </summary>
    public sealed record ShaderGenerationCheckRequest(
        string? Surface = null,
        string? SurfaceKey = null,
        string? Database = null,
        int Limit = 200,
        int Seeds = 8);

    /// <summary>
    /// One pixel program: whether it was regenerated (Status, with the first problem in Detail), whether the regenerated
    /// program declares the same signature elements in the same registers, and where its HLSL was written.
    /// </summary>
    public sealed record ProgramGenerationCheck(string Program, string Profile, string Status, string? Detail, bool? SameInterface, string? Source);

    public sealed record ShaderGenerationCheck(ShaderGenerationCheckRequest Request, IReadOnlyDictionary<string, int> Counts,
        IReadOnlyList<ProgramGenerationCheck> Programs, IReadOnlyList<InspectionDiagnostic> Diagnostics);

    [CommandDescription("Regenerates mounted pixel programs from their recovered graphs and checks the results compute the same, read-only. " +
                        "The request: surface or surfaceKey (else every surface), and optionally database, limit and seeds. Writes generation.json and the HLSL of each program.")]
    public class CheckShaderGenerationCommand : JsonCommand<ShaderGenerationCheckRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "generation.json");

        protected override JsonSerializerOptions ReportOptions => CommandJson.WithoutNulls;

        protected override object Run(GameContext p_Game, ShaderGenerationCheckRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (p_Request.Limit < 1 || p_Request.Seeds < 1)
                throw new BuildException(BuildError.InvalidInput, "limit and seeds must be positive.");
            if (!HlslCompiler.IsAvailable(out var s_Problem))
                throw new BuildException(BuildError.Unsupported, s_Problem);

            var s_Mounter = p_Game.GetMounter();
            var s_Inspector = Require<ISurfaceCodec>(s_Mounter);

            var s_Diagnostics = new List<InspectionDiagnostic>();
            var s_Checks = new List<ProgramGenerationCheck>();
            var s_Seen = new HashSet<string>();
            foreach (var s_Surface in Surfaces(s_Mounter, s_Inspector, p_Request, s_Diagnostics))
            {
                foreach (var s_Stage in s_Surface.Variants.SelectMany(p_V => p_V.Stages))
                {
                    if (s_Checks.Count >= p_Request.Limit)
                        break;
                    if (s_Seen.Add(s_Stage.Program))
                        if (Check(s_Stage, p_Request.Seeds, p_Output) is { } s_Check)
                            s_Checks.Add(s_Check);
                }

                if (s_Checks.Count >= p_Request.Limit)
                    break;
            }

            var s_Counts = s_Checks.GroupBy(p_C => p_C.Status).OrderBy(p_G => p_G.Key, StringComparer.Ordinal).ToDictionary(p_G => p_G.Key, p_G => p_G.Count());
            foreach (var (s_Status, s_Count) in s_Counts)
                p_Writer.WriteLine($"{s_Status}: {s_Count}");
            p_Writer.WriteLine($"same interface: {s_Checks.Count(p_C => p_C.SameInterface == true)}/{s_Checks.Count(p_C => p_C.SameInterface != null)}");
            return new ShaderGenerationCheck(p_Request, s_Counts, s_Checks, s_Diagnostics);
        }

        static IEnumerable<SurfaceModel> Surfaces(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, ShaderGenerationCheckRequest p_Request,
            List<InspectionDiagnostic> p_Diagnostics)
        {
            if (!string.IsNullOrWhiteSpace(p_Request.Surface) || !string.IsNullOrWhiteSpace(p_Request.SurfaceKey))
            {
                var s_Key = ShaderInspector.Key(p_Codec, p_Request.Surface, p_Request.SurfaceKey);
                foreach (var (_, s_Surface) in ShaderInspector.Holding(p_Mounter, p_Codec, p_Request.Database, s_Key, p_Diagnostics))
                    yield return s_Surface;
                yield break;
            }

            var s_Builder = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(p_Mounter.GetEngineType());
            foreach (var s_Database in p_Codec.Databases(p_Mounter, null))
            {
                if (p_Request.Database != null && !string.Equals(p_Request.Database, s_Database.Name, StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (var s_Key in s_Builder.GetShaderKeys(new MemoryObject(s_Database.Data)).OrderBy(p_K => p_K))
                {
                    SurfaceModel? s_Surface;
                    try
                    {
                        s_Surface = p_Codec.Decode(s_Database.Name, s_Database.Data, s_Key, p_Diagnostics);
                    }
                    catch (InvalidDataException s_Error)
                    {
                        p_Diagnostics.Add(new InspectionDiagnostic("unreadable_database", $"{s_Database.Name}: {s_Error.Message}"));
                        break;
                    }

                    if (s_Surface != null)
                        yield return s_Surface;
                }
            }
        }

        /// <summary>Regenerates one program and compares it with the original, null when it is not a pixel program.</summary>
        static ProgramGenerationCheck? Check(StageModel p_Stage, int p_Seeds, string p_Output)
        {
            var s_Result = GraphRegeneration.Regenerate(p_Stage.Bytecode, p_Seeds);
            if (s_Result == null)
                return null;

            string? s_Path = null;
            if (s_Result.Source != null)
            {
                s_Path = Path.Join(p_Output, p_Stage.Program[..16] + ".hlsl");
                File.WriteAllText(s_Path, s_Result.Source);
                File.WriteAllLines(Path.ChangeExtension(s_Path, ".original.asm"), s_Result.Original!.Instructions.Select(p_I => p_I.Text));
            }
            if (s_Result.Bytecode != null)
                File.WriteAllLines(Path.ChangeExtension(s_Path!, ".regenerated.asm"), DxbcInstructions.Read(s_Result.Bytecode).Instructions.Select(p_I => p_I.Text));

            return new ProgramGenerationCheck(p_Stage.Program, s_Result.Original?.Profile ?? "unknown", s_Result.Status, s_Result.Detail, s_Result.SameInterface, s_Path);
        }
    }
}
