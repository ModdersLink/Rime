using Newtonsoft.Json.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Modding;

/// <summary>
/// One thing a patch can hold: an entry of a game partition (by its place in the partition's list), or a whole
/// partition added or removed.
/// </summary>
public sealed record ExportItem(string Partition, int Index, string Group, ExportItemKind Kind)
{
    public bool IsEntry => Kind == ExportItemKind.Entry;

    public override string ToString() => Kind switch
    {
        ExportItemKind.Entry => $"{Partition} #{Index} ({Group})",
        ExportItemKind.Added => $"{Partition}, added ({Group})",
        _ => $"{Partition}, removed ({Group})",
    };
}

public enum ExportItemKind
{
    Entry,
    Added,
    Removed,
}

/// <summary>Something the selected changes need that isn't selected: <see cref="Item"/> depends on <see cref="On"/>.</summary>
public sealed record ExportDependency(ExportItem Item, ExportItem On, string Why)
{
    public override string ToString() => $"{Item} needs {On}: {Why}";
}

/// <summary>What exporting found: the items selected, and what they need from outside the selection.</summary>
public sealed class ExportPlan
{
    public required IReadOnlyList<ExportItem> Selected { get; init; }

    /// <summary>What the selection needs and doesn't have (each needed item once, with the first reason found).</summary>
    public required IReadOnlyList<ExportDependency> Missing { get; init; }

    /// <summary>The selection plus everything it needs, directly or not: what "pull it in" exports.</summary>
    public required IReadOnlyList<ExportItem> Closure { get; init; }

    public bool IsComplete => Missing.Count == 0;

    /// <summary>The groups the missing items are in.</summary>
    public IReadOnlyList<string> MissingGroups => Missing.Select(p_M => p_M.On.Group).Distinct().Order(StringComparer.OrdinalIgnoreCase).ToList();
}

/// <summary>
/// A game's saved changes as an export reads them: every changed partition's entries (all groups), the partitions
/// added and removed, each with its group. <see cref="ChangeStore"/> gives one (<see cref="FromStore"/>).
/// </summary>
public sealed class ExportSource
{
    public Dictionary<string, PartitionChanges> Changes { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Added partitions: their JSON, GUID, group and the bundle they go into (none: the level's main bundle).</summary>
    public Dictionary<string, (string Json, GUID PartitionGuid, string Group, string? Bundle)> Added { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Removed game partitions: their GUID and group.</summary>
    public Dictionary<string, (GUID PartitionGuid, string Group)> Removed { get; } = new(StringComparer.OrdinalIgnoreCase);

    public static ExportSource FromStore(ChangeStore p_Store)
    {
        var s_Source = new ExportSource();
        foreach (var s_Name in p_Store.ChangedPartitions)
            s_Source.Changes[s_Name] = p_Store.ReadChanges(s_Name)!;
        foreach (var s_Name in p_Store.AddedPartitions)
        {
            var s_Json = p_Store.ReadAddedPartition(s_Name)!;
            var s_Guid = p_Store.AddedGuid(s_Name) ?? GuidOf(s_Json);
            s_Source.Added[s_Name] = (s_Json, s_Guid, p_Store.AddedGroup(s_Name) ?? "", p_Store.AddedBundle(s_Name));
        }

        foreach (var s_Name in p_Store.RemovedPartitions)
        {
            var s_Mark = p_Store.ReadRemoved(s_Name)!;
            s_Source.Removed[s_Name] = (s_Mark.PartitionGuid, s_Mark.Group ?? "");
        }

        return s_Source;
    }

    /// <summary>Every group with something in it.</summary>
    public IReadOnlyList<string> Groups => Changes.Values.SelectMany(p_C => p_C.Entries.Select(p_E => p_E.Group))
        .Concat(Added.Values.Select(p_A => p_A.Group))
        .Concat(Removed.Values.Select(p_R => p_R.Group))
        .Distinct()
        .Order(StringComparer.OrdinalIgnoreCase)
        .ToList();

    private static GUID GuidOf(string p_Json) =>
        new(((JObject)ChangeValues.Parse(p_Json)).Value<string>("PartitionGuid") ?? throw new FormatException("An added partition has no PartitionGuid."));
}

/// <summary>
/// Makes a <c>.rimepatch</c> from chosen change groups (phase 6): finds what the chosen changes depend on in other
/// groups, and builds the patch from the selection or, to pull the rest in, from its closure.
/// </summary>
/// <remarks>
/// <para>An entry depends on an earlier entry of the same partition that touches the same instance where the paths
/// overlap (one is the other or inside it): a set after another set of that field (its old value is what the earlier
/// one set), anything inside a list after an insert, remove or move of that list (the indices moved), anything on an
/// instance after it was added. It also depends on whatever its values refer to that the project added: an added
/// instance (in any partition), or an added partition. An added partition depends on the added partitions and
/// instances its JSON refers to.</para>
/// <para>Exporting a selection that depends on something outside it would give a patch that doesn't apply on its
/// own, so the default is to refuse and report (<see cref="ExportPlan.Missing"/>); the closure is what "pull it in"
/// exports. Entries keep their order.</para>
/// </remarks>
public static class PatchExporter
{
    /// <summary>Finds the selection (the groups, narrowed to <paramref name="p_Assets"/> if given) and what it needs.</summary>
    public static ExportPlan Plan(ExportSource p_Source, IReadOnlySet<string> p_Groups, IReadOnlySet<string>? p_Assets = null)
    {
        var s_Graph = Graph(p_Source);
        var s_Selected = s_Graph.Items
            .Where(p_I => p_Groups.Contains(p_I.Group) && (p_Assets is null || p_Assets.Contains(p_I.Partition)))
            .ToList();
        var s_InSelection = s_Selected.ToHashSet();

        var s_Closure = new HashSet<ExportItem>(s_Selected);
        var s_Missing = new List<ExportDependency>();
        var s_Queue = new Queue<ExportItem>(s_Selected);
        while (s_Queue.TryDequeue(out var s_Item))
        {
            foreach (var (s_On, s_Why) in s_Graph.Needs.GetValueOrDefault(s_Item) ?? [])
            {
                if (!s_Closure.Add(s_On))
                    continue;
                s_Queue.Enqueue(s_On);
                if (!s_InSelection.Contains(s_On))
                    s_Missing.Add(new ExportDependency(s_Item, s_On, s_Why));
            }
        }

        return new ExportPlan
        {
            Selected = s_Selected,
            Missing = s_Missing,
            Closure = s_Graph.Items.Where(s_Closure.Contains).ToList(),
        };
    }

    /// <summary>A patch holding exactly <paramref name="p_Items"/> (entries in their order), with this manifest.</summary>
    public static RimePatch Build(ExportSource p_Source, IEnumerable<ExportItem> p_Items, RimePatchManifest p_Manifest)
    {
        var s_Patch = new RimePatch { Manifest = p_Manifest };
        foreach (var s_Partition in p_Items.GroupBy(p_I => p_I.Partition, StringComparer.OrdinalIgnoreCase))
        {
            var s_Name = s_Partition.Key;
            foreach (var s_Item in s_Partition.Where(p_I => !p_I.IsEntry))
            {
                if (s_Item.Kind == ExportItemKind.Added)
                {
                    s_Patch.Added[s_Name] = p_Source.Added[s_Name].Json;
                    if (p_Source.Added[s_Name].Bundle is { } s_Bundle)
                        s_Patch.AddedBundles[s_Name] = s_Bundle;
                }
                else
                    s_Patch.Removed[s_Name] = p_Source.Removed[s_Name].PartitionGuid;
            }

            var s_Indices = s_Partition.Where(p_I => p_I.IsEntry).Select(p_I => p_I.Index).Order().ToList();
            if (s_Indices.Count == 0)
                continue;
            var s_Changes = p_Source.Changes[s_Name];
            s_Patch.Changes[s_Name] = new PartitionChanges
            {
                Name = s_Changes.Name,
                PartitionGuid = s_Changes.PartitionGuid,
                Entries = s_Indices.Select(i => s_Changes.Entries[i]).ToList(),
            };
        }

        return s_Patch;
    }

    private sealed record DependencyGraph(List<ExportItem> Items, Dictionary<ExportItem, List<(ExportItem On, string Why)>> Needs);

    private static DependencyGraph Graph(ExportSource p_Source)
    {
        var s_Items = new List<ExportItem>();
        var s_Needs = new Dictionary<ExportItem, List<(ExportItem, string)>>();

        // What the project added, to find references to it: partitions by GUID, instances by partition GUID and id.
        var s_AddedPartitions = new Dictionary<GUID, ExportItem>();
        foreach (var (s_Name, s_Added) in p_Source.Added.OrderBy(p_A => p_A.Key, StringComparer.OrdinalIgnoreCase))
        {
            var s_Item = new ExportItem(s_Name, -1, s_Added.Group, ExportItemKind.Added);
            s_Items.Add(s_Item);
            s_AddedPartitions[s_Added.PartitionGuid] = s_Item;
        }

        foreach (var (s_Name, s_Removed) in p_Source.Removed.OrderBy(p_R => p_R.Key, StringComparer.OrdinalIgnoreCase))
            s_Items.Add(new ExportItem(s_Name, -1, s_Removed.Group, ExportItemKind.Removed));

        var s_AddedInstances = new Dictionary<(GUID, DataContainerId), ExportItem>();
        var s_Partitions = p_Source.Changes.OrderBy(p_C => p_C.Key, StringComparer.OrdinalIgnoreCase).ToList();
        foreach (var (s_Name, s_Changes) in s_Partitions)
        {
            for (var i = 0; i < s_Changes.Entries.Count; i++)
            {
                var s_Entry = s_Changes.Entries[i];
                var s_Item = new ExportItem(s_Name, i, s_Entry.Group, ExportItemKind.Entry);
                s_Items.Add(s_Item);
                if (s_Entry.Operation == ChangeOperation.AddInstance)
                    s_AddedInstances[(s_Changes.PartitionGuid, s_Entry.Instance)] = s_Item;
            }
        }

        void Need(ExportItem p_Item, ExportItem p_On, string p_Why)
        {
            if (p_Item == p_On)
                return;
            if (!s_Needs.TryGetValue(p_Item, out var s_List))
                s_Needs[p_Item] = s_List = new();
            if (!s_List.Any(p_N => p_N.Item1 == p_On))
                s_List.Add((p_On, p_Why));
        }

        void References(ExportItem p_Item, IEnumerable<JToken?> p_Values)
        {
            foreach (var (s_Partition, s_Instance) in p_Values.SelectMany(ReferencesIn))
            {
                if (s_Instance is not null && s_AddedInstances.TryGetValue((s_Partition, s_Instance), out var s_Instanced))
                    Need(p_Item, s_Instanced, $"refers to instance {s_Instance}, which it adds");
                if (s_AddedPartitions.TryGetValue(s_Partition, out var s_Added))
                    Need(p_Item, s_Added, $"refers to {s_Added.Partition}, which it adds");
            }
        }

        // Within a partition: an entry needs the earlier entries on the same instance whose paths overlap its own.
        foreach (var (s_Name, s_Changes) in s_Partitions)
        {
            var s_Entries = s_Changes.Entries;
            for (var i = 0; i < s_Entries.Count; i++)
            {
                var s_Entry = s_Entries[i];
                var s_Item = new ExportItem(s_Name, i, s_Entry.Group, ExportItemKind.Entry);
                for (var j = i - 1; j >= 0; j--)
                {
                    var s_Earlier = s_Entries[j];
                    if (s_Earlier.Instance.Equals(s_Entry.Instance) && Overlap(s_Earlier.Path, s_Entry.Path))
                        Need(s_Item, new ExportItem(s_Name, j, s_Earlier.Group, ExportItemKind.Entry), Why(s_Earlier));
                }

                References(s_Item, [s_Entry.Old, s_Entry.New, s_Entry.Value, s_Entry.Element, s_Entry.Before, s_Entry.After]);
            }
        }

        foreach (var s_Item in s_Items.Where(p_I => p_I.Kind == ExportItemKind.Added).ToList())
            References(s_Item, [ChangeValues.Parse(p_Source.Added[s_Item.Partition].Json)]);

        return new DependencyGraph(s_Items, s_Needs);
    }

    private static string Why(ChangeEntry p_Earlier) => p_Earlier.Operation switch
    {
        ChangeOperation.Set => $"changes {p_Earlier.Path} after it was set",
        ChangeOperation.AddInstance => $"changes instance {p_Earlier.Instance}, which it adds",
        ChangeOperation.Insert or ChangeOperation.Remove or ChangeOperation.Move => $"changes {p_Earlier.Path} after its elements moved",
        _ => $"changes instance {p_Earlier.Instance} after an earlier change to it",
    };

    /// <summary>Whether one field path is the other or inside it ("" is the whole instance).</summary>
    private static bool Overlap(string p_A, string p_B) => Within(p_A, p_B) || Within(p_B, p_A);

    private static bool Within(string p_Path, string p_Outer) =>
        p_Outer.Length == 0 || p_Path == p_Outer
                            || p_Path.StartsWith(p_Outer + ".", StringComparison.Ordinal)
                            || p_Path.StartsWith(p_Outer + "[", StringComparison.Ordinal);

    /// <summary>The references in a value: every object with a "PartitionGuid" (and an instance GUID or index, if any).</summary>
    private static IEnumerable<(GUID Partition, DataContainerId? Instance)> ReferencesIn(JToken? p_Value)
    {
        if (p_Value is null)
            yield break;
        var s_Objects = p_Value is JContainer s_Container ? s_Container.DescendantsAndSelf().OfType<JObject>() : [];
        foreach (var s_Object in s_Objects)
        {
            if (s_Object["PartitionGuid"] is not JValue { Type: JTokenType.String } s_Partition || !Guid.TryParse((string)s_Partition!, out _))
                continue;
            DataContainerId? s_Instance = s_Object["InstanceIndex"] is JValue { Type: JTokenType.Integer } s_Index
                ? new DataContainerId.Index((long)s_Index)
                : s_Object["InstanceGuid"] switch
                {
                    JValue { Type: JTokenType.Integer } s_Number => new DataContainerId.Index((long)s_Number),
                    JValue { Type: JTokenType.String } s_Text when Guid.TryParse((string)s_Text!, out _) => new DataContainerId.Guid(new GUID((string)s_Text!)),
                    _ => null,
                };
            yield return (new GUID((string)s_Partition!), s_Instance);
        }
    }
}
