using Newtonsoft.Json.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Modding;

public enum ChangeOperation
{
    /// <summary>A field (or list element) was replaced: <see cref="ChangeEntry.Old"/> → <see cref="ChangeEntry.New"/>.</summary>
    Set,

    /// <summary>An element was inserted into a list at <see cref="ChangeEntry.Index"/>.</summary>
    Insert,

    /// <summary>The element at <see cref="ChangeEntry.Index"/> was removed from a list.</summary>
    Remove,

    /// <summary>The element at <see cref="ChangeEntry.Index"/> was moved to <see cref="ChangeEntry.To"/>.</summary>
    Move,

    /// <summary>An instance was added to the partition.</summary>
    AddInstance,

    /// <summary>An instance was removed from the partition.</summary>
    RemoveInstance,
}

/// <summary>
/// One change to one partition. A partition's entries are applied in order to a fresh parse of the game's own
/// partition (<see cref="ChangeApplier"/>); each carries what it expects to find, and one that doesn't find it is a
/// conflict, not applied.
/// </summary>
/// <remarks>
/// <para><b>Instances (R3, settled 2026-12-14).</b> <see cref="Instance"/> is the instance's id. GUID ids are stable.
/// An <c>Index</c> id (a Frostbite 2013.2 instance that isn't exported) is only the instance's position when the file
/// was read, and the EBX writer reorders instances by type, so a rebuilt partition numbers them differently. Entries
/// always use the index from parsing the <b>unmodified game file</b>: they are only ever applied to a fresh parse of
/// that file, never to a rebuilt one, so the numbering is the same every time until the game itself is updated (the
/// project's game fingerprint catches that). Nothing renumbers instances in memory. Added instances always get a new
/// GUID, because an index one mod picks for its new instance could be picked by another mod too.</para>
/// <para><b>Lists (R4, settled 2026-12-14).</b> Every list change is an element operation (insert, remove, move, or a
/// set inside an element), never a whole-list replace, so two mods editing different elements of one list combine
/// instead of always conflicting. An index only means something in the list it was recorded against, so each
/// element operation records what it expects there: the element itself (<see cref="Value"/>, or <see cref="Element"/>
/// for a set inside one) and, for insert and remove, its neighbours (<see cref="Before"/>, <see cref="After"/>). If
/// another mod shifted the list first, the check fails and the entry is reported instead of editing the wrong element.</para>
/// </remarks>
public sealed class ChangeEntry
{
    public required ChangeOperation Operation { get; init; }

    /// <summary>The change group (named while editing) this entry belongs to.</summary>
    public string Group { get; set; } = "";

    /// <summary>The instance changed (added or removed for the instance operations).</summary>
    public required DataContainerId Instance { get; init; }

    /// <summary>The field path in the instance; for list operations, the path of the list. Empty for instance operations.</summary>
    public string Path { get; init; } = "";

    /// <summary>The list index (insert, remove, the source of a move).</summary>
    public int Index { get; init; }

    /// <summary>Where a move put the element.</summary>
    public int To { get; init; }

    /// <summary>Set: the value before.</summary>
    public JToken? Old { get; init; }

    /// <summary>Set: the value after.</summary>
    public JToken? New { get; set; }

    /// <summary>
    /// Set through a list element (<c>InstanceTransforms[3].trans.y</c>): the whole innermost element the path goes
    /// through, as it was before. The leaf's old value alone (often 0) could match by chance in a shifted list.
    /// Null when the path goes through no list element, or ends at one (then <see cref="Old"/> is that element).
    /// </summary>
    public JToken? Element { get; init; }

    /// <summary>The element inserted, removed or moved; for instance operations, the whole instance.</summary>
    public JToken? Value { get; init; }

    /// <summary>Insert and remove: the element before the place, or null at the start of the list.</summary>
    public JToken? Before { get; init; }

    /// <summary>Insert and remove: the element after the place, or null at the end of the list.</summary>
    public JToken? After { get; init; }

    public static ChangeEntry Set(DataContainerId p_Instance, string p_Path, JToken p_Old, JToken p_New, JToken? p_Element) =>
        new() { Operation = ChangeOperation.Set, Instance = p_Instance, Path = p_Path, Old = p_Old, New = p_New, Element = p_Element };

    public static ChangeEntry Insert(DataContainerId p_Instance, string p_Path, int p_Index, JToken p_Value, JToken? p_Before, JToken? p_After) =>
        new() { Operation = ChangeOperation.Insert, Instance = p_Instance, Path = p_Path, Index = p_Index, Value = p_Value, Before = p_Before, After = p_After };

    public static ChangeEntry Remove(DataContainerId p_Instance, string p_Path, int p_Index, JToken p_Value, JToken? p_Before, JToken? p_After) =>
        new() { Operation = ChangeOperation.Remove, Instance = p_Instance, Path = p_Path, Index = p_Index, Value = p_Value, Before = p_Before, After = p_After };

    public static ChangeEntry Move(DataContainerId p_Instance, string p_Path, int p_From, int p_To, JToken p_Value) =>
        new() { Operation = ChangeOperation.Move, Instance = p_Instance, Path = p_Path, Index = p_From, To = p_To, Value = p_Value };

    public static ChangeEntry AddInstance(DataContainerId p_Instance, JObject p_Value)
    {
        // R3: an added instance's id must not be an index (see the remarks on this class).
        if (p_Instance is not DataContainerId.Guid)
            throw new ArgumentException("Added instances need a GUID id, so two mods' additions can't collide (R3).", nameof(p_Instance));
        return new ChangeEntry { Operation = ChangeOperation.AddInstance, Instance = p_Instance, Value = p_Value };
    }

    public static ChangeEntry RemoveInstance(DataContainerId p_Instance, JObject p_Value) =>
        new() { Operation = ChangeOperation.RemoveInstance, Instance = p_Instance, Value = p_Value };

    public ChangeEntry WithGroup(string p_Group)
    {
        var s_Copy = (ChangeEntry)MemberwiseClone();
        s_Copy.Group = p_Group;
        return s_Copy;
    }

    /// <summary>
    /// A set made from other values: what the field (and, for a set inside a list element, the element) holds now.
    /// Used when a later patch overrides what an earlier one set, so the entry checks against what it replaces.
    /// </summary>
    public ChangeEntry Rebased(JToken? p_Old, JToken? p_Element)
    {
        if (Operation != ChangeOperation.Set)
            throw new InvalidOperationException("Only a set can be rebased.");
        return new ChangeEntry
        {
            Operation = ChangeOperation.Set, Group = Group, Instance = Instance, Path = Path, Old = p_Old, New = New,
            Element = Element is null ? null : p_Element,
        };
    }

    /// <summary>
    /// The entry as JSON, keys in a fixed order and only those its operation uses, so saving the same entries
    /// always writes the same text. A neighbour or element that doesn't exist is left out; one that is a null
    /// reference is written as <c>null</c>, so the two stay distinct.
    /// </summary>
    public JObject ToJson()
    {
        var s_Json = new JObject
        {
            ["op"] = OperationName(Operation),
            ["group"] = Group,
            ["instance"] = Instance switch
            {
                DataContainerId.Guid s_Guid => new JValue(s_Guid.Id.ToString()),
                DataContainerId.Index s_Index => new JValue(s_Index.Id),
                _ => throw new InvalidOperationException(),
            },
        };

        switch (Operation)
        {
            case ChangeOperation.Set:
                s_Json["path"] = Path;
                if (Element is not null)
                    s_Json["element"] = Element.DeepClone();
                s_Json["old"] = Old!.DeepClone();
                s_Json["new"] = New!.DeepClone();
                break;
            case ChangeOperation.Insert:
            case ChangeOperation.Remove:
                s_Json["path"] = Path;
                s_Json["index"] = Index;
                if (Before is not null)
                    s_Json["before"] = Before.DeepClone();
                if (After is not null)
                    s_Json["after"] = After.DeepClone();
                s_Json["value"] = Value!.DeepClone();
                break;
            case ChangeOperation.Move:
                s_Json["path"] = Path;
                s_Json["index"] = Index;
                s_Json["to"] = To;
                s_Json["value"] = Value!.DeepClone();
                break;
            case ChangeOperation.AddInstance:
            case ChangeOperation.RemoveInstance:
                s_Json["value"] = Value!.DeepClone();
                break;
        }

        return s_Json;
    }

    public static ChangeEntry FromJson(JObject p_Json)
    {
        var s_Operation = ParseOperation(p_Json.Value<string>("op") ?? throw new FormatException("An entry has no 'op'."));
        var s_InstanceToken = p_Json["instance"] ?? throw new FormatException("An entry has no 'instance'.");
        DataContainerId s_Instance = s_InstanceToken.Type == JTokenType.Integer
            ? new DataContainerId.Index(s_InstanceToken.Value<long>())
            : new DataContainerId.Guid(new GUID(s_InstanceToken.Value<string>()!));

        return new ChangeEntry
        {
            Operation = s_Operation,
            Group = p_Json.Value<string>("group") ?? "",
            Instance = s_Instance,
            Path = p_Json.Value<string>("path") ?? "",
            Index = p_Json.Value<int?>("index") ?? 0,
            To = p_Json.Value<int?>("to") ?? 0,
            Old = p_Json["old"],
            New = p_Json["new"],
            Element = p_Json["element"],
            Value = p_Json["value"],
            Before = p_Json["before"],
            After = p_Json["after"],
        };
    }

    private static string OperationName(ChangeOperation p_Operation) => p_Operation switch
    {
        ChangeOperation.Set => "set",
        ChangeOperation.Insert => "insert",
        ChangeOperation.Remove => "remove",
        ChangeOperation.Move => "move",
        ChangeOperation.AddInstance => "addInstance",
        ChangeOperation.RemoveInstance => "removeInstance",
        _ => throw new ArgumentOutOfRangeException(nameof(p_Operation)),
    };

    private static ChangeOperation ParseOperation(string p_Name) => p_Name switch
    {
        "set" => ChangeOperation.Set,
        "insert" => ChangeOperation.Insert,
        "remove" => ChangeOperation.Remove,
        "move" => ChangeOperation.Move,
        "addInstance" => ChangeOperation.AddInstance,
        "removeInstance" => ChangeOperation.RemoveInstance,
        _ => throw new FormatException($"Unknown entry operation '{p_Name}'."),
    };

    public override string ToString() => $"{OperationName(Operation)} {Instance} {Path}".TrimEnd();
}

/// <summary>One partition's entries, in the order they apply.</summary>
public sealed class PartitionChanges
{
    public required string Name { get; init; }

    public required GUID PartitionGuid { get; init; }

    /// <summary>
    /// The project removes this game partition (a <c>removeAsset</c>): it isn't built, whatever its entries say.
    /// Written only when true, so files of edited partitions don't carry it.
    /// </summary>
    public bool Removed { get; init; }

    /// <summary>
    /// The change group a removal (or, in an added-partition mark, an addition) belongs to; entries carry their own.
    /// Written only when set.
    /// </summary>
    public string? Group { get; init; }

    /// <summary>
    /// In an added-partition mark: the bundle of the level it goes into (phase 8); none for the level's main bundle.
    /// Written only when set.
    /// </summary>
    public string? Bundle { get; init; }

    public List<ChangeEntry> Entries { get; init; } = new();

    public JObject ToJson()
    {
        var s_Json = new JObject
        {
            ["partition"] = Name,
            ["partitionGuid"] = PartitionGuid.ToString(),
        };
        if (Removed)
            s_Json["removed"] = true;
        if (!string.IsNullOrEmpty(Group))
            s_Json["group"] = Group;
        if (!string.IsNullOrEmpty(Bundle))
            s_Json["bundle"] = Bundle;
        s_Json["entries"] = new JArray(Entries.Select(p_E => (object)p_E.ToJson()));
        return s_Json;
    }

    /// <summary>The changes as indented JSON text (the form change files use).</summary>
    public string ToText() => ToJson().ToString(Newtonsoft.Json.Formatting.Indented);

    /// <summary>
    /// Reads changes from JSON text. Always read entries through this (or <see cref="ChangeValues.Parse"/>):
    /// Newtonsoft's default parse turns strings that look like dates into dates, and the values would then no
    /// longer compare equal to the same values encoded from the game.
    /// </summary>
    public static PartitionChanges FromText(string p_Json) => FromJson((JObject)ChangeValues.Parse(p_Json));

    public static PartitionChanges FromJson(JObject p_Json) => new()
    {
        Name = p_Json.Value<string>("partition") ?? throw new FormatException("Changes have no 'partition'."),
        PartitionGuid = new GUID(p_Json.Value<string>("partitionGuid") ?? throw new FormatException("Changes have no 'partitionGuid'.")),
        Removed = p_Json.Value<bool?>("removed") ?? false,
        Group = p_Json.Value<string>("group"),
        Bundle = p_Json.Value<string>("bundle"),
        Entries = (p_Json["entries"] as JArray ?? new JArray()).Select(p_E => ChangeEntry.FromJson((JObject)p_E)).ToList(),
    };
}
