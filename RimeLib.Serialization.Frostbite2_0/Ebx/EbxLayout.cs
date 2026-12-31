using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// A type's layout as a partition's descriptors give it: what the writer needs to write instances
/// of that type the way the game wrote them. Types refer to each other by key.
/// </summary>
public class EbxTypeLayout
{
    /// <summary>
    /// The type's name, or for an array type named only "array", as all are before Frostbite 2016.4,
    /// <c>array&lt;member flags:member type&gt;</c>.
    /// </summary>
    public string Key { get; init; } = "";
    public string Name { get; init; } = "";
    public uint NameHash { get; init; }
    public byte Alignment { get; init; }
    public ushort Flags { get; init; }
    public ushort Size { get; init; }
    public ushort SecondarySize { get; init; }
    public List<EbxFieldLayout> Fields { get; } = new();

    public bool SameAs(EbxTypeLayout p_Other) =>
        ReferenceEquals(this, p_Other) ||
        NameHash == p_Other.NameHash && Alignment == p_Other.Alignment && Flags == p_Other.Flags &&
        Size == p_Other.Size && SecondarySize == p_Other.SecondarySize && Fields.SequenceEqual(p_Other.Fields);

    public FieldType Code => (FieldType)((Flags >> 4) & 0x1F);
}

public record EbxFieldLayout
{
    public string Name { get; init; } = "";
    public uint NameHash { get; init; }
    public ushort Flags { get; init; }
    public int Offset { get; init; }
    public int SecondaryOffset { get; init; }

    /// <summary>The key of the type the descriptor points at, or null where it stores index 0 (primitives, references).</summary>
    public string? TypeKey { get; init; }

    public FieldType Code => (FieldType)((Flags >> 4) & 0x1F);
}

/// <summary>
/// The type layouts of one game: those its classes give, and for types whose class doesn't tell the first one seen in a
/// parsed partition. A parsed partition keeps the layouts of its file: only files tell the secondary offsets, and a game
/// can hold partitions built with older versions of a type.
/// </summary>
public sealed class EbxLayoutLibrary
{
    private static readonly ConcurrentDictionary<(Assembly, EbxFormat), EbxLayoutLibrary> s_Libraries = new();

    private readonly ConcurrentDictionary<string, EbxTypeLayout> m_Layouts = new();
    private readonly EbxClassLayouts m_Classes;

    private EbxLayoutLibrary(Assembly p_Game, EbxFormat p_Format)
    {
        m_Classes = new EbxClassLayouts(p_Game, p_Format);
    }

    /// <summary>The library of the game whose types the assembly has.</summary>
    public static EbxLayoutLibrary For(Assembly p_Game, EbxFormat p_Format) =>
        s_Libraries.GetOrAdd((p_Game, p_Format), p_Key => new EbxLayoutLibrary(p_Key.Item1, p_Key.Item2));

    /// <summary>The format a game's partitions have, by the ones read so far; none if there weren't any.</summary>
    public static EbxFormat? FormatOf(Assembly p_Game)
    {
        foreach (var ((s_Game, s_Format), s_Library) in s_Libraries)
        {
            if (s_Game == p_Game && !s_Library.m_Layouts.IsEmpty)
                return s_Format;
        }

        return null;
    }

    public bool TryGet(string p_Key, out EbxTypeLayout p_Layout) => m_Classes.TryGet(p_Key, out p_Layout) || m_Layouts.TryGetValue(p_Key, out p_Layout!);

    /// <summary>Every layout read or added so far.</summary>
    public ICollection<EbxTypeLayout> All => m_Layouts.Values;

    /// <summary>A layout made elsewhere; false if the key already has one.</summary>
    public bool Add(EbxTypeLayout p_Layout) => m_Layouts.TryAdd(p_Layout.Key, p_Layout);

    /// <summary>Records the layouts of a partition's descriptors; the first layout seen for a key stays.</summary>
    /// <returns>The partition's own layouts, by key</returns>
    internal IReadOnlyDictionary<string, EbxTypeLayout> Register(IReadOnlyList<TypeDescriptor> p_Types, IReadOnlyList<FieldDescriptor> p_Fields)
    {
        var s_Keys = new string?[p_Types.Count];

        // The field that uses each array type first, as "Owner.Field": enum arrays don't name their
        // enum (member type 0), and the game keeps one such array type per enum.
        var s_Users = new Dictionary<int, string>();
        foreach (var s_Owner in p_Types)
        {
            for (var f = s_Owner.LayoutDescriptor; f < s_Owner.LayoutDescriptor + s_Owner.FieldCount && f < p_Fields.Count; ++f)
            {
                var s_Field = p_Fields[(int)f];
                if ((FieldType)((s_Field.RawFlags >> 4) & 0x1F) == FieldType.Array)
                    s_Users.TryAdd(s_Field.FieldType, $"{s_Owner.Name}.{s_Field.Name}");
            }
        }

        string Key(int p_Index)
        {
            if (s_Keys[p_Index] is { } s_Known)
                return s_Known;

            var s_Type = p_Types[p_Index];
            if (s_Type.Name != "array")
                return s_Keys[p_Index] = s_Type.Name;

            // Guard against a self-referencing array while its member is resolved.
            s_Keys[p_Index] = "array<?>";
            var s_Member = p_Fields[(int)s_Type.LayoutDescriptor];
            var s_MemberKey = MemberKey(s_Member);
            if (s_MemberKey == null && (FieldType)((s_Member.RawFlags >> 4) & 0x1F) == FieldType.Enum && s_Users.TryGetValue(p_Index, out var s_User))
                s_MemberKey = "@" + s_User;
            return s_Keys[p_Index] = $"array<{s_Member.RawFlags:x4}:{s_MemberKey}>";
        }

        // The type a field's descriptor points at: always for bases, structs and arrays;
        // for others only when it isn't index 0 (references to a specific type).
        string? MemberKey(FieldDescriptor p_Field)
        {
            var s_Code = (FieldType)((p_Field.RawFlags >> 4) & 0x1F);
            if (p_Field.FieldType >= p_Types.Count)
                return null;
            return p_Field.Name == "$" || s_Code is FieldType.ValueType or FieldType.Array || p_Field.FieldType != 0
                ? Key(p_Field.FieldType)
                : null;
        }

        var s_Own = new Dictionary<string, EbxTypeLayout>(p_Types.Count);

        for (var i = 0; i < p_Types.Count; ++i)
        {
            var s_Key = Key(i);
            var s_Type = p_Types[i];
            var s_Layout = new EbxTypeLayout
            {
                Key = s_Key,
                Name = s_Type.Name,
                NameHash = s_Type.NameHash,
                Alignment = s_Type.Alignment,
                Flags = s_Type.RawFlags,
                Size = s_Type.Size,
                SecondarySize = s_Type.SecondarySize,
            };

            for (var f = s_Type.LayoutDescriptor; f < s_Type.LayoutDescriptor + s_Type.FieldCount && f < p_Fields.Count; ++f)
            {
                var s_Field = p_Fields[(int)f];
                s_Layout.Fields.Add(new EbxFieldLayout
                {
                    Name = s_Field.Name,
                    NameHash = s_Field.NameHash,
                    Flags = s_Field.RawFlags,
                    Offset = s_Field.Offset,
                    SecondaryOffset = s_Field.SecondaryOffset,
                    TypeKey = MemberKey(s_Field),
                });
            }

            // Partitions with the same layout share one object.
            var s_Known = m_Layouts.GetOrAdd(s_Key, s_Layout);
            s_Own.TryAdd(s_Key, s_Known.SameAs(s_Layout) ? s_Known : s_Layout);
        }

        return s_Own;
    }
}
