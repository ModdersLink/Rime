using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Generation;
using FieldType = RimeLib.Serialization.Generation.FieldType;
using TypeCode = RimeLib.Frostbite.Core.FieldType;

namespace TypeGenerator;

/// <summary>
/// The flag bits EBX files up to Frostbite 2020 have in the descriptors of a class and its fields, from what a game's json
/// says about them.
/// </summary>
internal static class DescriptorFlags
{
    public static ushort Of(ClassType p_Class) => GameModel.IsValueType(p_Class)
        ? Pack(TypeCategory.ValueType, TypeCode.ValueType, p_Class.Flags)
        : Pack(TypeCategory.Class, TypeCode.Class, p_Class.Flags);

    public static ushort Of(GameModel p_Game, FieldType p_Field)
    {
        if (p_Field.Array)
            return Pack(TypeCategory.NotApplicable, TypeCode.Array, p_Field.Flags);

        if (p_Game.Classes.TryGetValue(p_Field.Type, out var s_Class))
        {
            return GameModel.IsValueType(s_Class)
                ? Pack(TypeCategory.ValueType, TypeCode.ValueType, p_Field.Flags)
                : Pack(TypeCategory.Class, TypeCode.Class, p_Field.Flags);
        }

        if (p_Game.Enums.ContainsKey(p_Field.Type))
            return Pack(TypeCategory.ValueType, TypeCode.Enum, p_Field.Flags);

        // Unknown types stay 0, which the writer refuses
        return Enum.TryParse<TypeCode>(p_Field.Type, true, out var s_Code) ? Pack(TypeCategory.PrimitiveType, s_Code, p_Field.Flags) : (ushort)0;
    }

    private static ushort Pack(TypeCategory p_Category, TypeCode p_Code, List<string> p_Flags)
    {
        var s_Bits = (int)MemberType.TypeInfo | (int)p_Category << 2 | (int)p_Code << 4;

        // AlwaysPersist and Exposed aren't in files
        foreach (var s_Flag in p_Flags)
        {
            s_Bits |= s_Flag switch
            {
                nameof(MemberInfoFlags.Metadata) => 0x800,
                nameof(MemberInfoFlags.Homogeneous) => 0x1000,
                nameof(MemberInfoFlags.LayoutImmutable) => 0x4000,
                nameof(MemberInfoFlags.Blittable) => 0x8000,
                _ => 0,
            };
        }

        return (ushort)s_Bits;
    }
}
