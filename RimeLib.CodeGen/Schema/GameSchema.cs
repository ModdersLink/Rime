using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace RimeLib.CodeGen.Schema;

/// <summary>
/// Every EBX type of one game: what the generator needs to emit that game's <c>fb.*</c> classes, and,
/// merged with the other games' schemas, the shared interfaces. Checked in as
/// <c>schemas/&lt;InternalName&gt;.json</c>, so regenerating needs no game installed.
/// </summary>
public sealed class GameSchema
{
    public const int CurrentFormatVersion = 1;

    public int FormatVersion { get; set; } = CurrentFormatVersion;

    /// <summary>The game's internal name, from its BuildInfo (<c>Venice</c>, <c>Warsaw</c>, <c>Havana</c>).</summary>
    public string Game { get; set; } = string.Empty;

    /// <summary>The engine, as an <c>EngineType</c> name (<c>Frostbite2_0</c>, <c>Frostbite2013_2</c>).</summary>
    public string Engine { get; set; } = string.Empty;

    /// <summary>Sorted by name (ordinal), so the file diffs cleanly.</summary>
    public List<TypeSchema> Types { get; set; } = [];
}

public enum TypeKind
{
    /// <summary>A data container: derives from DataContainer, referenced through <c>CtrRef</c>.</summary>
    Class,

    /// <summary>A value type stored inline in its owner (EBX "struct"; a C# class deriving EbxSerializable).</summary>
    Struct,

    Enum,
}

/// <summary>Where a type's definition came from. A merge never lets a weaker source drop what a stronger one gave.</summary>
public enum SchemaSource
{
    /// <summary>EBX type descriptors: layout and enum members, no default values.</summary>
    Ebx,

    /// <summary>Reflection over compiled <c>fb</c> types (the original executable dumps, via fbc).</summary>
    Reflection,

    /// <summary>The game executable's type info: layout, defaults, and types the data does not use.</summary>
    Executable,
}

public sealed class TypeSchema
{
    /// <summary>
    /// The EBX name. A nested type is <c>Outer::Inner</c>; its C# class is <c>Outer_Inner</c> and its file
    /// <c>Outer__Inner.cs</c>.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public TypeKind Kind { get; set; }

    /// <summary>The type's module (<c>Render</c> for <c>fb.Render</c>). Frostbite 2.0 has none: everything is in <c>fb</c>.</summary>
    public string? Module { get; set; }

    /// <summary>The base type's name, or null when the type derives from no other EBX type.</summary>
    public string? Base { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Abstract { get; set; }

    public int Alignment { get; set; }

    public int Size { get; set; }

    /// <summary>Layout flags on the type itself: <c>Homogeneous</c>, <c>LayoutImmutable</c>, <c>Blittable</c>.</summary>
    public List<string>? Flags { get; set; }

    /// <summary>The type's own fields (not its base's), in declaration order.</summary>
    public List<FieldSchema>? Fields { get; set; }

    /// <summary>
    /// This type's own defaults for fields its bases declare, by field name, in order. Same value forms as
    /// <see cref="FieldSchema.Default"/>.
    /// </summary>
    public JsonObject? Overrides { get; set; }

    /// <summary>Enum members, in declaration order.</summary>
    public List<EnumMemberSchema>? Members { get; set; }

    public SchemaSource Source { get; set; }
}

public sealed class FieldSchema
{
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The element type: a primitive (<see cref="Primitives"/>) or another EBX type's name. A reference to a
    /// class is just the class's name; whether it's a reference follows from the type's kind.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Array { get; set; }

    public uint Offset { get; set; }

    /// <summary>The JSON order, when it differs from <see cref="Offset"/>.</summary>
    public int? Order { get; set; }

    /// <summary>Layout flags: <c>Homogeneous</c>, <c>LayoutImmutable</c>, <c>Blittable</c>.</summary>
    public List<string>? Flags { get; set; }

    /// <summary>
    /// The default value, absent when the field has none. A number or bool for primitives, a string for
    /// strings, the member name for enums, and for structs an object of the fields the default sets.
    /// </summary>
    public JsonNode? Default { get; set; }
}

public sealed class EnumMemberSchema
{
    public string Name { get; set; } = string.Empty;

    public long Value { get; set; }
}

/// <summary>Primitive field type names, as EBX names them.</summary>
public static class Primitives
{
    public const string Boolean = "Boolean";
    public const string Int8 = "Int8";
    public const string UInt8 = "UInt8";
    public const string Int16 = "Int16";
    public const string UInt16 = "UInt16";
    public const string Int32 = "Int32";
    public const string UInt32 = "UInt32";
    public const string Int64 = "Int64";
    public const string UInt64 = "UInt64";
    public const string Float32 = "Float32";
    public const string Float64 = "Float64";
    public const string CString = "CString";
    public const string Guid = "Guid";
    public const string ResourceRef = "ResourceRef";

    private static readonly HashSet<string> s_All =
        [Boolean, Int8, UInt8, Int16, UInt16, Int32, UInt32, Int64, UInt64, Float32, Float64, CString, Guid, ResourceRef];

    public static bool IsPrimitive(string p_Type) => s_All.Contains(p_Type);
}
