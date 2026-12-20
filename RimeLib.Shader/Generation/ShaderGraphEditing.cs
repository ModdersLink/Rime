using System.Collections.Generic;
using System.Linq;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// One change to a recovered graph node. Values replaces the words of a literal node. Opcode swaps an operation for one
/// with the same pins. Saturate sets the saturate flag. With Pin: Negate and Absolute set an argument's modifiers, Sources
/// relinks it to other values (node:lane, as many as it reads now), Register rebinds a texture or sampler pin. Channels
/// sets the texel channel of each written lane of a resource read.
/// </summary>
public sealed record ShaderEdit(
    string Node,
    string? Pin = null,
    IReadOnlyList<uint>? Values = null,
    string? Opcode = null,
    bool? Saturate = null,
    bool? Negate = null,
    bool? Absolute = null,
    IReadOnlyList<string>? Sources = null,
    string? Register = null,
    IReadOnlyList<int>? Channels = null);

/// <summary>A pin of an editable node: whether its sources and modifiers can change, or the registers it can bind.</summary>
public sealed record EditablePin(string Pin, bool Sources = false, bool Modifiers = false, IReadOnlyList<string>? Registers = null);

/// <summary>What can change on one node: the opcodes it can become, saturate, literal words, texel channels and its pins.</summary>
public sealed record EditableNode(string Node, IReadOnlyList<string>? Opcodes, bool Saturate, bool Values, bool Channels, IReadOnlyList<EditablePin> Pins);

/// <summary>
/// The edits a program accepts. Editable is whether its recovered graph regenerates; Status is that regeneration's status
/// and Problem why it cannot replace the program. Nodes is empty when it is not editable.
/// </summary>
public sealed record ShaderEditing(bool Editable, string Status, string? Problem, IReadOnlyList<EditableNode> Nodes);

/// <summary>The edits <see cref="ShaderGraphChanges"/> can make on a program whose graph regenerates.</summary>
public static class ShaderGraphEditing
{
    /// <summary>Opcodes the generator writes with the same pins, so one can replace another.</summary>
    static readonly string[][] s_Swaps =
    [
        ["mov", "sqrt", "rsq", "rcp", "frc", "round_ni", "round_pi", "round_ne", "round_z", "exp", "log", "not", "ineg", "ftoi", "ftou", "itof", "utof",
            "f32tof16", "f16tof32", "countbits", "firstbit_lo", "firstbit_hi", "firstbit_shi", "bfrev", "deriv_rtx", "deriv_rty", "deriv_rtx_coarse",
            "deriv_rty_coarse", "deriv_rtx_fine", "deriv_rty_fine"],
        ["add", "mul", "div", "min", "max", "eq", "ne", "lt", "ge", "ieq", "ine", "ilt", "ige", "ult", "uge", "and", "or", "xor", "iadd", "imax", "imin",
            "umax", "umin", "ishl", "ishr", "ushr"],
        ["mad", "movc", "imad", "umad", "ubfe", "ibfe"],
        ["sample_c", "sample_c_lz"],
        ["discard_z", "discard_nz"],
        ["if_z", "if_nz"],
    ];

    /// <summary>The edits each node of the program accepts, given how its unedited graph regenerated.</summary>
    public static ShaderEditing Capabilities(ShaderGraph p_Graph, RegeneratedProgram p_Regenerated)
    {
        if (!p_Regenerated.Succeeded)
            return new ShaderEditing(false, p_Regenerated.Status, p_Regenerated.Problem, []);

        var s_Nodes = new List<EditableNode>();
        foreach (var s_Node in p_Graph.Nodes)
        {
            if (s_Node.Kind == "literal")
            {
                s_Nodes.Add(new EditableNode(s_Node.Id, null, false, true, false, []));
                continue;
            }

            if (s_Node.Arguments.Count == 0 || s_Node.Kind is "region" or "indirect" or "undefined")
                continue;

            var s_Pins = s_Node.Arguments.Select(p_A => ShaderGraphAnchors.IsBinding(p_A)
                ? new EditablePin(p_A.Pin, Registers: Compatible(p_Graph.Declarations, p_A.Register!))
                : new EditablePin(p_A.Pin, true, TakesModifiers(s_Node))).ToList();
            var s_Opcodes = s_Node.Result == null ? s_Swaps.FirstOrDefault(p_S => p_S.Contains(s_Node.Opcode)) : null;
            s_Nodes.Add(new EditableNode(s_Node.Id, s_Opcodes, TakesSaturate(s_Node), false, s_Node is { Kind: "resource", Channels: not null }, s_Pins));
        }

        return new ShaderEditing(true, p_Regenerated.Status, null, s_Nodes);
    }

    static bool TakesModifiers(GraphNode p_Node) => p_Node.Kind is "operation" or "resource" && p_Node.Type is not ("int" or "uint");

    static bool TakesSaturate(GraphNode p_Node) => p_Node.Kind == "operation" && p_Node.Type is "float" or "bits";

    /// <summary>The texture or sampler registers declared like the register itself, itself included.</summary>
    static List<string> Compatible(GraphDeclarations p_Declarations, string p_Register)
    {
        if (p_Declarations.Textures.FirstOrDefault(p_T => $"t{p_T.Slot}" == p_Register) is { } s_Texture)
            return p_Declarations.Textures.Where(p_T => p_T.Dimension == s_Texture.Dimension && p_T.Element == s_Texture.Element).Select(p_T => $"t{p_T.Slot}").ToList();
        if (p_Declarations.Samplers.FirstOrDefault(p_S => $"s{p_S.Slot}" == p_Register) is { } s_Sampler)
            return p_Declarations.Samplers.Where(p_S => p_S.Comparison == s_Sampler.Comparison).Select(p_S => $"s{p_S.Slot}").ToList();
        return [p_Register];
    }
}
