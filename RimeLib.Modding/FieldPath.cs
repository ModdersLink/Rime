using System.Collections;
using System.Reflection;
using System.Text;

namespace RimeLib.Modding;

/// <summary>
/// A field path inside an instance, e.g. <c>Components[2].Transform.trans.y</c>: field names (as the
/// <c>fb.*</c> properties are named) and list indices. Resolves against the live objects by reflection.
/// </summary>
public sealed class FieldPath
{
    private readonly object[] m_Segments; // string (field) or int (index)

    private FieldPath(string p_Text, object[] p_Segments)
    {
        Text = p_Text;
        m_Segments = p_Segments;
    }

    public string Text { get; }

    public int Count => m_Segments.Length;

    public override string ToString() => Text;

    public static FieldPath Parse(string p_Path)
    {
        var s_Segments = new List<object>();
        var s_Name = new StringBuilder();
        for (var i = 0; i < p_Path.Length; i++)
        {
            var c = p_Path[i];
            switch (c)
            {
                case '.':
                    Flush();
                    break;
                case '[':
                {
                    Flush();
                    var s_End = p_Path.IndexOf(']', i);
                    if (s_End < 0 || !int.TryParse(p_Path.AsSpan(i + 1, s_End - i - 1), out var s_Index) || s_Index < 0)
                        throw new FormatException($"Bad index in field path '{p_Path}'.");
                    s_Segments.Add(s_Index);
                    i = s_End;
                    break;
                }
                default:
                    s_Name.Append(c);
                    break;
            }
        }

        Flush();
        if (s_Segments.Count == 0)
            throw new FormatException("A field path can't be empty.");
        return new FieldPath(p_Path, s_Segments.ToArray());

        void Flush()
        {
            if (s_Name.Length == 0)
                return;
            s_Segments.Add(s_Name.ToString());
            s_Name.Clear();
        }
    }

    /// <summary>"a.b[1]" + "c" → "a.b[1].c"; "a" + "[2]" → "a[2]".</summary>
    public static string Combine(string p_Path, string p_Child) =>
        p_Path.Length == 0 ? p_Child : p_Child.StartsWith('[') ? p_Path + p_Child : $"{p_Path}.{p_Child}";

    /// <summary>Whether one path is the other or lies inside it ("a.b" and "a.b.c" overlap; "a.b" and "a.c" don't).</summary>
    public static bool Overlaps(string p_A, string p_B)
    {
        var (s_Short, s_Long) = p_A.Length <= p_B.Length ? (p_A, p_B) : (p_B, p_A);
        return s_Long.StartsWith(s_Short, StringComparison.OrdinalIgnoreCase)
               && (s_Long.Length == s_Short.Length || s_Long[s_Short.Length] is '.' or '[');
    }

    /// <summary>
    /// The path of the innermost list element this path goes through: <c>a[3].b</c> → <c>a[3]</c>,
    /// <c>a[1].b[2].c</c> → <c>a[1].b[2]</c>. Null when it goes through none, or when the path ends at the element
    /// itself. Change entries record that element as a check (R4): see <c>ChangeEntry.Element</c>.
    /// </summary>
    public string? ElementPath()
    {
        var s_Last = Array.FindLastIndex(m_Segments, p_S => p_S is int);
        return s_Last < 0 || s_Last == m_Segments.Length - 1 ? null : Describe(s_Last);
    }

    /// <summary>The value at this path.</summary>
    public object? Get(object p_Root) => Resolve(p_Root).Get();

    /// <summary>Replaces the value at this path.</summary>
    public void Set(object p_Root, object? p_Value) => Resolve(p_Root).Set(p_Value);

    /// <summary>The place the last segment names: its owner and how to read and write it.</summary>
    public FieldSlot Resolve(object p_Root)
    {
        var s_Owner = p_Root;
        for (var i = 0; i < m_Segments.Length - 1; i++)
            s_Owner = Slot(s_Owner, m_Segments[i]).Get() ?? throw new InvalidOperationException($"'{Text}': {Describe(i)} is null.");
        return Slot(s_Owner, m_Segments[^1]);
    }

    private string Describe(int p_Last)
    {
        var s_Text = new StringBuilder();
        for (var i = 0; i <= p_Last; i++)
            s_Text.Append(m_Segments[i] is int s_Index ? $"[{s_Index}]" : (i == 0 ? "" : ".") + m_Segments[i]);
        return s_Text.ToString();
    }

    private static FieldSlot Slot(object p_Owner, object p_Segment)
    {
        if (p_Segment is int s_Index)
        {
            if (p_Owner is not IList s_List)
                throw new InvalidOperationException($"[{s_Index}] on a {p_Owner.GetType().Name}, which isn't a list.");
            if (s_Index >= s_List.Count)
                throw new ArgumentOutOfRangeException(nameof(p_Segment), $"[{s_Index}] is past the end of a list of {s_List.Count}.");
            return new FieldSlot(p_Owner, null, s_Index);
        }

        var s_Name = (string)p_Segment;
        var s_Type = p_Owner.GetType();
        var s_Property = s_Type.GetProperty(s_Name, BindingFlags.Public | BindingFlags.Instance)
                         ?? s_Type.GetProperty(s_Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                         ?? throw new MissingMemberException(s_Type.Name, s_Name);
        return new FieldSlot(p_Owner, s_Property, -1);
    }
}

/// <summary>A field of an object, or an element of a list.</summary>
public readonly record struct FieldSlot(object Owner, PropertyInfo? Property, int Index)
{
    public Type Type => Property?.PropertyType ?? ElementType(Owner.GetType());

    public object? Get() => Property is not null ? Property.GetValue(Owner) : ((IList)Owner)[Index];

    public void Set(object? p_Value)
    {
        if (Property is not null)
        {
            if (Property.SetMethod is null)
                throw new InvalidOperationException($"{Property.DeclaringType?.Name}.{Property.Name} can't be set.");
            Property.SetValue(Owner, p_Value);
        }
        else
        {
            ((IList)Owner)[Index] = p_Value;
        }
    }

    /// <summary>
    /// The element type of a list type, from the <c>IList&lt;T&gt;</c> it implements. Not the type's own generic
    /// argument: <c>RefArray&lt;T&gt;</c> is a list of <c>CtrRef&lt;T&gt;</c>, not of <c>T</c>.
    /// </summary>
    public static Type ElementType(Type p_ListType)
    {
        if (p_ListType.IsArray)
            return p_ListType.GetElementType()!;
        var s_List = p_ListType.IsGenericType && p_ListType.GetGenericTypeDefinition() == typeof(IList<>)
            ? p_ListType
            : p_ListType.GetInterfaces().FirstOrDefault(p_I => p_I.IsGenericType && p_I.GetGenericTypeDefinition() == typeof(IList<>));
        return s_List?.GetGenericArguments()[0] ?? typeof(object);
    }
}
