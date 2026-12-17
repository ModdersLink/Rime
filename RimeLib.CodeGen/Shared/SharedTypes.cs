using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Schema;

namespace RimeLib.CodeGen.Shared;

/// <summary>The C# of shared interface members, in the Types project (prefix "") or a game's (prefix "Types.").</summary>
public static class SharedTypes
{
    /// <summary>
    /// A member's type: primitives as themselves, references as <c>CtrRef</c>/<c>RefArray</c> of the class's
    /// interface, structs as their interface, enums as the shared enum (an array as an <c>IList</c> view).
    /// </summary>
    public static string MemberType(Shape p_Shape, string p_Prefix)
    {
        var s_Element = p_Shape.Kind switch
        {
            ShapeKind.Primitive => TypeEmitter.PrimitiveName(p_Shape.Type)!,
            ShapeKind.UnnamedEnum => "int",
            ShapeKind.Enum => p_Prefix + SharedModel.EnumName(p_Shape.Type),
            ShapeKind.Struct => p_Prefix + SharedModel.StructName(p_Shape.Type),
            _ => p_Prefix + SharedModel.InterfaceName(p_Shape.Type),
        };

        return (p_Shape.Kind, p_Shape.Array) switch
        {
            (ShapeKind.Reference, false) => $"CtrRef<{s_Element}>",
            (ShapeKind.Reference, true) => $"RefArray<{s_Element}>",
            (ShapeKind.Enum, true) => $"IList<{s_Element}>",
            (_, true) => $"List<{s_Element}>",
            _ => s_Element,
        };
    }

    /// <summary>What a member the game doesn't have reads as: its type's default (a struct: null).</summary>
    public static string MissingValue(Shape p_Shape, string p_Prefix) => (p_Shape.Kind, p_Shape.Array) switch
    {
        (ShapeKind.Enum, true) => $"new List<{p_Prefix}{SharedModel.EnumName(p_Shape.Type)}>()",
        (_, true) or (ShapeKind.Reference, false) => "new()",
        (ShapeKind.Struct, false) => "null!",
        (ShapeKind.Primitive, false) => p_Shape.Type switch
        {
            Primitives.CString => "string.Empty",
            Primitives.Guid => "GUID.Empty",
            Primitives.ResourceRef => "new()",
            _ => "default",
        },
        _ => "default",
    };
}
