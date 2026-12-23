using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader;

/// <summary>What the textures a shader binds are for, by their names.</summary>
public static class ShaderTextures
{
    // Words in a texture's name that mark it as a mask, detail or placeholder rather than the surface's own.
    private static readonly string[] s_SecondaryWords = ["mask", "detail", "dirt", "default", "dummy", "black", "white"];

    /// <summary>The colour textures, best first: the <c>_d</c> ones, then the <c>_c</c> ones (terrain layers use both).</summary>
    public static IEnumerable<string> Colour(IEnumerable<string> p_Textures) =>
        BySuffix(p_Textures, "_d").Concat(BySuffix(p_Textures, "_c"));

    /// <summary>The textures ending in <paramref name="p_Suffix"/>, the surface's own before masks, details and placeholders.</summary>
    public static IEnumerable<string> BySuffix(IEnumerable<string> p_Textures, string p_Suffix)
    {
        var s_Candidates = p_Textures.Where(p_T => p_T.EndsWith(p_Suffix, StringComparison.OrdinalIgnoreCase)).ToList();
        var s_Own = s_Candidates.Where(p_T =>
        {
            var s_Name = p_T[(p_T.LastIndexOf('/') + 1)..];
            return !s_SecondaryWords.Any(p_W => s_Name.Contains(p_W, StringComparison.OrdinalIgnoreCase));
        });
        return s_Own.Concat(s_Candidates.Except(s_Own));
    }
}
