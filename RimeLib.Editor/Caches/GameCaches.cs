namespace RimeLib.Editor.Caches;

/// <summary>The caches registered for one game (thread-safe).</summary>
public sealed class GameCaches
{
    private readonly object m_Lock = new();
    private readonly List<IGameCache> m_Caches = new();

    /// <summary>A cache was registered or removed.</summary>
    public event EventHandler? Changed;

    public IReadOnlyList<IGameCache> Items
    {
        get
        {
            lock (m_Lock)
                return m_Caches.ToList();
        }
    }

    /// <summary>Adds a cache; disposing the result removes it.</summary>
    public IDisposable Register(IGameCache p_Cache)
    {
        lock (m_Lock)
            m_Caches.Add(p_Cache);
        Changed?.Invoke(this, EventArgs.Empty);
        return new Registration(this, p_Cache);
    }

    private void Unregister(IGameCache p_Cache)
    {
        bool s_Removed;
        lock (m_Lock)
            s_Removed = m_Caches.Remove(p_Cache);
        if (s_Removed)
            Changed?.Invoke(this, EventArgs.Empty);
    }

    // The awaits below stay on the caller's context: caches owned by the UI (an explorer's folder index)
    // expect to be cleared and rebuilt on its thread. Caches with heavy work move it off themselves.

    /// <summary>Clears every cache.</summary>
    public async Task ClearAllAsync(CancellationToken p_Cancel = default)
    {
        foreach (var s_Cache in Items)
        {
            p_Cancel.ThrowIfCancellationRequested();
            await s_Cache.ClearAsync(p_Cancel);
        }
    }

    /// <summary>Clears every cache, then rebuilds the ones that fill themselves again.</summary>
    public async Task RebuildAllAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        foreach (var s_Cache in Items)
        {
            p_Cancel.ThrowIfCancellationRequested();
            p_Progress?.Report(s_Cache.Name);
            await s_Cache.RebuildAsync(p_Progress, p_Cancel);
        }
    }

    private sealed class Registration(GameCaches p_Owner, IGameCache p_Cache) : IDisposable
    {
        private int m_Disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref m_Disposed, 1) == 0)
                p_Owner.Unregister(p_Cache);
        }
    }
}
