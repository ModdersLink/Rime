namespace RimeLib.Editor.Edits;

/// <summary>
/// Which assets of one game have changes the project hasn't saved. Each step of the history has an id; per
/// asset the tracker keeps the ids of the done steps that touched it. The asset is unsaved when the newest
/// of those isn't the one it had when it was last saved, so undoing back to the saved state makes it saved
/// again, and a different edit made after an undo doesn't. "Patched" (differs from the game) comes from
/// the change entries, in <see cref="ChangeLog"/>.
/// </summary>
public sealed class ChangeTracker
{
    private readonly Dictionary<AssetKey, Stack<long>> m_Steps = new();
    private readonly Dictionary<AssetKey, long> m_Saved = new();

    /// <summary>An asset's state changed (edited, undone, saved).</summary>
    public event EventHandler<AssetKey>? Changed;

    /// <summary>Assets whose current state isn't the saved one.</summary>
    public IReadOnlyList<AssetKey> UnsavedAssets => m_Steps.Keys.Where(IsUnsaved).OrderBy(p_A => p_A.Name, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>Assets with done edits this session (saved or not).</summary>
    public IReadOnlyList<AssetKey> EditedAssets => m_Steps.Where(p_P => p_P.Value.Count > 0).Select(p_P => p_P.Key).ToList();

    public bool HasUnsaved => m_Steps.Keys.Any(IsUnsaved);

    public bool IsUnsaved(AssetKey p_Asset) => Current(p_Asset) != m_Saved.GetValueOrDefault(p_Asset);

    /// <summary>How many done steps touched the asset.</summary>
    public int EditCount(AssetKey p_Asset) => m_Steps.TryGetValue(p_Asset, out var s_Steps) ? s_Steps.Count : 0;

    private long Current(AssetKey p_Asset) => m_Steps.TryGetValue(p_Asset, out var s_Steps) && s_Steps.Count > 0 ? s_Steps.Peek() : 0;

    internal void Done(long p_Step, IEnumerable<AssetKey> p_Assets)
    {
        foreach (var s_Asset in p_Assets)
        {
            if (!m_Steps.TryGetValue(s_Asset, out var s_Steps))
                m_Steps[s_Asset] = s_Steps = new Stack<long>();
            s_Steps.Push(p_Step);
            Changed?.Invoke(this, s_Asset);
        }
    }

    internal void Undone(long p_Step, IEnumerable<AssetKey> p_Assets)
    {
        foreach (var s_Asset in p_Assets)
        {
            if (m_Steps.TryGetValue(s_Asset, out var s_Steps) && s_Steps.Count > 0 && s_Steps.Peek() == p_Step)
                s_Steps.Pop();
            Changed?.Invoke(this, s_Asset);
        }
    }

    /// <summary>The asset's current state is now the saved one.</summary>
    public void MarkSaved(AssetKey p_Asset)
    {
        m_Saved[p_Asset] = Current(p_Asset);
        Changed?.Invoke(this, p_Asset);
    }

    public void MarkAllSaved()
    {
        foreach (var s_Asset in m_Steps.Keys.ToList())
            MarkSaved(s_Asset);
    }
}
