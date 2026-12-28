using System;
using System.Linq;
using RimeLib.Shader.Generation;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// The pixel shader of a decal this engine draws as an opaque surface with holes, as one of a see-through decal, the
/// only kind Frostbite 2 draws. Both write the normal to the first target and the colour to the second alike; the
/// see-through one's fourth components are how much of it covers what is below, which is all of it here, and it has
/// no further targets. How smooth and shiny the surface is stays what it is below.
/// </summary>
public static class DecalPixelShader
{
    private const int c_Targets = 2;
    private const string c_One = "#3f800000";

    /// <summary>The see-through decal's shader, or null with the reason it cannot be made.</summary>
    public static byte[]? Cover(byte[] p_Pixel, out string? p_Failure)
    {
        var s_Program = PixelGraphEdit.Recover(p_Pixel);
        var s_Further = s_Program.Interface.Outputs
            .Where(p_E => string.Equals(p_E.SemanticName, "SV_Target", StringComparison.OrdinalIgnoreCase) && p_E.Register >= c_Targets)
            .Select(p_E => p_E.Register).ToList();
        var s_Covered = Enumerable.Range(0, c_Targets).Select(i => new ShaderEdit("output", $"o{i}.w", Sources: [c_One])).ToList();

        return PixelGraphEdit.Apply(s_Program, s_Covered, [], new ShaderDeclarationChange(DroppedOutputs: s_Further), out p_Failure);
    }
}
