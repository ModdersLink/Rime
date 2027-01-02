using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// Edits made on one pixel program of a surface (Program, the SHA-256 of its bytecode), to make in every pixel program of
/// the surface that renders in the same mode. An entry of its own, with Textures in place of Edits, names the texture that
/// the whole surface shows in place of another one, by the lowercase name of that one.
/// </summary>
public sealed record ProgramEdits(string Program, IReadOnlyList<ShaderEdit>? Edits, IReadOnlyList<ShaderNodeAddition>? Additions = null,
    IReadOnlyDictionary<string, string>? Textures = null);

/// <summary>
/// The edits of a surface. A program that several entries of Programs change gets them in the order of the list. The
/// diagnostics name each entry whose program the surface does not have, and its edits are left out. Seeds is how many
/// made-up inputs check each regenerated program. Name, when given, is the private surface the edited surface is stored
/// under; without it the edited surface keeps its own key.
/// </summary>
public sealed record SurfaceGenerationRequest(
    IReadOnlyList<ProgramEdits> Programs,
    string? Surface = null,
    string? SurfaceKey = null,
    string? Database = null,
    int Seeds = 4,
    string? Name = null);

/// <summary>
/// One pixel program of the surface. Status is generated (from its recovered graph with the edits, Bytecode names the file
/// of the new program), kept (the edits do not all apply, Detail says why, so <see cref="ISurfaceCodec.Encode"/>
/// regenerates it without them), other-mode (no edits are for its mode, regenerated in the same way) or failed (Detail
/// says why; the request is refused then). When only some entries of the request apply to a generated program, Detail says
/// why the others do not. MatchingOutputs counts the output lanes of a generated program that compute what the edited
/// source program of its last entry computes there, and Detail names the others.
/// </summary>
public sealed record GeneratedProgram(string Program, IReadOnlyList<string> Variants, IReadOnlyList<string> Modes, string Status, string? Detail,
    string? Bytecode, int? Size, string? MatchingOutputs);

/// <summary>
/// The result: each pixel program, and the shader database holding only the edited surface under its key (SurfaceKey),
/// every pixel program in it regenerated. Database is its file and Data its bytes in base64. Refusal says why edits
/// do not apply to the program they were made on, or which programs could not be regenerated; nothing is written then.
/// </summary>
public sealed record SurfaceGeneration(SurfaceGenerationRequest Request, IReadOnlyList<GeneratedProgram> Programs, string? Database, string? SurfaceKey,
    string? Data, string? Refusal, IReadOnlyList<InspectionDiagnostic> Diagnostics);

/// <summary>A pixel program of a surface, with the variants that run it and their render modes.</summary>
public sealed record PixelProgram(AnchoredProgram Program, IReadOnlyList<string> Variants, IReadOnlyList<string> Modes);

/// <summary>Makes graph edits of pixel programs of a mounted surface in every pixel program that renders in the same mode.</summary>
public static class SurfaceGenerator
{
    /// <summary>
    /// Writes each program's HLSL and bytecode, and the edited surface's database (surface.shaderdb), into the output
    /// directory. A result with a refusal wrote no database.
    /// </summary>
    public static SurfaceGeneration Generate(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, SurfaceGenerationRequest p_Request, string p_Output)
    {
        var s_Key = ShaderInspector.Key(p_Codec, p_Request.Surface, p_Request.SurfaceKey);
        var s_Diagnostics = new List<InspectionDiagnostic>();
        var s_Holding = ShaderInspector.Holding(p_Mounter, p_Codec, p_Request.Database, s_Key, s_Diagnostics);
        if (s_Holding.Count != 1)
            throw new BuildException(s_Holding.Count == 0 ? BuildError.NotFound : BuildError.InvalidInput, s_Holding.Count == 0
                ? "No mounted shader database holds the surface."
                : $"The surface is in {s_Holding.Count} databases ({string.Join(", ", s_Holding.Select(p_D => p_D.Database.Name))}): give database.");

        return Generate(p_Codec, p_Request, s_Holding[0].Database, s_Holding[0].Surface, s_Diagnostics, p_Output);
    }

    /// <summary>The same for a surface that was decoded from <paramref name="p_Template"/>.</summary>
    public static SurfaceGeneration Generate(ISurfaceCodec p_Codec, SurfaceGenerationRequest p_Request, ShaderDatabaseSource p_Template, SurfaceModel p_Surface,
        List<InspectionDiagnostic> p_Diagnostics, string p_Output)
    {
        if (p_Request.Programs is not { Count: > 0 } || p_Request.Programs.Any(p_P => p_P.Program == null || (p_P.Edits == null && p_P.Textures == null)))
            throw new BuildException(BuildError.InvalidInput, "The request needs programs, each with program and edits or textures, and exactly one of surface and surfaceKey.");
        if (p_Request.Seeds < 1)
            throw new BuildException(BuildError.InvalidInput, "seeds must be positive.");
        if (!HlslCompiler.IsAvailable(out var s_Problem))
            throw new BuildException(BuildError.Unsupported, s_Problem);

        SurfaceGeneration Refused(IReadOnlyList<GeneratedProgram> p_Programs, string p_Refusal) =>
            new(p_Request, p_Programs, null, null, null, p_Refusal, p_Diagnostics);

        var s_Programs = PixelPrograms(p_Surface, p_Diagnostics);
        if (p_Diagnostics.FirstOrDefault(p_D => p_D.Code == "undecodable_program") is { } s_Undecodable)
            return Refused([], $"Pixel program {s_Undecodable.Program} cannot be regenerated: it is undecodable: {s_Undecodable.Message}");

        var s_Sources = Sources(s_Programs, p_Request.Programs, p_Diagnostics);
        var s_Changes = s_Programs.ToDictionary(p_P => p_P.Program.Id, p_P => Change(p_P.Program, p_P.Modes, s_Sources));
        foreach (var s_Source in s_Sources)
            if (!s_Changes[s_Source.Program.Id].Applied.Contains(s_Source))
                return Refused([], $"The edits do not apply to the program they were made on: {string.Join(" ", s_Changes[s_Source.Program.Id].Problems)}");

        var s_Results = new List<GeneratedProgram>();
        foreach (var (s_Program, s_Variants, s_Modes) in s_Programs)
        {
            GeneratedProgram Result(string p_Status, string? p_Detail, string? p_Bytecode = null, int? p_Size = null, string? p_Matching = null) =>
                new(s_Program.Id, s_Variants, s_Modes, p_Status, p_Detail, p_Bytecode, p_Size, p_Matching);

            var s_Change = s_Changes[s_Program.Id];
            if (s_Change.Applied.Count == 0)
            {
                s_Results.Add(s_Change.Problems.Count > 0 ? Result("kept", string.Join(" ", s_Change.Problems)) : Result("other-mode", null));
                continue;
            }

            var s_Reference = s_Change.Applied[^1].Program;
            s_Results.Add(Generate(s_Program, s_Change, s_Reference with { Graph = s_Changes[s_Reference.Id].Graph }, p_Request.Seeds, p_Output, Result));
        }

        var s_Failed = s_Results.Where(p_R => p_R.Status == "failed").ToList();
        if (s_Failed.Count > 0)
            return Refused(s_Results, "These pixel programs cannot be regenerated: " +
                string.Join("; ", s_Failed.Select(p_R => $"{p_R.Program} ({string.Join(",", p_R.Modes)}): {p_R.Detail}")));

        var s_NewKey = p_Request.Name == null ? ShaderInspector.Key(p_Codec, p_Request.Surface, p_Request.SurfaceKey) : p_Codec.GetSurfaceKey(p_Request.Name);
        var s_Bytecode = s_Results.Where(p_R => p_R.Bytecode != null).ToDictionary(p_R => p_R.Program, p_R => File.ReadAllBytes(p_R.Bytecode!));
        var s_Generated = new SurfaceEdit(s_NewKey, p_Surface.Variants.Select(p_V => new VariantEdit(p_V.Source,
            p_V.Stages.FirstOrDefault(p_S => p_S.Stage == "Pixel") is { } s_Pixel ? s_Bytecode.GetValueOrDefault(s_Pixel.Program) : null)).ToList(),
            p_Request.Programs.FirstOrDefault(p_P => p_P.Textures != null)?.Textures);

        byte[] s_Data;
        try
        {
            // The file cannot refer to the programs of the game.
            var s_Databases = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(p_Codec.GetSupportedEngines()[0]);
            s_Data = s_Databases.ReplacePrograms(new MemoryObject(p_Codec.Encode([s_Generated], p_Template.Data)));
        }
        catch (BuildException s_Error)
        {
            return Refused(s_Results, s_Error.Message);
        }

        var s_Database = Path.Join(p_Output, "surface.shaderdb");
        File.WriteAllBytes(s_Database, s_Data);
        return new SurfaceGeneration(p_Request, s_Results, s_Database, $"0x{s_NewKey:x8}", Convert.ToBase64String(s_Data), null, p_Diagnostics);
    }

    /// <summary>The graph of a pixel program of a surface with the edits that apply to it.</summary>
    public static ShaderGraph EditedGraph(PixelProgram p_Program, IReadOnlyList<PixelProgram> p_Programs, IReadOnlyList<ProgramEdits> p_Edits) =>
        Change(p_Program.Program, p_Program.Modes, Sources(p_Programs, p_Edits, [])).Graph;

    /// <summary>The entries with edits whose program the surface has. One of another program adds a diagnostic.</summary>
    static List<EditedSource> Sources(IReadOnlyList<PixelProgram> p_Programs, IReadOnlyList<ProgramEdits> p_Edits, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Sources = new List<EditedSource>();
        foreach (var s_Edits in p_Edits.Where(p_E => p_E.Edits != null))
        {
            if (p_Programs.FirstOrDefault(p_P => p_P.Program.Id == s_Edits.Program) is not { } s_Source)
            {
                p_Diagnostics.Add(new InspectionDiagnostic("missing_program",
                    "Edits of a pixel program that the surface does not have are left out.", Program: s_Edits.Program));
                continue;
            }

            s_Sources.Add(new EditedSource(s_Edits, s_Source.Program, ShaderGraphAnchors.Of(s_Source.Program), s_Source.Modes));
        }

        return s_Sources;
    }

    /// <summary>One entry of the request with the program its edits were made on.</summary>
    sealed record EditedSource(ProgramEdits Edits, AnchoredProgram Program, ShaderGraphAnchors Anchors, IReadOnlyList<string> Modes);

    /// <summary>The graph of a program with the edits that apply to it, and why the others for its mode do not.</summary>
    sealed record ProgramChange(ShaderGraph Graph, IReadOnlyList<EditedSource> Applied, IReadOnlyList<string> Problems);

    /// <summary>
    /// Makes the edits of every entry for the program's mode, one entry after the other. A changed graph keeps the ids of
    /// its nodes, so the anchors of the original find them for each entry.
    /// </summary>
    static ProgramChange Change(AnchoredProgram p_Program, IReadOnlyList<string> p_Modes, IReadOnlyList<EditedSource> p_Sources)
    {
        var s_Graph = p_Program.Graph;
        var s_Applied = new List<EditedSource>();
        var s_Problems = new List<string>();
        foreach (var s_Source in p_Sources.Where(p_S => p_S.Modes.Intersect(p_Modes).Any()))
        {
            var s_Changed = ShaderGraphChanges.Apply(s_Source.Program, s_Source.Anchors, p_Program with { Graph = s_Graph },
                ShaderGraphAnchors.Of(p_Program, s_Source.Program), s_Source.Edits.Edits!, s_Source.Edits.Additions ?? []);
            if (s_Changed.Graph == null)
            {
                s_Problems.AddRange(s_Changed.Problems);
                continue;
            }

            s_Graph = s_Changed.Graph;
            s_Applied.Add(s_Source);
        }

        return new ProgramChange(s_Graph, s_Applied, s_Problems);
    }

    /// <summary>Each distinct pixel program of the surface, recovered, with the variants that run it and their render modes.</summary>
    public static List<PixelProgram> PixelPrograms(SurfaceModel p_Surface, List<InspectionDiagnostic> p_Diagnostics)
    {
        var s_Programs = new List<PixelProgram>();
        var s_Stages = p_Surface.Variants
            .SelectMany(p_V => p_V.Stages.Where(p_Stage => p_Stage.Stage == "Pixel").Select(p_Stage => (Variant: p_V, Stage: p_Stage)));
        foreach (var s_Group in s_Stages.GroupBy(p_S => p_S.Stage.Program))
        {
            var s_Stage = s_Group.First().Stage;
            try
            {
                var s_Decoded = DxbcInstructions.Read(s_Stage.Bytecode);
                var s_Program = new AnchoredProgram(s_Group.Key, ShaderProgram.Read(s_Stage.Bytecode), ShaderGraphRecovery.Recover(s_Decoded), s_Stage.Bindings);
                s_Programs.Add(new PixelProgram(s_Program, s_Group.Select(p_S => p_S.Variant.Id).Distinct().ToList(),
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
    static GeneratedProgram Generate(AnchoredProgram p_Program, ProgramChange p_Change, AnchoredProgram p_EditedSource, int p_Seeds, string p_Output,
        Func<string, string?, string?, int?, string?, GeneratedProgram> p_Result)
    {
        var s_Graph = p_Change.Graph;
        var s_Regenerated = GraphRegeneration.Regenerate(p_Program.Interface, s_Graph, p_Seeds);
        if (Write(p_Program, s_Regenerated, p_Output) is not { } s_Bytecode)
            return p_Result("failed", s_Regenerated.Problem, null, null, null);

        var s_Edited = p_Program with { Graph = s_Graph };
        var s_Mine = p_Program.Id == p_EditedSource.Id ? ShaderGraphAnchors.Of(s_Edited) : ShaderGraphAnchors.Of(s_Edited, p_EditedSource);
        var s_Theirs = ShaderGraphAnchors.Of(p_EditedSource);
        var s_Differing = s_Graph.Outputs.Where(p_O => !(p_EditedSource.Graph.Outputs.FirstOrDefault(p_S => p_S.Register == p_O.Register && p_S.Lane == p_O.Lane) is { } s_Other
            && s_Mine.Anchors.GetValueOrDefault(p_O.Source) is { } s_A && s_A == s_Theirs.Anchors.GetValueOrDefault(s_Other.Source))).Select(p_O => $"{p_O.Register}.{p_O.Lane}").ToList();
        var s_Details = new List<string>();
        if (p_Change.Problems.Count > 0)
            s_Details.Add($"some edits are left out: {string.Join(" ", p_Change.Problems)}");
        if (s_Differing.Count > 0)
            s_Details.Add($"outputs that differ from the edited program: {string.Join(" ", s_Differing)}");
        return p_Result("generated", s_Details.Count == 0 ? null : string.Join(" ", s_Details),
            s_Bytecode, s_Regenerated.Bytecode!.Length, $"{s_Graph.Outputs.Count - s_Differing.Count}/{s_Graph.Outputs.Count}");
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
