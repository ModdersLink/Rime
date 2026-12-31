using System.Collections.Concurrent;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Modding;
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
    // Partitions the project adds (null: saved, not read yet) and game partitions it removes (with their GUIDs).
    private readonly Dictionary<string, DatabasePartitionBase?> m_Added = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> m_AddedBundles = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, GUID> m_Removed = new(StringComparer.OrdinalIgnoreCase);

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

    /// <summary>What to tell the user where the game is another build than its types were made from, or none.</summary>
    public string? BuildWarning { get; internal init; }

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
    /// The engine's implementation of <typeparamref name="T"/> (a converter, codec...) with the game's
    /// types, made once per session; none when the engine's support assemblies don't provide one.
    /// </summary>
    public T? GetEngineInterface<T>() where T : class, IEngineInterface =>
        (T?)m_EngineInterfaces.GetOrAdd(typeof(T), _ =>
            EngineInterfaceRegistry.IsSupported<T>(Engine) ? MountedGame.For<T>(Engine, (Types as GeneratedTypeResolver)?.Game) : null);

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

        return Partitions.GetOrParse(p_Name, p_Variant, (p_N, p_V) => ParseWithChanges(p_N, p_V, s_Converter));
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

    /// <summary>
    /// A partition by name: one the project adds, or a mounted game partition (first variant, with the project's
    /// saved changes applied); none when it isn't mounted or the project removes it.
    /// </summary>
    public DatabasePartitionBase? TryGetPartition(string p_Name)
    {
        lock (m_PinLock)
        {
            if (m_Removed.ContainsKey(p_Name))
                return null;
            if (m_Added.TryGetValue(p_Name, out var s_Added))
                return s_Added ?? LoadAddedPartition(p_Name);
        }

        return Mounter.TryGetPartition(p_Name, out var s_Partition) ? GetPartition(p_Name, s_Partition.FirstVariant) : null;
    }

    // ---- The project's saved changes (phase 5) ----

    /// <summary>The project's saved changes of this game, once <see cref="AttachStore"/> was called.</summary>
    public ChangeStore? Store { get; private set; }

    /// <summary>
    /// Uses a project's saved changes. Added and removed partitions are known at once (from file names); a game
    /// partition's entries are read and applied when it is first parsed (lazily: a level has thousands of partitions,
    /// and most are never opened). Call before anything is parsed.
    /// </summary>
    public void AttachStore(ChangeStore p_Store)
    {
        Store = p_Store;
        var s_Removed = p_Store.RemovedPartitions.ToDictionary(p_N => p_N, p_N => p_Store.ReadRemoved(p_N)!, StringComparer.OrdinalIgnoreCase);
        lock (m_PinLock)
        {
            foreach (var s_Name in p_Store.AddedPartitions)
            {
                m_Added[s_Name] = null;
                if (p_Store.AddedBundle(s_Name) is { } s_Bundle)
                    m_AddedBundles[s_Name] = s_Bundle;
            }
            foreach (var (s_Name, s_Mark) in s_Removed)
                m_Removed[s_Name] = s_Mark.PartitionGuid;
        }

        foreach (var s_Name in p_Store.AddedPartitions)
            History.Log.Load(Edits.AssetKey.Partition(s_Name), Edits.AssetChangeState.Added, [], p_Group: p_Store.AddedGroup(s_Name));
        foreach (var (s_Name, s_Mark) in s_Removed)
            History.Log.Load(Edits.AssetKey.Partition(s_Name), Edits.AssetChangeState.Removed, [], p_Group: s_Mark.Group);
    }

    /// <summary>Partitions the project adds, by name.</summary>
    public IReadOnlyList<string> AddedPartitions
    {
        get
        {
            lock (m_PinLock)
                return m_Added.Keys.OrderBy(p_N => p_N, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    /// <summary>Game partitions the project removes, with their GUIDs.</summary>
    public IReadOnlyList<(string Name, GUID PartitionGuid)> RemovedPartitions
    {
        get
        {
            lock (m_PinLock)
                return m_Removed.Select(p_P => (p_P.Key, p_P.Value)).OrderBy(p_P => p_P.Key, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    /// <summary>The bundle of the level an added partition goes into (phase 8); none for the level's main bundle.</summary>
    public string? AddedBundleOf(string p_Name)
    {
        lock (m_PinLock)
            return m_AddedBundles.GetValueOrDefault(p_Name);
    }

    /// <summary>Sets where an added partition goes (see <see cref="Edits.PlaceInBundleCommand"/>).</summary>
    internal void SetAddedBundle(string p_Name, string? p_Bundle)
    {
        lock (m_PinLock)
        {
            if (p_Bundle is null)
                m_AddedBundles.Remove(p_Name);
            else
                m_AddedBundles[p_Name] = p_Bundle;
        }
    }

    public bool IsAdded(string p_Name)
    {
        lock (m_PinLock)
            return m_Added.ContainsKey(p_Name);
    }

    public bool IsRemoved(string p_Name)
    {
        lock (m_PinLock)
            return m_Removed.ContainsKey(p_Name);
    }

    /// <summary>
    /// The game's own partition, parsed afresh: no cache, no saved changes, not shared. What reverts rebuild from and
    /// what change entries are recorded against.
    /// </summary>
    public DatabasePartitionBase ParseGamePartition(string p_Name)
    {
        if (!Mounter.TryGetPartition(p_Name, out var s_Mounted))
            throw new KeyNotFoundException($"The partition '{p_Name}' isn't mounted.");
        var s_Converter = m_PartitionConverter.Value ?? throw new NotSupportedException($"No partition reader is loaded for {Engine}.");
        return s_Converter.FromPartitionObject(p_Name, s_Mounted.FirstVariant, Types);
    }

    /// <summary>
    /// A command that reverts some of a game partition's entries (<paramref name="p_Revert"/> picks them): see
    /// <see cref="Edits.ResetPartitionCommand"/>. Throws <see cref="Edits.RevertBlockedException"/> when kept
    /// entries depend on reverted ones.
    /// </summary>
    public Edits.ResetPartitionCommand CreateRevert(string p_Name, Func<ChangeEntry, bool> p_Revert, string p_Description)
    {
        var s_Asset = Edits.AssetKey.Partition(p_Name);
        if (History.Log.StateOf(s_Asset) != Edits.AssetChangeState.Game)
            throw new InvalidOperationException($"{p_Name} is added or removed by the project: undo that instead of reverting entries.");
        var s_Live = EditPartition(p_Name) ?? throw new KeyNotFoundException($"The partition '{p_Name}' isn't mounted.");
        var s_Before = History.Log.EntriesOf(s_Asset);
        var s_After = s_Before.Where(p_E => !p_Revert(p_E)).ToList();
        return new Edits.ResetPartitionCommand(p_Description, s_Asset, s_Live, () => ParseGamePartition(p_Name), Types, s_Before, s_After, History.Log.IsFixed);
    }

    /// <summary>Adds a partition the project makes (see <see cref="Edits.AddPartitionCommand"/>).</summary>
    internal void AddPartition(DatabasePartitionBase p_Partition)
    {
        lock (m_PinLock)
        {
            m_Added[p_Partition.Name] = p_Partition;
            PinPartition(p_Partition, true);
        }
    }

    internal void TakeBackAddedPartition(string p_Name)
    {
        lock (m_PinLock)
        {
            m_Added.Remove(p_Name);
            m_Pinned.Remove(p_Name);
        }
    }

    internal void MarkRemoved(string p_Name, GUID p_PartitionGuid)
    {
        lock (m_PinLock)
            m_Removed[p_Name] = p_PartitionGuid;
    }

    internal void UnmarkRemoved(string p_Name)
    {
        lock (m_PinLock)
            m_Removed.Remove(p_Name);
    }

    // Under m_PinLock: reads a saved added partition (the engine's partition JSON) the first time it's asked for.
    private DatabasePartitionBase LoadAddedPartition(string p_Name)
    {
        var s_Json = Store?.ReadAddedPartition(p_Name) ?? throw new FileNotFoundException($"The project has no file for {p_Name}.");
        var s_Converter = m_PartitionConverter.Value ?? throw new NotSupportedException($"No partition reader is loaded for {Engine}.");
        var s_Partition = s_Converter.FromJsonStream(new StringReader(s_Json), Types);
        s_Partition.Name = p_Name;
        m_Added[p_Name] = s_Partition;
        PinPartition(s_Partition, true);
        return s_Partition;
    }

    /// <summary>
    /// Parses a game partition and applies the project's saved entries to it, if it has any. Entries that no longer
    /// apply (the game changed, or the file was edited by hand) are kept, not applied, and listed as conflicts.
    /// A patched partition is pinned like an edited one: its changes must outlive the parse cache.
    /// </summary>
    private DatabasePartitionBase ParseWithChanges(string p_Name, IObjectVariant p_Variant, IPartitionConverter p_Converter)
    {
        var s_Partition = p_Converter.FromPartitionObject(p_Name, p_Variant, Types);
        if (Store?.ReadChanges(p_Name) is not { } s_Changes)
            return s_Partition;

        var s_Result = ChangeApplier.Apply(s_Partition, s_Changes.Entries, Types);
        History.Log.Load(Edits.AssetKey.Partition(p_Name), Edits.AssetChangeState.Game, s_Changes.Entries, s_Result.Conflicts.Select(p_C => p_C.Entry));
        PinPartition(s_Partition, true);
        return s_Partition;
    }

    /// <summary>
    /// The open document of a mounted partition, parsing it off the calling thread the first time.
    /// Opening it again returns the same document, so every view of it stays in sync.
    /// </summary>
    public Task<Documents.PartitionDocument> OpenPartitionAsync(string p_Name)
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);

        var s_Lazy = m_Documents.GetOrAdd(p_Name, p_N => new Lazy<Task<Documents.PartitionDocument>>(() => Task.Run(() =>
        {
            var s_Found = TryGetPartition(p_N)
                ?? throw new KeyNotFoundException(IsRemoved(p_N) ? $"The project removes the partition '{p_N}'." : $"The partition '{p_N}' isn't mounted.");
            var s_Partition = PinPartition(s_Found, false, 1);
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
        {
            m_Pinned.Clear();
            m_Added.Clear();
            m_Removed.Clear();
        }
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
