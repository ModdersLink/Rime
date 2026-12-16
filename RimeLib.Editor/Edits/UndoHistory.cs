namespace RimeLib.Editor.Edits;

/// <summary>A step in the history, as the UI lists it.</summary>
public sealed record HistoryStep(long Id, IUndoableCommand Command)
{
    public string Description => Command.Description;

    public IReadOnlyList<AssetKey> Assets { get; } = Command.Changes.Select(p_C => p_C.Asset).Distinct().ToList();
}

/// <summary>
/// One game's undo history, in time order (R2, settled 2026-12-14): Ctrl+Z anywhere in the game undoes its
/// newest step, whichever document or viewport made it. Each step records the assets it touched; the
/// <see cref="ChangeTracker"/> counts them, and <see cref="ObjectChanged"/> tells every view.
/// Use it from the UI thread only: the <c>fb.*</c> objects it edits aren't thread-safe (R11).
/// </summary>
public sealed class UndoHistory
{
    private readonly List<HistoryStep> m_Done = new();
    private readonly Stack<HistoryStep> m_Undone = new();
    private Group? m_Transaction;
    private long m_NextId = 1;
    private bool m_Sealed = true;

    public UndoHistory(int p_Limit = 1000)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(p_Limit, 1);
        Limit = p_Limit;
    }

    /// <summary>The most steps kept; older ones can no longer be undone.</summary>
    public int Limit { get; }

    public ChangeTracker Tracker { get; } = new();

    /// <summary>The change entries of the done steps, per asset (what the project saves).</summary>
    public ChangeLog Log { get; } = new();

    /// <summary>Raised for every change a command makes, done or undone, after it's made.</summary>
    public event EventHandler<ObjectChange>? ObjectChanged;

    /// <summary>A step was done, undone or redone (for the Edit menu and history lists).</summary>
    public event EventHandler? Changed;

    /// <summary>Raised before a command first runs, with the assets it will touch (the session pins them).</summary>
    public event EventHandler<IReadOnlyList<AssetKey>>? Touching;

    public bool CanUndo => m_Done.Count > 0 && m_Transaction is null;

    public bool CanRedo => m_Undone.Count > 0 && m_Transaction is null;

    public string? UndoDescription => m_Done.Count > 0 ? m_Done[^1].Description : null;

    public string? RedoDescription => m_Undone.Count > 0 ? m_Undone.Peek().Description : null;

    /// <summary>Done steps, oldest first.</summary>
    public IReadOnlyList<HistoryStep> Done => m_Done;

    /// <summary>Undone steps, the next to redo first.</summary>
    public IReadOnlyList<HistoryStep> Undone => m_Undone.ToList();

    public bool IsInTransaction => m_Transaction is not null;

    /// <summary>
    /// Does the command and records it (or adds it to the open transaction). A command that throws while
    /// doing is not recorded; it must leave things as they were.
    /// </summary>
    public void Execute(IUndoableCommand p_Command)
    {
        Touching?.Invoke(this, p_Command.Changes.Select(p_C => p_C.Asset).Distinct().ToList());
        p_Command.Do();
        Notify(p_Command);

        if (m_Transaction is not null)
        {
            m_Transaction.Add(p_Command);
            return;
        }

        if (!m_Sealed && m_Done.Count > 0 && m_Done[^1].Command.TryMerge(p_Command))
        {
            Log.Merged(m_Done[^1].Id, m_Done[^1].Command);
            Changed?.Invoke(this, EventArgs.Empty);
            return;
        }

        Record(p_Command);
    }

    /// <summary>The next command starts a new step even if it could merge with the last (focus left a field, a drag ended).</summary>
    public void Seal() => m_Sealed = true;

    /// <summary>
    /// Groups the commands executed until <see cref="Transaction.Commit"/> into one step:
    /// <c>using var t = history.BeginTransaction("Move 3 objects"); … t.Commit();</c>. Disposing without
    /// committing undoes them. Transactions nest: an inner one joins the outer.
    /// </summary>
    public Transaction BeginTransaction(string p_Description)
    {
        m_Transaction ??= new Group(this, p_Description);
        return new Transaction(m_Transaction);
    }

    public void Undo()
    {
        if (!CanUndo)
            return;

        var s_Step = m_Done[^1];
        m_Done.RemoveAt(m_Done.Count - 1);
        s_Step.Command.Undo();
        m_Undone.Push(s_Step);
        m_Sealed = true;
        Tracker.Undone(s_Step.Id, s_Step.Assets);
        Log.Undone(s_Step.Id);
        Notify(s_Step.Command);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Redo()
    {
        if (!CanRedo)
            return;

        var s_Step = m_Undone.Pop();
        s_Step.Command.Do();
        m_Done.Add(s_Step);
        m_Sealed = true;
        Tracker.Done(s_Step.Id, s_Step.Assets);
        Log.Redone(s_Step.Id);
        Notify(s_Step.Command);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Undoes steps until <paramref name="p_Step"/> is the newest done one (or redoes up to it).</summary>
    public void GoTo(HistoryStep? p_Step)
    {
        if (p_Step is null)
        {
            while (CanUndo)
                Undo();
            return;
        }

        if (m_Done.Contains(p_Step))
        {
            while (m_Done[^1] != p_Step)
                Undo();
        }
        else if (m_Undone.Contains(p_Step))
        {
            while (m_Done.Count == 0 || m_Done[^1] != p_Step)
                Redo();
        }
    }

    private void Record(IUndoableCommand p_Command)
    {
        var s_Step = new HistoryStep(m_NextId++, p_Command);
        m_Done.Add(s_Step);
        if (m_Done.Count > Limit)
            m_Done.RemoveAt(0);
        Log.Forget(m_Undone.Select(p_S => p_S.Id));
        m_Undone.Clear();
        m_Sealed = false;
        Tracker.Done(s_Step.Id, s_Step.Assets);
        Log.Done(s_Step.Id, p_Command);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Notify(IUndoableCommand p_Command)
    {
        foreach (var s_Change in p_Command.Changes)
            ObjectChanged?.Invoke(this, s_Change);
    }

    /// <summary>
    /// One level of an open group of commands (see <see cref="BeginTransaction"/>). Each level is committed or
    /// disposed on its own; the step is recorded when the outermost commits, and a level disposed without
    /// committing undoes the whole group.
    /// </summary>
    public sealed class Transaction : IDisposable
    {
        private readonly Group m_Group;
        private bool m_Ended;

        internal Transaction(Group p_Group)
        {
            m_Group = p_Group;
            ++m_Group.Open;
        }

        public string Description => m_Group.Description;

        public void Commit()
        {
            if (m_Ended)
                return;
            m_Ended = true;
            m_Group.End(false);
        }

        public void Dispose()
        {
            if (m_Ended)
                return;
            m_Ended = true;
            m_Group.End(true);
        }
    }

    internal sealed class Group(UndoHistory p_History, string p_Description)
    {
        private readonly List<IUndoableCommand> m_Commands = new();
        private bool m_Failed;

        public string Description { get; } = p_Description;

        public int Open { get; set; }

        public void Add(IUndoableCommand p_Command) => m_Commands.Add(p_Command);

        public void End(bool p_Failed)
        {
            m_Failed |= p_Failed;
            if (--Open > 0)
                return;

            p_History.m_Transaction = null;
            p_History.m_Sealed = true;
            if (m_Failed)
            {
                for (var i = m_Commands.Count - 1; i >= 0; i--)
                {
                    m_Commands[i].Undo();
                    p_History.Notify(m_Commands[i]);
                }
                return;
            }

            if (m_Commands.Count > 0)
                p_History.Record(m_Commands.Count == 1 ? m_Commands[0] : new CompositeCommand(Description, m_Commands.ToList()));
            p_History.m_Sealed = true;
        }
    }
}
