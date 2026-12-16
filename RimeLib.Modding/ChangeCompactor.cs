namespace RimeLib.Modding;

/// <summary>
/// Shortens a partition's entries without changing what they do: editing one field many times (typing, dragging
/// an object back and forth) is saved as one change from the first old value to the last new value.
/// </summary>
/// <remarks>
/// Only sets are merged, and only when nothing between the two could have changed what the later one saw or
/// what the earlier one's check means:
/// <list type="bullet">
/// <item>the same instance, the same path (as text, so <c>a[2]</c> and <c>a[2]</c> but not a shifted element), the same group;</item>
/// <item>no entry in between on the same instance whose path overlaps (a set of <c>a</c> between two sets of
/// <c>a.b</c>, or a list operation on a list the path goes through), and no instance operation on it.</item>
/// </list>
/// The merged entry keeps the first entry's place, old value and element check, and takes the last new value.
/// A set that ends where it started is dropped: it changes nothing. List and instance operations are kept as
/// recorded (an insert later removed stays two entries), as folding them would need to rewrite indices.
/// <para><b>Fixed entries</b> (those that conflicted when the project was opened, so they aren't in effect) are
/// kept exactly as they are: nothing merges into them, and on their instance they stop merging across them, so a
/// later edit can never take on a conflicting entry's old value.</para>
/// </remarks>
public static class ChangeCompactor
{
    public static List<ChangeEntry> Compact(IEnumerable<ChangeEntry> p_Entries, Func<ChangeEntry, bool>? p_IsFixed = null)
    {
        var s_IsFixed = p_IsFixed ?? (_ => false);
        var s_Out = new List<ChangeEntry>();
        foreach (var s_Entry in p_Entries)
        {
            if (s_Entry.Operation == ChangeOperation.Set && !s_IsFixed(s_Entry) && FindMergeTarget(s_Out, s_Entry, s_IsFixed) is { } s_Target)
            {
                var s_Merged = s_Out[s_Target].WithGroup(s_Out[s_Target].Group);
                s_Merged.New = s_Entry.New;
                s_Out[s_Target] = s_Merged;
                continue;
            }

            s_Out.Add(s_Entry);
        }

        s_Out.RemoveAll(p_E => p_E.Operation == ChangeOperation.Set && !s_IsFixed(p_E) && ChangeValues.Same(p_E.Old, p_E.New));
        return s_Out;
    }

    private static int? FindMergeTarget(List<ChangeEntry> p_Out, ChangeEntry p_Set, Func<ChangeEntry, bool> p_IsFixed)
    {
        for (var i = p_Out.Count - 1; i >= 0; i--)
        {
            var s_Earlier = p_Out[i];
            if (!Equals(s_Earlier.Instance, p_Set.Instance))
                continue;
            if (p_IsFixed(s_Earlier))
                return null;
            if (s_Earlier.Operation is ChangeOperation.AddInstance or ChangeOperation.RemoveInstance)
                return null;
            if (s_Earlier.Operation == ChangeOperation.Set && string.Equals(s_Earlier.Path, p_Set.Path, StringComparison.Ordinal))
                return s_Earlier.Group == p_Set.Group ? i : null;
            if (FieldPath.Overlaps(s_Earlier.Path, p_Set.Path))
                return null;
        }

        return null;
    }
}
