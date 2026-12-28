using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// A graph compiled back into a pixel program. Status is match when the compiled program, recovered again, computes what
/// the graph computes on every seed; otherwise it names the step that failed (undecodable, read-only, unsupported,
/// compile-failed, regenerated-read-only, not-evaluated, mismatch) and Detail the first problem. SameInterface says whether
/// the compiled program declares the same signature elements in the same registers as the interface it was asked for.
/// Original is the program read from bytecode, when regeneration started from bytecode.
/// </summary>
public sealed record RegeneratedProgram(string Status, string? Detail, DxbcProgram? Original, string? Source, byte[]? Bytecode, bool? SameInterface)
{
    /// <summary>Whether the compiled program can replace the original: it computes the same and keeps its bindings.</summary>
    public bool Succeeded => Status == "match" && SameInterface == true;

    /// <summary>Why the compiled program cannot replace the original.</summary>
    public string Problem => Status == "match" ? "the compiled program declares other signature elements or registers" : $"{Status}: {Detail}";
}

/// <summary>Compiles recovered pixel program graphs back into programs and checks they compute what the graph computes.</summary>
public static class GraphRegeneration
{
    /// <summary>
    /// What each source compiled to, for the life of the process: the edits of a shader for many others mostly come to
    /// the same program.
    /// </summary>
    static readonly ConcurrentDictionary<string, Lazy<RegeneratedProgram>> s_Compiled = new();

    /// <summary>Regenerates a program from its own recovered graph, null when it is not a pixel program.</summary>
    public static RegeneratedProgram? Regenerate(byte[] p_Bytecode, int p_Seeds)
    {
        DxbcProgram s_Program;
        ShaderProgram s_Interface;
        try
        {
            s_Program = DxbcInstructions.Read(p_Bytecode);
            if (s_Program.Stage != "ps")
                return null;
            s_Interface = ShaderProgram.Read(p_Bytecode);
        }
        catch (Exception s_Error) when (s_Error is InvalidDataException or InvalidOperationException)
        {
            return new RegeneratedProgram("undecodable", s_Error.Message, null, null, null, null);
        }

        return Regenerate(s_Interface, ShaderGraphRecovery.Recover(s_Program), p_Seeds) with { Original = s_Program };
    }

    /// <summary>
    /// Compiles a pixel program graph, a recovered one or an edited one, against the signature of p_Interface, and checks
    /// the result.
    /// </summary>
    public static RegeneratedProgram Regenerate(ShaderProgram p_Interface, ShaderGraph p_Graph, int p_Seeds)
    {
        if (ReadOnlyNode(p_Graph) is { } s_ReadOnly)
            return new RegeneratedProgram("read-only", s_ReadOnly, null, null, null, null);

        var s_Generated = GraphShaderSource.Emit(p_Interface, p_Graph);
        if (s_Generated.Source == null)
            return new RegeneratedProgram("unsupported", s_Generated.Problems[0], null, null, null, null);

        var s_Key = string.Join("\n", p_Interface.Inputs.Append(null).Concat(p_Interface.Outputs)) + $"\n{p_Seeds} {s_Generated.Profile}\n{s_Generated.Source}";
        var s_Result = s_Compiled.GetOrAdd(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s_Key))),
            _ => new Lazy<RegeneratedProgram>(() => Compile(p_Interface, p_Graph, s_Generated, p_Seeds)));
        return s_Result.Value with { Source = s_Generated.Source };
    }

    static RegeneratedProgram Compile(ShaderProgram p_Interface, ShaderGraph p_Graph, GeneratedSource p_Generated, int p_Seeds)
    {
        static RegeneratedProgram Result(string p_Status, string? p_Detail, byte[]? p_Bytecode = null, bool? p_Same = null) =>
            new(p_Status, p_Detail, null, null, p_Bytecode, p_Same);

        var s_Compilation = HlslCompiler.Compile(p_Generated.Source!, p_Generated.Profile);
        if (!s_Compilation.Succeeded)
        {
            var s_Error = s_Compilation.Diagnostics.FirstOrDefault(p_D => p_D.Severity == ShaderDiagnosticSeverity.Error);
            return Result("compile-failed", s_Error == null ? null : $"line {s_Error.Line}: {s_Error.Message}");
        }

        var s_Bytecode = s_Compilation.Bytecode!;
        var s_Interface = ShaderProgram.Read(s_Bytecode);
        var s_Same = SameElements(p_Interface.Inputs, s_Interface.Inputs) && SameElements(p_Interface.Outputs, s_Interface.Outputs);
        var s_Recovered = ShaderGraphRecovery.Recover(DxbcInstructions.Read(s_Bytecode));
        if (ReadOnlyNode(s_Recovered) is { } s_Other)
            return Result("regenerated-read-only", s_Other, s_Bytecode, s_Same);

        for (var s_Seed = 0; s_Seed < p_Seeds; s_Seed++)
        {
            var s_Expected = GraphEvaluator.Run(p_Interface, p_Graph, s_Seed, out var s_Problem);
            var s_Actual = s_Expected == null ? null : GraphEvaluator.Run(s_Interface, s_Recovered, s_Seed, out s_Problem);
            if (s_Expected == null || s_Actual == null)
                return Result("not-evaluated", s_Problem, s_Bytecode, s_Same);

            if (GraphEvaluator.Compare(s_Expected, s_Actual) is { } s_Difference)
                return Result("mismatch", $"seed {s_Seed}: {s_Difference}", s_Bytecode, s_Same);
        }

        return Result("match", null, s_Bytecode, s_Same);
    }

    /// <summary>The first node the generator cannot write, with why, or null.</summary>
    static string? ReadOnlyNode(ShaderGraph p_Graph) =>
        p_Graph.Nodes.FirstOrDefault(p_N => p_N.Kind is "region" or "indirect" or "undefined") is { } s_Node ? $"{s_Node.Id}: {s_Node.Reason ?? s_Node.Kind}" : null;

    /// <summary>The same elements, in order, with the same semantics, registers and masks.</summary>
    static bool SameElements(IReadOnlyList<ShaderSignatureElement> p_A, IReadOnlyList<ShaderSignatureElement> p_B) =>
        p_A.Count == p_B.Count && p_A.Zip(p_B).All(p_P => string.Equals(p_P.First.SemanticName, p_P.Second.SemanticName, StringComparison.OrdinalIgnoreCase)
            && p_P.First.SemanticIndex == p_P.Second.SemanticIndex && p_P.First.Register == p_P.Second.Register && p_P.First.Mask == p_P.Second.Mask);
}
