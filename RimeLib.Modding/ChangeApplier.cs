using System.Collections;
using Newtonsoft.Json.Linq;
using RimeLib.Serialization;

namespace RimeLib.Modding;

/// <summary>An entry that wasn't applied, and why.</summary>
public sealed record ChangeConflict(ChangeEntry Entry, string Reason)
{
    public override string ToString() => $"{Entry}: {Reason}";
}

/// <summary>What applying entries did.</summary>
public sealed class ApplyResult
{
    public List<ChangeEntry> Applied { get; } = new();

    public List<ChangeConflict> Conflicts { get; } = new();

    public bool HasConflicts => Conflicts.Count > 0;
}

/// <summary>
/// Applies change entries to a partition. Used by the editor when it opens a project and by the mod manager,
/// so both give the same result.
/// </summary>
/// <remarks>
/// The partition must be a <b>fresh parse of the game's own file</b>, not a rebuilt one: entries name
/// Frostbite 2013.2 instances without a GUID by the index they had in the unmodified file (R3, see
/// <see cref="ChangeEntry"/>), and a rebuilt file numbers them differently.
/// <para>Entries apply in order. Each first checks what it expects to find (the old value, the element and its
/// neighbours, the instance); one whose check fails changes nothing and is returned as a conflict, and the rest
/// still apply, each with its own check. Nothing is applied by guessing: a shifted list is a conflict, not a search.</para>
/// </remarks>
public static class ChangeApplier
{
    public static ApplyResult Apply(DatabasePartitionBase p_Partition, IEnumerable<ChangeEntry> p_Entries, IContainerTypeResolver p_Types)
    {
        var s_Result = new ApplyResult();
        var s_Instances = p_Partition.Instances.ToDictionary(p_I => p_I.InstanceId);

        foreach (var s_Entry in p_Entries)
        {
            string? s_Conflict;
            try
            {
                s_Conflict = ApplyOne(p_Partition, s_Instances, s_Entry, p_Types);
            }
            catch (Exception s_Error) when (s_Error is InvalidOperationException or ArgumentException or MissingMemberException
                                                or FormatException or Newtonsoft.Json.JsonException)
            {
                // A path that no longer resolves, or a value this game's types can't hold: nothing was changed,
                // as every operation checks and decodes before it changes anything.
                s_Conflict = s_Error.Message;
            }

            if (s_Conflict is null)
                s_Result.Applied.Add(s_Entry);
            else
                s_Result.Conflicts.Add(new ChangeConflict(s_Entry, s_Conflict));
        }

        return s_Result;
    }

    /// <summary>Applies one entry; returns why it wasn't applied, or null.</summary>
    private static string? ApplyOne(DatabasePartitionBase p_Partition, Dictionary<DataContainerId, DataContainerBase> p_Instances,
        ChangeEntry p_Entry, IContainerTypeResolver p_Types)
    {
        switch (p_Entry.Operation)
        {
            case ChangeOperation.AddInstance:
            {
                if (p_Instances.ContainsKey(p_Entry.Instance))
                    return $"the partition already has an instance {p_Entry.Instance}";
                var s_Instance = ChangeValues.DecodeInstance((JObject)p_Entry.Value!, p_Entry.Instance, p_Types);
                s_Instance.Partition = p_Partition;
                if (!p_Partition.AddInstance(s_Instance))
                    return $"the partition refused instance {p_Entry.Instance}";
                p_Instances[p_Entry.Instance] = s_Instance;
                return null;
            }
            case ChangeOperation.RemoveInstance:
            {
                if (!p_Instances.TryGetValue(p_Entry.Instance, out var s_Instance))
                    return $"there is no instance {p_Entry.Instance}";
                if (!ChangeValues.Same(ChangeValues.EncodeInstance(s_Instance), p_Entry.Value))
                    return "the instance isn't the one that was removed (it was changed)";
                if (ReferenceEquals(s_Instance, p_Partition.PrimaryInstance))
                    return "the primary instance can't be removed";
                p_Partition.RemoveInstance(p_Entry.Instance);
                p_Instances.Remove(p_Entry.Instance);
                return null;
            }
        }

        if (!p_Instances.TryGetValue(p_Entry.Instance, out var s_Owner))
            return $"there is no instance {p_Entry.Instance}";
        var s_Path = FieldPath.Parse(p_Entry.Path);

        switch (p_Entry.Operation)
        {
            case ChangeOperation.Set:
            {
                if (p_Entry.Element is not null && s_Path.ElementPath() is { } s_ElementPath
                                                && !ChangeValues.Same(ChangeValues.Encode(FieldPath.Parse(s_ElementPath).Get(s_Owner)), p_Entry.Element))
                    return $"the element at {s_ElementPath} isn't the one that was edited (the list changed)";
                var s_Slot = s_Path.Resolve(s_Owner);
                if (!ChangeValues.Same(ChangeValues.Encode(s_Slot.Get()), p_Entry.Old))
                    return "the value isn't the old value the change was made from";
                var s_New = ChangeValues.Decode(p_Entry.New!, s_Slot.Type);
                s_Slot.Set(s_New);
                return null;
            }
            case ChangeOperation.Insert:
            {
                var s_List = EditableList(s_Path, s_Owner);
                if (p_Entry.Index > s_List.Count)
                    return $"index {p_Entry.Index} is past the end of a list of {s_List.Count}";
                if (Neighbours(s_List, p_Entry.Index - 1, p_Entry.Index, p_Entry) is { } s_Why)
                    return s_Why;
                s_List.Insert(p_Entry.Index, ChangeValues.Decode(p_Entry.Value!, FieldSlot.ElementType(s_List.GetType())));
                return null;
            }
            case ChangeOperation.Remove:
            {
                var s_List = EditableList(s_Path, s_Owner);
                if (p_Entry.Index >= s_List.Count)
                    return $"index {p_Entry.Index} is past the end of a list of {s_List.Count}";
                if (!ChangeValues.Same(ChangeValues.Encode(s_List[p_Entry.Index]), p_Entry.Value))
                    return $"the element at {p_Entry.Index} isn't the one that was removed";
                if (Neighbours(s_List, p_Entry.Index - 1, p_Entry.Index + 1, p_Entry) is { } s_Why)
                    return s_Why;
                s_List.RemoveAt(p_Entry.Index);
                return null;
            }
            case ChangeOperation.Move:
            {
                var s_List = EditableList(s_Path, s_Owner);
                if (p_Entry.Index >= s_List.Count || p_Entry.To >= s_List.Count)
                    return $"a move {p_Entry.Index} → {p_Entry.To} is past the end of a list of {s_List.Count}";
                var s_Item = s_List[p_Entry.Index];
                if (!ChangeValues.Same(ChangeValues.Encode(s_Item), p_Entry.Value))
                    return $"the element at {p_Entry.Index} isn't the one that was moved";
                s_List.RemoveAt(p_Entry.Index);
                s_List.Insert(p_Entry.To, s_Item);
                return null;
            }
            default:
                return $"unknown operation {p_Entry.Operation}";
        }
    }

    private static IList EditableList(FieldPath p_Path, DataContainerBase p_Owner)
    {
        if (p_Path.Get(p_Owner) is not IList s_List)
            throw new InvalidOperationException($"{p_Path} isn't a list (or is null).");
        if (s_List.IsFixedSize)
            throw new InvalidOperationException($"{p_Path} is a fixed-size array.");
        return s_List;
    }

    /// <summary>
    /// Checks the recorded neighbours: the element at <paramref name="p_Before"/> must be
    /// <see cref="ChangeEntry.Before"/> and the one at <paramref name="p_After"/> must be <see cref="ChangeEntry.After"/>.
    /// A neighbour recorded as absent (the start or end of the list) must still be absent.
    /// </summary>
    private static string? Neighbours(IList p_List, int p_Before, int p_After, ChangeEntry p_Entry)
    {
        var s_Before = p_Before >= 0 ? ChangeValues.Encode(p_List[p_Before]) : null;
        var s_After = p_After < p_List.Count ? ChangeValues.Encode(p_List[p_After]) : null;
        if (!ChangeValues.Same(s_Before, p_Entry.Before))
            return "the element before the place changed (the list changed)";
        if (!ChangeValues.Same(s_After, p_Entry.After))
            return "the element after the place changed (the list changed)";
        return null;
    }
}
