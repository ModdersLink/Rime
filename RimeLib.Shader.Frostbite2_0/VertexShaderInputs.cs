using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using SharpDX.DXGI;
using VertexElementUsage = Rime.Serialization.Frostbite2_0.VertexElementUsage;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>What the inputs of a solution's vertex shader hold, by its vertex declaration.</summary>
public static class VertexShaderInputs
{
    /// <summary>
    /// The vertex value of each component of each input, by the input's semantic index. An input may span two
    /// elements (two UV sets in one); every component past its elements is left out.
    /// </summary>
    public static IReadOnlyDictionary<int, VertexValue?[]> Read(ShaderSolution p_Solution) => Read(p_Solution, typeof(VertexElementUsage));

    /// <inheritdoc cref="Read(ShaderSolution)"/>
    /// <param name="p_Usage">The fb::VertexElementUsage of the solution's engine: the engines number their usages differently.</param>
    public static IReadOnlyDictionary<int, VertexValue?[]> Read(ShaderSolution p_Solution, Type p_Usage)
    {
        var s_Result = new Dictionary<int, VertexValue?[]>();
        if (p_Solution.VertexPermutation == null || p_Solution.State?.GeometryDeclarationDesc is not { } s_Declaration)
            return s_Result;

        foreach (var s_Input in p_Solution.VertexPermutation.Elements)
        {
            var (s_Size, s_Count) = Components(s_Input.Format);
            var s_Values = new VertexValue?[4];
            for (var i = 0; i < s_Count; i++)
            {
                var s_Offset = s_Input.AlignedByteOffset + i * s_Size;
                var s_Element = s_Declaration.Elements.Where(p_E => p_E.StreamIndex == s_Input.Slot && p_E.Offset <= s_Offset).MaxBy(p_E => p_E.Offset);
                if (s_Element != null)
                    s_Values[i] = new VertexValue(Enum.ToObject(p_Usage, (uint)s_Element.Usage).ToString()!.Split('_')[^1], (s_Offset - s_Element.Offset) / s_Size, s_Input.Format == Format.R8G8B8A8_UInt);
            }

            s_Result[s_Input.SemanticIndex] = s_Values;
        }

        return s_Result;
    }

    /// <summary>The size of a component and their number, none for a format no interpolated value comes in.</summary>
    private static (int Size, int Count) Components(Format p_Format) => p_Format switch
    {
        Format.R32_Float => (4, 1),
        Format.R32G32_Float => (4, 2),
        Format.R32G32B32_Float => (4, 3),
        Format.R32G32B32A32_Float => (4, 4),
        Format.R16_Float or Format.R16_SNorm or Format.R16_UNorm => (2, 1),
        Format.R16G16_Float or Format.R16G16_SNorm or Format.R16G16_UNorm => (2, 2),
        Format.R16G16B16A16_Float or Format.R16G16B16A16_SNorm or Format.R16G16B16A16_UNorm => (2, 4),
        Format.R8G8B8A8_UNorm or Format.R8G8B8A8_SNorm or Format.R8G8B8A8_UInt => (1, 4),
        _ => (1, 0),
    };
}
