using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// The layouts of a game's types made from its generated classes: the fields one after another, each at its alignment, the
/// way files have them. Only files tell the secondary offsets, so those are 0 here.
/// </summary>
public sealed class EbxClassLayouts(Assembly p_Game, EbxFormat p_Format)
{
    private const ushort c_ArrayFlags = 1 | (int)FieldType.Array << 4;
    private const ushort c_ReferenceFlags = 1 | (int)TypeCategory.Class << 2 | (int)FieldType.Class << 4;
    private const ushort c_Homogeneous = 0x1000;
    private const ushort c_LayoutImmutable = 0x4000;
    private const ushort c_VectorFlags = c_Homogeneous | c_LayoutImmutable;
    private const ushort c_Blittable = 0x8000;

    private readonly ushort m_EnumFlags = (ushort)(1 | (int)TypeCategory.ValueType << 2 | (int)FieldType.Enum << 4 |
        (p_Format == EbxFormat.Frostbite2_0 ? 0 : c_LayoutImmutable | c_Blittable));

    private readonly ConcurrentDictionary<string, EbxTypeLayout> m_Layouts = new();

    private readonly Lazy<Dictionary<string, Type>> m_Types = new(() => p_Game.GetExportedTypes()
        .Where(p_T => p_T.IsEnum || p_T.GetCustomAttribute<ContainerTypeAttribute>() != null)
        .GroupBy(p_T => p_T.Name).ToDictionary(p_G => p_G.Key, p_G => p_G.First()));

    /// <summary>The layout of a type, or of an array type once a type that uses it was asked for.</summary>
    public bool TryGet(string p_Key, out EbxTypeLayout p_Layout)
    {
        if (m_Layouts.TryGetValue(p_Key, out p_Layout!))
            return true;

        if (!m_Types.Value.TryGetValue(p_Key, out var s_Type) || (s_Type.IsEnum ? OfEnum(s_Type) : OfClass(s_Type)) is not { } s_Layout)
            return false;

        p_Layout = m_Layouts.GetOrAdd(p_Key, s_Layout);
        return true;
    }

    /// <summary>
    /// The flags files have. From Frostbite 2016.4 on many types are homogeneous whose layout can change, and older files
    /// don't say that of them.
    /// </summary>
    private ushort FileFlags(ushort p_Flags) =>
        p_Format < EbxFormat.Frostbite2016_4 && (p_Flags & c_VectorFlags) == c_Homogeneous ? (ushort)(p_Flags & ~c_Homogeneous) : p_Flags;

    /// <summary>A name's hash in files; from Frostbite 2018.2 on games have other ones in memory, which their types carry.</summary>
    private uint Hash(MemberInfo p_Member, string p_Name) =>
        p_Format >= EbxFormat.Frostbite2018_2 ? Frostbite.Utils.HashQuick(p_Name) :
        p_Member.GetCustomAttribute<NameHashAttribute>()?.Hash ?? Frostbite.Utils.HashQuick(p_Name);

    private EbxTypeLayout OfEnum(Type p_Enum)
    {
        var s_Layout = new EbxTypeLayout { Key = p_Enum.Name, Name = p_Enum.Name, NameHash = Hash(p_Enum, p_Enum.Name), Alignment = 4, Flags = m_EnumFlags, Size = 4 };

        var s_ValueFlags = p_Format == EbxFormat.Frostbite2018_2 ? (ushort)((int)FieldType.Int32 << 4) : (ushort)0;

        foreach (var s_Value in p_Enum.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var s_Number = unchecked((int)Convert.ToInt64(s_Value.GetRawConstantValue()));
            s_Layout.Fields.Add(new EbxFieldLayout { Name = s_Value.Name, NameHash = Hash(s_Value, s_Value.Name), Flags = s_ValueFlags, Offset = s_Number, SecondaryOffset = s_Number });
        }

        return s_Layout;
    }

    /// <summary>None for a class with something in it whose descriptor flags or layout aren't known.</summary>
    private EbxTypeLayout? OfClass(Type p_Class)
    {
        var s_Info = p_Class.GetCustomAttribute<ContainerTypeAttribute>(false)!;
        if (s_Info.Flags == 0)
            return null;

        // Vectors and the like are stored as they are in memory
        var s_AsInMemory = (FileFlags(s_Info.Flags) & c_VectorFlags) == c_VectorFlags;
        var s_IsContainer = typeof(DataContainerBase).IsAssignableFrom(p_Class);
        var s_Fields = new List<EbxFieldLayout>();
        var s_End = 0;
        var s_Alignment = s_IsContainer ? 4 : 1;

        if (p_Class.BaseType?.GetCustomAttribute<ContainerTypeAttribute>(false) != null)
        {
            if (!TryGet(p_Class.BaseType.Name, out var s_Base))
                return null;

            s_End = s_Base.Size;
            s_Alignment = System.Math.Max(s_Alignment, s_Base.Alignment);
            s_Fields.Add(new EbxFieldLayout { Name = "$", NameHash = Frostbite.Utils.HashQuick("$"), Offset = p_Format == EbxFormat.Frostbite2_0 ? 0 : 8, TypeKey = s_Base.Key });
        }
        else if (s_IsContainer)
            s_End = 8;

        foreach (var s_Property in p_Class.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (s_Property.GetCustomAttribute<ContainerFieldAttribute>() is not { } s_Field)
                continue;

            var s_Code = (FieldType)((s_Field.Flags >> 4) & 0x1F);
            var s_TypeKey = s_Code switch
            {
                FieldType.ValueType or FieldType.Enum => s_Property.PropertyType.Name,
                FieldType.Array => ArrayKey(p_Class, s_Field.Name, s_Property.PropertyType),
                _ => null,
            };

            if (s_Field.Flags == 0 || SizeOf(s_Code, s_TypeKey) is not { } s_Size)
                return null;

            var s_Offset = s_AsInMemory ? (int)s_Field.Offset : Align(s_End, s_Size.Alignment);
            s_End = s_Offset + s_Size.Size;
            s_Alignment = System.Math.Max(s_Alignment, s_Size.Alignment);
            s_Fields.Add(new EbxFieldLayout { Name = s_Field.Name, NameHash = Hash(s_Property, s_Field.Name), Flags = FileFlags(s_Field.Flags), Offset = s_Offset, TypeKey = s_TypeKey });
        }

        var s_Layout = new EbxTypeLayout
        {
            Key = p_Class.Name,
            Name = p_Class.Name,
            NameHash = Hash(p_Class, p_Class.Name),
            Alignment = s_AsInMemory ? s_Info.DataAlignment : (byte)s_Alignment,
            Flags = FileFlags(s_Info.Flags),
            Size = s_AsInMemory ? s_Info.Size : (ushort)Align(s_End, s_Alignment),
        };
        s_Layout.Fields.AddRange(s_Fields);
        return s_Layout;
    }

    private static int Align(int p_Offset, int p_Alignment) => (p_Offset + p_Alignment - 1) / p_Alignment * p_Alignment;

    /// <summary>The room a value takes in a file, where references, strings and arrays are 4 byte indices.</summary>
    private (int Size, int Alignment)? SizeOf(FieldType p_Code, string? p_TypeKey) => p_Code switch
    {
        FieldType.ValueType => TryGet(p_TypeKey!, out var s_Type) ? (s_Type.Size, s_Type.Alignment) : null,
        FieldType.Boolean or FieldType.Int8 or FieldType.UInt8 => (1, 1),
        FieldType.Int16 or FieldType.UInt16 => (2, 2),
        FieldType.Int64 or FieldType.UInt64 or FieldType.Float64 or FieldType.ResourceRef or FieldType.TypeRef => (8, 8),
        FieldType.BoxedValueRef => (16, 8),
        FieldType.Guid => (16, 4),
        FieldType.Sha1 => (20, 4),
        FieldType.Class or FieldType.Array or FieldType.String or FieldType.CString or FieldType.FileRef or FieldType.Enum or
            FieldType.Int32 or FieldType.UInt32 or FieldType.Float32 => (4, 4),
        _ => null,
    };

    /// <summary>The key of an array field's type, which is made here too since nothing else describes it.</summary>
    private string ArrayKey(Type p_Owner, string p_Field, Type p_List)
    {
        var s_Element = p_List.GetGenericArguments()[0];
        var (s_Flags, s_Type) = ElementFlags(s_Element);
        var s_IsNamed = p_Format >= EbxFormat.Frostbite2016_4;
        var s_Name = s_IsNamed ? ElementName(s_Element, s_Flags) + (p_Format == EbxFormat.Frostbite2016_4 ? "-Array" : "[]") : "array";
        var s_Key = s_IsNamed ? s_Name : $"array<{s_Flags:x4}:{(s_Element.IsEnum ? $"@{p_Owner.Name}.{p_Field}" : s_Type)}>";
        if (s_IsNamed && s_Element.IsEnum)
            s_Type = s_Element.Name;

        m_Layouts.GetOrAdd(s_Key, p_Key =>
        {
            var s_Layout = new EbxTypeLayout { Key = p_Key, Name = s_Name, NameHash = Frostbite.Utils.HashQuick(s_Name), Alignment = 4, Flags = c_ArrayFlags, Size = 4 };
            s_Layout.Fields.Add(new EbxFieldLayout { Name = "member", NameHash = Frostbite.Utils.HashQuick("member"), Flags = s_Flags, TypeKey = s_Type });
            return s_Layout;
        });

        return s_Key;
    }

    /// <summary>The name array types have for what they hold; references are all the same.</summary>
    private static string ElementName(Type p_Element, ushort p_Flags)
    {
        return (FieldType)((p_Flags >> 4) & 0x1F) switch
        {
            FieldType.Class => "DataContainer",
            FieldType.ValueType or FieldType.Enum => p_Element.Name,
            FieldType.UInt8 => "Uint8",
            FieldType.UInt16 => "Uint16",
            FieldType.UInt32 => "Uint32",
            FieldType.UInt64 => "Uint64",
            var s_Code => s_Code.ToString(),
        };
    }

    private static FieldType PrimitiveCode(Type p_Primitive)
    {
        var s_Info = new MemberInfoFlags();
        s_Info.SetIsPrimitive(false, p_Primitive);
        return s_Info.Type;
    }

    private (ushort Flags, string? TypeKey) ElementFlags(Type p_Element)
    {
        if (typeof(DataContainerBase).IsAssignableFrom(p_Element) || typeof(CtrRefBase).IsAssignableFrom(p_Element))
            return (c_ReferenceFlags, null);
        if (p_Element.IsEnum)
            return (m_EnumFlags, null);
        if (p_Element.GetCustomAttribute<ContainerTypeAttribute>(false) is { } s_Struct)
            return (FileFlags(s_Struct.Flags), p_Element.Name);

        var s_Code = p_Element == typeof(ResourceRef) ? FieldType.ResourceRef
            : p_Element == typeof(TypeRef) ? FieldType.TypeRef
            : p_Element == typeof(BoxedValueRef) ? FieldType.BoxedValueRef
            : PrimitiveCode(p_Element);

        return ((ushort)(1 | (int)TypeCategory.PrimitiveType << 2 | (int)s_Code << 4 | c_LayoutImmutable | (s_Code == FieldType.CString ? 0 : c_Blittable)), null);
    }
}
