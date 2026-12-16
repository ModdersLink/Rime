using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

public enum EbxTypeKind
{
    /// <summary>A data container, referenced from other types.</summary>
    Class,

    /// <summary>A value type, stored inline.</summary>
    Struct,

    Enum,

    /// <summary>An array type (fields refer to arrays through these; not a type of its own in the schema).</summary>
    Array,

    /// <summary>A primitive (Float32, CString, ...), when a partition carries a descriptor for one.</summary>
    Primitive,
}

/// <summary>A field as a partition's descriptors state it.</summary>
/// <param name="Type">The field's kind: a primitive, <c>ValueType</c>, <c>Class</c>, <c>Enum</c> or <c>Array</c>.</param>
/// <param name="TypeName">
/// The struct, enum or class the field holds, or null for primitives and arrays, and for references whose
/// descriptor doesn't name the class.
/// </param>
/// <param name="ElementType">For arrays, the element's kind.</param>
/// <param name="ElementTypeName">For arrays, the element's struct, enum or class, when the descriptors name it.</param>
public sealed record EbxFieldInfo(
    string Name,
    FieldType Type,
    string? TypeName,
    FieldType ElementType,
    string? ElementTypeName,
    uint Offset,
    bool Homogeneous,
    bool LayoutImmutable,
    bool Blittable);

/// <summary>A type as a partition's descriptors state it: no defaults, no module.</summary>
/// <param name="Base">The base type's name, or null.</param>
/// <param name="Fields">The type's own fields (not its base's), in descriptor order.</param>
/// <param name="Members">For enums, the members and their values.</param>
public sealed record EbxTypeInfo(
    string Name,
    EbxTypeKind Kind,
    string? Base,
    int Alignment,
    int Size,
    bool Homogeneous,
    bool LayoutImmutable,
    bool Blittable,
    IReadOnlyList<EbxFieldInfo> Fields,
    IReadOnlyList<(string Name, long Value)> Members);

/// <summary>
/// Reads the type and field descriptors a partition carries, without creating any instance, so a game's
/// types can be extracted before any <c>fb.*</c> types exist for it (RimeLib.CodeGen, see PLAN_MULTIGAME.md).
/// </summary>
public interface IEbxSchemaReader : IEngineInterface
{
    /// <summary>The types the partition describes, or null when it isn't a partition this engine reads.</summary>
    IReadOnlyList<EbxTypeInfo>? ReadTypes(byte[] p_Partition);
}

/// <summary>A type descriptor as an engine reads it; <see cref="EbxSchemaBuilder"/> turns these into types.</summary>
/// <param name="Kind">The type code of the descriptor's flags.</param>
/// <param name="FirstField">The index of the type's first field descriptor.</param>
public readonly record struct RawTypeDescriptor(string Name, FieldType Kind, int FirstField, int FieldCount, int Alignment, int Size, bool Homogeneous, bool LayoutImmutable, bool Blittable);

/// <summary>A field descriptor as an engine reads it.</summary>
/// <param name="TypeIndex">The type descriptor the field refers to: its base, struct, enum, array or (when not 0) class.</param>
/// <param name="Offset">The field's offset; an enum member's value.</param>
public readonly record struct RawFieldDescriptor(string Name, FieldType Type, int TypeIndex, int Offset, bool Homogeneous, bool LayoutImmutable, bool Blittable);

/// <summary>
/// Turns a partition's descriptors into types, the same for every engine: a base class is a field of type
/// Void pointing at the base's descriptor; an enum's fields are its members, their offsets the values; an
/// array type's one field describes the element; a reference names its class only when its index isn't 0.
/// </summary>
public static class EbxSchemaBuilder
{
    public static IReadOnlyList<EbxTypeInfo> Build(IReadOnlyList<RawTypeDescriptor> p_Types, IReadOnlyList<RawFieldDescriptor> p_Fields)
    {
        var s_Result = new List<EbxTypeInfo>(p_Types.Count);
        foreach (var s_Type in p_Types)
            s_Result.Add(Convert(s_Type, p_Types, p_Fields));
        return s_Result;
    }

    private static EbxTypeInfo Convert(RawTypeDescriptor p_Type, IReadOnlyList<RawTypeDescriptor> p_Types, IReadOnlyList<RawFieldDescriptor> p_Fields)
    {
        var s_Kind = p_Type.Kind switch
        {
            FieldType.Class => EbxTypeKind.Class,
            FieldType.ValueType => EbxTypeKind.Struct,
            FieldType.Enum => EbxTypeKind.Enum,
            FieldType.Array => EbxTypeKind.Array,
            _ => EbxTypeKind.Primitive,
        };

        string? s_Base = null;
        var s_Fields = new List<EbxFieldInfo>();
        var s_Members = new List<(string, long)>();

        for (var i = p_Type.FirstField; i < p_Type.FirstField + p_Type.FieldCount && i < p_Fields.Count; ++i)
        {
            var s_Field = p_Fields[i];

            if (s_Kind == EbxTypeKind.Enum)
            {
                s_Members.Add((s_Field.Name, s_Field.Offset));
                continue;
            }

            if (s_Field.Type == FieldType.Void)
            {
                s_Base = NameAt(p_Types, s_Field.TypeIndex);
                continue;
            }

            var s_ElementType = FieldType.Void;
            string? s_ElementTypeName = null;

            if (s_Field.Type == FieldType.Array && s_Field.TypeIndex < p_Types.Count && p_Types[s_Field.TypeIndex].FirstField < p_Fields.Count)
            {
                var s_Element = p_Fields[p_Types[s_Field.TypeIndex].FirstField];
                s_ElementType = s_Element.Type;
                s_ElementTypeName = TargetName(s_Element, p_Types);
            }

            s_Fields.Add(new EbxFieldInfo(
                s_Field.Name,
                s_Field.Type,
                s_Field.Type == FieldType.Array ? null : TargetName(s_Field, p_Types),
                s_ElementType,
                s_ElementTypeName,
                (uint)s_Field.Offset,
                s_Field.Homogeneous,
                s_Field.LayoutImmutable,
                s_Field.Blittable));
        }

        return new EbxTypeInfo(p_Type.Name, s_Kind, s_Base, p_Type.Alignment, p_Type.Size,
            p_Type.Homogeneous, p_Type.LayoutImmutable, p_Type.Blittable, s_Fields, s_Members);
    }

    /// <summary>
    /// The type a struct, enum or reference field names, or null when it names none. A reference names none
    /// with index 0, and so does an array's enum element (the enum is in the partition but not linked): a
    /// target only counts when it is of the field's kind.
    /// </summary>
    private static string? TargetName(RawFieldDescriptor p_Field, IReadOnlyList<RawTypeDescriptor> p_Types) => p_Field.Type switch
    {
        FieldType.ValueType or FieldType.Enum when p_Field.TypeIndex < p_Types.Count && p_Types[p_Field.TypeIndex].Kind == p_Field.Type
            => NameAt(p_Types, p_Field.TypeIndex),
        FieldType.Class when p_Field.TypeIndex != 0 => NameAt(p_Types, p_Field.TypeIndex),
        _ => null,
    };

    private static string? NameAt(IReadOnlyList<RawTypeDescriptor> p_Types, int p_Index) =>
        p_Index < p_Types.Count && p_Types[p_Index].Name.Length > 0 ? p_Types[p_Index].Name : null;
}
