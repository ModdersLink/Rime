using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

/// <summary>
/// The order the fields of a class are in. They are shuffled, with the same random numbers for every class of a game, then sorted by
/// alignment and size. What comes out depends on how many fields there are. So where files have more of them than the game's type
/// information, the others are in another order there than in memory. Both are calculated from the order the fields are declared in.
/// </summary>
internal static class FieldOrder
{
    /// <summary>Stands in for the fields the game's type information lacks.</summary>
    private sealed class Unnamed
    {
        public string Text { get; set; } = "";
        public GUID Id { get; set; } = GUID.Empty;
        public uint Number { get; set; }
    }

    /// <summary>A class files have with fields the game's type information lacks.</summary>
    /// <param name="Type">The name of the class.</param>
    /// <param name="Fields">The type and name of every field any game has, in the order they are declared in. Those of <see cref="Unnamed"/> are in angle brackets.</param>
    /// <param name="Added">Those without a name that files can have. What has more is first, as less can also fit where there is more.</param>
    private sealed record Declaration(string Type, (string Type, string Name)[] Fields, string[][] Added);

    private static readonly Declaration s_Element = new("RimeElementBaseData",
    [
        ("String", "InstanceName"), ("Vec3", "Color"), ("LinearTransform", "Transform"), ("Single", "Alpha"), ("Boolean", "Visible"),
        ("RimeBlendMode", "BlendMode"), ("RimeAxisLayoutData", "HorizontalLayout"), ("RimeAxisLayoutData", "VerticalLayout"), ("Single", "Width"),
        ("Single", "Height"), ("Boolean", "FitWidthToContent"), ("Boolean", "FitHeightToContent"), ("UInt32", "<Number>"), ("RimeEdgeSizes", "Padding"),
        ("RimeAxisSizeConstraint", "WidthConstraint"), ("RimeAxisSizeConstraint", "HeightConstraint"), ("ColorListValue", "ColorValue"),
        ("Vec3", "TransformPivot"), ("String", "<Text>"), ("GUID", "<Id>"), ("UInt32", "InstanceNameHash"),
    ], [["<Text>", "<Id>"], ["<Text>", "<Number>"], ["<Text>"]]);

    private static readonly Declaration s_Layer = new("RimeLayerEntityData",
    [
        ("RimeLayerInclusionSettings", "InclusionSettings"), ("GameObjectData", "Elements"), ("Boolean", "Visible"), ("String", "<Text>"), ("GUID", "<Id>"),
    ], [["<Text>", "<Id>"], ["<Text>"]]);

    private static readonly Declaration s_Widget = new("RimeWidgetReferenceBaseData",
    [
        ("String", "InstanceName"), ("UInt32", "InstanceNameHash"), ("Vec3", "Color"), ("ColorListValue", "ColorValue"), ("Single", "Alpha"),
        ("Boolean", "Visible"), ("Boolean", "UseWidgetWidth"), ("Boolean", "UseWidgetHeight"), ("Boolean", "UseWidgetFitWidthToContent"),
        ("Boolean", "UseWidgetFitHeightToContent"), ("RimeFlowDirection", "FlowDirection"), ("RimeAxisLayoutData", "HorizontalLayout"),
        ("RimeAxisLayoutData", "VerticalLayout"), ("Single", "Width"), ("Single", "Height"), ("Boolean", "FitWidthToContent"),
        ("Boolean", "FitHeightToContent"), ("RimeEdgeSizes", "Padding"), ("RimeAxisSizeConstraint", "WidthConstraint"),
        ("RimeAxisSizeConstraint", "HeightConstraint"), ("RimeLayerInclusionSettings", "InclusionSettings"), ("Vec3", "TransformPivot"),
        ("String", "<Text>"), ("LinearTransform", "WidgetTransform"), ("GUID", "<Id>"), ("RimeWidgetCreationTime", "CreationTime"),
    ], [["<Text>", "<Id>"], ["<Text>"]]);

    private static readonly Declaration[] s_Declarations = [s_Element, s_Layer, s_Widget];

    /// <summary>What the random numbers of the games start from.</summary>
    private static readonly int[] s_Seeds = [128, 19303, 1298279704, 1855078413];

    private static readonly ConcurrentDictionary<Assembly, int?> s_SeedOfGame = new();
    private static readonly ConcurrentDictionary<Type, TypeLayout[]> s_Layouts = new();

    /// <summary>Whether a field is one the game's type information lacks.</summary>
    public static bool IsUnnamed(FieldLayout p_Field) => p_Field.Property.DeclaringType == typeof(Unnamed);

    /// <summary>The layouts of a type and all it inherits, once for every set of fields files can have in one of them that the game lacks.</summary>
    public static IEnumerable<TypeLayout[]> WithUnnamed(Type p_Type)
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
        if (Array.Find(s_Declarations, p_Declaration => p_Declaration.Type == p_Key.Name) is not { } s_Declaration
            || s_SeedOfGame.GetOrAdd(p_Key.Assembly, SeedOf) is not { } s_Seed
            || InDeclaration(s_Declaration, p_Layout.Fields, s_Seed) is not { } s_Known)
            return [];

        return s_Declaration.Added.Select(p_Added =>
        {
            var s_Fields = s_Declaration.Fields.Where(p_Field => s_Known.ContainsKey(p_Field.Name) || p_Added.Contains(p_Field.Name))
                .Select(p_Field => s_Known.GetValueOrDefault(p_Field.Name) ?? TypeLayout.FieldOf(typeof(Unnamed).GetProperty(p_Field.Name[1..^1])!, 0));
            var s_Stored = TypeLayout.Pack(Order(s_Fields, p_Field => p_Field, s_Seed), p_Layout.Start);

            var s_End = s_Stored[^1].Offset + s_Stored[^1].Size;
            var s_Alignment = System.Math.Max((int)p_Key.GetCustomAttribute<ContainerTypeAttribute>(false)!.DataAlignment, 1);
            return new TypeLayout(p_Layout.Start, s_End, s_Stored, null) { Growth = ArrayLayout.AlignUp(s_End, s_Alignment) - ValueLayout.SizeOf(p_Key) };
        }).ToArray();
    });

    /// <summary>The seed of the game an assembly has the types of, which is the one that gives the order its fields are in. Null if none does.</summary>
    private static int? SeedOf(Assembly p_Game)
    {
        if (Array.Find(p_Game.GetTypes(), p_Type => p_Type.Name == s_Element.Type) is not { } s_Type)
            return s_Seeds[0];

        return s_Seeds.Cast<int?>().FirstOrDefault(p_Seed => InDeclaration(s_Element, TypeLayout.Of(s_Type)[0].Fields, p_Seed!.Value) != null);
    }

    /// <summary>
    /// The fields of a class by their names in the declaration. Some games call a few of them something else, those are told by where they
    /// come out. Null if a field comes out elsewhere than the game has it.
    /// </summary>
    private static Dictionary<string, FieldLayout>? InDeclaration(Declaration p_Declaration, FieldLayout[] p_Fields, int p_Seed)
    {
        var s_Names = p_Declaration.Fields.Select(p_Field => p_Field.Name).ToHashSet();
        var s_ByName = p_Fields.Where(p_Field => s_Names.Contains(p_Field.Property.Name)).ToDictionary(p_Field => p_Field.Property.Name);
        var s_Alike = new Dictionary<string, FieldLayout>(s_ByName);

        foreach (var s_Renamed in p_Fields.Where(p_Field => !s_ByName.ContainsKey(p_Field.Property.Name)).GroupBy(p_Field => p_Field.Value.Type.Name))
        {
            var s_Missing = p_Declaration.Fields.Where(p_Field => p_Field.Type == s_Renamed.Key && p_Field.Name[0] != '<' && !s_ByName.ContainsKey(p_Field.Name)).ToArray();
            if (s_Missing.Length != s_Renamed.Count())
                return null;

            foreach (var s_Field in s_Missing)
                s_Alike.Add(s_Field.Name, s_Renamed.First());
        }

        var s_Ordered = Order(p_Declaration.Fields.Select(p_Field => p_Field.Name).Where(s_Alike.ContainsKey), p_Name => s_Alike[p_Name], p_Seed);

        for (var i = 0; i < p_Fields.Length; ++i)
        {
            if (p_Fields[i].Value != s_Alike[s_Ordered[i]].Value || s_ByName.TryGetValue(s_Ordered[i], out var s_Field) && s_Field != p_Fields[i])
                return null;
        }

        return s_Ordered.Zip(p_Fields).ToDictionary(p_Pair => p_Pair.First, p_Pair => p_Pair.Second);
    }

    /// <summary>Puts fields from the order they are declared in into the one the game gives them.</summary>
    private static T[] Order<T>(IEnumerable<T> p_Declared, Func<T, FieldLayout> p_Layout, int p_Seed)
    {
        var s_Result = p_Declared.ToArray();
        var s_Random = new Random(p_Seed);

        for (var i = s_Result.Length - 1; i > 0; --i)
        {
            var s_Other = s_Random.Next(i + 1);
            (s_Result[i], s_Result[s_Other]) = (s_Result[s_Other], s_Result[i]);
        }

        return [.. s_Result.OrderByDescending(p_Field => p_Layout(p_Field).Alignment).ThenByDescending(p_Field => p_Layout(p_Field).Size)];
    }
}
