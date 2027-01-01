using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>The flags arrays, boxed values and references to basic types say their type with.</summary>
internal static class TypeFlags
{
    private const int c_KindShift = 5;
    private const int c_ArrayFlag = 1 << 3;

    /// <summary>Set in the flags of games that say the category of a type, but not in those of arrays and their elements.</summary>
    public const int CategoryBits = 7;

    private const int c_ArrayCategory = 1;

    public static FieldType KindOf(ushort p_Flags) => (FieldType)((p_Flags >> c_KindShift) & 0x1F);

    public static bool IsArray(ushort p_Flags) => (p_Flags & (c_ArrayFlag | CategoryBits)) is c_ArrayFlag or (c_ArrayFlag | c_ArrayCategory);

    public static ushort OfArray(FieldType p_Element) => (ushort)((int)p_Element << c_KindShift | c_ArrayFlag);

    /// <summary>What a reference to an array of a basic type has.</summary>
    public static ushort OfArrayReference(FieldType p_Element, bool p_HasCategories) => (ushort)(OfArray(p_Element) | (p_HasCategories ? c_ArrayCategory : 0));

    public static ushort Of(FieldType p_Kind, bool p_HasCategories) => (ushort)((int)p_Kind << c_KindShift | (!p_HasCategories ? 0 : p_Kind switch
    {
        FieldType.Class => 3,
        FieldType.ValueType => 5,
        FieldType.Enum => 11,
        _ => 7,
    }));
}
