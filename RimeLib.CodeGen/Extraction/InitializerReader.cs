using System.Reflection;
using System.Reflection.Emit;

namespace RimeLib.CodeGen.Extraction;

/// <summary>
/// What a property initializer sets: for a struct built with <c>new() { z = ..., y = ... }</c>, the
/// properties it assigns, in order, each with what it sets in turn.
/// </summary>
public sealed class Initializer
{
    public List<(string Property, Initializer Value)> Sets { get; } = [];
}

/// <summary>
/// Reads a constructor's IL to find which auto-properties have an initializer, and for struct-valued
/// ones which of the struct's properties the object initializer sets. An instance can't tell
/// <c>public float x { get; set; }</c> from <c>= 0.000f</c>, nor <c>new()</c> from <c>new() { x = 0.000f }</c>;
/// the constructor's IL can.
/// </summary>
public static class InitializerReader
{
    private static readonly Dictionary<short, OpCode> s_OpCodes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(p_F => (OpCode)p_F.GetValue(null)!)
        .ToDictionary(p_O => p_O.Value);

    /// <summary>
    /// By property name, the initializer of each of the type's own auto-properties; and, in order, the
    /// inherited properties the constructor body sets (a derived type's own defaults for its bases' fields).
    /// </summary>
    public static (Dictionary<string, Initializer> Properties, List<(string Property, Initializer Value)> Inherited) Read(Type p_Type)
    {
        var s_Result = new Dictionary<string, Initializer>(StringComparer.Ordinal);
        var s_Inherited = new List<(string, Initializer)>();
        var s_Ctor = p_Type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
        var s_Il = s_Ctor?.GetMethodBody()?.GetILAsByteArray();

        if (s_Ctor == null || s_Il == null)
            return (s_Result, s_Inherited);

        var s_Module = s_Ctor.Module;

        // Objects under construction: newobj pushes one, and a setter call on a type the top one isn't
        // pops it as the value of that setter on the object below.
        var s_Frames = new Stack<(Type Type, Initializer Init)>();

        foreach (var (s_OpCode, s_Token) in Instructions(s_Il))
        {
            if (s_OpCode == OpCodes.Newobj)
            {
                var s_Method = s_Module.ResolveMethod(s_Token);
                if (s_Method?.DeclaringType != null)
                    s_Frames.Push((s_Method.DeclaringType, new Initializer()));
            }
            else if (s_OpCode == OpCodes.Call || s_OpCode == OpCodes.Callvirt)
            {
                if (s_Module.ResolveMethod(s_Token) is not MethodInfo { IsSpecialName: true } s_Method
                    || !s_Method.Name.StartsWith("set_", StringComparison.Ordinal)
                    || s_Method.DeclaringType == null)
                    continue;

                Initializer? s_Value = null;
                while (s_Frames.Count > 0 && !s_Method.DeclaringType.IsAssignableFrom(s_Frames.Peek().Type))
                    s_Value = s_Frames.Pop().Init;

                // A setter on an object under construction is part of its initializer; with none left,
                // it's the constructor body setting one of this type's inherited properties.
                if (s_Frames.Count > 0)
                    s_Frames.Peek().Init.Sets.Add((s_Method.Name[4..], s_Value ?? new Initializer()));
                else if (s_Method.DeclaringType != p_Type && s_Method.DeclaringType.IsAssignableFrom(p_Type))
                    s_Inherited.Add((s_Method.Name[4..], s_Value ?? new Initializer()));
            }
            else if (s_OpCode == OpCodes.Stfld)
            {
                var s_Field = s_Module.ResolveField(s_Token);
                var s_Name = s_Field?.Name;

                if (s_Field?.DeclaringType != p_Type || s_Name == null || !s_Name.StartsWith('<') || !s_Name.EndsWith(">k__BackingField", StringComparison.Ordinal))
                {
                    s_Frames.Clear();
                    continue;
                }

                // Whatever is left under construction is this property's value.
                var s_Init = new Initializer();
                while (s_Frames.Count > 0)
                    s_Init = s_Frames.Pop().Init;

                s_Result[s_Name[1..s_Name.IndexOf('>')]] = s_Init;
            }
        }

        return (s_Result, s_Inherited);
    }

    /// <summary>Each instruction's opcode and, for those with a metadata token operand, the token.</summary>
    private static IEnumerable<(OpCode OpCode, int Token)> Instructions(byte[] p_Il)
    {
        var s_Position = 0;

        while (s_Position < p_Il.Length)
        {
            short s_Value = p_Il[s_Position++];
            if (s_Value == 0xFE)
                s_Value = (short)(0xFE00 | p_Il[s_Position++]);

            var s_OpCode = s_OpCodes[s_Value];
            var s_Token = 0;

            switch (s_OpCode.OperandType)
            {
                case OperandType.InlineNone:
                    break;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar:
                    s_Position += 1;
                    break;
                case OperandType.InlineVar:
                    s_Position += 2;
                    break;
                case OperandType.InlineI8:
                case OperandType.InlineR:
                    s_Position += 8;
                    break;
                case OperandType.InlineSwitch:
                    var s_Count = BitConverter.ToInt32(p_Il, s_Position);
                    s_Position += 4 + s_Count * 4;
                    break;
                case OperandType.InlineField:
                case OperandType.InlineMethod:
                case OperandType.InlineTok:
                case OperandType.InlineType:
                case OperandType.InlineSig:
                case OperandType.InlineString:
                    s_Token = BitConverter.ToInt32(p_Il, s_Position);
                    s_Position += 4;
                    break;
                default: // InlineBrTarget, InlineI, ShortInlineR
                    s_Position += 4;
                    break;
            }

            yield return (s_OpCode, s_Token);
        }
    }
}
