using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace RimeLib.Serialization.Conversion;

/// <summary>The references a partition's instances hold, in their fields, in structs and in lists.</summary>
public static class PartitionReferences
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> s_Properties = new();

    /// <summary>Every reference of the partition that is not null, each once.</summary>
    public static IEnumerable<CtrRefBase> Of(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.SelectMany(Fields).Where(p_R => !p_R.IsNull());

    private static IEnumerable<CtrRefBase> Fields(object p_Value) =>
        s_Properties.GetOrAdd(p_Value.GetType(), p_T => p_T.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p_P => p_P.CanRead && p_P.GetIndexParameters().Length == 0 && Holds(p_P.PropertyType)).ToArray())
            .SelectMany(p_P => In(p_P.GetValue(p_Value)));

    private static bool Holds(Type p_Type) => typeof(CtrRefBase).IsAssignableFrom(p_Type) || typeof(EbxSerializable).IsAssignableFrom(p_Type)
        || p_Type != typeof(string) && !p_Type.IsArray && typeof(IEnumerable).IsAssignableFrom(p_Type);

    // An instance is referenced, not held: a field that is one is another's, walked with its own partition.
    private static IEnumerable<CtrRefBase> In(object? p_Value) => p_Value switch
    {
        CtrRefBase s_Ref => [s_Ref],
        EbxSerializable s_Struct and not DataContainerBase => Fields(s_Struct),
        IEnumerable s_List and not string => s_List.Cast<object?>().SelectMany(In),
        _ => [],
    };
}
