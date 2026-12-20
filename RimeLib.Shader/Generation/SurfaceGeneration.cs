using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// Edits made on one pixel program of a surface (Program, the SHA-256 of its bytecode), to make in every pixel program of
/// the surface that renders in the same mode. Seeds is how many made-up inputs check each regenerated program. Name, when
/// given, is the private surface the edited surface is stored under; without it the edited surface keeps its own key.
/// </summary>
public sealed record SurfaceGenerationRequest(
    string Program,
    IReadOnlyList<ShaderEdit> Edits,
    IReadOnlyList<ShaderNodeAddition>? Additions = null,
    string? Surface = null,
    string? SurfaceKey = null,
    string? Database = null,
    int Seeds = 4,
    string? Name = null);

/// <summary>
/// One pixel program of the surface, regenerated from its recovered graph (Bytecode names the file of the new program).
/// Status is generated (with the edits), kept (the edits do not all apply, Detail says why, so it is regenerated
/// without them), other-mode (it renders in another mode and is regenerated without the edits) or failed (Detail says
/// why; the request is refused then). MatchingOutputs counts the output lanes of a generated program that compute what
/// the edited source program computes there, and Detail names the others.
/// </summary>
public sealed record GeneratedProgram(string Program, IReadOnlyList<string> Variants, IReadOnlyList<string> Modes, string Status, string? Detail,
    string? Bytecode, int? Size, string? MatchingOutputs);

/// <summary>
/// The result: each pixel program, and the shader database holding only the edited surface under its key (SurfaceKey),
/// every pixel program in it regenerated. Database is its file and Data its bytes in base64. Refusal says why the edits
/// do not apply to the program they were made on, or which programs could not be regenerated; nothing is written then.
/// </summary>
public sealed record SurfaceGeneration(SurfaceGenerationRequest Request, IReadOnlyList<GeneratedProgram> Programs, string? Database, string? SurfaceKey,
    string? Data, string? Refusal, IReadOnlyList<InspectionDiagnostic> Diagnostics);

/// <summary>Makes graph edits of one pixel program in every pixel program of a mounted surface that renders in its mode.</summary>
public static class SurfaceGenerator
{
    /// <summary>
    /// Writes each program's HLSL and bytecode, and the edited surface's database (surface.shaderdb), into the output
    /// directory. A result with a refusal wrote no database.
    /// </summary>
    public static SurfaceGeneration Generate(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, SurfaceGenerationRequest p_Request, string p_Output)
    {
        if (p_Request.Program == null || p_Request.Edits == null)
            throw new BuildException(BuildError.InvalidInput, "The request needs program, edits and exactly one of surface and surfaceKey.");
        if (p_Request.Seeds < 1)
            throw new BuildException(BuildError.InvalidInput, "seeds must be positive.");
        if (!HlslCompiler.IsAvailable(out var s_Problem))
            throw new BuildException(BuildError.Unsupported, s_Problem);

        var s_Key = ShaderInspector.Key(p_Codec, p_Request.Surface, p_Request.SurfaceKey);
        var s_Diagnostics = new List<InspectionDiagnostic>();
        var s_Holding = ShaderInspector.Holding(p_Mounter, p_Codec, p_Request.Database, s_Key, s_Diagnostics);
        if (s_Holding.Count != 1)
            throw new BuildException(s_Holding.Count == 0 ? BuildError.NotFound : BuildError.InvalidInput, s_Holding.Count == 0
                ? "No mounted shader database holds the surface."
                : $"The surface is in {s_Holding.Count} databases ({string.Join(", ", s_Holding.Select(p_D => p_D.Database.Name))}): give database.");

        var (s_Template, s_Model) = s_Holding[0];
        SurfaceGeneration Refused(IReadOnlyList<GeneratedProgram> p_Programs, string p_Refusal) =>
            new(p_Request, p_Programs, null, null, null, p_Refusal, s_Diagnostics);

        var s_Programs = PixelPrograms(s_Model, s_Diagnostics);
        if (s_Diagnostics.FirstOrDefault(p_D => p_D.Code == "undecodable_program") is { } s_Undecodable)
            return Refused([], $"Pixel program {s_Undecodable.Program} cannot be regenerated: it is undecodable: {s_Undecodable.Message}");

        var s_Source = s_Programs.FirstOrDefault(p_P => p_P.Program.Id == p_Request.Program);
        if (s_Source.Program == null)
            throw new BuildException(BuildError.NotFound, $"The surface has no pixel program {p_Request.Program}.");

        var s_Additions = p_Request.Additions ?? [];
        var s_SourceAnchors = ShaderGraphAnchors.Of(s_Source.Program);
        var s_Edited = ShaderGraphChanges.Apply(s_Source.Program, s_SourceAnchors, s_Source.Program, s_SourceAnchors, p_Request.Edits, s_Additions);
        if (s_Edited.Graph == null)
            return Refused([], $"The edits do not apply to the program they were made on: {string.Join(" ", s_Edited.Problems)}");
        var s_EditedSource = s_Source.Program with { Graph = s_Edited.Graph };

        var s_Results = new List<GeneratedProgram>();
        foreach (var (s_Program, s_Variants, s_Modes) in s_Programs)
        {
            GeneratedProgram Result(string p_Status, string? p_Detail, string? p_Bytecode = null, int? p_Size = null, string? p_Matching = null) =>
                new(s_Program.Id, s_Variants, s_Modes, p_Status, p_Detail, p_Bytecode, p_Size, p_Matching);

            if (!s_Modes.Intersect(s_Source.Modes).Any())
            {
                s_Results.Add(Regenerate(s_Program, p_Request.Seeds, p_Output, Result("other-mode", null)));
                continue;
            }

            var s_Changed = s_Program.Id == s_Source.Program.Id
                ? s_Edited
                : ShaderGraphChanges.Apply(s_Source.Program, s_SourceAnchors, s_Program, ShaderGraphAnchors.Of(s_Program, s_Source.Program), p_Request.Edits, s_Additions);
            if (s_Changed.Graph == null)
            {
                s_Results.Add(Regenerate(s_Program, p_Request.Seeds, p_Output, Result("kept", string.Join(" ", s_Changed.Problems))));
                continue;
            }

            s_Results.Add(Generate(s_Program, s_Changed, s_EditedSource, p_Request.Seeds, p_Output, Result));
        }

        var s_Failed = s_Results.Where(p_R => p_R.Status == "failed").ToList();
        if (s_Failed.Count > 0)
            return Refused(s_Results, "These pixel programs cannot be regenerated: " +
                string.Join("; ", s_Failed.Select(p_R => $"{p_R.Program} ({string.Join(",", p_R.Modes)}): {p_R.Detail}")));

        var s_NewKey = p_Request.Name == null ? s_Key : p_Codec.GetSurfaceKey(p_Request.Name);
        var s_Bytecode = s_Results.ToDictionary(p_R => p_R.Program, p_R => File.ReadAllBytes(p_R.Bytecode!));
        var s_Generated = new SurfaceEdit(s_NewKey, s_Model.Variants.Select(p_V => new VariantEdit(p_V.Source,
            p_V.Stages.FirstOrDefault(p_S => p_S.Stage == "Pixel") is { } s_Pixel ? s_Bytecode.GetValueOrDefault(s_Pixel.Program) : null)).ToList());

        byte[] s_Data;
        try
        {
            s_Data = p_Codec.Encode([s_Generated], s_Template.Data);
        }
        catch (BuildException s_Error)
        {
            return Refused(s_Results, s_Error.Message);
        }

        var s_Database = Path.Join(p_Output, "surface.shaderdb");
        File.WriteAllBytes(s_Database, s_Data);
        return new SurfaceGeneration(p_Request, s_Results, s_Database, $"0x{s_NewKey:x8}", Convert.ToBase64String(s_Data), null, s_Diagnostics);
    }

    /// <summary>Each distinct pixel program of the surface, recovered, with the variants that run it and their render modes.</summary>
    static List<(AnchoredProgram Program, IReadOnlyList<string> Variants, IReadOnlyList<string> Modes)> PixelPrograms(SurfaceModel p_Surface,
        List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Programs = new List<(AnchoredProgram, IReadOnlyList<string>, IReadOnlyList<string>)>();
        var s_Stages = p_Surface.Variants
            .SelectMany(p_V => p_V.Stages.Where(p_Stage => p_Stage.Stage == "Pixel").Select(p_Stage => (Variant: p_V, Stage: p_Stage)));
        foreach (var s_Group in s_Stages.GroupBy(p_S => p_S.Stage.Program))
        {
            var s_Stage = s_Group.First().Stage;
            try
            {
                var s_Decoded = DxbcInstructions.Read(s_Stage.Bytecode);
                var s_Program = new AnchoredProgram(s_Group.Key, ShaderProgram.Read(s_Stage.Bytecode), ShaderGraphRecovery.Recover(s_Decoded), s_Stage.Bindings);
                s_Programs.Add((s_Program, s_Group.Select(p_S => p_S.Variant.Id).Distinct().ToList(),
                    s_Group.Select(p_S => p_S.Variant.State.GetValueOrDefault("mode", "")).Distinct().ToList()));
            }
            catch (Exception s_Error) when (s_Error is InvalidDataException or InvalidOperationException)
            {
                p_Diagnostics.Add(new InspectionDiagnostic("undecodable_program", s_Error.Message, Program: s_Group.Key));
            }
        }

        return s_Programs;
    }

    /// <summary>
    /// Writes, compiles and checks one edited graph: the compiled program, recovered again, must compute what the edited
    /// graph computes and keep the original's signature. Its output lanes are compared with the edited source program's by anchor.
    /// </summary>
    static GeneratedProgram Generate(AnchoredProgram p_Program, ChangedGraph p_Changed, AnchoredProgram p_EditedSource, int p_Seeds, string p_Output,
        Func<string, string?, string?, int?, string?, GeneratedProgram> p_Result)
    {
        var s_Graph = p_Changed.Graph!;
        var s_Regenerated = GraphRegeneration.Regenerate(p_Changed.Interface, s_Graph, p_Seeds);
        if (Write(p_Program, s_Regenerated, p_Output) is not { } s_Bytecode)
            return p_Result("failed", s_Regenerated.Problem, null, null, null);

        var s_Edited = p_Program with { Graph = s_Graph };
        var s_Mine = p_Program.Id == p_EditedSource.Id ? ShaderGraphAnchors.Of(s_Edited) : ShaderGraphAnchors.Of(s_Edited, p_EditedSource);
        var s_Theirs = ShaderGraphAnchors.Of(p_EditedSource);
        var s_Differing = s_Graph.Outputs.Where(p_O => !(p_EditedSource.Graph.Outputs.FirstOrDefault(p_S => p_S.Register == p_O.Register && p_S.Lane == p_O.Lane) is { } s_Other
            && s_Mine.Anchors.GetValueOrDefault(p_O.Source) is { } s_A && s_A == s_Theirs.Anchors.GetValueOrDefault(s_Other.Source))).Select(p_O => $"{p_O.Register}.{p_O.Lane}").ToList();
        return p_Result("generated", s_Differing.Count == 0 ? null : $"outputs that differ from the edited program: {string.Join(" ", s_Differing)}",
            s_Bytecode, s_Regenerated.Bytecode!.Length, $"{s_Graph.Outputs.Count - s_Differing.Count}/{s_Graph.Outputs.Count}");
    }

    /// <summary>Regenerates a program the edits do not change from its own graph, as <paramref name="p_Result"/> on success.</summary>
    static GeneratedProgram Regenerate(AnchoredProgram p_Program, int p_Seeds, string p_Output, GeneratedProgram p_Result)
    {
        var s_Regenerated = GraphRegeneration.Regenerate(p_Program.Interface, p_Program.Graph, p_Seeds);
        return Write(p_Program, s_Regenerated, p_Output) is { } s_Bytecode
            ? p_Result with { Bytecode = s_Bytecode, Size = s_Regenerated.Bytecode!.Length }
            : p_Result with { Status = "failed", Detail = s_Regenerated.Problem };
    }

    /// <summary>Writes the HLSL of a program and, when it regenerated, its bytecode, and returns the bytecode's file.</summary>
    static string? Write(AnchoredProgram p_Program, RegeneratedProgram p_Regenerated, string p_Output)
    {
        var s_Name = Path.Join(p_Output, p_Program.Id[..16]);
        if (p_Regenerated.Source != null)
            File.WriteAllText(s_Name + ".hlsl", p_Regenerated.Source);
        if (!p_Regenerated.Succeeded)
            return null;

        File.WriteAllBytes(s_Name + ".dxbc", p_Regenerated.Bytecode!);
        return s_Name + ".dxbc";
    }
}
