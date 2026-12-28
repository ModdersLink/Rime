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

/// <summary>What a field or an array's element holds, and the space it takes.</summary>
internal sealed record ValueLayout(ValueKind Kind, Type Type, int Size)
{
    private static readonly Dictionary<Type, (ValueKind Kind, int Size)> s_Basic = new()
    {
        [typeof(bool)] = (ValueKind.Bool, 1), [typeof(sbyte)] = (ValueKind.Int8, 1), [typeof(byte)] = (ValueKind.UInt8, 1),
        [typeof(short)] = (ValueKind.Int16, 2), [typeof(ushort)] = (ValueKind.UInt16, 2), [typeof(int)] = (ValueKind.Int32, 4),
        [typeof(uint)] = (ValueKind.UInt32, 4), [typeof(long)] = (ValueKind.Int64, 8), [typeof(ulong)] = (ValueKind.UInt64, 8),
        [typeof(float)] = (ValueKind.Float32, 4), [typeof(double)] = (ValueKind.Float64, 8), [typeof(GUID)] = (ValueKind.Guid, 16),
        [typeof(Sha1)] = (ValueKind.Sha1, 20), [typeof(ResourceRef)] = (ValueKind.ResourceRef, 8), [typeof(string)] = (ValueKind.String, 8),
        [typeof(TypeRef)] = (ValueKind.TypeRef, 8), [typeof(BoxedValueRef)] = (ValueKind.BoxedValue, 16),
    };

    private static readonly ConcurrentDictionary<Type, ValueLayout> s_Layouts = new();

    public static ValueLayout Of(Type p_Type) => s_Layouts.GetOrAdd(p_Type, p_Key =>
    {
        if (s_Basic.TryGetValue(p_Key, out var s_Value))
            return new ValueLayout(s_Value.Kind, p_Key, s_Value.Size);

        if (p_Key.IsEnum)
            return new ValueLayout(ValueKind.Enum, p_Key, 4);

        if (typeof(CtrRefBase).IsAssignableFrom(p_Key))
            return new ValueLayout(ValueKind.Reference, p_Key, 8);

        return p_Key.GetCustomAttribute<ContainerTypeAttribute>() is { } s_Type
            ? new ValueLayout(ValueKind.Struct, p_Key, s_Type.AlignedSize)
            : new ValueLayout(ValueKind.Unknown, p_Key, 0);
    });
}

/// <summary>A field of a container; <paramref name="Value"/> describes the elements when it's an array.</summary>
internal sealed record FieldLayout(PropertyInfo Property, int Offset, bool IsArray, ValueLayout Value)
{
    /// <summary>Offset of a field the data has but the game doesn't keep in memory. Where it lies in the data isn't known.</summary>
    private const uint c_NotInMemory = 0xFFFF;

    private static readonly ConcurrentDictionary<Type, FieldLayout[]> s_Fields = new();

    /// <summary>The fields of a type and all it inherits, also those another field of the same name hides.</summary>
    public static FieldLayout[] Of(Type p_Type) => s_Fields.GetOrAdd(p_Type, p_Key =>
    {
        var s_Result = new List<FieldLayout>();

        for (var s_Type = p_Key; s_Type != null; s_Type = s_Type.BaseType)
        {
            foreach (var s_Property in s_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (s_Property.GetCustomAttribute<ContainerFieldAttribute>() is not { Offset: not c_NotInMemory } s_Field)
                    continue;

                var s_List = s_Property.PropertyType;

                while (s_List != null && !(s_List.IsGenericType && s_List.GetGenericTypeDefinition() == typeof(List<>)))
                    s_List = s_List.BaseType;

                s_Result.Add(new FieldLayout(s_Property, (int)s_Field.Offset, s_List != null, ValueLayout.Of(s_List?.GetGenericArguments()[0] ?? s_Property.PropertyType)));
            }
        }

        return s_Result.ToArray();
    });
}
