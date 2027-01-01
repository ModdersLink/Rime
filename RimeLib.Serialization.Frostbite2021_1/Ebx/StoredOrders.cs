using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>
/// Classes files have with fields the game's type information lacks. The order of a class's fields depends on how many it has: they are
/// shuffled, the same way for every class with as many, then sorted by alignment and size. So with more fields in files, the others
/// are in another order there than in memory.
/// </summary>
internal static class StoredOrders
{
    /// <summary>Stands in for the fields without a name.</summary>
    private sealed class Unnamed
    {
        public string Text { get; set; } = "";
        public GUID Id { get; set; } = GUID.Empty;
        public uint Number { get; set; }
    }

    /// <param name="Type">The name of the class.</param>
    /// <param name="Memory">The fields in the order the game has them in memory, which tells the games apart.</param>
    /// <param name="File">The fields in the order files have them, those without a name as what they hold.</param>
    private sealed record Order(string Type, string Memory, string File);

    private static readonly Order[] s_Orders =
    [
        new("RimeElementBaseData",
            "Transform ColorValue Color TransformPivot HorizontalLayout VerticalLayout Padding HeightConstraint WidthConstraint Width InstanceNameHash Alpha BlendMode Height Visible FitWidthToContent FitHeightToContent",
            "Transform ColorValue Color TransformPivot <Text> VerticalLayout HorizontalLayout HeightConstraint Padding <Id> WidthConstraint InstanceNameHash Height BlendMode Alpha Width Visible FitHeightToContent FitWidthToContent"),
        new("RimeElementBaseData",
            "Transform ColorValue Color TransformPivot VerticalLayout HorizontalLayout Padding InstanceNameHash Width Alpha BlendMode Height FitWidthToContent FitHeightToContent Visible",
            "Transform ColorValue Color TransformPivot <Text> VerticalLayout HorizontalLayout Padding <Id> Height InstanceNameHash BlendMode Width Alpha FitWidthToContent Visible FitHeightToContent"),
        new("RimeElementBaseData",
            "Transform ColorValue Color TransformPivot VerticalLayout HorizontalLayout Padding InstanceNameHash Width Alpha BlendMode Height FitWidthToContent FitHeightToContent Visible",
            "Transform ColorValue Color TransformPivot <Text> VerticalLayout HorizontalLayout Padding Height InstanceNameHash Width Alpha BlendMode FitHeightToContent Visible FitWidthToContent"),
        new("RimeElementBaseData",
            "Transform ColorValue Color TransformPivot InstanceName VerticalLayout HorizontalLayout Padding Width InstanceNameHash Alpha BlendMode Height FitWidthToContent Visible FitHeightToContent",
            "Transform ColorValue Color TransformPivot <Text> InstanceName VerticalLayout HorizontalLayout Padding InstanceNameHash <Number> Height Width BlendMode Alpha FitHeightToContent Visible FitWidthToContent"),
        new("RimeLayerEntityData", "InclusionSettings Elements Visible", "InclusionSettings <Text> Elements <Id> Visible"),
        new("RimeLayerEntityData", "InclusionSettings Elements Visible", "InclusionSettings <Text> Elements Visible"),
        new("RimeLayerEntityData", "InclusionSettings Elements Visible", "InclusionSettings Elements <Text> Visible"),
    ];

    private static readonly ConcurrentDictionary<Type, TypeLayout[]> s_Layouts = new();

    /// <summary>Whether a field is one the game's type information lacks.</summary>
    public static bool IsUnnamed(FieldLayout p_Field) => p_Field.Property.DeclaringType == typeof(Unnamed);

    /// <summary>The layouts of a type and all it inherits, once for every order files can have the fields of one of them in.</summary>
    public static IEnumerable<TypeLayout[]> Of(Type p_Type)
    {
        var s_Result = TypeLayout.Of(p_Type);

        foreach (var (s_Index, s_Layout) in s_Result.Index())
        {
            foreach (var s_Stored in OfOne(s_Layout.Fields[0].Property.DeclaringType!, s_Layout))
                yield return [.. s_Result[..s_Index], s_Stored, .. s_Result[(s_Index + 1)..]];
        }
    }

    private static TypeLayout[] OfOne(Type p_Type, TypeLayout p_Layout) => s_Layouts.GetOrAdd(p_Type, p_Key =>
    {
        var s_Fields = p_Layout.Fields.ToDictionary(p_Field => p_Field.Property.Name);
        var s_Memory = string.Join(' ', p_Layout.Fields.Select(p_Field => p_Field.Property.Name));

        return s_Orders.Where(p_Order => p_Order.Type == p_Key.Name && p_Order.Memory == s_Memory).Select(p_Order =>
        {
            var s_Stored = TypeLayout.Pack(p_Order.File.Split(' ').Select(p_Name => p_Name[0] == '<'
                ? TypeLayout.FieldOf(typeof(Unnamed).GetProperty(p_Name[1..^1])!, 0)
                : s_Fields[p_Name]).ToArray(), p_Layout.Start);

            var s_End = s_Stored[^1].Offset + s_Stored[^1].Size;
            var s_Alignment = System.Math.Max((int)p_Key.GetCustomAttribute<ContainerTypeAttribute>(false)!.DataAlignment, 1);
            return new TypeLayout(p_Layout.Start, s_End, s_Stored, null) { Growth = ArrayLayout.AlignUp(s_End, s_Alignment) - ValueLayout.SizeOf(p_Key) };
        }).ToArray();
    });
}
