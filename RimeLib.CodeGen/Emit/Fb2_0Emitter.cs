using System.Text;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>
/// Frostbite 2.0 style: everything in a block-scoped <c>namespace fb</c>, decimal offsets, no default
/// values, and a <c>Serialize</c> override on every class and struct.
/// </summary>
public sealed class Fb2_0Emitter(GameSchema p_Schema, IReadOnlyDictionary<string, string>? p_Members = null, GameView? p_Shared = null)
    : TypeEmitter(p_Schema, p_Members, p_Shared)
{
    public override string QualifiedClass(string p_Type) => "fb." + ClassName(p_Type);

    public override (string Path, string Text) Emit(TypeSchema p_Type)
    {
        var s_Text = new StringBuilder(FileHeader);
        // fbc's files name the engine's Ebx namespace without using it; a game assembly references no engine.
        s_Text.Append(Shared == null ? "using RimeLib.Serialization.Frostbite2_0.Ebx;\n\n" : "\n");
        s_Text.Append("namespace fb\n{\n");

        if (p_Type.Kind == TypeKind.Enum)
            EmitEnum(s_Text, p_Type);
        else if (p_Type is { Kind: TypeKind.Class, Base: null })
            EmitRootContainer(s_Text, p_Type);
        else
            EmitClass(s_Text, p_Type);

        s_Text.Append("}\n");
        return (FileName(p_Type), s_Text.ToString());
    }

    private static void EmitEnum(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"\t{TypeAttributes(p_Type)}\n");
        p_Text.Append($"\tpublic enum {ClassName(p_Type.Name)} : int\n\t{{\n");
        p_Text.Append(string.Join(",\n", (p_Type.Members ?? []).Select(p_M => $"\t\t{p_M.Name} = {p_M.Value}")));
        p_Text.Append("\n\t}\n\n");
    }

    /// <summary>DataContainer itself (as fbc's output was hand-adjusted: the base and brace are indented differently).</summary>
    private void EmitRootContainer(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"\t{TypeAttributes(p_Type)}\n");
        p_Text.Append($"\tpublic {(p_Type.Abstract ? "abstract " : "")}class {ClassName(p_Type.Name)} :\n        DataContainerBase{InterfaceSuffix(p_Type)}\n{{\n");
        p_Text.Append("\t\t[JsonProperty(\"$type\", Order = -2)]\n");
        p_Text.Append("\t\tpublic string TypeName => GetType().Name;\n");
        p_Text.Append("\t\tpublic override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)\n\t\t{\n");
        p_Text.Append("\t\t\tbase.Serialize(p_Writer, p_EbxWriter);\n");
        p_Text.Append($"\t\t\tp_Writer.WriteNullBytes({p_Type.Size});\n");
        p_Text.Append("\t\t}\n");
        p_Text.Append(ExplicitMembers(p_Type, "\t\t"));
        p_Text.Append("\t}\n");
    }

    private void EmitClass(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"\t{TypeAttributes(p_Type)}\n");
        p_Text.Append($"\tpublic {(p_Type.Abstract ? "abstract " : "")}class {ClassName(p_Type.Name)} :\n");
        p_Text.Append($"\t\t{(p_Type.Base != null ? ClassName(p_Type.Base) : "EbxSerializable")}{InterfaceSuffix(p_Type)}\n\t{{\n");

        // Fields are separated by an empty line in data containers and an indented one in structs.
        var s_Separator = p_Type.Kind == TypeKind.Class ? "\n" : "\t\t\n";

        foreach (var s_Field in p_Type.Fields ?? [])
        {
            p_Text.Append($"\t\t{FieldAttributes(p_Type, s_Field, s_Field.Offset.ToString())}\n");
            p_Text.Append($"\t\tpublic {PropertyType(p_Type, s_Field)} {PropertyName(p_Type, s_Field)} {{ get; set; }}{Initializer(s_Field)}\n");
            p_Text.Append(s_Separator);
        }

        p_Text.Append("\t\tpublic override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)\n\t\t{\n");
        foreach (var s_Line in SerializeBody(p_Type))
            p_Text.Append($"\t\t\t{s_Line}\n");
        p_Text.Append("\t\t}\n");
        p_Text.Append(ExplicitMembers(p_Type, "\t\t"));
        p_Text.Append(Members(p_Type));
        p_Text.Append("\t}\n");
    }

    protected override int WrittenSize(FieldSchema p_Field, bool p_FileLayout)
    {
        if (p_Field.Array)
            return 4;

        return p_Field.Type switch
        {
            Primitives.CString => 4,
            _ when Primitives.IsPrimitive(p_Field.Type) => PrimitiveSize(p_Field.Type),
            _ => KindOf(p_Field.Type) switch
            {
                TypeKind.Enum => 4,
                TypeKind.Class => 4,
                _ => StructSize(p_Field.Type),
            },
        };
    }

    /// <summary>
    /// Frostbite 2.0 types construct every non-primitive property and set nothing else. A struct held as its
    /// interface is constructed as the game's class.
    /// </summary>
    private string Initializer(FieldSchema p_Field)
    {
        if (Shared != null && !p_Field.Array && !Primitives.IsPrimitive(Emitted(p_Field.Type)) && KindOf(p_Field.Type) == TypeKind.Struct)
            return SharedModel.MathTypes.Contains(p_Field.Type) ? $" = new Types.{p_Field.Type}();" : $" = new {ClassName(p_Field.Type)}();";

        if (p_Field.Array || !Primitives.IsPrimitive(p_Field.Type) || p_Field.Type == Primitives.ResourceRef)
            return " = new();";

        return p_Field.Type switch
        {
            Primitives.CString => " = string.Empty;",
            Primitives.Guid => " = GUID.Empty;",
            _ => "",
        };
    }
}
