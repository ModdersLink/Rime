using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

internal enum ValueKind
{
    /// <summary>A type the dump couldn't name; its value is skipped.</summary>
    Unknown,
    Bool, Int8, UInt8, Int16, UInt16, Int32, UInt32, Int64, UInt64, Float32, Float64,
    Enum, Guid, Sha1, ResourceRef, String, TypeRef, BoxedValue, Reference, Struct,
}

/// <summary>Where arrays start: their count is right in front of them, but has the room of their alignment.</summary>
internal static class ArrayLayout
{
    private static readonly int[] s_Alignments = [4, 8, 16];

    public static int StartAfter(int p_End, int p_Alignment)
    {
        var s_Alignment = System.Math.Max(p_Alignment, sizeof(int));
        return AlignUp(p_End, s_Alignment) + s_Alignment;
    }

    public static bool CanFollow(int p_End, int p_Start) => s_Alignments.Any(p_Alignment => StartAfter(p_End, p_Alignment) == p_Start);

    public static int AlignUp(int p_Offset, int p_Alignment) => (p_Offset + p_Alignment - 1) / p_Alignment * p_Alignment;
}

/// <summary>What a field or an array's element holds, and the space it takes.</summary>
internal sealed record ValueLayout(ValueKind Kind, Type Type, int Size, int Alignment)
{
    private static readonly Dictionary<Type, (ValueKind Kind, int Size, int Alignment)> s_Basic = new()
    {
        [typeof(bool)] = (ValueKind.Bool, 1, 1), [typeof(sbyte)] = (ValueKind.Int8, 1, 1), [typeof(byte)] = (ValueKind.UInt8, 1, 1),
        [typeof(short)] = (ValueKind.Int16, 2, 2), [typeof(ushort)] = (ValueKind.UInt16, 2, 2), [typeof(int)] = (ValueKind.Int32, 4, 4),
        [typeof(uint)] = (ValueKind.UInt32, 4, 4), [typeof(long)] = (ValueKind.Int64, 8, 8), [typeof(ulong)] = (ValueKind.UInt64, 8, 8),
        [typeof(float)] = (ValueKind.Float32, 4, 4), [typeof(double)] = (ValueKind.Float64, 8, 8), [typeof(GUID)] = (ValueKind.Guid, 16, 4),
        [typeof(Sha1)] = (ValueKind.Sha1, 20, 4), [typeof(ResourceRef)] = (ValueKind.ResourceRef, 8, 8), [typeof(string)] = (ValueKind.String, 8, 8),
        [typeof(TypeRef)] = (ValueKind.TypeRef, 8, 8), [typeof(BoxedValueRef)] = (ValueKind.BoxedValue, 16, 8),
    };

    private static readonly ConcurrentDictionary<Type, ValueLayout> s_Layouts = new();

    /// <summary>The size of a class or struct in memory. Files can have more of a class, see <see cref="TypeLayout.SizeInFile"/>.</summary>
    public static int SizeOf(Type p_Type) => p_Type.GetCustomAttribute<ContainerTypeAttribute>(false)?.Size ?? 0;

    public static ValueLayout Of(Type p_Type) => s_Layouts.GetOrAdd(p_Type, p_Key =>
    {
        if (s_Basic.TryGetValue(p_Key, out var s_Value))
            return new ValueLayout(s_Value.Kind, p_Key, s_Value.Size, s_Value.Alignment);

        if (p_Key.IsEnum)
            return new ValueLayout(ValueKind.Enum, p_Key, 4, 4);

        if (typeof(CtrRefBase).IsAssignableFrom(p_Key))
            return new ValueLayout(ValueKind.Reference, p_Key, 8, 8);

        return p_Key.GetCustomAttribute<ContainerTypeAttribute>() is { } s_Type
            ? new ValueLayout(ValueKind.Struct, p_Key, s_Type.AlignedSize, System.Math.Max((int)s_Type.DataAlignment, 1))
            : new ValueLayout(ValueKind.Unknown, p_Key, 0, 1);
    });
}

/// <summary>A field of a container; <paramref name="Value"/> describes the elements when it's an array.</summary>
internal sealed record FieldLayout(PropertyInfo Property, int Offset, bool IsArray, ValueLayout Value)
{
    private const int c_ListSize = 8;

    public int Size => IsArray ? c_ListSize : Value.Size;
    public int Alignment => IsArray ? c_ListSize : Value.Alignment;

    /// <summary>Whether the field itself is a pointer in files.</summary>
    public bool IsPointer => IsArray || Value.Kind is ValueKind.String or ValueKind.Reference;
}

/// <summary>The fields a type itself adds to its base, also those another field of the same name hides.</summary>
/// <param name="Start">Where the base ends.</param>
/// <param name="Fields">The fields where the game has them in memory.</param>
/// <param name="Packed">
/// The fields one after the other, where that is something else: the game keeps values of its own between them, which some types
/// have room for in files and some don't.
/// </param>
internal sealed record TypeLayout(int Start, int End, FieldLayout[] Fields, FieldLayout[]? Packed)
{
    /// <summary>How much further back than in memory the types that inherit this one start.</summary>
    public int Growth { get; init; }

    /// <summary>Offset of a field the data has but the game doesn't keep in memory.</summary>
    private const uint c_NotInMemory = 0xFFFF;

    private static readonly ConcurrentDictionary<Type, TypeLayout[]> s_Layouts = new();
    private static readonly ConcurrentDictionary<Type, TypeLayout[]> s_InMemory = new();
    private static readonly ConcurrentDictionary<(Type Type, int Start, bool InMemory), int[]> s_Gaps = new();

    private static readonly ConcurrentDictionary<Type, TypeLayout?> s_NotInMemory = new();

    /// <summary>The layouts of a type and all it inherits as the game has them, without the fields it doesn't keep.</summary>
    public static TypeLayout[] InMemory(Type p_Type) => s_InMemory.GetOrAdd(p_Type, p_Key =>
    {
        var s_Result = new List<TypeLayout>();

        for (var s_Type = p_Key; s_Type != null; s_Type = s_Type.BaseType)
        {
            if (OfOne(s_Type) is { } s_Layout)
                s_Result.Add(s_Layout);
        }

        return s_Result.ToArray();
    });

    /// <summary>The layouts of a type and all it inherits.</summary>
    public static TypeLayout[] Of(Type p_Type) => s_Layouts.GetOrAdd(p_Type, p_Key =>
    {
        var s_Result = new List<TypeLayout>();

        for (var s_Type = p_Key; s_Type != null; s_Type = s_Type.BaseType)
        {
            // Where fields the game doesn't keep are is only known behind all others
            if ((OfOne(s_Type) ?? (s_Result.Count == 0 ? NotInMemory(s_Type) : null)) is { } s_Layout)
                s_Result.Add(s_Layout);
        }

        return s_Result.ToArray();
    });

    /// <summary>The size of a class in files, which also have the fields the game doesn't keep in memory.</summary>
    public static int SizeInFile(Type p_Type)
    {
        var s_Size = ValueLayout.SizeOf(p_Type);
        if (Of(p_Type) is not [var s_Last, ..] || s_Last.End <= s_Size)
            return s_Size;

        var s_Alignment = System.Math.Max((int)(p_Type.GetCustomAttribute<ContainerTypeAttribute>(false)?.DataAlignment ?? 0), 1);
        return ArrayLayout.AlignUp(s_Last.End, s_Alignment);
    }

    /// <summary>
    /// The fields of a class the game keeps none of in memory. Files have them behind the base as any others: those with the largest
    /// alignment first, and otherwise in the order of the type information.
    /// </summary>
    private static TypeLayout? NotInMemory(Type p_Type) => s_NotInMemory.GetOrAdd(p_Type, p_Key =>
    {
        if (!p_Key.IsSubclassOf(typeof(DataContainerBase)))
            return null;

        var s_Fields = p_Key.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(p_Property => p_Property.GetCustomAttribute<ContainerFieldAttribute>()?.Offset == c_NotInMemory)
            .OrderBy(p_Property => p_Property.MetadataToken)
            .Select(p_Property => FieldOf(p_Property, 0)).OrderByDescending(p_Field => p_Field.Alignment).ToArray();

        if (s_Fields.Length == 0 || s_Fields.Any(p_Field => p_Field is { IsArray: false, Value.Kind: ValueKind.Unknown }))
            return null;

        var s_Start = ValueLayout.SizeOf(p_Key.BaseType!);
        s_Fields = Pack(s_Fields, s_Start);
        return new TypeLayout(s_Start, s_Fields[^1].Offset + s_Fields[^1].Size, s_Fields, null);
    });

    /// <summary>The bytes of a class or struct that no field has, from an offset on.</summary>
    /// <param name="p_InMemory">Whether it is without the fields the game doesn't keep.</param>
    public static int[] GapsOf(Type p_Type, int p_Start, bool p_InMemory) => s_Gaps.GetOrAdd((p_Type, p_Start, p_InMemory), p_Key =>
    {
        var s_Fields = (p_Key.InMemory ? InMemory(p_Key.Type) : Of(p_Key.Type)).SelectMany(p_Layout => p_Layout.Fields).ToArray();
        var s_Size = p_Key.InMemory ? ValueLayout.SizeOf(p_Key.Type) : SizeInFile(p_Key.Type);
        return Enumerable.Range(p_Key.Start, System.Math.Max(s_Size - p_Key.Start, 0))
            .Where(p_Offset => !s_Fields.Any(p_Field => p_Field.Offset <= p_Offset && p_Offset < p_Field.Offset + p_Field.Size)).ToArray();
    });

    private static TypeLayout? OfOne(Type p_Type)
    {
        var s_Fields = p_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(p_Property => (Property: p_Property, p_Property.GetCustomAttribute<ContainerFieldAttribute>()?.Offset))
            .Where(p_Field => p_Field.Offset is not (null or c_NotInMemory))
            .Select(p_Field => FieldOf(p_Field.Property, (int)p_Field.Offset!))
            .OrderBy(p_Field => p_Field.Offset)
            .ToArray();

        if (s_Fields.Length == 0)
            return null;

        var s_Start = p_Type.BaseType?.GetCustomAttribute<ContainerTypeAttribute>(false)?.Size ?? 0;
        var s_Packed = Pack(s_Fields, s_Start);
        return new TypeLayout(s_Start, s_Fields.Max(p_Field => p_Field.Offset + p_Field.Size), s_Fields, s_Packed.SequenceEqual(s_Fields) ? null : s_Packed);
    }

    public static FieldLayout FieldOf(PropertyInfo p_Property, int p_Offset)
    {
        var s_List = p_Property.PropertyType;

        while (s_List != null && !(s_List.IsGenericType && s_List.GetGenericTypeDefinition() == typeof(List<>)))
            s_List = s_List.BaseType;

        return new FieldLayout(p_Property, p_Offset, s_List != null, ValueLayout.Of(s_List?.GetGenericArguments()[0] ?? p_Property.PropertyType));
    }

    public static FieldLayout[] Pack(FieldLayout[] p_Fields, int p_Start)
    {
        var s_Result = new FieldLayout[p_Fields.Length];

        for (var i = 0; i < p_Fields.Length; ++i)
        {
            var s_Alignment = p_Fields[i].Alignment;
            var s_Offset = (p_Start + s_Alignment - 1) / s_Alignment * s_Alignment;
            s_Result[i] = p_Fields[i] with { Offset = s_Offset };
            p_Start = s_Offset + p_Fields[i].Size;
        }

        return s_Result;
    }
}
