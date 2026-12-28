using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Serialization.Shared;

public static class SharedListExtensions
{
    public static void AddRange<T>(this IList<T> p_List, IEnumerable<T> p_Items)
    {
        foreach (var s_Item in p_Items)
            p_List.Add(s_Item);
    }

    /// <summary>The index of the first item the predicate matches, or -1.</summary>
    public static int FindIndex<T>(this IList<T> p_List, Predicate<T> p_Match)
    {
        for (var i = 0; i < p_List.Count; ++i)
        {
            if (p_Match(p_List[i]))
                return i;
        }

        return -1;
    }

    /// <summary>Removes the items the predicate matches and returns how many those were.</summary>
    public static int RemoveAll<T>(this IList<T> p_List, Predicate<T> p_Match)
    {
        var s_Removed = 0;

        for (var i = p_List.Count - 1; i >= 0; --i)
        {
            if (!p_Match(p_List[i]))
                continue;

            p_List.RemoveAt(i);
            ++s_Removed;
        }

        return s_Removed;
    }
}

/// <summary>
/// A game's list seen as a list of the shared type. Changes go through to the game's list.
/// </summary>
public class SharedList<TGame, TShared>(IList<TGame> p_List, Func<TGame, TShared> p_ToShared, Func<TShared, TGame> p_ToGame) : IList<TShared>
{
    public TShared this[int p_Index]
    {
        get => p_ToShared(p_List[p_Index]);
        set => p_List[p_Index] = p_ToGame(value);
    }

    public int Count => p_List.Count;

    public bool IsReadOnly => p_List.IsReadOnly;

    public void Add(TShared p_Item) => p_List.Add(p_ToGame(p_Item));

    public void Insert(int p_Index, TShared p_Item) => p_List.Insert(p_Index, p_ToGame(p_Item));

    public void RemoveAt(int p_Index) => p_List.RemoveAt(p_Index);

    public void Clear() => p_List.Clear();

    public int IndexOf(TShared p_Item)
    {
        for (var i = 0; i < p_List.Count; ++i)
        {
            if (EqualityComparer<TShared>.Default.Equals(p_ToShared(p_List[i]), p_Item))
                return i;
        }

        return -1;
    }

    public bool Contains(TShared p_Item) => IndexOf(p_Item) >= 0;

    public bool Remove(TShared p_Item)
    {
        var s_Index = IndexOf(p_Item);

        if (s_Index < 0)
            return false;

        p_List.RemoveAt(s_Index);
        return true;
    }

    public void CopyTo(TShared[] p_Array, int p_Index)
    {
        foreach (var s_Item in this)
            p_Array[p_Index++] = s_Item;
    }

    public IEnumerator<TShared> GetEnumerator() => p_List.Select(p_ToShared).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
