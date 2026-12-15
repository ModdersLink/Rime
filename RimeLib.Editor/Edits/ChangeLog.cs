using RimeLib.Modding;

namespace RimeLib.Editor.Edits;

/// <summary>What the project does with an asset as a whole.</summary>
public enum AssetChangeState
{
    /// <summary>A game asset, as the game has it plus its entries (none: unchanged).</summary>
    Game,

    /// <summary>An asset the project adds; saved whole, not as entries.</summary>
    Added,

    /// <summary>A game asset the project removes.</summary>
    Removed,
}

/// <summary>
/// A command that sets an asset's whole list of entries (and state) instead of adding entries: a revert, moving
/// entries to another group, adding or removing the asset. Undoing it brings the previous list back.
/// </summary>
public interface IReplacesEntries
{
    IReadOnlyList<EntryReplacement> Replacements { get; }
}

/// <summary>
/// An asset's entries and state from now on. An added or removed asset belongs to a change group as a whole
/// (<paramref name="Group"/>); left out, it goes into the active group when the step is done.
/// </summary>
public sealed record EntryReplacement(AssetKey Asset, AssetChangeState State, IReadOnlyList<ChangeEntry> Entries, string? Group = null);

/// <summary>
/// One game's change entries: what the project saves, and what makes an asset <b>patched</b> (different from the
/// game). Per asset it holds the entries loaded from the project, then the entries of the done steps in the order
/// they were done. The undo history drives it: doing or redoing a step appends the step's entries, undoing removes
/// them (the undone step is always the newest, so its entries are always last), and a step that merges with the
/// next edit (typing, a drag) has its entries replaced. Steps that fall off the undo limit keep their entries:
/// they can't be undone any more, but they still happened.
/// </summary>
/// <remarks>
/// <para>A step can also set an asset's whole list (<see cref="IReplacesEntries"/>): the asset's entries are then that
/// list plus whatever comes after it, and undoing the step brings back what was before. So reverting and regrouping
/// are ordinary steps: undoable, counted as unsaved, in one history.</para>
/// <para>Entries that conflicted when the project was opened are <b>fixed</b>: they aren't in effect, they are kept
/// and saved exactly as they were (so nothing is silently lost), compaction leaves them alone, and the Pending
/// Changes panel lists them until they're reverted.</para>
/// <para>Thread-safe: partitions are parsed, and their saved entries loaded, off the UI thread; events may be raised
/// on any thread.</para>
/// </remarks>
public sealed class ChangeLog
{
    /// <summary>The step id of entries loaded from the project: no step, never undone.</summary>
    private const long c_Loaded = 0;

    /// <summary>An entry, or the start of a replaced list.</summary>
    private sealed record Item(long Step, ChangeEntry? Entry, EntryReplacement? Replacement);

    private readonly object m_Lock = new();
    private readonly Dictionary<AssetKey, List<Item>> m_Items = new();
    private readonly Dictionary<long, List<(AssetKey Asset, Item Item)>> m_Undone = new();
    private readonly HashSet<ChangeEntry> m_Fixed = new(ReferenceEqualityComparer.Instance);

    /// <summary>The change group new entries go into.</summary>
    public string ActiveGroup { get; set; } = "Default";

    /// <summary>An asset's entries or state changed. May be raised on any thread.</summary>
    public event EventHandler<AssetKey>? Changed;

    /// <summary>Every asset the log knows (loaded or edited this session), patched or not.</summary>
    public IReadOnlyList<AssetKey> KnownAssets
    {
        get
        {
            lock (m_Lock)
                return m_Items.Keys.OrderBy(p_A => p_A.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    /// <summary>Assets that differ from the game: with entries, added or removed.</summary>
    public IReadOnlyList<AssetKey> PatchedAssets => KnownAssets.Where(IsPatched).ToList();

    public bool IsPatched(AssetKey p_Asset) => StateOf(p_Asset) != AssetChangeState.Game || EntriesOf(p_Asset).Count > 0;

    public AssetChangeState StateOf(AssetKey p_Asset)
    {
        lock (m_Lock)
            return Current(p_Asset).State;
    }

    /// <summary>The change group an added or removed asset belongs to; none for a game asset (its entries carry theirs).</summary>
    public string? GroupOf(AssetKey p_Asset)
    {
        lock (m_Lock)
        {
            var s_Current = Current(p_Asset);
            return s_Current.State == AssetChangeState.Game ? null : s_Current.Group ?? "";
        }
    }

    /// <summary>The asset's entries in order, compacted (<see cref="ChangeCompactor"/>), fixed ones included.</summary>
    public IReadOnlyList<ChangeEntry> EntriesOf(AssetKey p_Asset)
    {
        lock (m_Lock)
            return ChangeCompactor.Compact(Current(p_Asset).Entries, IsFixedLocked);
    }

    /// <summary>Whether this entry conflicted when the project was opened (it isn't in effect).</summary>
    public bool IsFixed(ChangeEntry p_Entry)
    {
        lock (m_Lock)
            return m_Fixed.Contains(p_Entry);
    }

    /// <summary>The asset's entries that conflicted when it was opened.</summary>
    public IReadOnlyList<ChangeEntry> ConflictsOf(AssetKey p_Asset) => EntriesOf(p_Asset).Where(IsFixed).ToList();

    /// <summary>
    /// The project's saved state of an asset, loaded when the asset is first opened: its state and entries, of which
    /// <paramref name="p_Conflicted"/> weren't applied, and the group an added or removed asset belongs to. They come
    /// before any edit of this session.
    /// </summary>
    public void Load(AssetKey p_Asset, AssetChangeState p_State, IEnumerable<ChangeEntry> p_Entries, IEnumerable<ChangeEntry>? p_Conflicted = null,
        string? p_Group = null)
    {
        lock (m_Lock)
        {
            var s_List = List(p_Asset);
            if (s_List.Any(p_I => p_I.Step != c_Loaded))
                throw new InvalidOperationException($"{p_Asset} was edited before its saved changes were loaded.");
            s_List.Clear();
            var s_Entries = p_Entries.ToList();
            s_List.Add(new Item(c_Loaded, null, new EntryReplacement(p_Asset, p_State, s_Entries, p_Group)));
            foreach (var s_Entry in p_Conflicted ?? [])
                m_Fixed.Add(s_Entry);
        }

        Changed?.Invoke(this, p_Asset);
    }

    /// <summary>A step was done for the first time: its entries go into the active group.</summary>
    internal void Done(long p_Step, IUndoableCommand p_Command) => Append(p_Step, Items(p_Command, ActiveGroup));

    /// <summary>A step was redone: it gets back the entries it had, in the group it had.</summary>
    internal void Redone(long p_Step)
    {
        List<(AssetKey, Item)>? s_Items;
        lock (m_Lock)
            m_Undone.Remove(p_Step, out s_Items);
        if (s_Items is not null)
            Append(p_Step, s_Items);
    }

    /// <summary>The newest step merged the next edit into itself: its entries now describe the merged edit.</summary>
    internal void Merged(long p_Step, IUndoableCommand p_Command)
    {
        var s_Group = Remove(p_Step).Select(p_I => p_I.Item.Entry?.Group).FirstOrDefault(p_G => p_G is not null) ?? ActiveGroup;
        Append(p_Step, Items(p_Command, s_Group));
    }

    internal void Undone(long p_Step)
    {
        var s_Removed = Remove(p_Step);
        lock (m_Lock)
            m_Undone[p_Step] = s_Removed;
    }

    /// <summary>The redo stack was cleared: those steps can't come back.</summary>
    internal void Forget(IEnumerable<long> p_Steps)
    {
        lock (m_Lock)
        {
            foreach (var s_Step in p_Steps)
                m_Undone.Remove(s_Step);
        }
    }

    /// <summary>A command's replacements and entries in the order it makes them (a composite's commands in turn).</summary>
    private static List<(AssetKey, Item)> Items(IUndoableCommand p_Command, string p_Group)
    {
        var s_Items = new List<(AssetKey, Item)>();
        Add(p_Command);
        return s_Items;

        void Add(IUndoableCommand p_C)
        {
            if (p_C is CompositeCommand s_Composite)
            {
                foreach (var s_Inner in s_Composite.Commands)
                    Add(s_Inner);
                return;
            }

            if (p_C is IReplacesEntries s_Replaces)
            {
                // A replaced list keeps the groups its entries have; an asset added or removed without a group
                // goes into the step's.
                foreach (var s_Replacement in s_Replaces.Replacements)
                {
                    var s_Grouped = s_Replacement.State != AssetChangeState.Game && s_Replacement.Group is null
                        ? s_Replacement with { Group = p_Group }
                        : s_Replacement;
                    s_Items.Add((s_Replacement.Asset, new Item(0, null, s_Grouped)));
                }
            }

            foreach (var s_Entry in p_C.Entries)
                s_Items.Add((s_Entry.Asset, new Item(0, s_Entry.Entry.WithGroup(p_Group), null)));
        }
    }

    private void Append(long p_Step, IReadOnlyList<(AssetKey Asset, Item Item)> p_Items)
    {
        lock (m_Lock)
        {
            foreach (var (s_Asset, s_Item) in p_Items)
                List(s_Asset).Add(s_Item with { Step = p_Step });
        }

        foreach (var s_Asset in p_Items.Select(p_I => p_I.Asset).Distinct())
            Changed?.Invoke(this, s_Asset);
    }

    private List<(AssetKey Asset, Item Item)> Remove(long p_Step)
    {
        var s_Removed = new List<(AssetKey, Item)>();
        lock (m_Lock)
        {
            foreach (var (s_Asset, s_List) in m_Items)
            {
                // Undo only ever takes back the newest step, so its items are the last ones of every asset it touched.
                var s_First = s_List.FindIndex(p_I => p_I.Step == p_Step);
                if (s_First < 0)
                    continue;
                if (s_List.Skip(s_First).Any(p_I => p_I.Step != p_Step))
                    throw new InvalidOperationException($"Step {p_Step} isn't the newest change to {s_Asset}.");
                s_Removed.AddRange(s_List.Skip(s_First).Select(p_I => (s_Asset, p_I)));
                s_List.RemoveRange(s_First, s_List.Count - s_First);
            }
        }

        foreach (var s_Asset in s_Removed.Select(p_I => p_I.Item1).Distinct())
            Changed?.Invoke(this, s_Asset);
        return s_Removed;
    }

    /// <summary>The asset's state and entries: the last replaced list (or the game's, none) and the entries after it.</summary>
    private (AssetChangeState State, List<ChangeEntry> Entries, string? Group) Current(AssetKey p_Asset)
    {
        if (!m_Items.TryGetValue(p_Asset, out var s_List))
            return (AssetChangeState.Game, [], null);
        var s_Start = s_List.FindLastIndex(p_I => p_I.Replacement is not null);
        var s_Replacement = s_Start >= 0 ? s_List[s_Start].Replacement : null;
        var s_Entries = s_Replacement?.Entries.ToList() ?? new List<ChangeEntry>();
        s_Entries.AddRange(s_List.Skip(s_Start + 1).Select(p_I => p_I.Entry!));
        return (s_Replacement?.State ?? AssetChangeState.Game, s_Entries, s_Replacement?.Group);
    }

    private bool IsFixedLocked(ChangeEntry p_Entry) => m_Fixed.Contains(p_Entry);

    private List<Item> List(AssetKey p_Asset)
    {
        if (!m_Items.TryGetValue(p_Asset, out var s_List))
            m_Items[p_Asset] = s_List = new List<Item>();
        return s_List;
    }
}
