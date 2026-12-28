using System.Collections.Generic;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>Edits on the recovered graph of a pixel program, compiled into the program they describe.</summary>
internal static class PixelGraphEdit
{
    public static AnchoredProgram Recover(byte[] p_Pixel) =>
        new(PixelRegeneration.Id(p_Pixel), ShaderProgram.Read(p_Pixel), ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Pixel)), []);

    /// <summary>The program with the edits made, or null with the reason they do not apply.</summary>
    public static AnchoredProgram? Change(AnchoredProgram p_Program, IReadOnlyList<ShaderEdit> p_Edits, IReadOnlyList<ShaderNodeAddition> p_Additions,
        ShaderDeclarationChange? p_Declarations, out string? p_Failure)
    {
        var s_Anchors = ShaderGraphAnchors.Of(p_Program);
        var s_Changed = ShaderGraphChanges.Apply(p_Program, s_Anchors, p_Program, s_Anchors, p_Edits, p_Additions, p_Declarations);
        p_Failure = s_Changed.Graph == null ? string.Join(" ", s_Changed.Problems) : null;
        return s_Changed.Graph == null ? null : p_Program with { Interface = s_Changed.Interface, Graph = s_Changed.Graph };
    }

    /// <summary>The program compiled, or null with the reason it does not compile to what its graph computes.</summary>
    public static byte[]? Compile(AnchoredProgram p_Program, out string? p_Failure)
    {
        var s_Regenerated = GraphRegeneration.Regenerate(p_Program.Interface, p_Program.Graph, PixelRegeneration.Seeds);
        p_Failure = s_Regenerated.Succeeded ? null : s_Regenerated.Problem;
        if (!s_Regenerated.Succeeded)
            return null;

        PixelRegeneration.Keep(s_Regenerated.Bytecode!);
        return s_Regenerated.Bytecode;
    }

    public static byte[]? Apply(AnchoredProgram p_Program, IReadOnlyList<ShaderEdit> p_Edits, IReadOnlyList<ShaderNodeAddition> p_Additions,
        ShaderDeclarationChange? p_Declarations, out string? p_Failure) =>
        Change(p_Program, p_Edits, p_Additions, p_Declarations, out p_Failure) is { } s_Changed ? Compile(s_Changed, out p_Failure) : null;
}
