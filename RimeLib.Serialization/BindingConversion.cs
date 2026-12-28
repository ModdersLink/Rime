using System;
using System.Collections;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

/// <summary>
/// Converts between the types of a game's generated bindings and those of the general interfaces they implement.
/// </summary>
public static class BindingConversion
{
    /// <summary>
    /// A reference to an instance. The instance must be of the game's own type and belong to a partition,
    /// since a reference is its partition's guid and its id in there.
    /// </summary>
    public static CtrRef<T> ToRef<T>(object? p_Instance) where T : DataContainerBase
    {
        if (p_Instance is null)
            return new CtrRef<T>();

        if (p_Instance is not T s_Instance)
            throw new InvalidCastException($"A reference to '{typeof(T)}' cannot hold a '{p_Instance.GetType()}'.");

        if (s_Instance.Partition is null)
            throw new InvalidOperationException($"Cannot reference a '{typeof(T)}' that is not in a partition.");

        return new CtrRef<T>(s_Instance.Partition.PartitionGuid, s_Instance.InstanceId);
    }

    public static RefArray<T> ToRefArray<T>(IEnumerable<object?> p_Instances) where T : DataContainerBase
    {
        var s_Array = new RefArray<T>();

        foreach (var s_Instance in p_Instances)
            s_Array.Add(ToRef<T>(s_Instance));

        return s_Array;
    }

    /// <summary>
    /// A value of the game's own type. Values are always present, even where another game has a reference that may be null.
    /// </summary>
    public static T ToValueType<T>(object? p_Value) where T : EbxSerializable => p_Value switch
    {
        T s_Value => s_Value,
        null => throw new ArgumentNullException(nameof(p_Value), $"A '{typeof(T)}' cannot be null."),
        _ => throw new InvalidCastException($"A '{typeof(T)}' cannot be set to a '{p_Value.GetType()}'."),
    };

    public static List<T> ToList<T>(IList<T> p_List) => p_List as List<T> ?? new List<T>(p_List);

    public static List<TTo> ToList<TFrom, TTo>(IList<TFrom> p_List, Func<TFrom, TTo> p_Convert)
    {
        var s_List = new List<TTo>(p_List.Count);

        foreach (var s_Item in p_List)
            s_List.Add(p_Convert(s_Item));

        return s_List;
    }

    public static Guid ToGuid(GUID p_Guid) => new(p_Guid.Id);

    /// <summary>
    /// The member of <typeparamref name="TTo"/> with the same name as a member of <typeparamref name="TFrom"/>.
    /// The enums give their members different values, so a value without a name has no counterpart.
    /// </summary>
    public static TTo ToEnum<TFrom, TTo>(TFrom p_Value) where TFrom : struct, Enum where TTo : struct, Enum
    {
        if (EnumMap<TFrom, TTo>.Values.TryGetValue(p_Value, out var s_Value))
            return s_Value;

        throw new InvalidCastException($"'{typeof(TFrom)}' value '{p_Value}' has no counterpart in '{typeof(TTo)}'.");
    }

    private static class EnumMap<TFrom, TTo> where TFrom : struct, Enum where TTo : struct, Enum
    {
        public static readonly Dictionary<TFrom, TTo> Values = Create();

        private static Dictionary<TFrom, TTo> Create()
        {
            var s_Values = new Dictionary<TFrom, TTo>();

            // Several names can share a value; the first one the other enum has is used
            foreach (var s_Name in Enum.GetNames<TFrom>())
            {
                if (Enum.TryParse<TTo>(s_Name, out var s_Value))
                    s_Values.TryAdd(Enum.Parse<TFrom>(s_Name), s_Value);
            }

            return s_Values;
        }
    }
}

/// <summary>
/// A live view of a list as a list of another type: changes to either are visible in both.
/// </summary>
public sealed class MappedList<TSource, TItem>(IList<TSource> p_Source, Func<TSource, TItem> p_ToItem, Func<TItem, TSource> p_ToSource) : IList<TItem>
{
    public int Count => p_Source.Count;

    public bool IsReadOnly => p_Source.IsReadOnly;

    public TItem this[int p_Index]
    {
        get => p_ToItem(p_Source[p_Index]);
        set => p_Source[p_Index] = p_ToSource(value);
    }

    public void Add(TItem p_Item) => p_Source.Add(p_ToSource(p_Item));

    public void Insert(int p_Index, TItem p_Item) => p_Source.Insert(p_Index, p_ToSource(p_Item));

    public void RemoveAt(int p_Index) => p_Source.RemoveAt(p_Index);

    public void Clear() => p_Source.Clear();

    public bool Contains(TItem p_Item) => IndexOf(p_Item) >= 0;

    public int IndexOf(TItem p_Item)
    {
        for (var i = 0; i < p_Source.Count; ++i)
        {
            if (EqualityComparer<TItem>.Default.Equals(p_ToItem(p_Source[i]), p_Item))
                return i;
        }

        return -1;
    }

    public bool Remove(TItem p_Item)
    {
        var s_Index = IndexOf(p_Item);

        if (s_Index < 0)
            return false;

        p_Source.RemoveAt(s_Index);
        return true;
    }

    public void CopyTo(TItem[] p_Array, int p_ArrayIndex)
    {
        foreach (var s_Item in this)
            p_Array[p_ArrayIndex++] = s_Item;
    }

    public IEnumerator<TItem> GetEnumerator()
    {
        foreach (var s_Item in p_Source)
            yield return p_ToItem(s_Item);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
