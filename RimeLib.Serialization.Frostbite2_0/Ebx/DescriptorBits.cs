using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// The flag bits of type and field descriptors in a file. In memory they always are those of Frostbite 2. From Frostbite 2016.4
/// on files have a third bit for the category, which moves the kind up by one, and categories of their own for enums and arrays.
/// </summary>
internal static class DescriptorBits
{
    private const int c_Unmoved = 0xF803;
    private const int c_KindMask = 0x1F;

    public static ushort FromFile(ushort p_Bits, EbxFormat p_Format)
    {
        if (p_Format != EbxFormat.Frostbite2016_4)
            return p_Bits;

        var s_Kind = (FieldType)(p_Bits >> 5 & c_KindMask);
        var s_Category = s_Kind switch
        {
            FieldType.Array => TypeCategory.NotApplicable,
            FieldType.Enum => TypeCategory.ValueType,
            _ => (TypeCategory)(p_Bits >> 2 & 3),
        };
        return (ushort)(p_Bits & c_Unmoved | (int)s_Category << 2 | (int)s_Kind << 4);
    }

    public static ushort ToFile(ushort p_Bits, EbxFormat p_Format)
    {
        if (p_Format != EbxFormat.Frostbite2016_4)
            return p_Bits;

        var s_Kind = (FieldType)(p_Bits >> 4 & c_KindMask);
        var s_Category = s_Kind switch
        {
            FieldType.Array => TypeCategory.ArrayType,
            FieldType.Enum => TypeCategory.EnumType,
            _ => (TypeCategory)(p_Bits >> 2 & 3),
        };
        return (ushort)(p_Bits & c_Unmoved | (int)s_Category << 2 | (int)s_Kind << 5);
    }
}
