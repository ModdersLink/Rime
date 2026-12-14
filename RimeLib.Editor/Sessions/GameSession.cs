using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;

namespace RimeLib.Editor.Sessions;

/// <summary>
/// One open game: its mounter, the types it reads partitions with, what it holds and the partitions
/// parsed from it. Sessions share nothing, so several games, on the same engine or not, can be open
/// at once. Made by <see cref="SessionManager"/>.
/// </summary>
public sealed class GameSession
{
    private readonly ConcurrentDictionary<string, Lazy<Task>> m_Mounts = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> m_Mounted = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> m_FullSuperbundles = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> m_RequestedBundles = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<Type, object?> m_EngineInterfaces = new();
    private readonly CancellationTokenSource m_Closing = new();
    private readonly Lazy<IPartitionConverter?> m_PartitionConverter;
    private readonly ConcurrentDictionary<string, Lazy<Task<Documents.PartitionDocument>>> m_Documents = new(StringComparer.OrdinalIgnoreCase);
    // Partitions the cache mustn't drop (R12): open in a document, or edited. Name → (partition, open documents, edited).
    private readonly Dictionary<string, Pin> m_Pinned = new(StringComparer.OrdinalIgnoreCase);
    private readonly object m_PinLock = new();

    internal GameSession(GameSessionOptions p_Options, IEngineMounter p_Mounter, IContainerTypeResolver p_Types)
    {
        Id = Guid.NewGuid();
        Options = p_Options;
        Name = p_Options.Name ?? Path.GetFileName(Path.TrimEndingDirectorySeparator(p_Options.GamePath));
        Mounter = p_Mounter;
        Types = p_Types;
        Assets = new AssetIndex(p_Mounter);
        Partitions = new PartitionCache(p_Options.PartitionCacheCapacity);
        Caches.Register(new Caches.ParseCache(Partitions));
        History = new Edits.UndoHistory();
        History.Touching += OnTouching;
        m_PartitionConverter = new(GetEngineInterface<IPartitionConverter>);

        p_Mounter.Mounted += OnMounted;
    }

    public Guid Id { get; }

    public string Name { get; }

    public GameSessionOptions Options { get; }

    public EngineType Engine => Options.Engine;

    public string GamePath => Options.GamePath;

    public IEngineMounter Mounter { get; }

    /// <summary>This game's EBX types: the engine's plus its own bindings.</summary>
    public IContainerTypeResolver Types { get; }

    public AssetIndex Assets { get; }

    public PartitionCache Partitions { get; }

    /// <summary>
    /// This game's undo history and change tracker (<see cref="Edits.UndoHistory.Tracker"/>). Every edit goes
    /// through it, on the UI thread.
    /// </summary>
    public Edits.UndoHistory History { get; }

    /// <summary>This session's caches (the parse cache, explorer folder indexes, …), for the Options dialog.</summary>
    public Caches.GameCaches Caches { get; } = new();

    public bool IsClosed => m_Closing.IsCancellationRequested;

    /// <summary>The readers that turn this game's assets into engine-neutral data (see <see cref="ReadAsync{TData}"/>).</summary>
    public AssetData.AssetDataReaders Readers { get; init; } = AssetData.AssetDataReaders.Default;

    /// <summary>
    /// Reads a mounted asset into its engine-neutral form (<see cref="AssetData.MeshData"/>,
    /// <see cref="AssetData.TextureData"/>, ...) off the calling thread.
    /// </summary>
    /// <exception cref="NotSupportedException">No reader handles the asset in this engine yet.</exception>
    public Task<TData> ReadAsync<TData>(string p_Name, CancellationToken p_Cancel = default) where TData : AssetData.AssetData
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);
        return Task.Run(() => Readers.Read<TData>(this, p_Name, p_Cancel), p_Cancel);
    }

    /// <summary>
    /// A superbundle or bundle finished mounting. Raised on the mounting thread; marshal to the UI
    /// thread before touching UI. See <see cref="IEngineMounter.Mounted"/>.
    /// </summary>
    public event EventHandler<MountedEventArgs>? Mounted;

    /// <summary>
    /// The engine's implementation of <typeparamref name="T"/> (a converter, codec...), made once per
    /// session; none when the engine's support assemblies don't provide one.
    /// </summary>
    public T? GetEngineInterface<T>() where T : class, IEngineInterface =>
        (T?)m_EngineInterfaces.GetOrAdd(typeof(T), _ =>
            EngineInterfaceRegistry.IsSupported<T>(Engine) ? EngineInterfaceRegistry.Create<T>(Engine) : null);

    /// <summary>
    /// Mounts a superbundle's table of contents and chunks, without mounting its bundles. Mounting
    /// twice, or while it is already mounting, waits for the one mount.
    /// </summary>
    public Task MountSuperbundleAsync(string p_Superbundle, CancellationToken p_Cancel = default) =>
        IsMounted(p_Superbundle, MountKind.Superbundle)
            ? Task.CompletedTask
            : Once(Key(MountKind.Superbundle, p_Superbundle), p_Cancel, () => Mounter.MountSuperbundle(p_Superbundle, false));

    /// <summary>Mounts a bundle, mounting its superbundle first if needed.</summary>
    public Task MountBundleAsync(string p_Bundle, CancellationToken p_Cancel = default)
    {
        var s_Superbundle = Assets.SuperbundleOf(p_Bundle)
            ?? throw new ArgumentException($"The game has no bundle named '{p_Bundle}'.", nameof(p_Bundle));

        if (IsMounted(p_Bundle, MountKind.Bundle))
            return Task.CompletedTask;

        return Once(Key(MountKind.Bundle, p_Bundle), p_Cancel, async () =>
        {
            await MountSuperbundleAsync(s_Superbundle, p_Cancel).ConfigureAwait(false);

            // Mounting the superbundle may have mounted the bundle too.
            if (!IsMounted(p_Bundle, MountKind.Bundle))
                await Mounter.MountBundle(p_Bundle).ConfigureAwait(false);

            m_RequestedBundles.TryAdd(p_Bundle.ToLowerInvariant(), 0);
        });
    }

    /// <summary>
    /// Mounts every superbundle with its bundles, one superbundle at a time in manifest order.
    /// Cancelling stops before the next superbundle; what is mounted stays mounted.
    /// </summary>
    public async Task MountAllAsync(IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        var s_Superbundles = Assets.Superbundles;
        for (var i = 0; i < s_Superbundles.Count; i++)
        {
            p_Cancel.ThrowIfCancellationRequested();
            var s_Superbundle = s_Superbundles[i];
            p_Progress?.Report(new SessionProgress($"Mounting {s_Superbundle}", i, s_Superbundles.Count));

            await MountSuperbundleWithBundlesAsync(s_Superbundle, p_Cancel).ConfigureAwait(false);
        }

        p_Progress?.Report(new SessionProgress("Mounted", s_Superbundles.Count, s_Superbundles.Count));
    }

    /// <summary>
    /// Mounts a superbundle with all its bundles ("Mount All" on a superbundle). Cancelling stops
    /// between bundles when the superbundle was already mounted for browsing.
    /// </summary>
    public async Task MountSuperbundleWithBundlesAsync(string p_Superbundle, CancellationToken p_Cancel = default)
    {
        // Not mounted yet: let the mounter mount it with all its bundles, as the command line does.
        // If a browse mount of it (without bundles) is already running, this waits for that one.
        if (!IsMounted(p_Superbundle, MountKind.Superbundle))
            await Once(Key(MountKind.Superbundle, p_Superbundle), p_Cancel, () => Mounter.MountSuperbundle(p_Superbundle, true)).ConfigureAwait(false);

        // Mount any bundles still missing: those of a superbundle mounted for browsing. After a
        // full mount every bundle is already marked, so this costs nothing.
        foreach (var s_Bundle in Assets.BundlesIn(p_Superbundle).ToArray())
        {
            p_Cancel.ThrowIfCancellationRequested();
            if (!IsMounted(s_Bundle, MountKind.Bundle))
                await MountBundleAsync(s_Bundle, p_Cancel).ConfigureAwait(false);
        }

        m_FullSuperbundles.TryAdd(p_Superbundle.ToLowerInvariant(), 0);
    }

    /// <summary>
    /// What was asked for, to mount again next time: superbundles mounted with all their bundles,
    /// and bundles mounted one by one outside those. Sorted, lower case.
    /// </summary>
    public (IReadOnlyList<string> Superbundles, IReadOnlyList<string> Bundles) GetRequestedMounts()
    {
        var s_Superbundles = m_FullSuperbundles.Keys.Order(StringComparer.Ordinal).ToArray();
        var s_Covered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Superbundle in s_Superbundles)
            s_Covered.UnionWith(Assets.BundlesIn(s_Superbundle));

        var s_Bundles = m_RequestedBundles.Keys.Where(p_B => !s_Covered.Contains(p_B)).Order(StringComparer.Ordinal).ToArray();
        return (s_Superbundles, s_Bundles);
    }

    /// <summary>Whether the superbundle or bundle has mounted, however it was mounted.</summary>
    public bool IsMounted(string p_Name, MountKind p_Kind) => m_Mounted.ContainsKey(Key(p_Kind, p_Name));

    /// <summary>
    /// A mounted partition, parsed with this game's types; from the cache when it was parsed before.
    /// The result is shared: don't change it.
    /// </summary>
    public DatabasePartitionBase GetPartition(string p_Name, IObjectVariant p_Variant)
    {
        // An open or edited partition is the one object everything shares, whatever the cache has done since.
        lock (m_PinLock)
        {
            if (m_Pinned.TryGetValue(p_Name, out var s_Pin))
                return s_Pin.Partition;
        }

        var s_Converter = m_PartitionConverter.Value
            ?? throw new NotSupportedException($"No partition reader is loaded for {Engine}.");

        return Partitions.GetOrParse(p_Name, p_Variant, (p_N, p_V) => s_Converter.FromPartitionObject(p_N, p_V, Types));
    }

    /// <summary>
    /// A partition to edit: the shared object, pinned so the cache can't drop it (it then lives as long as the
    /// session). Edits must be made on objects got this way (or from an open document).
    /// </summary>
    public DatabasePartitionBase? EditPartition(string p_Name)
    {
        var s_Partition = TryGetPartition(p_Name);
        if (s_Partition is not null)
            PinPartition(s_Partition, true);
        return s_Partition;
    }

    /// <summary>An instance of a partition to edit (see <see cref="EditPartition"/>).</summary>
    public DataContainerBase? EditInstance(string p_Partition, DataContainerId p_Instance) =>
        EditPartition(p_Partition)?.Instances.FirstOrDefault(p_I => p_I.InstanceId.Equals(p_Instance));

    /// <summary>Whether the partition is held outside the cache (open or edited).</summary>
    public bool IsPinned(string p_Name)
    {
        lock (m_PinLock)
            return m_Pinned.ContainsKey(p_Name);
    }

    private DatabasePartitionBase PinPartition(DatabasePartitionBase p_Partition, bool p_Edited, int p_Documents = 0)
    {
        lock (m_PinLock)
        {
            if (!m_Pinned.TryGetValue(p_Partition.Name, out var s_Pin))
                m_Pinned[p_Partition.Name] = s_Pin = new Pin(p_Partition);
            s_Pin.Edited |= p_Edited;
            s_Pin.Documents += p_Documents;
            return s_Pin.Partition;
        }
    }

    private void UnpinDocument(string p_Name)
    {
        lock (m_PinLock)
        {
            if (m_Pinned.TryGetValue(p_Name, out var s_Pin) && --s_Pin.Documents <= 0 && !s_Pin.Edited)
                m_Pinned.Remove(p_Name);
        }
    }

    // Before an edit: what it touches stays in memory from now on.
    private void OnTouching(object? p_Sender, IReadOnlyList<Edits.AssetKey> p_Assets)
    {
        foreach (var s_Asset in p_Assets)
        {
            if (s_Asset.Kind == global::RimeLib.Editor.Assets.AssetKinds.Partition && TryGetPartition(s_Asset.Name) is { } s_Partition)
                PinPartition(s_Partition, true);
        }
    }

    private sealed class Pin(DatabasePartitionBase p_Partition)
    {
        public DatabasePartitionBase Partition { get; } = p_Partition;
        public int Documents { get; set; }
        public bool Edited { get; set; }
    }

    /// <summary>A mounted partition by name, using its first variant; none when it isn't mounted.</summary>
    public DatabasePartitionBase? TryGetPartition(string p_Name) =>
        Mounter.TryGetPartition(p_Name, out var s_Partition) ? GetPartition(p_Name, s_Partition.FirstVariant) : null;

    /// <summary>
    /// The open document of a mounted partition, parsing it off the calling thread the first time.
    /// Opening it again returns the same document, so every view of it stays in sync.
    /// </summary>
    public Task<Documents.PartitionDocument> OpenPartitionAsync(string p_Name)
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);

        var s_Lazy = m_Documents.GetOrAdd(p_Name, p_N => new Lazy<Task<Documents.PartitionDocument>>(() => Task.Run(() =>
        {
            if (!Mounter.TryGetPartition(p_N, out var s_Mounted))
                throw new KeyNotFoundException($"The partition '{p_N}' isn't mounted.");
            var s_Partition = PinPartition(GetPartition(p_N, s_Mounted.FirstVariant), false, 1);
            return new Documents.PartitionDocument(this, p_N, s_Partition);
        })));

        // A failed open is forgotten, so it can be tried again.
        s_Lazy.Value.ContinueWith(_ => m_Documents.TryRemove(new KeyValuePair<string, Lazy<Task<Documents.PartitionDocument>>>(p_Name, s_Lazy)),
            CancellationToken.None, TaskContinuationOptions.NotOnRanToCompletion, TaskScheduler.Default);
        return s_Lazy.Value;
    }

    /// <summary>Forgets an open document; the next open makes a new one.</summary>
    public void ClosePartition(Documents.PartitionDocument p_Document)
    {
        if (m_Documents.TryGetValue(p_Document.Name, out var s_Lazy) && s_Lazy.IsValueCreated && s_Lazy.Value.IsCompletedSuccessfully && s_Lazy.Value.Result == p_Document
            && m_Documents.TryRemove(new KeyValuePair<string, Lazy<Task<Documents.PartitionDocument>>>(p_Document.Name, s_Lazy)))
        {
            p_Document.Detach();
            UnpinDocument(p_Document.Name);
        }
    }

    internal void Close()
    {
        if (m_Closing.IsCancellationRequested)
            return;

        m_Closing.Cancel();
        Mounter.Mounted -= OnMounted;
        Partitions.Clear();
        m_Documents.Clear();
        lock (m_PinLock)
            m_Pinned.Clear();
    }

    private void OnMounted(object? p_Sender, MountedEventArgs p_Args)
    {
        m_Mounted.TryAdd(Key(p_Args.Kind, p_Args.Name), 0);
        Mounted?.Invoke(this, p_Args);
    }

    private static string Key(MountKind p_Kind, string p_Name) =>
        (p_Kind == MountKind.Superbundle ? "sb:" : "b:") + p_Name.ToLowerInvariant();

    /// <summary>
    /// Runs a mount once per key, off the calling thread. A failed or cancelled mount is forgotten,
    /// so it can be tried again. Cancelling stops waiting; a mount already running in the mounter
    /// runs to its end, since the mounters can't stop part way.
    /// </summary>
    private Task Once(string p_Key, CancellationToken p_Cancel, Func<Task> p_Mount)
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);

        var s_Mount = m_Mounts.GetOrAdd(p_Key, _ => new Lazy<Task>(() => Task.Run(p_Mount, m_Closing.Token)));
        var s_Task = s_Mount.Value;

        s_Task.ContinueWith(_ => m_Mounts.TryRemove(new KeyValuePair<string, Lazy<Task>>(p_Key, s_Mount)),
            CancellationToken.None, TaskContinuationOptions.NotOnRanToCompletion, TaskScheduler.Default);

        return s_Task.WaitAsync(p_Cancel);
    }
}
