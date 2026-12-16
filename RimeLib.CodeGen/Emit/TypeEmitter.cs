using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>
/// Emits one game's <c>fb.*</c> classes from its schema, in the style of the game's engine. The output
/// matches what fbc generated, attributes and all.
/// </summary>
public abstract class TypeEmitter
{
    protected const string Header =
        "///////////////////////////////////////////////////////////////\n" +
        "//                                                           //\n" +
        "// This is an automatically generated file.                  //\n" +
        "// Do *NOT* modify unless you really know what you're doing. //\n" +
        "//                                                           //\n" +
        "///////////////////////////////////////////////////////////////\n" +
        "\n" +
        "using System;\n" +
        "using System.IO;\n" +
        "using System.Collections.Generic;\n" +
        "using Newtonsoft.Json;\n" +
        "using RimeLib.IO;\n" +
        "using RimeLib.Frostbite.Core;\n" +
        "using RimeLib.Serialization.Attributes;\n" +
        "using RimeLib.Serialization;\n";

    protected GameSchema Schema { get; }

    /// <summary>
    /// The game's side of the shared interfaces, or null to emit classes as fbc did (no interfaces, concrete
    /// field types): the phase 1 round trip.
    /// </summary>
    protected GameView? Shared { get; }

    private readonly Dictionary<string, TypeSchema> m_Types;

    private readonly IReadOnlyDictionary<string, string> m_Members;

    /// <param name="p_Members">Hand-written members by type name, inserted verbatim at the end of the class body.</param>
    /// <param name="p_Shared">The shared interfaces the classes implement, or null for none.</param>
    protected TypeEmitter(GameSchema p_Schema, IReadOnlyDictionary<string, string>? p_Members, GameView? p_Shared)
    {
        Schema = p_Schema;
        Shared = p_Shared;
        m_Types = p_Schema.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);
        m_Members = p_Members ?? new Dictionary<string, string>();
    }

    /// <summary>The usings every file starts with; with interfaces, also the <c>Types</c> alias of the shared namespace.</summary>
    protected string FileHeader => Shared == null ? Header : Header + "using Types = RimeLib.Serialization.Types;\n";

    /// <summary>A game class's fully qualified name, for code outside its file.</summary>
    public abstract string QualifiedClass(string p_Type);

    /// <summary>The interface a class adds to its base list: <c>, Types.IMeshAsset</c>; nothing without interfaces.</summary>
    protected string InterfaceSuffix(TypeSchema p_Type) => Shared == null ? "" : $", Types.{SharedModel.InterfaceName(p_Type.Name)}";

    /// <summary>
    /// The class's explicit implementations of shared members: a field held as the game's enum, under another
    /// name, or not at all. One line each, indented by <paramref name="p_Indent"/>.
    /// </summary>
    protected string ExplicitMembers(TypeSchema p_Type, string p_Indent)
    {
        if (Shared == null)
            return "";

        var s_Text = new StringBuilder();
        var s_Enums = $"RimeLib.Serialization.{Schema.Game}.{Schema.Game}Enums";

        foreach (var (s_Member, s_Property, s_Shape) in Shared.Explicit(p_Type.Name))
        {
            var s_Type = SharedTypes.MemberType(s_Member.Shape, "Types.");
            var s_Name = $"Types.{SharedModel.InterfaceName(s_Member.Owner)}.{s_Member.Name}";
            string s_Get, s_Set;

            if (s_Property == null)
            {
                s_Get = SharedTypes.MissingValue(s_Member.Shape, "Types.");
                s_Set = $"throw new Types.FieldNotInGameException(\"{Schema.Game}\", \"{p_Type.Name}\", \"{s_Member.Name}\")";
            }
            else if (s_Shape!.Kind == ShapeKind.Enum && s_Shape.Array)
            {
                var s_View = $"new Types.EnumListView<{QualifiedClass(s_Shape.Type)}, Types.{SharedModel.EnumName(s_Shape.Type)}>({s_Property}, {s_Enums}.ToShared, {s_Enums}.FromShared)";
                s_Get = s_View;
                s_Set = $"{s_View}.ReplaceWith(value)";
            }
            else if (s_Shape.Kind == ShapeKind.Enum)
            {
                s_Get = $"{s_Enums}.ToShared({s_Property})";
                s_Set = $"{s_Property} = {s_Enums}.FromShared(value)";
            }
            else
            {
                s_Get = s_Property;
                s_Set = $"{s_Property} = value";
            }

            s_Text.Append($"{p_Indent}{s_Type} {s_Name} {{ get => {s_Get}; set => {s_Set}; }}\n");
        }

        return s_Text.Length == 0 ? "" : p_Indent + "\n" + s_Text;
    }

    /// <summary>The type's hand-written members, or an empty string.</summary>
    protected string Members(TypeSchema p_Type) => m_Members.GetValueOrDefault(p_Type.Name) ?? string.Empty;

    /// <summary>
    /// The C# property name: the field's name, with an underscore appended where a base already has a field
    /// of that name (the attribute then carries the EBX name).
    /// </summary>
    protected string PropertyName(TypeSchema p_Type, FieldSchema p_Field) =>
        p_Type.Base != null && HasField(Find(p_Type.Base)!, p_Field.Name) ? p_Field.Name + "_" : p_Field.Name;

    private bool HasField(TypeSchema p_Type, string p_Name)
    {
        for (var s_Type = p_Type; s_Type != null; s_Type = s_Type.Base == null ? null : Find(s_Type.Base))
        {
            if (s_Type.Fields?.Any(p_F => p_F.Name == p_Name) == true)
                return true;
        }

        return false;
    }

    /// <summary>The file's path relative to the output folder, and its text.</summary>
    public abstract (string Path, string Text) Emit(TypeSchema p_Type);

    protected TypeSchema? Find(string p_Name) => m_Types.GetValueOrDefault(p_Name);

    /// <summary>The C# class name: a nested type <c>Outer::Inner</c> is <c>Outer_Inner</c>.</summary>
    protected static string ClassName(string p_Name) => p_Name.Replace("::", "_");

    /// <summary>The file name: a nested type <c>Outer::Inner</c> is <c>Outer__Inner.cs</c>.</summary>
    protected static string FileName(TypeSchema p_Type) => p_Type.Name.Replace("::", "__") + ".cs";

    /// <summary>The field of this name on the type or one of its bases, and the type that declares it.</summary>
    protected (FieldSchema Field, TypeSchema Declarer) FieldOf(TypeSchema p_Type, string p_Name)
    {
        for (var s_Type = p_Type; s_Type != null; s_Type = s_Type.Base == null ? null : Find(s_Type.Base))
        {
            var s_Field = s_Type.Fields?.FirstOrDefault(p_F => p_F.Name == p_Name);
            if (s_Field != null)
                return (s_Field, s_Type);
        }

        throw new InvalidDataException($"{p_Type.Name} has no field {p_Name}.");
    }

    protected TypeKind? KindOf(string p_Type) => Primitives.IsPrimitive(p_Type) ? null : Find(p_Type)?.Kind
        ?? throw new InvalidDataException($"Unknown type {p_Type}.");

    /// <summary>The C# name of a primitive.</summary>
    protected internal static string? PrimitiveName(string p_Type) => p_Type switch
    {
        Primitives.Boolean => "bool",
        Primitives.Int8 => "sbyte",
        Primitives.UInt8 => "byte",
        Primitives.Int16 => "short",
        Primitives.UInt16 => "ushort",
        Primitives.Int32 => "int",
        Primitives.UInt32 => "uint",
        Primitives.Int64 => "long",
        Primitives.UInt64 => "ulong",
        Primitives.Float32 => "float",
        Primitives.Float64 => "double",
        Primitives.CString => "string",
        Primitives.Guid => "GUID",
        Primitives.ResourceRef => "ResourceRef",
        _ => null,
    };

    /// <summary>
    /// The property's C# type: <c>CtrRef&lt;T&gt;</c> for references, <c>RefArray</c>/<c>List</c> for arrays.
    /// With interfaces, a reference or struct is held as its interface (<c>CtrRef&lt;Types.IMeshLodGroup&gt;</c>,
    /// <c>Types.IVec3</c>); an enum stays the game's own.
    /// </summary>
    protected string PropertyType(TypeSchema p_Declarer, FieldSchema p_Field)
    {
        var s_Type = Emitted(p_Field.Type);
        var s_Kind = KindOf(s_Type);
        var s_Reference = s_Kind == TypeKind.Class;
        var s_Element = PrimitiveName(s_Type) ?? (Shared, s_Kind) switch
        {
            (null, _) or (_, TypeKind.Enum) => ClassName(s_Type),
            (_, TypeKind.Class) => "Types." + SharedModel.InterfaceName(Shared.ReferenceTarget(p_Declarer.Name, p_Field.Name)),
            _ => "Types." + SharedModel.InterfaceName(s_Type),
        };

        if (p_Field.Array)
            return s_Reference ? $"RefArray<{s_Element}>" : $"List<{s_Element}>";

        return s_Reference ? $"CtrRef<{s_Element}>" : s_Element;
    }

    protected string FieldAttributes(TypeSchema p_Type, FieldSchema p_Field, string p_Offset)
    {
        var s_Name = PropertyName(p_Type, p_Field) == p_Field.Name ? "" : $", Name = \"{p_Field.Name}\"";
        var s_Attributes = new StringBuilder($"[ContainerField({p_Offset}{s_Name})");
        foreach (var s_Flag in p_Field.Flags ?? [])
            s_Attributes.Append(", ").Append(s_Flag);
        s_Attributes.Append($", JsonProperty(Order = {p_Field.Order ?? (int)p_Field.Offset})]");
        return s_Attributes.ToString();
    }

    protected static string TypeAttributes(TypeSchema p_Type)
    {
        var s_Attributes = new StringBuilder($"[ContainerType({p_Type.Alignment}, {p_Type.Size})");
        foreach (var s_Flag in p_Type.Flags ?? [])
            s_Attributes.Append(", ").Append(s_Flag);
        return s_Attributes.Append(']').ToString();
    }

    /// <summary>
    /// The bytes a field's write statement is taken to cover when padding to the next field. Not always
    /// what the statement writes: fbc padded from these sizes, and the output follows it.
    /// </summary>
    /// <param name="p_FileLayout">The declaring type's layout is the file's (from EBX), not the runtime's.</param>
    protected abstract int WrittenSize(FieldSchema p_Field, bool p_FileLayout);

    protected int StructSize(string p_Type) => Find(p_Type)!.Size;

    protected static int PrimitiveSize(string p_Type) => p_Type switch
    {
        Primitives.Boolean or Primitives.Int8 or Primitives.UInt8 => 1,
        Primitives.Int16 or Primitives.UInt16 => 2,
        Primitives.Int32 or Primitives.UInt32 or Primitives.Float32 => 4,
        Primitives.Int64 or Primitives.UInt64 or Primitives.Float64 => 8,
        Primitives.Guid => 16,
        Primitives.ResourceRef => 8,
        _ => throw new ArgumentOutOfRangeException(nameof(p_Type), p_Type, null),
    };

    /// <summary>
    /// The statements of a <c>Serialize</c> override: the base, then each field in offset order (a file can
    /// store fields in another order than they're declared), padded to its offset and to the type's size.
    /// </summary>
    /// <exception cref="InvalidDataException">A file layout whose fields overlap.</exception>
    protected List<string> SerializeBody(TypeSchema p_Type)
    {
        var s_Lines = new List<string> { "base.Serialize(p_Writer, p_EbxWriter);" };
        var s_Position = p_Type.Base != null ? Find(p_Type.Base)!.Size : 0;
        var s_FileLayout = p_Type.Source == SchemaSource.Ebx;

        foreach (var s_Field in (p_Type.Fields ?? []).OrderBy(p_F => p_F.Offset))
        {
            if (s_Field.Offset > s_Position)
                s_Lines.Add($"p_Writer.WriteNullBytes({s_Field.Offset - s_Position});");
            else if (s_FileLayout && s_Field.Offset < s_Position)
                throw new InvalidDataException($"{p_Type.Name}.{s_Field.Name} at {s_Field.Offset} overlaps what comes before it (up to {s_Position}).");

            s_Lines.AddRange(WriteStatements(s_Field, PropertyName(p_Type, s_Field)));
            s_Position = (int)s_Field.Offset + WrittenSize(s_Field, s_FileLayout);
        }

        if (s_FileLayout && s_Position > p_Type.Size)
            throw new InvalidDataException($"{p_Type.Name}'s fields end at {s_Position}, past its size {p_Type.Size}.");

        if (p_Type.Size > s_Position)
            s_Lines.Add($"p_Writer.WriteNullBytes({p_Type.Size - s_Position});");

        return s_Lines;
    }

    private IEnumerable<string> WriteStatements(FieldSchema p_Field, string p_Property)
    {
        var s_Name = p_Property;

        if (!p_Field.Array)
        {
            yield return $"{WriteValue(p_Field.Type, s_Name, "p_Writer")};";
            yield break;
        }

        var s_Array = $"s_{s_Name}";
        yield return $"(RimeWriter Writer, uint ArrayIndex) {s_Array} = p_EbxWriter.GetArrayWriter({s_Name}.GetType(), {s_Name}.Count);";
        yield return $"p_Writer.Write({s_Array}.ArrayIndex);";
        yield return $"foreach (var s_Entry in {s_Name})";
        yield return "{";
        yield return $"\t{WriteValue(p_Field.Type, "s_Entry", $"{s_Array}.Writer")};";
        yield return "}";
    }

    /// <summary>
    /// The type emitted for a schema type: an enum array whose enum nothing names
    /// (<see cref="Extraction.EbxSchemaExtractor.UnnamedType"/>) holds the values as <c>int</c>.
    /// </summary>
    protected static string Emitted(string p_Type) => p_Type == Extraction.EbxSchemaExtractor.UnnamedType ? Primitives.Int32 : p_Type;

    private string WriteValue(string p_Type, string p_Value, string p_Writer) => WriteEmitted(Emitted(p_Type), p_Value, p_Writer);

    private string WriteEmitted(string p_Type, string p_Value, string p_Writer) => p_Type switch
    {
        Primitives.CString => $"{p_Writer}.Write(p_EbxWriter.WriteString({p_Value}))",
        Primitives.Guid or Primitives.ResourceRef => $"{p_Value}.Serialize({p_Writer})",
        _ when Primitives.IsPrimitive(p_Type) => $"{p_Writer}.Write({p_Value})",
        _ => KindOf(p_Type) switch
        {
            TypeKind.Enum => $"{p_Writer}.Write((int) {p_Value})",
            TypeKind.Class => $"{p_Writer}.Write(p_EbxWriter.WriteImport({p_Value}))",
            _ => $"{p_Value}.Serialize({p_Writer}, p_EbxWriter)",
        },
    };

    protected static string FloatLiteral(JsonNode p_Value) =>
        p_Value.GetValue<float>().ToString("F3", CultureInfo.InvariantCulture) + "f";

    protected static string DoubleLiteral(JsonNode p_Value) =>
        p_Value.GetValue<double>().ToString("F3", CultureInfo.InvariantCulture);

    protected static string StringLiteral(string p_Value) =>
        p_Value.Length == 0 ? "string.Empty" : "@\"" + p_Value.Replace("\"", "\"\"") + "\"";
}
