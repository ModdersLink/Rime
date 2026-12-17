using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>
/// Frostbite 2013.2 style: one file-scoped namespace per module (<c>fb.Render</c>), hex offsets, default
/// values, and a <c>Serialize</c> override on data containers only.
/// </summary>
public sealed class Fb2013_2Emitter(GameSchema p_Schema, IReadOnlyDictionary<string, string>? p_Members = null, GameView? p_Shared = null)
    : TypeEmitter(p_Schema, p_Members, p_Shared)
{
    public override string QualifiedClass(string p_Type) => Qualified(p_Type);

    public override (string Path, string Text) Emit(TypeSchema p_Type)
    {
        var s_Text = new StringBuilder(FileHeader);

        s_Text.Append('\n');
        foreach (var s_Module in ReferencedModules(p_Type))
            s_Text.Append($"using fb.{s_Module};\n");
        s_Text.Append('\n');

        s_Text.Append($"namespace {Namespace(p_Type)};\n\n");

        if (p_Type.Kind == TypeKind.Enum)
            EmitEnum(s_Text, p_Type);
        else if (p_Type is { Kind: TypeKind.Class, Base: null })
            EmitRootContainer(s_Text, p_Type);
        else
            EmitClass(s_Text, p_Type);

        return (FileName(p_Type), s_Text.ToString());
    }

    private static string Namespace(TypeSchema p_Type) => p_Type.Module == null ? "fb" : $"fb.{p_Type.Module}";

    private string Qualified(string p_Type) => $"{Namespace(Find(p_Type)!)}.{ClassName(p_Type)}";

    /// <summary>
    /// The modules this type's fields and bases use, other than its own: the fields' first, then the base
    /// chain's. An array of primitives counts as Core (where the type info keeps such array types).
    /// fbc ordered these by the executable's field order, which the generated types don't keep, so this
    /// order matches most files, not all.
    /// </summary>
    private HashSet<string> EmittedModules => m_EmittedModules ??= Schema.Types
        .Where(p_T => p_T.Module != null && (Shared == null || !SharedModel.MathTypes.Contains(p_T.Name)))
        .Select(p_T => p_T.Module!)
        .ToHashSet(StringComparer.Ordinal);

    private HashSet<string>? m_EmittedModules;

    private List<string> ReferencedModules(TypeSchema p_Type)
    {
        var s_Modules = new List<string>();

        // Only a module with a class of the game's own: with interfaces the math types (Core's) are the shared
        // classes, so a game may have no fb.Core namespace for a using to name.
        void Add(string? p_Module)
        {
            if (p_Module != null && p_Module != p_Type.Module && !s_Modules.Contains(p_Module) && EmittedModules.Contains(p_Module))
                s_Modules.Add(p_Module);
        }

        foreach (var s_Field in p_Type.Fields ?? [])
        {
            if (!Primitives.IsPrimitive(s_Field.Type))
                Add(Find(s_Field.Type)?.Module);
            else if (s_Field.Array)
                Add("Core");
        }

        for (var s_Base = p_Type.Base == null ? null : Find(p_Type.Base); s_Base != null; s_Base = s_Base.Base == null ? null : Find(s_Base.Base))
            Add(s_Base.Module);

        return s_Modules;
    }

    private static void EmitEnum(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"{TypeAttributes(p_Type)}\n");
        p_Text.Append($"public enum {ClassName(p_Type.Name)} : int\n{{\n");
        foreach (var s_Member in p_Type.Members ?? [])
            p_Text.Append($"\t{s_Member.Name} = {s_Member.Value},\n");
        p_Text.Append("}\n\n");
    }

    /// <summary>DataContainer itself, and the runtime types that derive from DataContainerBase directly.</summary>
    private void EmitRootContainer(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"{TypeAttributes(p_Type)}\n");
        p_Text.Append($"public {(p_Type.Abstract ? "abstract " : "")}class {ClassName(p_Type.Name)}\n\t: DataContainerBase{InterfaceSuffix(p_Type)}\n{{\n");
        p_Text.Append("\t[JsonProperty(\"$type\", Order = -2)]\n");
        p_Text.Append("\tpublic string TypeName => GetType().Name;\n");
        p_Text.Append("\tpublic override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)\n\t{\n");
        p_Text.Append("\t\tbase.Serialize(p_Writer, p_EbxWriter);\n");
        p_Text.Append($"\t\tp_Writer.WriteNullBytes({p_Type.Size});\n");
        p_Text.Append("\t}\n");
        p_Text.Append(ExplicitMembers(p_Type, "\t"));
        p_Text.Append("}\n\n");
    }

    private void EmitClass(StringBuilder p_Text, TypeSchema p_Type)
    {
        p_Text.Append($"{TypeAttributes(p_Type)}\n");
        p_Text.Append($"public {(p_Type.Abstract ? "abstract " : "")}class {ClassName(p_Type.Name)}\n");
        p_Text.Append($"\t: {(p_Type.Base != null ? Qualified(p_Type.Base) : "EbxSerializable")}{InterfaceSuffix(p_Type)}\n{{\n");

        if (p_Type.Overrides is { Count: > 0 })
        {
            p_Text.Append($"\tpublic {ClassName(p_Type.Name)}()\n\t{{\n");
            string? s_LastSource = null;
            foreach (var (s_Name, s_Value) in p_Type.Overrides)
            {
                // Each group is headed by the base the inherited default comes from.
                var s_Source = DefaultSource(p_Type, s_Name);
                if (s_Source != s_LastSource)
                    p_Text.Append($"\t\t//{ClassName(s_Source)}\n");
                s_LastSource = s_Source;

                var (s_Field, _) = FieldOf(p_Type, s_Name);
                p_Text.Append($"\t\t{s_Name} = {Value(s_Field.Type, s_Name, s_Value!, 2)};\n");
            }
            p_Text.Append("\t}\n\t\n");
        }

        foreach (var s_Field in p_Type.Fields ?? [])
        {
            var s_Initializer = Initializer(p_Type, s_Field);
            p_Text.Append($"\t{FieldAttributes(p_Type, s_Field, $"0x{s_Field.Offset:x}")}\n");
            p_Text.Append($"\tpublic {PropertyType(p_Type, s_Field)} {PropertyName(p_Type, s_Field)} {{ get; set; }}{(s_Initializer.Length > 0 ? s_Initializer + ";" : "")}\n");
            p_Text.Append("\t\n");
        }

        if (p_Type.Kind == TypeKind.Class)
        {
            p_Text.Append("\tpublic override void Serialize(RimeWriter p_Writer, IEbxWriter p_EbxWriter)\n\t{\n");
            foreach (var s_Line in SerializeBody(p_Type))
                p_Text.Append($"\t\t{s_Line}\n");
            p_Text.Append("\t}\n");
        }

        p_Text.Append(ExplicitMembers(p_Type, "\t"));
        p_Text.Append(Members(p_Type));
        p_Text.Append("}\n\n");
    }

    /// <summary>The nearest base that gives this field its default: the one that declares it or overrides it.</summary>
    private string DefaultSource(TypeSchema p_Type, string p_Field)
    {
        for (var s_Type = p_Type.Base == null ? null : Find(p_Type.Base); s_Type != null; s_Type = s_Type.Base == null ? null : Find(s_Type.Base))
        {
            if (s_Type.Overrides?.ContainsKey(p_Field) == true || s_Type.Fields?.Any(p_F => p_F.Name == p_Field) == true)
                return s_Type.Name;
        }

        throw new InvalidDataException($"{p_Type.Name} overrides {p_Field}, which none of its bases has.");
    }

    protected override int WrittenSize(FieldSchema p_Field, bool p_FileLayout)
    {
        if (p_Field.Array)
            return 4;

        return p_Field.Type switch
        {
            Primitives.CString => p_FileLayout ? 4 : 8, // an offset in the file, a pointer at runtime (x64)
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
    /// The text after <c>{ get; set; }</c>, up to the semicolon. A string EBX gives no default (EBX has none)
    /// starts empty, not null.
    /// </summary>
    private string Initializer(TypeSchema p_Declarer, FieldSchema p_Field)
    {
        if (p_Field is { Type: Primitives.CString, Default: null, Array: false } && p_Declarer.Source == SchemaSource.Ebx)
            return " = string.Empty";

        if (p_Field.Array || KindOf(p_Field.Type) == TypeKind.Class || p_Field.Type is Primitives.ResourceRef)
            return " = new()";

        if (p_Field.Type == Primitives.Guid)
            return " = GUID.Empty";

        if (KindOf(p_Field.Type) == TypeKind.Struct)
            return p_Field.Default is JsonObject s_Object ? " = " + StructValue(p_Field.Type, s_Object, 1) : " = " + NewStruct(p_Field.Type);

        return p_Field.Default == null ? "" : " = " + Value(p_Field.Type, p_Field.Name, p_Field.Default, 1);
    }

    /// <param name="p_Name">The field being set: an enum value is qualified only where it would clash with it.</param>
    private string Value(string p_Type, string p_Name, JsonNode p_Value, int p_Indent)
    {
        switch (p_Type)
        {
            case Primitives.Boolean:
                return p_Value.GetValue<bool>() ? "true" : "false";
            case Primitives.Float32:
                return FloatLiteral(p_Value);
            case Primitives.Float64:
                return DoubleLiteral(p_Value);
            case Primitives.CString:
                return StringLiteral(p_Value.GetValue<string>());
            case Primitives.Guid:
                return "GUID.Empty";
            case Primitives.ResourceRef:
                return "new()";
        }

        if (Primitives.IsPrimitive(p_Type))
            return p_Value.ToJsonString();

        var s_Enum = p_Name == ClassName(p_Type) ? Qualified(p_Type) : ClassName(p_Type);

        return KindOf(p_Type) switch
        {
            TypeKind.Enum => p_Value.GetValueKind() == JsonValueKind.String
                ? $"{s_Enum}.{p_Value.GetValue<string>()}"
                : $"({s_Enum}){p_Value.GetValue<long>().ToString(CultureInfo.InvariantCulture)}",
            TypeKind.Struct => p_Value is JsonObject s_Object && s_Object.Count > 0 ? StructValue(p_Type, s_Object, p_Indent) : NewStruct(p_Type),
            _ => "new()",
        };
    }

    /// <summary>A new struct: target-typed, or, held as its interface, the game's class.</summary>
    private string NewStruct(string p_Type) => Shared == null ? "new()"
        : SharedModel.MathTypes.Contains(p_Type) ? $"new Types.{p_Type}()" : $"new {Qualified(p_Type)}()";

    private string StructValue(string p_Type, JsonObject p_Value, int p_Indent)
    {
        var s_Indent = new string('\t', p_Indent);
        var s_Text = new StringBuilder($"{NewStruct(p_Type)}\n{s_Indent}{{\n");
        var s_Struct = Find(p_Type)!;

        foreach (var (s_Name, s_Value) in p_Value)
        {
            var (s_Field, _) = FieldOf(s_Struct, s_Name);
            s_Text.Append($"{s_Indent}\t{s_Name} = {Value(s_Field.Type, s_Name, s_Value!, p_Indent + 1)},\n");
        }

        return s_Text.Append($"{s_Indent}}}").ToString();
    }
}
