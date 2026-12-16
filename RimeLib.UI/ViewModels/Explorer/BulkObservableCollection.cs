using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace RimeLib.UI.ViewModels.Explorer;

/// <summary>
/// An observable list that adds and removes runs of items with one change notification, so
/// expanding a node with thousands of children updates the list once rather than thousands of times.
/// </summary>
public sealed class BulkObservableCollection<T> : ObservableCollection<T>
{
    public void InsertRange(int p_Index, IReadOnlyList<T> p_Items)
    {
        if (p_Items.Count == 0)
            return;

        CheckReentrancy();
        for (var i = 0; i < p_Items.Count; i++)
            Items.Insert(p_Index + i, p_Items[i]);

        Changed(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, (System.Collections.IList)ToList(p_Items), p_Index));
    }

    public void RemoveRange(int p_Index, int p_Count)
    {
        if (p_Count == 0)
            return;

        CheckReentrancy();
        var s_Removed = new List<T>(p_Count);
        for (var i = 0; i < p_Count; i++)
        {
            s_Removed.Add(Items[p_Index]);
            Items.RemoveAt(p_Index);
        }

        Changed(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, s_Removed, p_Index));
    }

    /// <summary>Replaces everything with one reset notification.</summary>
    public void ReplaceAll(IEnumerable<T> p_Items)
    {
        CheckReentrancy();
        Items.Clear();
        foreach (var s_Item in p_Items)
            Items.Add(s_Item);

        Changed(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    private void Changed(NotifyCollectionChangedEventArgs p_Args)
    {
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(p_Args);
    }

    private static List<T> ToList(IReadOnlyList<T> p_Items) => p_Items as List<T> ?? new List<T>(p_Items);
}
