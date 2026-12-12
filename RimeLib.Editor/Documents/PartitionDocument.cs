using System.Collections;
using System.Reflection;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Editor.Documents;

/// <summary>
/// An open partition: the parsed partition from its session (the cached original, not a copy), its
/// instances, and which instance is selected. Every view of the partition (the property grid, the
/// node graph) works on this one object, so selecting in one selects in the others; edits will go
/// through commands on the same object (phase 3).
/// </summary>
public sealed class PartitionDocument
{
    private readonly Dictionary<DataContainerId, DataContainerBase> m_ById = new();
    private IReadOnlyList<Connection>? m_Connections;
    private DataContainerBase? m_SelectedInstance;

    internal PartitionDocument(GameSession p_Session, string p_Name, DatabasePartitionBase p_Partition)
    {
        Session = p_Session;
        Name = p_Name;
        Partition = p_Partition;

        // The primary instance first, then the rest in partition order.
        var s_Instances = new List<DataContainerBase> { p_Partition.PrimaryInstance };
        s_Instances.AddRange(p_Partition.Instances.Where(p_I => !ReferenceEquals(p_I, p_Partition.PrimaryInstance)));
        Instances = s_Instances;

        foreach (var s_Instance in s_Instances)
            m_ById.TryAdd(s_Instance.InstanceId, s_Instance);

        m_SelectedInstance = p_Partition.PrimaryInstance;
    }

    public GameSession Session { get; }

    public string Name { get; }

    public DatabasePartitionBase Partition { get; }

    public IReadOnlyList<DataContainerBase> Instances { get; }

    public DataContainerBase? SelectedInstance
    {
        get => m_SelectedInstance;
        set
        {
            if (ReferenceEquals(m_SelectedInstance, value))
                return;
            m_SelectedInstance = value;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>The selected instance changed. Raised on the thread that changed it (the UI thread).</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>A partition was asked to open (following a reference out of this one), with the instance to select.</summary>
    public event EventHandler<(string Partition, DataContainerId Instance)>? OpenRequested;

    public DataContainerBase? FindInstance(DataContainerId p_Id) => m_ById.GetValueOrDefault(p_Id);

    /// <summary>
    /// Where a reference points: null, an instance of this partition, or an instance of another
    /// partition of the same game (by name, when that partition is mounted).
    /// </summary>
    public ReferenceTarget Resolve(CtrRefBase p_Ref)
    {
        if (p_Ref.IsNull())
            return new ReferenceTarget(ReferenceTargetKind.Null, null, null, p_Ref.InstanceId);

        if (p_Ref.PartitionGuid == Partition.PartitionGuid)
            return new ReferenceTarget(ReferenceTargetKind.Internal, FindInstance(p_Ref.InstanceId), Name, p_Ref.InstanceId);

        return Session.Mounter.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out _)
            ? new ReferenceTarget(ReferenceTargetKind.External, null, s_Name, p_Ref.InstanceId)
            : new ReferenceTarget(ReferenceTargetKind.Unresolved, null, p_Ref.PartitionGuid.ToString(), p_Ref.InstanceId);
    }

    /// <summary>Follows a reference: selects an instance of this partition, or asks for the other partition to open.</summary>
    public void Follow(CtrRefBase p_Ref)
    {
        var s_Target = Resolve(p_Ref);
        switch (s_Target.Kind)
        {
            case ReferenceTargetKind.Internal when s_Target.Instance is not null:
                SelectedInstance = s_Target.Instance;
                break;
            case ReferenceTargetKind.External:
                OpenRequested?.Invoke(this, (s_Target.PartitionName!, s_Target.InstanceId));
                break;
        }
    }

    /// <summary>A reference as one line: "Type Name" for an instance here, "partition / id" for one elsewhere.</summary>
    public string Describe(CtrRefBase p_Ref)
    {
        var s_Target = Resolve(p_Ref);
        return s_Target.Kind switch
        {
            ReferenceTargetKind.Null => "null",
            ReferenceTargetKind.Internal when s_Target.Instance is not null => Describe(s_Target.Instance),
            ReferenceTargetKind.Internal => $"missing instance {s_Target.InstanceId}",
            ReferenceTargetKind.External => $"{s_Target.PartitionName} / {s_Target.InstanceId}",
            _ => $"unmounted partition {s_Target.PartitionName} / {s_Target.InstanceId}",
        };
    }

    /// <summary>An instance as one line: its type, and its name when it has one.</summary>
    public static string Describe(DataContainerBase p_Instance)
    {
        var s_Type = p_Instance.GetType().Name;
        var s_Name = NameOf(p_Instance);
        return string.IsNullOrEmpty(s_Name) ? $"{s_Type} {p_Instance.InstanceId}" : $"{s_Type} {s_Name}";
    }

    /// <summary>The instance's <c>Name</c> field (assets have one), if any.</summary>
    public static string? NameOf(DataContainerBase p_Instance) =>
        p_Instance.GetType().GetProperty("Name", BindingFlags.Public | BindingFlags.Instance)?.GetValue(p_Instance) as string;

    /// <summary>
    /// Every connection in the partition: elements of any list whose items have <c>Source</c> and
    /// <c>Target</c> references (event, property and link connections, and the like), found on first use.
    /// </summary>
    public IReadOnlyList<Connection> Connections => m_Connections ??= FindConnections();

    private List<Connection> FindConnections()
    {
        var s_Connections = new List<Connection>();
        foreach (var s_Instance in Instances)
        {
            foreach (var s_Node in PropertyNode.Of(s_Instance))
            {
                if (s_Node.Kind != PropertyNodeKind.Array || s_Node.Value is not IList { Count: > 0 } s_List)
                    continue;

                var s_ItemType = s_List[0]!.GetType();
                var s_Source = s_ItemType.GetProperty("Source");
                var s_Target = s_ItemType.GetProperty("Target");
                if (s_Source is null || s_Target is null || !typeof(CtrRefBase).IsAssignableFrom(s_Source.PropertyType) || !typeof(CtrRefBase).IsAssignableFrom(s_Target.PropertyType))
                    continue;

                var s_Kind = s_ItemType.Name.EndsWith("Connection", StringComparison.Ordinal) ? s_ItemType.Name[..^"Connection".Length] : s_ItemType.Name;
                for (var i = 0; i < s_List.Count; i++)
                {
                    if (s_List[i] is not { } s_Item)
                        continue;
                    s_Connections.Add(new Connection(s_Kind, s_Instance, $"{s_Node.Path}[{i}]", s_Item,
                        (CtrRefBase)s_Source.GetValue(s_Item)!, (CtrRefBase)s_Target.GetValue(s_Item)!, PortOf(s_Item, "Source"), PortOf(s_Item, "Target")));
                }
            }
        }

        return s_Connections;
    }

    /// <summary>
    /// A connection end's port as text: the event or field id (<c>SourceEvent.Id</c>,
    /// <c>SourceFieldId</c>). Ids are name hashes; turning them back into names needs a hash
    /// dictionary, which comes with the node graph editor.
    /// </summary>
    private static string? PortOf(object p_Connection, string p_End)
    {
        var s_Type = p_Connection.GetType();
        if (s_Type.GetProperty(p_End + "FieldId")?.GetValue(p_Connection) is int s_Field)
            return $"field 0x{s_Field:X8}";
        if (s_Type.GetProperty(p_End + "Event")?.GetValue(p_Connection) is { } s_Event && s_Event.GetType().GetProperty("Id")?.GetValue(s_Event) is int s_EventId)
            return $"event 0x{s_EventId:X8}";
        return null;
    }
}

public enum ReferenceTargetKind
{
    Null,
    Internal,
    External,

    /// <summary>A partition the game doesn't have mounted.</summary>
    Unresolved,
}

public sealed record ReferenceTarget(ReferenceTargetKind Kind, DataContainerBase? Instance, string? PartitionName, DataContainerId InstanceId);

/// <summary>A connection between two instances, as stored in <see cref="Owner"/> at <see cref="Path"/>.</summary>
public sealed record Connection(string Kind, DataContainerBase Owner, string Path, object Value, CtrRefBase Source, CtrRefBase Target, string? SourcePort, string? TargetPort);
