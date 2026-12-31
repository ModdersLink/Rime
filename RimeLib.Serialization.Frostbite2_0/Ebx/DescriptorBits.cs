using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// The flag bits of type and field descriptors in a file. In memory they always are those of Frostbite 2. From Frostbite 2016.4
/// on files have more bits for the category, which moves the kind up by one, and categories of their own for enums and arrays.
/// The category follows from the kind, so what is in front of the kind needn't be read.
/// </summary>
internal static class DescriptorBits
{
    private const int c_Options = 0xF800;
    private const int c_KindMask = 0x1F;

    /// <summary>What is in front of the kind in a file; bases and enum values have nothing there.</summary>
    private const int c_FrontMask = 0x1F;
    private const int c_MemberMask = 3;

    /// <summary>Which of the two later formats a file is of, by the flags it has for a class.</summary>
    public static EbxFormat FormatOf(ushort p_ClassBits) =>
        (p_ClassBits >> 1 & 1) == 0 ? EbxFormat.Frostbite2016_4 : EbxFormat.Frostbite2018_2;

    public static ushort FromFile(ushort p_Bits, EbxFormat p_Format)
    {
        if (p_Format < EbxFormat.Frostbite2016_4)
            return p_Bits;

        var s_Kind = (FieldType)(p_Bits >> 5 & c_KindMask);
        if ((p_Bits & c_FrontMask) == 0)
            return (ushort)(p_Bits & c_Options | (int)s_Kind << 4);

        var s_Category = CategoryOf(s_Kind) switch
        {
            TypeCategory.ArrayType => TypeCategory.NotApplicable,
            TypeCategory.EnumType => TypeCategory.ValueType,
            var s_Other => s_Other,
        };
        return (ushort)(p_Bits & c_Options | (int)s_Kind << 4 | (int)s_Category << 2 | (int)MemberType.TypeInfo);
    }

    public static ushort ToFile(ushort p_Bits, EbxFormat p_Format)
    {
        if (p_Format < EbxFormat.Frostbite2016_4)
            return p_Bits;

        var s_Kind = (FieldType)(p_Bits >> 4 & c_KindMask);
        if ((p_Bits & c_MemberMask) == 0)
            return (ushort)(p_Bits & c_Options | (int)s_Kind << 5);

        var s_CategoryStart = p_Format == EbxFormat.Frostbite2016_4 ? 2 : 1;
        return (ushort)(p_Bits & c_Options | (int)s_Kind << 5 | (int)CategoryOf(s_Kind) << s_CategoryStart | (int)MemberType.TypeInfo);
    }

    private static TypeCategory CategoryOf(FieldType p_Kind) => p_Kind switch
    {
        FieldType.Void => TypeCategory.NotApplicable,
        FieldType.Class => TypeCategory.Class,
        FieldType.ValueType => TypeCategory.ValueType,
        FieldType.Array => TypeCategory.ArrayType,
        FieldType.Enum => TypeCategory.EnumType,
        _ => TypeCategory.PrimitiveType,
    };
}
