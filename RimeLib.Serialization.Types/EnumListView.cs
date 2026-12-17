using System.Collections;

namespace RimeLib.Serialization.Types;

/// <summary>
/// A game's enum array seen as the shared enum: reads and writes go to the game's list, each value mapped
/// by name. What an interface's enum array property returns.
/// </summary>
public sealed class EnumListView<TGame, TShared>(List<TGame> p_List, Func<TGame, TShared> p_ToShared, Func<TShared, TGame> p_FromShared)
    : IList<TShared>
    where TGame : struct, Enum
    where TShared : struct, Enum
{
    public TShared this[int p_Index]
    {
        get => p_ToShared(p_List[p_Index]);
        set => p_List[p_Index] = p_FromShared(value);
    }

    public int Count => p_List.Count;

    public bool IsReadOnly => false;

    public void Add(TShared p_Item) => p_List.Add(p_FromShared(p_Item));

    public void Clear() => p_List.Clear();

    public bool Contains(TShared p_Item) => IndexOf(p_Item) >= 0;

    public void CopyTo(TShared[] p_Array, int p_Index)
    {
        for (var i = 0; i < p_List.Count; ++i)
            p_Array[p_Index + i] = this[i];
    }

    public int IndexOf(TShared p_Item)
    {
        for (var i = 0; i < p_List.Count; ++i)
        {
            if (EqualityComparer<TShared>.Default.Equals(this[i], p_Item))
                return i;
        }

        return -1;
    }

    public void Insert(int p_Index, TShared p_Item) => p_List.Insert(p_Index, p_FromShared(p_Item));

    public bool Remove(TShared p_Item)
    {
        var s_Index = IndexOf(p_Item);
        if (s_Index < 0)
            return false;

        p_List.RemoveAt(s_Index);
        return true;
    }

    public void RemoveAt(int p_Index) => p_List.RemoveAt(p_Index);

    /// <summary>Replaces the game list's contents with <paramref name="p_Items"/>, mapped.</summary>
    public void ReplaceWith(IEnumerable<TShared> p_Items)
    {
        var s_Items = p_Items.Select(p_FromShared).ToList();
        p_List.Clear();
        p_List.AddRange(s_Items);
    }

    public IEnumerator<TShared> GetEnumerator() => p_List.Select(p_ToShared).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
