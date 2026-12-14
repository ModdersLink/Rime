using System.Collections;
using RimeLib.Serialization;

namespace RimeLib.Editor.Edits;

/// <summary>
/// Sets one field (or list element) of an instance. Keeps its own copies of the old and new values.
/// Edits with the same <see cref="MergeKey"/> on the same field merge into one step (typing, a slider drag).
/// </summary>
public sealed class SetValueCommand : IUndoableCommand
{
    private readonly FieldPath m_Path;
    private readonly object? m_Old;
    private object? m_New;

    public SetValueCommand(AssetKey p_Asset, DataContainerBase p_Instance, string p_Path, object? p_Value, string? p_Description = null)
    {
        m_Path = FieldPath.Parse(p_Path);
        Asset = p_Asset;
        Instance = p_Instance;
        var s_Slot = m_Path.Resolve(p_Instance);
        if (p_Value is not null && !s_Slot.Type.IsInstanceOfType(p_Value))
            throw new ArgumentException($"{p_Path} holds {s_Slot.Type.Name}, not {p_Value.GetType().Name}.", nameof(p_Value));
        if (p_Value is null && s_Slot.Type.IsValueType && Nullable.GetUnderlyingType(s_Slot.Type) is null)
            throw new ArgumentException($"{p_Path} can't be null.", nameof(p_Value));

        m_Old = ValueCloner.Clone(s_Slot.Get());
        m_New = ValueCloner.Clone(p_Value);
        Description = p_Description ?? $"Set {Leaf(p_Path)}";
        Changes = [new ObjectChange(p_Asset, p_Instance, p_Path)];
    }

    public AssetKey Asset { get; }

    public DataContainerBase Instance { get; }

    public string Path => m_Path.Text;

    public object? OldValue => ValueCloner.Clone(m_Old);

    public object? NewValue => ValueCloner.Clone(m_New);

    /// <summary>Set to merge consecutive edits of this field made by one gesture; null never merges.</summary>
    public object? MergeKey { get; init; }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    /// <summary>Whether doing it would change nothing.</summary>
    public bool IsNoOp => ValueCloner.ValueEquals(m_Old, m_New);

    public void Do() => m_Path.Set(Instance, ValueCloner.Clone(m_New));

    public void Undo() => m_Path.Set(Instance, ValueCloner.Clone(m_Old));

    public bool TryMerge(IUndoableCommand p_Next)
    {
        if (MergeKey is null || p_Next is not SetValueCommand s_Next || !Equals(MergeKey, s_Next.MergeKey)
            || !ReferenceEquals(Instance, s_Next.Instance) || !string.Equals(Path, s_Next.Path, StringComparison.Ordinal))
            return false;

        m_New = s_Next.m_New;
        return true;
    }

    private static string Leaf(string p_Path)
    {
        var s_Dot = p_Path.LastIndexOf('.');
        return s_Dot < 0 ? p_Path : p_Path[(s_Dot + 1)..];
    }
}

/// <summary>Base for list edits: the list at a path of an instance.</summary>
public abstract class ArrayCommand : IUndoableCommand
{
    private readonly FieldPath m_Path;

    protected ArrayCommand(AssetKey p_Asset, DataContainerBase p_Instance, string p_Path, string p_Description)
    {
        m_Path = FieldPath.Parse(p_Path);
        Asset = p_Asset;
        Instance = p_Instance;
        Description = p_Description;
        if (m_Path.Get(p_Instance) is not IList s_List)
            throw new InvalidOperationException($"{p_Path} isn't a list (or is null).");
        if (s_List.IsFixedSize)
            throw new InvalidOperationException($"{p_Path} is a fixed-size array.");
        ElementType = FieldSlot.ElementType(s_List.GetType());
        Changes = [new ObjectChange(p_Asset, p_Instance, p_Path, ObjectChangeKind.Array)];
    }

    public AssetKey Asset { get; }

    public DataContainerBase Instance { get; }

    public string Path => m_Path.Text;

    public Type ElementType { get; }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    protected IList List => (IList)m_Path.Get(Instance)!;

    public abstract void Do();

    public abstract void Undo();

    public bool TryMerge(IUndoableCommand p_Next) => false;

    /// <summary>A new element for a list: a default struct, an empty (null) reference, or the type's default.</summary>
    public static object? NewElement(Type p_Type)
    {
        if (p_Type == typeof(string))
            return "";
        if (p_Type.IsValueType || (!p_Type.IsAbstract && p_Type.GetConstructor(Type.EmptyTypes) is not null))
            return Activator.CreateInstance(p_Type);
        return null;
    }
}

/// <summary>Inserts an element into a list (<paramref name="p_Index"/> = count appends).</summary>
public sealed class ArrayInsertCommand : ArrayCommand
{
    private readonly int m_Index;
    private readonly object? m_Value;

    public ArrayInsertCommand(AssetKey p_Asset, DataContainerBase p_Instance, string p_Path, int p_Index, object? p_Value)
        : base(p_Asset, p_Instance, p_Path, $"Insert into {p_Path}")
    {
        var s_Count = List.Count;
        ArgumentOutOfRangeException.ThrowIfGreaterThan(p_Index, s_Count);
        ArgumentOutOfRangeException.ThrowIfNegative(p_Index);
        if (p_Value is not null && !ElementType.IsInstanceOfType(p_Value))
            throw new ArgumentException($"{p_Path} holds {ElementType.Name}, not {p_Value.GetType().Name}.", nameof(p_Value));
        m_Index = p_Index;
        m_Value = ValueCloner.Clone(p_Value);
    }

    public override void Do() => List.Insert(m_Index, ValueCloner.Clone(m_Value));

    public override void Undo() => List.RemoveAt(m_Index);
}

/// <summary>Removes an element from a list.</summary>
public sealed class ArrayRemoveCommand : ArrayCommand
{
    private readonly int m_Index;
    private readonly object? m_Removed;

    public ArrayRemoveCommand(AssetKey p_Asset, DataContainerBase p_Instance, string p_Path, int p_Index)
        : base(p_Asset, p_Instance, p_Path, $"Remove {p_Path}[{p_Index}]")
    {
        if (p_Index < 0 || p_Index >= List.Count)
            throw new ArgumentOutOfRangeException(nameof(p_Index));
        m_Index = p_Index;
        m_Removed = ValueCloner.Clone(List[p_Index]);
    }

    public override void Do() => List.RemoveAt(m_Index);

    public override void Undo() => List.Insert(m_Index, ValueCloner.Clone(m_Removed));
}

/// <summary>Moves an element within a list.</summary>
public sealed class ArrayMoveCommand : ArrayCommand
{
    private readonly int m_From;
    private readonly int m_To;

    public ArrayMoveCommand(AssetKey p_Asset, DataContainerBase p_Instance, string p_Path, int p_From, int p_To)
        : base(p_Asset, p_Instance, p_Path, $"Move {p_Path}[{p_From}]")
    {
        var s_Count = List.Count;
        if (p_From < 0 || p_From >= s_Count || p_To < 0 || p_To >= s_Count)
            throw new ArgumentOutOfRangeException(nameof(p_To));
        m_From = p_From;
        m_To = p_To;
    }

    public override void Do() => Move(m_From, m_To);

    public override void Undo() => Move(m_To, m_From);

    private void Move(int p_From, int p_To)
    {
        var s_List = List;
        var s_Item = s_List[p_From];
        s_List.RemoveAt(p_From);
        s_List.Insert(p_To, s_Item);
    }
}

/// <summary>Adds an instance to a partition (it must already have its id).</summary>
public sealed class AddInstanceCommand(AssetKey p_Asset, DatabasePartitionBase p_Partition, DataContainerBase p_Instance) : IUndoableCommand
{
    public string Description { get; } = $"Add {p_Instance.GetType().Name}";

    public IReadOnlyList<ObjectChange> Changes { get; } = [new ObjectChange(p_Asset, p_Instance, "", ObjectChangeKind.Instances)];

    public DataContainerBase Instance => p_Instance;

    public void Do()
    {
        if (!p_Partition.AddInstance(p_Instance))
            throw new InvalidOperationException($"{p_Partition.Name} already has an instance {p_Instance.InstanceId}.");
    }

    public void Undo() => p_Partition.RemoveInstance(p_Instance.InstanceId);

    public bool TryMerge(IUndoableCommand p_Next) => false;
}

/// <summary>Removes an instance from a partition. References to it are left as they are (they dangle).</summary>
public sealed class RemoveInstanceCommand : IUndoableCommand
{
    private readonly DatabasePartitionBase m_Partition;
    private readonly DataContainerBase m_Instance;

    public RemoveInstanceCommand(AssetKey p_Asset, DatabasePartitionBase p_Partition, DataContainerBase p_Instance)
    {
        if (ReferenceEquals(p_Partition.PrimaryInstance, p_Instance))
            throw new InvalidOperationException("The primary instance can't be removed.");
        m_Partition = p_Partition;
        m_Instance = p_Instance;
        Description = $"Remove {p_Instance.GetType().Name}";
        Changes = [new ObjectChange(p_Asset, p_Instance, "", ObjectChangeKind.Instances)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public void Do()
    {
        if (!m_Partition.RemoveInstance(m_Instance.InstanceId))
            throw new InvalidOperationException($"{m_Partition.Name} has no instance {m_Instance.InstanceId}.");
    }

    public void Undo() => m_Partition.AddInstance(m_Instance);

    public bool TryMerge(IUndoableCommand p_Next) => false;
}
