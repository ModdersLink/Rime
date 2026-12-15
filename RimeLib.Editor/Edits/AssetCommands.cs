using RimeLib.Editor.Sessions;
using RimeLib.Modding;
using RimeLib.Serialization;

namespace RimeLib.Editor.Edits;

/// <summary>A revert can't be made: later entries depend on what it would take away.</summary>
public sealed class RevertBlockedException(string p_Message, IReadOnlyList<ChangeConflict> p_Dependents) : InvalidOperationException(p_Message)
{
    /// <summary>The kept entries that would no longer apply; reverting them too makes the revert possible.</summary>
    public IReadOnlyList<ChangeConflict> Dependents { get; } = p_Dependents;
}

/// <summary>
/// Sets a game partition back to the game's own partition plus a chosen list of its entries: reverting entries,
/// an asset or a group. Undoing it brings back the entries and values it took away.
/// </summary>
/// <remarks>
/// <para><b>How:</b> the partition is parsed afresh from the game, the kept entries are applied to it (as when the
/// project is opened), and the live partition is made to match it <b>in place</b>: the instance objects every open
/// view, the level and older undo steps hold stay the same objects, with their fields copied from the rebuilt
/// ones. Undoing does the same with the entries the asset had before. So a revert is exact (no inverse operations
/// are worked out), and the rest of the undo history stays valid.</para>
/// <para><b>Refused</b> when a kept entry depends on a reverted one (an element set after an insert that is
/// reverted, for instance): it wouldn't apply any more. <see cref="RevertBlockedException.Dependents"/> lists them,
/// so they can be reverted too. Entries that conflicted on open (not in effect) are kept as they are and not applied.</para>
/// </remarks>
public sealed class ResetPartitionCommand : IUndoableCommand, IReplacesEntries
{
    private readonly DatabasePartitionBase m_Live;
    private readonly Func<DatabasePartitionBase> m_Fresh;
    private readonly IContainerTypeResolver m_Types;
    private readonly IReadOnlyList<ChangeEntry> m_Before;
    private readonly IReadOnlyList<ChangeEntry> m_After;
    private readonly Func<ChangeEntry, bool> m_IsFixed;
    // Every instance object the partition has had while this command ran, by id: resets reuse them.
    private readonly Dictionary<DataContainerId, DataContainerBase> m_Pool = new();

    public ResetPartitionCommand(string p_Description, AssetKey p_Asset, DatabasePartitionBase p_Live, Func<DatabasePartitionBase> p_Fresh,
        IContainerTypeResolver p_Types, IReadOnlyList<ChangeEntry> p_Before, IReadOnlyList<ChangeEntry> p_After, Func<ChangeEntry, bool> p_IsFixed)
    {
        Description = p_Description;
        m_Live = p_Live;
        m_Fresh = p_Fresh;
        m_Types = p_Types;
        m_Before = p_Before;
        m_After = p_After;
        m_IsFixed = p_IsFixed;

        // A dry run: the kept entries must all still apply.
        var s_Target = p_Fresh();
        var s_Result = ChangeApplier.Apply(s_Target, p_After.Where(p_E => !p_IsFixed(p_E)), p_Types);
        if (s_Result.HasConflicts)
            throw new RevertBlockedException(
                $"{s_Result.Conflicts.Count} other change{(s_Result.Conflicts.Count == 1 ? "" : "s")} to {p_Asset} depend on what this would revert.",
                s_Result.Conflicts);

        foreach (var s_Instance in p_Live.Instances)
            m_Pool[s_Instance.InstanceId] = s_Instance;
        foreach (var s_Instance in s_Target.Instances)
        {
            if (!m_Pool.ContainsKey(s_Instance.InstanceId))
            {
                s_Instance.Partition = p_Live;
                m_Pool[s_Instance.InstanceId] = s_Instance;
            }
        }

        Replacements = [new EntryReplacement(p_Asset, AssetChangeState.Game, p_After)];
        Changes = m_Pool.Values.Select(p_I => new ObjectChange(p_Asset, p_I, "", ObjectChangeKind.Reset)).ToList();
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public IReadOnlyList<EntryReplacement> Replacements { get; }

    public void Do() => ResetTo(m_After);

    public void Undo() => ResetTo(m_Before);

    public bool TryMerge(IUndoableCommand p_Next) => false;

    private void ResetTo(IReadOnlyList<ChangeEntry> p_Entries)
    {
        var s_Target = m_Fresh();
        var s_Result = ChangeApplier.Apply(s_Target, p_Entries.Where(p_E => !m_IsFixed(p_E)), m_Types);
        if (s_Result.HasConflicts)
            throw new InvalidOperationException($"The partition couldn't be rebuilt: {s_Result.Conflicts[0]}");
        PartitionReset.Match(m_Live, s_Target, m_Pool);
    }
}

/// <summary>Makes a live partition hold what another holds, keeping the live instance objects (see <see cref="ResetPartitionCommand"/>).</summary>
public static class PartitionReset
{
    /// <summary>
    /// After this, <paramref name="p_Live"/> has exactly <paramref name="p_Target"/>'s instances and values. An instance
    /// with the same id and type as one the live partition has (or had, in <paramref name="p_Pool"/>) keeps that object,
    /// its EBX fields copied from the target's; others are taken from the target.
    /// </summary>
    public static void Match(DatabasePartitionBase p_Live, DatabasePartitionBase p_Target, Dictionary<DataContainerId, DataContainerBase> p_Pool)
    {
        var s_Live = p_Live.Instances.ToDictionary(p_I => p_I.InstanceId);
        foreach (var s_Instance in s_Live.Values)
            p_Pool[s_Instance.InstanceId] = s_Instance;

        var s_Wanted = new HashSet<DataContainerId>();
        foreach (var s_Target in p_Target.Instances.ToList())
        {
            var s_Id = s_Target.InstanceId;
            s_Wanted.Add(s_Id);
            if (p_Pool.TryGetValue(s_Id, out var s_Object) && s_Object.GetType() == s_Target.GetType())
            {
                foreach (var s_Field in ValueCloner.Fields(s_Target.GetType()))
                    s_Field.SetValue(s_Object, ValueCloner.Clone(s_Field.GetValue(s_Target)));
            }
            else
            {
                s_Object = s_Target;
                p_Pool[s_Id] = s_Object;
                if (s_Live.ContainsKey(s_Id))
                {
                    p_Live.RemoveInstance(s_Id);
                    s_Live.Remove(s_Id);
                }
            }

            s_Object.Partition = p_Live;
            if (!s_Live.ContainsKey(s_Id))
                p_Live.AddInstance(s_Object);
        }

        foreach (var s_Id in s_Live.Keys.Where(p_Id => !s_Wanted.Contains(p_Id)))
            p_Live.RemoveInstance(s_Id);
    }
}

/// <summary>
/// Moves entries of one asset to another change group (the objects don't change). An added or removed asset moves
/// as a whole: <paramref name="p_AssetGroup"/> is the group it belongs to afterwards.
/// </summary>
public sealed class RegroupCommand : IUndoableCommand, IReplacesEntries
{
    public RegroupCommand(AssetKey p_Asset, AssetChangeState p_State, IReadOnlyList<ChangeEntry> p_Entries, ISet<ChangeEntry> p_Moving, string p_Group,
        string? p_AssetGroup = null)
    {
        Description = p_State == AssetChangeState.Game || p_Moving.Count > 0
            ? $"Move {p_Moving.Count} change{(p_Moving.Count == 1 ? "" : "s")} to {p_Group}"
            : $"Move {p_Asset.Name} to {p_Group}";
        // New entry objects for the moved ones; the others (fixed ones too) stay the same objects.
        Replacements = [new EntryReplacement(p_Asset, p_State, p_Entries.Select(p_E => p_Moving.Contains(p_E) ? p_E.WithGroup(p_Group) : p_E).ToList(),
            p_State == AssetChangeState.Game ? null : p_AssetGroup ?? "")];
        Changes = [new ObjectChange(p_Asset, null, "", ObjectChangeKind.Entries)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public IReadOnlyList<EntryReplacement> Replacements { get; }

    public void Do() { }

    public void Undo() { }

    public bool TryMerge(IUndoableCommand p_Next) => false;
}

/// <summary>
/// Adds a new partition to the game (an asset the project adds). It is saved whole under <c>assets/</c>, not as
/// entries, and built like any other asset.
/// </summary>
public sealed class AddPartitionCommand : IUndoableCommand, IReplacesEntries
{
    private readonly GameSession m_Session;
    private readonly DatabasePartitionBase m_Partition;

    /// <param name="p_Group">The change group it belongs to; none for the active group.</param>
    public AddPartitionCommand(GameSession p_Session, DatabasePartitionBase p_Partition, string? p_Group = null)
    {
        if (p_Session.TryGetPartition(p_Partition.Name) is not null || p_Session.IsRemoved(p_Partition.Name))
            throw new InvalidOperationException($"The game already has a partition named {p_Partition.Name}.");
        m_Session = p_Session;
        m_Partition = p_Partition;
        var s_Asset = AssetKey.Partition(p_Partition.Name);
        Description = $"Add {p_Partition.Name}";
        Replacements = [new EntryReplacement(s_Asset, AssetChangeState.Added, [], p_Group)];
        Changes = [new ObjectChange(s_Asset, null, "", ObjectChangeKind.Asset)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public IReadOnlyList<EntryReplacement> Replacements { get; }

    public void Do() => m_Session.AddPartition(m_Partition);

    public void Undo() => m_Session.TakeBackAddedPartition(m_Partition.Name);

    public bool TryMerge(IUndoableCommand p_Next) => false;
}

/// <summary>
/// Removes a partition: one the project added is taken out of the project; a game partition is marked removed (it
/// isn't built), and its entries are put aside until the removal is undone.
/// </summary>
public sealed class RemovePartitionCommand : IUndoableCommand, IReplacesEntries
{
    private readonly GameSession m_Session;
    private readonly DatabasePartitionBase m_Partition;
    private readonly bool m_Added;

    /// <param name="p_Group">The change group a removed game partition belongs to; none for the active group.</param>
    public RemovePartitionCommand(GameSession p_Session, string p_Name, string? p_Group = null)
    {
        m_Session = p_Session;
        m_Partition = p_Session.TryGetPartition(p_Name) ?? throw new InvalidOperationException($"There is no partition {p_Name}.");
        m_Added = p_Session.IsAdded(p_Name);
        var s_Asset = AssetKey.Partition(m_Partition.Name);
        Description = $"Remove {m_Partition.Name}";
        Replacements = [new EntryReplacement(s_Asset, m_Added ? AssetChangeState.Game : AssetChangeState.Removed, [], m_Added ? null : p_Group)];
        Changes = [new ObjectChange(s_Asset, null, "", ObjectChangeKind.Asset)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public IReadOnlyList<EntryReplacement> Replacements { get; }

    public void Do()
    {
        if (m_Added)
            m_Session.TakeBackAddedPartition(m_Partition.Name);
        else
            m_Session.MarkRemoved(m_Partition.Name, m_Partition.PartitionGuid);
    }

    public void Undo()
    {
        if (m_Added)
            m_Session.AddPartition(m_Partition);
        else
            m_Session.UnmarkRemoved(m_Partition.Name);
    }

    public bool TryMerge(IUndoableCommand p_Next) => false;
}

/// <summary>
/// Chooses the bundle of the level an added partition goes into when the level is generated (phase 8); none puts it
/// in the level's main bundle.
/// </summary>
public sealed class PlaceInBundleCommand : IUndoableCommand
{
    private readonly GameSession m_Session;
    private readonly string m_Name;
    private readonly string? m_Before;
    private readonly string? m_After;

    public PlaceInBundleCommand(GameSession p_Session, string p_Name, string? p_Bundle)
    {
        if (!p_Session.IsAdded(p_Name))
            throw new InvalidOperationException($"{p_Name} isn't a partition the project adds.");
        m_Session = p_Session;
        m_Name = p_Name;
        m_Before = p_Session.AddedBundleOf(p_Name);
        m_After = string.IsNullOrWhiteSpace(p_Bundle) ? null : p_Bundle.Trim();
        Description = m_After is null ? $"Place {p_Name} in the level's main bundle" : $"Place {p_Name} in {m_After}";
        Changes = [new ObjectChange(AssetKey.Partition(p_Name), null, "", ObjectChangeKind.Asset)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public void Do() => m_Session.SetAddedBundle(m_Name, m_After);

    public void Undo() => m_Session.SetAddedBundle(m_Name, m_Before);

    public bool TryMerge(IUndoableCommand p_Next) => false;
}

/// <summary>Takes back the removal of a game partition, as a new step (its entries put aside at removal don't come back).</summary>
public sealed class RestorePartitionCommand : IUndoableCommand, IReplacesEntries
{
    private readonly GameSession m_Session;
    private readonly string m_Name;
    private readonly Frostbite.Core.GUID m_Guid;

    public RestorePartitionCommand(GameSession p_Session, string p_Name)
    {
        m_Session = p_Session;
        m_Name = p_Name;
        m_Guid = p_Session.RemovedPartitions.FirstOrDefault(p_R => string.Equals(p_R.Name, p_Name, StringComparison.OrdinalIgnoreCase)).PartitionGuid
                 ?? throw new InvalidOperationException($"{p_Name} isn't removed.");
        var s_Asset = AssetKey.Partition(p_Name);
        Description = $"Restore {p_Name}";
        Replacements = [new EntryReplacement(s_Asset, AssetChangeState.Game, [])];
        Changes = [new ObjectChange(s_Asset, null, "", ObjectChangeKind.Asset)];
    }

    public string Description { get; }

    public IReadOnlyList<ObjectChange> Changes { get; }

    public IReadOnlyList<AssetEntry> Entries => [];

    public IReadOnlyList<EntryReplacement> Replacements { get; }

    public void Do() => m_Session.UnmarkRemoved(m_Name);

    public void Undo() => m_Session.MarkRemoved(m_Name, m_Guid);

    public bool TryMerge(IUndoableCommand p_Next) => false;
}
