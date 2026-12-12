using System;
using System.Collections.Generic;
using System.Linq;
using RimeShaderEditor.Emit;

namespace RimeShaderEditor.Translate;

/// <summary>
/// What a vertex shader puts into the interpolators a pixel shader's own use of them does not name: the world
/// normal next to the tangent frame that already holds it, and the position within the object.
/// </summary>
public static class VertexRoles
{
    public const string Normal = "Normal";
    public const string ObjectPos = "ObjectPos";

    /// <summary>The role of each such interpolator, by TEXCOORD index.</summary>
    public static Dictionary<int, string> Read(IEnumerable<AsmInstruction> p_Instructions, IEnumerable<SignatureElement> p_Outputs)
    {
        // Each register component holds the identity of the value last written to it, which a mov passes on: two
        // outputs of the same identity are the same value.
        var s_Values = new Dictionary<(OperandKind, int, int), object>();
        var s_Inputs = new Dictionary<(int, int), object>();
        object InputValue(int p_Register, int p_Component)
        {
            if (!s_Inputs.TryGetValue((p_Register, p_Component), out var s_Value))
                s_Inputs[(p_Register, p_Component)] = s_Value = new object();
            return s_Value;
        }

        var s_Depth = 0;
        foreach (var s_Instruction in p_Instructions)
        {
            if (s_Instruction.Opcode.StartsWith("if", StringComparison.Ordinal))
                s_Depth++;
            else if (s_Instruction.Opcode == "endif")
                s_Depth--;
            if (s_Instruction.Destination is not { Kind: OperandKind.Temp or OperandKind.Output } s_Destination)
                continue;

            var s_Source = s_Instruction.Opcode == "mov" && !s_Instruction.Saturate ? s_Instruction.Sources.FirstOrDefault() : null;
            // The branch of a part that is gone zeroes what the other branch computes; the drawn one names the value.
            if (s_Depth > 0 && s_Source is { Kind: OperandKind.Literal })
                continue;

            var s_Written = new List<(int Component, object Value)>();
            foreach (var s_Component in s_Destination.WriteMask)
            {
                object? s_Value = null;
                if (s_Source is { Negate: false, Absolute: false, Kind: OperandKind.Temp or OperandKind.Input })
                {
                    var s_Read = s_Source.Swizzle.Length == 0 ? s_Component : s_Source.Swizzle[Math.Min(s_Component, s_Source.Swizzle.Length - 1)];
                    if (s_Source.Kind == OperandKind.Input)
                        s_Value = InputValue(s_Source.Index, s_Read);
                    else
                        s_Values.TryGetValue((OperandKind.Temp, s_Source.Index, s_Read), out s_Value);
                }

                s_Written.Add((s_Component, s_Value ?? new object()));
            }

            foreach (var (s_Component, s_Value) in s_Written)
                s_Values[(s_Destination.Kind, s_Destination.Index, s_Component)] = s_Value;
        }

        var s_Outputs = p_Outputs.Where(p_O => p_O.Semantic.Equals("TEXCOORD", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(p_O => p_O.Index, p_O => Enumerable.Range(0, 3)
                .Select(p_C => s_Values.GetValueOrDefault((OperandKind.Output, p_O.Register, p_C))).ToArray());
        var s_Position = Enumerable.Range(0, 3).Select(p_C => s_Inputs.GetValueOrDefault((0, p_C))).ToArray();

        var s_Roles = new Dictionary<int, string>();
        foreach (var (s_Index, s_Output) in s_Outputs)
        {
            if (s_Output.Any(p_V => p_V == null))
                continue;

            if (s_Output.SequenceEqual(s_Position))
                s_Roles[s_Index] = ObjectPos;
            // The frame's rows are three interpolators in a row, the normal the third column of them.
            else if (s_Outputs.Keys.Any(p_Row => (s_Index < p_Row || s_Index > p_Row + 2) &&
                         s_Outputs.TryGetValue(p_Row + 1, out var s_Second) && s_Outputs.TryGetValue(p_Row + 2, out var s_Third) &&
                         s_Output[0] == s_Outputs[p_Row][2] && s_Output[1] == s_Second[2] && s_Output[2] == s_Third[2]))
                s_Roles[s_Index] = Normal;
        }

        return s_Roles;
    }
}
