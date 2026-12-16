using System.Collections;
using System.Reflection;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Editor.Documents;

/// <summary>
/// An open partition: the parsed partition from its session (the cached original, not a copy), its
/// instances, and which instance is selected. Every view of the partition (the property grid, the
/// node graph) works on this one object, so selecting in one selects in the others. Edits go through
/// commands on the game's <see cref="UndoHistory"/>; the session keeps the partition pinned while it's open.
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

        Asset = AssetKey.Partition(p_Name);
        Instances = ReadInstances();
        m_SelectedInstance = p_Partition.PrimaryInstance;
        // Tests make documents without a session; there's no history to follow then.
        if (p_Session is not null)
            p_Session.History.ObjectChanged += OnObjectChanged;
    }

    // The primary instance first, then the rest in partition order.
    private List<DataContainerBase> ReadInstances()
    {
        var s_Instances = new List<DataContainerBase> { Partition.PrimaryInstance };
        s_Instances.AddRange(Partition.Instances.Where(p_I => !ReferenceEquals(p_I, Partition.PrimaryInstance)));

        m_ById.Clear();
        foreach (var s_Instance in s_Instances)
            m_ById.TryAdd(s_Instance.InstanceId, s_Instance);
        return s_Instances;
    }

    /// <summary>This partition as the history knows it.</summary>
    public AssetKey Asset { get; }

    public UndoHistory History => Session.History;

    /// <summary>Something in this partition was changed (by an edit, an undo or a redo). Raised on the UI thread.</summary>
    public event EventHandler<ObjectChange>? Changed;

    private void OnObjectChanged(object? p_Sender, ObjectChange p_Change)
    {
        if (!p_Change.Asset.Equals(Asset))
            return;

        m_Connections = null;
        if (p_Change.Kind is ObjectChangeKind.Instances or ObjectChangeKind.Reset)
        {
            Instances = ReadInstances();
            if (m_SelectedInstance is not null && !m_ById.ContainsKey(m_SelectedInstance.InstanceId))
                SelectedInstance = Partition.PrimaryInstance;
        }

        Changed?.Invoke(this, p_Change);
    }

    internal void Detach()
    {
        if (Session is not null)
            Session.History.ObjectChanged -= OnObjectChanged;
    }

    // ---- Edits (each one undo step on the game's history) ----

    /// <summary>Sets a field of an instance of this partition. Typing into one field merges when <paramref name="p_MergeKey"/> is given.</summary>
    public void SetValue(DataContainerBase p_Instance, string p_Path, object? p_Value, object? p_MergeKey = null)
    {
        var s_Command = new SetValueCommand(Asset, p_Instance, p_Path, p_Value) { MergeKey = p_MergeKey };
        if (!s_Command.IsNoOp)
            History.Execute(s_Command);
    }

    public void InsertElement(DataContainerBase p_Instance, string p_ListPath, int p_Index, object? p_Value) =>
        History.Execute(new ArrayInsertCommand(Asset, p_Instance, p_ListPath, p_Index, p_Value));

    public void RemoveElement(DataContainerBase p_Instance, string p_ListPath, int p_Index) =>
        History.Execute(new ArrayRemoveCommand(Asset, p_Instance, p_ListPath, p_Index));

    public void MoveElement(DataContainerBase p_Instance, string p_ListPath, int p_From, int p_To) =>
        History.Execute(new ArrayMoveCommand(Asset, p_Instance, p_ListPath, p_From, p_To));

    public void AddInstance(DataContainerBase p_Instance) => History.Execute(new AddInstanceCommand(Asset, Partition, p_Instance));

    public void RemoveInstance(DataContainerBase p_Instance) => History.Execute(new RemoveInstanceCommand(Asset, Partition, p_Instance));

    public GameSession Session { get; }

    public string Name { get; }

    public DatabasePartitionBase Partition { get; }

    public IReadOnlyList<DataContainerBase> Instances { get; private set; }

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
