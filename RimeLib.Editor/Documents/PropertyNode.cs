using System.Collections;
using System.Globalization;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Editor.Documents;

public enum PropertyNodeKind
{
    /// <summary>A number, string, bool, GUID or enum.</summary>
    Value,

    /// <summary>A nested struct (an <see cref="EbxSerializable"/> held by value).</summary>
    Struct,

    /// <summary>A list.</summary>
    Array,

    /// <summary>A reference to an instance (<see cref="CtrRefBase"/>).</summary>
    Reference,
}

/// <summary>
/// One field of an instance (or an element of an array), read from the object itself by
/// reflection: nothing is copied, and <see cref="Value"/> is read when asked. Children are found on
/// first use, so a large array costs nothing until it's expanded.
/// </summary>
public sealed class PropertyNode
{
    private readonly object m_Owner;
    private readonly PropertyInfo? m_Property;
    private readonly int m_Index;
    private IReadOnlyList<PropertyNode>? m_Children;

    private PropertyNode(object p_Owner, PropertyInfo? p_Property, int p_Index, string p_Name, string p_Path, Type p_Type, string? p_Category)
    {
        m_Owner = p_Owner;
        m_Property = p_Property;
        m_Index = p_Index;
        Name = p_Name;
        Path = p_Path;
        Type = p_Type;
        Category = p_Category;
        Kind = KindOf(p_Type);
    }

    /// <summary>The field name, or "[i]" for an array element.</summary>
    public string Name { get; }

    /// <summary>The field path from the instance, e.g. <c>Components[2].Transform.trans</c>.</summary>
    public string Path { get; }

    /// <summary>The declared type.</summary>
    public Type Type { get; }

    public PropertyNodeKind Kind { get; }

    /// <summary>For a top-level field, the class that declares it (fields are grouped by it).</summary>
    public string? Category { get; }

    /// <summary>The current value, read from the object.</summary>
    public object? Value => m_Property is not null ? m_Property.GetValue(m_Owner) : ((IList)m_Owner)[m_Index];

    public bool HasChildren => Kind switch
    {
        PropertyNodeKind.Struct => Value is not null,
        PropertyNodeKind.Array => Value is IList { Count: > 0 },
        _ => false,
    };

    public IReadOnlyList<PropertyNode> Children => m_Children ??= BuildChildren();

    /// <summary>The type name as shown: <c>List&lt;Vec3&gt;</c> rather than <c>List`1</c>.</summary>
    public string TypeName => FriendlyName(Type);

    /// <summary>The value as one line of text (references are described by <see cref="PartitionDocument.Describe(CtrRefBase)"/>).</summary>
    public string DisplayValue => Format(Value, Kind);

    /// <summary>The fields of an instance or struct, base class fields first, in layout order.</summary>
    public static IReadOnlyList<PropertyNode> Of(object p_Object, string p_Path = "", bool p_WithCategories = true)
    {
        var s_Nodes = new List<PropertyNode>();
        foreach (var s_Property in Fields(p_Object.GetType()))
        {
            var s_Path = p_Path.Length == 0 ? s_Property.Name : $"{p_Path}.{s_Property.Name}";
            var s_Category = p_WithCategories ? FriendlyName(s_Property.DeclaringType!) : null;
            s_Nodes.Add(new PropertyNode(p_Object, s_Property, -1, s_Property.Name, s_Path, s_Property.PropertyType, s_Category));
        }

        return s_Nodes;
    }

    private IReadOnlyList<PropertyNode> BuildChildren()
    {
        switch (Kind)
        {
            case PropertyNodeKind.Struct when Value is { } s_Struct:
                return Of(s_Struct, Path, false);

            case PropertyNodeKind.Array when Value is IList s_List:
            {
                var s_ElementType = ElementType(Type);
                var s_Nodes = new PropertyNode[s_List.Count];
                for (var i = 0; i < s_List.Count; i++)
                    s_Nodes[i] = new PropertyNode(s_List, null, i, $"[{i}]", $"{Path}[{i}]", s_List[i]?.GetType() ?? s_ElementType, null);
                return s_Nodes;
            }

            default:
                return [];
        }
    }

    // Field order per type, computed once: base classes first, then layout offset.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, PropertyInfo[]> s_Fields = new();

    private static PropertyInfo[] Fields(Type p_Type) => s_Fields.GetOrAdd(p_Type, p_T =>
    {
        var s_Chain = new List<Type>();
        for (var s_Type = p_T; s_Type is not null && s_Type != typeof(object); s_Type = s_Type.BaseType)
            s_Chain.Insert(0, s_Type);

        var s_Fields = new List<PropertyInfo>();
        foreach (var s_Type in s_Chain)
        {
            s_Fields.AddRange(s_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(p_P => p_P.GetIndexParameters().Length == 0 && p_P.GetCustomAttribute<ContainerFieldAttribute>() is not null)
                .OrderBy(p_P => p_P.GetCustomAttribute<ContainerFieldAttribute>()!.Offset)
                .ThenBy(p_P => p_P.MetadataToken));
        }

        return s_Fields.ToArray();
    });

    private static PropertyNodeKind KindOf(Type p_Type)
    {
        if (typeof(CtrRefBase).IsAssignableFrom(p_Type))
            return PropertyNodeKind.Reference;
        if (p_Type != typeof(string) && typeof(IList).IsAssignableFrom(p_Type))
            return PropertyNodeKind.Array;
        if (typeof(EbxSerializable).IsAssignableFrom(p_Type) && !typeof(DataContainerBase).IsAssignableFrom(p_Type))
            return PropertyNodeKind.Struct;
        return PropertyNodeKind.Value;
    }

    private static Type ElementType(Type p_ListType) =>
        p_ListType.IsArray ? p_ListType.GetElementType()! : p_ListType.GetGenericArguments().FirstOrDefault() ?? typeof(object);

    private static string Format(object? p_Value, PropertyNodeKind p_Kind) => p_Value switch
    {
        null => "null",
        string s_String => $"\"{s_String}\"",
        float s_Float => s_Float.ToString("0.######", CultureInfo.InvariantCulture),
        double s_Double => s_Double.ToString("0.######", CultureInfo.InvariantCulture),
        bool s_Bool => s_Bool ? "true" : "false",
        IList s_List when p_Kind == PropertyNodeKind.Array => $"{s_List.Count} item{(s_List.Count == 1 ? "" : "s")}",
        _ when p_Kind == PropertyNodeKind.Struct => Compact(p_Value),
        _ => Convert.ToString(p_Value, CultureInfo.InvariantCulture) ?? "",
    };

    /// <summary>A small all-number struct as "x, y, z"; anything else as its type name.</summary>
    private static string Compact(object p_Struct)
    {
        var s_Fields = Fields(p_Struct.GetType());
        if (s_Fields.Length is > 0 and <= 4 && s_Fields.All(p_F => p_F.PropertyType == typeof(float) || p_F.PropertyType == typeof(int) || p_F.PropertyType == typeof(uint)))
            return string.Join(", ", s_Fields.Select(p_F => Format(p_F.GetValue(p_Struct), PropertyNodeKind.Value)));
        return FriendlyName(p_Struct.GetType());
    }

    public static string FriendlyName(Type p_Type)
    {
        if (!p_Type.IsGenericType)
            return p_Type.Name;
        var s_Name = p_Type.Name[..p_Type.Name.IndexOf('`')];
        return $"{s_Name}<{string.Join(", ", p_Type.GetGenericArguments().Select(FriendlyName))}>";
    }
}
