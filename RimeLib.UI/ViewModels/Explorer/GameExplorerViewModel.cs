using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Content.Mounting;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.UI.ViewModels.Dialogs;

namespace RimeLib.UI.ViewModels.Explorer;

public enum ExplorerView
{
    Bundles,
    Folders,
}

public enum ExplorerState
{
    NotLocated,
    Opening,
    Failed,
    Open,
}

/// <summary>
/// The Game Explorer of one project game: its superbundles → bundles → partitions / resources by
/// type / chunks, or its mounted assets by folder, with search and filters. Rows refer to the
/// mounter's own names and objects (see <see cref="ExplorerRow"/>).
/// </summary>
public sealed partial class GameExplorerViewModel : Tool
{
    private const int c_MaxSearchResults = 2000;

    private readonly Project m_Project;
    private readonly IDialogService m_Dialogs;
    private readonly SynchronizationContext m_Ui;

    // Superbundle and bundle rows by name, to update them as mounts finish.
    private readonly Dictionary<string, ExplorerRow> m_ContainerRows = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentQueue<MountedEventArgs> m_PendingMounts = new();
    private int m_FlushScheduled;

    private GameSession? m_Session;
    private CancellationTokenSource? m_Search;
    private FolderIndex? m_Folders;
    private IDisposable? m_FolderCache;
    private bool m_FoldersStale = true;

    // The bundle view's folders, per (bundle, group) row, built when the group is first expanded.
    private readonly Dictionary<(string Bundle, string Group), FolderIndex> m_GroupFolders = new();
    private int m_TotalBundles = -1;

    /// <param name="p_Instance">1 for the game's own explorer; 2 and up for extra explorer windows on the same session.</param>
    public GameExplorerViewModel(Project p_Project, ProjectGameEntry p_Entry, IDialogService p_Dialogs, int p_Instance = 1)
    {
        m_Project = p_Project;
        m_Dialogs = p_Dialogs;
        m_Ui = SynchronizationContext.Current ?? new SynchronizationContext();
        Entry = p_Entry;
        Instance = p_Instance;

        Id = "explorer:" + p_Entry.Game.Alias + (p_Instance > 1 ? ":" + p_Instance : "");
        Title = p_Entry.Game.Name + (p_Instance > 1 ? $" ({p_Instance})" : "");

        // Closing hides the tab (see DockFactory); the session stays open.
        CanClose = true;

        p_Project.GameChanged += OnGameChanged;
        Refresh();
    }

    public ProjectGameEntry Entry { get; }

    /// <summary>1 for the game's own explorer, 2 and up for extra windows.</summary>
    public int Instance { get; }

    public bool IsExtraWindow => Instance > 1;

    public BulkObservableCollection<ExplorerRow> Rows { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGameOpen), nameof(IsNotLocated), nameof(IsFailed), nameof(IsOpening))]
    public partial ExplorerState State { get; set; }

    public bool IsGameOpen => State == ExplorerState.Open;
    public bool IsNotLocated => State == ExplorerState.NotLocated;
    public bool IsFailed => State == ExplorerState.Failed;
    public bool IsOpening => State == ExplorerState.Opening;

    /// <summary>Why the game isn't open, or what it's doing.</summary>
    [ObservableProperty]
    public partial string? StateMessage { get; set; }

    [ObservableProperty]
    public partial ExplorerRow? SelectedRow { get; set; }

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial bool ShowPartitions { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowResources { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowChunks { get; set; } = true;

    /// <summary>Bundles and superbundles in search results (the bundle tree always shows them).</summary>
    [ObservableProperty]
    public partial bool ShowBundles { get; set; } = true;

    [ObservableProperty]
    public partial ExplorerView View { get; set; }

    /// <summary>
    /// The bundle view shows a bundle's partitions and resources in folders by path, rather than as full
    /// paths. Set from <see cref="RimeLib.Editor.Projects.EditorSettings.NestAssetsByPath"/>.
    /// </summary>
    [ObservableProperty]
    public partial bool NestByPath { get; set; } = true;

    /// <summary>The bottom toolbar's left side: about the selected row.</summary>
    [ObservableProperty]
    public partial string? SelectionStatus { get; set; }

    /// <summary>The bottom toolbar's right side: what's mounted, or a running mount.</summary>
    [ObservableProperty]
    public partial string? MountStatus { get; set; }

    public bool IsFolderView
    {
        get => View == ExplorerView.Folders;
        set => View = value ? ExplorerView.Folders : ExplorerView.Bundles;
    }

    public bool IsBundleView
    {
        get => View == ExplorerView.Bundles;
        set => View = value ? ExplorerView.Bundles : ExplorerView.Folders;
    }

    public bool IsSearching => !string.IsNullOrWhiteSpace(SearchText);

    /// <summary>A partition, resource or chunk row was opened (double-click / Enter). Documents come in a later step.</summary>
    public event EventHandler<ExplorerRow>? OpenRequested;

    /// <summary>Stops listening to the project and session.</summary>
    public void Detach()
    {
        m_Project.GameChanged -= OnGameChanged;
        Attach(null);
    }

    [RelayCommand]
    private async Task ToggleExpand(ExplorerRow? p_Row)
    {
        if (p_Row is null || !p_Row.IsExpandable || m_Session is null)
            return;

        if (p_Row.IsExpanded)
        {
            Collapse(p_Row);
            return;
        }

        if (p_Row.Kind == ExplorerRowKind.Bundle && !p_Row.IsMounted)
        {
            if (!await MountAsync(p_Row, () => m_Session.MountBundleAsync(p_Row.Name)))
                return;
        }

        Expand(p_Row);
    }

    [RelayCommand]
    private void Open(ExplorerRow? p_Row)
    {
        if (p_Row is null)
            return;

        if (p_Row.Kind is ExplorerRowKind.Partition or ExplorerRowKind.Resource or ExplorerRowKind.Chunk)
            OpenRequested?.Invoke(this, p_Row);
        else
            _ = ToggleExpand(p_Row);
    }

    /// <summary>A partition was asked to open as a level in the main viewports (right-click → Open Level in Viewports).</summary>
    public event EventHandler<ExplorerRow>? OpenLevelRequested;

    [RelayCommand]
    private void OpenLevel(ExplorerRow? p_Row)
    {
        if (p_Row is { Kind: ExplorerRowKind.Partition })
            OpenLevelRequested?.Invoke(this, p_Row);
    }

    /// <summary>Right-click "Mount All" on a superbundle (or a bundle's "Mount").</summary>
    [RelayCommand]
    private async Task MountRow(ExplorerRow? p_Row)
    {
        if (m_Session is null || p_Row is null)
            return;

        if (p_Row.Kind == ExplorerRowKind.Superbundle)
            await MountAsync(p_Row, () => m_Session.MountSuperbundleWithBundlesAsync(p_Row.Name));
        else if (p_Row.Kind == ExplorerRowKind.Bundle)
            await MountAsync(p_Row, () => m_Session.MountBundleAsync(p_Row.Name));
    }

    /// <summary>"Mount All" on the session: every superbundle with its bundles.</summary>
    [RelayCommand]
    private async Task MountAll()
    {
        if (m_Session is null)
            return;

        var s_Progress = new Progress<SessionProgress>(p_P => MountStatus = $"{p_P.Stage} ({p_P.Done}/{p_P.Total})");
        try
        {
            await m_Session.MountAllAsync(s_Progress);
        }
        catch (Exception s_Ex) when (s_Ex is not OperationCanceledException)
        {
            MountStatus = $"Mount All failed: {s_Ex.Message}";
            return;
        }

        UpdateMountStatus();
    }

    [RelayCommand]
    private async Task Locate()
    {
        var s_Path = await m_Dialogs.PickFolderAsync($"Locate {Entry.Game.Name}");
        if (s_Path is null)
            return;

        await m_Project.LocateGameAsync(Entry, s_Path, new Progress<SessionProgress>(p_P => StateMessage = p_P.Stage));
    }

    [RelayCommand]
    private Task Retry() => m_Project.OpenGameAsync(Entry, false, new Progress<SessionProgress>(p_P => StateMessage = p_P.Stage));

    [RelayCommand]
    private async Task RemoveFromProject()
    {
        if (await m_Dialogs.ConfirmAsync("Remove game", $"Remove {Entry.Game.Name} from the project? Its game files aren't touched."))
            m_Project.RemoveGame(Entry);
    }

    [RelayCommand]
    private void ClearSearch() => SearchText = "";

    partial void OnSelectedRowChanged(ExplorerRow? value) => SelectionStatus = Describe(value);

    partial void OnSearchTextChanged(string value)
    {
        OnPropertyChanged(nameof(IsSearching));
        Rebuild();
    }

    partial void OnShowPartitionsChanged(bool value) => Rebuild();

    partial void OnShowResourcesChanged(bool value) => Rebuild();

    partial void OnShowChunksChanged(bool value) => Rebuild();

    partial void OnShowBundlesChanged(bool value) => Rebuild();

    partial void OnNestByPathChanged(bool value)
    {
        if (View == ExplorerView.Bundles)
            Rebuild();
    }

    partial void OnViewChanged(ExplorerView value)
    {
        OnPropertyChanged(nameof(IsFolderView));
        OnPropertyChanged(nameof(IsBundleView));
        Rebuild();
    }

    private void OnGameChanged(object? p_Sender, ProjectGameEntry p_Entry)
    {
        if (p_Entry == Entry)
            m_Ui.Post(_ => Refresh(), null);
    }

    /// <summary>Follows the entry's state: not located, failed, or open with a session.</summary>
    private void Refresh()
    {
        if (Entry.Session is { IsClosed: false } s_Session)
        {
            State = ExplorerState.Open;
            StateMessage = null;
            if (s_Session != m_Session)
                Attach(s_Session);
            return;
        }

        Attach(null);
        (State, StateMessage) = Entry switch
        {
            { IsLocated: false } => (ExplorerState.NotLocated, $"{Entry.Game.Name} hasn't been located on this machine."),
            { Error: { } s_Error } => (ExplorerState.Failed, s_Error),
            _ => (ExplorerState.Opening, "Opening…"),
        };
    }

    private void Attach(GameSession? p_Session)
    {
        if (m_Session != null)
            m_Session.Mounted -= OnMounted;
        m_FolderCache?.Dispose();
        m_FolderCache = null;

        m_Session = p_Session;
        m_Folders = null;
        m_FoldersStale = true;
        m_TotalBundles = -1;
        m_ContainerRows.Clear();
        Rows.ReplaceAll([]);

        if (p_Session is null)
            return;

        p_Session.Mounted += OnMounted;
        m_FolderCache = p_Session.Caches.Register(new RimeLib.Editor.Caches.DelegateCache(
            $"Folder index ({Title})",
            "Mounted names arranged by path, for this explorer's folder view. Built again when the folder view is shown.",
            () => new RimeLib.Editor.Caches.CacheSize(null, m_Folders is { } s_Folders ? $"{s_Folders.CountFolders():N0} folders" : "Not built"),
            _ => ClearFoldersAsync(),
            (_, _) => RebuildFoldersAsync()));
        Rebuild();
        _ = CountBundlesAsync(p_Session);
    }

    // ---- Building rows ----

    /// <summary>Shows the current view, search and filters again, keeping what was expanded.</summary>
    private void Rebuild()
    {
        if (m_Session is null)
            return;

        m_Search?.Cancel();
        m_Search = null;

        if (IsSearching)
        {
            _ = SearchAsync(SearchText.Trim());
            return;
        }

        var s_Expanded = Rows.Where(p_R => p_R.IsExpanded).Select(KeyOf).ToHashSet();
        m_GroupFolders.Clear();
        (ExplorerRowKind, string, string?, string?)? s_Selected = SelectedRow is null ? null : KeyOf(SelectedRow);
        m_ContainerRows.Clear();

        if (View == ExplorerView.Folders)
        {
            if (m_Folders is null || m_FoldersStale)
            {
                Rows.ReplaceAll([Message("Indexing mounted assets…")]);
                _ = BuildFoldersAsync();
                return;
            }

            Rows.ReplaceAll(FolderRoots());
        }
        else
        {
            Rows.ReplaceAll(SuperbundleRows());
        }

        // Expand again what was expanded (without mounting anything), top to bottom.
        for (var i = 0; i < Rows.Count; i++)
        {
            var s_Row = Rows[i];
            if (s_Row.IsExpandable && s_Expanded.Contains(KeyOf(s_Row)) && (s_Row.Kind != ExplorerRowKind.Bundle || s_Row.IsMounted))
                Expand(s_Row);
        }

        SelectedRow = s_Selected is null ? null : Rows.FirstOrDefault(p_R => KeyOf(p_R) == s_Selected);
        UpdateMountStatus();
    }

    private List<ExplorerRow> SuperbundleRows()
    {
        var s_Rows = new List<ExplorerRow>();
        foreach (var s_Superbundle in m_Session!.Assets.Superbundles)
        {
            var s_Row = new ExplorerRow(ExplorerRowKind.Superbundle, s_Superbundle, s_Superbundle, 0, null, true)
            {
                IsMounted = m_Session.IsMounted(s_Superbundle, MountKind.Superbundle),
            };
            m_ContainerRows[s_Superbundle] = s_Row;
            s_Rows.Add(s_Row);
        }

        _ = FillSuperbundleCountsAsync(s_Rows);
        return s_Rows;
    }

    private void Expand(ExplorerRow p_Row)
    {
        var s_Index = Rows.IndexOf(p_Row);
        if (s_Index < 0)
            return;

        p_Row.IsExpanded = true;
        Rows.InsertRange(s_Index + 1, ChildrenOf(p_Row));
    }

    private void Collapse(ExplorerRow p_Row)
    {
        p_Row.IsExpanded = false;
        var s_Index = Rows.IndexOf(p_Row);
        if (s_Index < 0)
            return;

        var s_End = s_Index + 1;
        while (s_End < Rows.Count && Rows[s_End].Depth > p_Row.Depth)
        {
            if (Rows[s_End].Kind is ExplorerRowKind.Superbundle or ExplorerRowKind.Bundle)
                m_ContainerRows.Remove(Rows[s_End].Name);
            s_End++;
        }

        if (SelectedRow is { } s_Selected && Rows.IndexOf(s_Selected) is var s_At && s_At > s_Index && s_At < s_End)
            SelectedRow = p_Row;

        Rows.RemoveRange(s_Index + 1, s_End - s_Index - 1);
    }

    private List<ExplorerRow> ChildrenOf(ExplorerRow p_Row)
    {
        var s_Assets = m_Session!.Assets;
        var s_Depth = p_Row.Depth + 1;
        var s_Rows = new List<ExplorerRow>();

        switch (p_Row.Kind)
        {
            case ExplorerRowKind.Superbundle:
                foreach (var s_Bundle in s_Assets.BundlesIn(p_Row.Name).Order(StringComparer.OrdinalIgnoreCase))
                {
                    var s_Row = new ExplorerRow(ExplorerRowKind.Bundle, s_Bundle, s_Bundle, s_Depth, p_Row, true)
                    {
                        IsMounted = m_Session.IsMounted(s_Bundle, MountKind.Bundle),
                        Detail = BundleDetail(s_Bundle),
                    };
                    m_ContainerRows[s_Bundle] = s_Row;
                    s_Rows.Add(s_Row);
                }
                break;

            case ExplorerRowKind.Bundle:
            {
                var s_Counts = s_Assets.CountsOf(p_Row.Name);
                if (ShowPartitions && s_Counts.Partitions > 0)
                    s_Rows.Add(GroupRow("Partitions", "partitions", s_Counts.Partitions, p_Row));
                if (ShowResources && s_Counts.Resources > 0)
                    s_Rows.Add(GroupRow("Resources", "resources", s_Counts.Resources, p_Row));
                if (ShowChunks && s_Counts.Chunks > 0)
                    s_Rows.Add(GroupRow("Chunks", "chunks", s_Counts.Chunks, p_Row));
                if (s_Rows.Count == 0)
                    s_Rows.Add(Message("Nothing to show with the current filters", s_Depth));
                break;
            }

            case ExplorerRowKind.Group when p_Row.Group == "partitions" && NestByPath:
                s_Rows.AddRange(FolderChildren(GroupFolders(p_Row, () => FolderIndex.Build(s_Assets.PartitionsIn(p_Row.Bundle!), [])).Root, s_Depth, p_Row));
                break;

            case ExplorerRowKind.Group when p_Row.Group == "partitions":
                foreach (var s_Name in s_Assets.PartitionsIn(p_Row.Bundle!).Order(StringComparer.OrdinalIgnoreCase))
                    s_Rows.Add(new ExplorerRow(ExplorerRowKind.Partition, s_Name, s_Name, s_Depth, p_Row, false) { Bundle = p_Row.Bundle });
                break;

            case ExplorerRowKind.Group when p_Row.Group == "resources":
                foreach (var s_Type in s_Assets.ResourcesIn(p_Row.Bundle!).GroupBy(p_R => p_R.ResourceType).OrderBy(p_G => p_G.Key.ToString(), StringComparer.Ordinal))
                    s_Rows.Add(new ExplorerRow(ExplorerRowKind.Group, s_Type.Key.ToString(), s_Type.Key.ToString(), s_Depth, p_Row, true)
                    {
                        Group = "resources:" + s_Type.Key,
                        Bundle = p_Row.Bundle,
                        Detail = Count(s_Type.Count()),
                    });
                break;

            case ExplorerRowKind.Group when p_Row.Group!.StartsWith("resources:", StringComparison.Ordinal) && NestByPath:
                s_Rows.AddRange(FolderChildren(GroupFolders(p_Row, () => FolderIndex.Build([],
                    s_Assets.ResourcesIn(p_Row.Bundle!).Where(p_R => p_R.ResourceType.ToString() == p_Row.Name).Select(p_R => p_R.Name))).Root, s_Depth, p_Row));
                break;

            case ExplorerRowKind.Group when p_Row.Group!.StartsWith("resources:", StringComparison.Ordinal):
                foreach (var (s_Name, _) in s_Assets.ResourcesIn(p_Row.Bundle!).Where(p_R => p_R.ResourceType.ToString() == p_Row.Name).OrderBy(p_R => p_R.Name, StringComparer.OrdinalIgnoreCase))
                    s_Rows.Add(new ExplorerRow(ExplorerRowKind.Resource, s_Name, s_Name, s_Depth, p_Row, false) { Bundle = p_Row.Bundle, Group = p_Row.Name });
                break;

            case ExplorerRowKind.Group when p_Row.Group == "chunks":
                foreach (var s_Id in s_Assets.ChunksIn(p_Row.Bundle!).Select(p_Id => p_Id.ToString()).Order(StringComparer.Ordinal))
                    s_Rows.Add(new ExplorerRow(ExplorerRowKind.Chunk, s_Id, s_Id, s_Depth, p_Row, false) { Bundle = p_Row.Bundle });
                break;

            case ExplorerRowKind.Folder:
            {
                var s_Node = FindFolder(p_Row.Bundle is null ? m_Folders : m_GroupFolders.GetValueOrDefault((p_Row.Bundle, p_Row.Group!)), p_Row.Name);
                if (s_Node is not null)
                    s_Rows.AddRange(FolderChildren(s_Node, s_Depth, p_Row));
                break;
            }
        }

        return s_Rows;
    }

    private ExplorerRow GroupRow(string p_Label, string p_Group, int p_Count, ExplorerRow p_Bundle) =>
        new(ExplorerRowKind.Group, p_Label, p_Label, p_Bundle.Depth + 1, p_Bundle, true)
        {
            Group = p_Group,
            Bundle = p_Bundle.Name,
            Detail = Count(p_Count),
        };

    // ---- Folder view ----

    // The Options dialog's cache actions (on the UI thread).
    private Task ClearFoldersAsync()
    {
        m_Folders = null;
        m_FoldersStale = true;
        if (View == ExplorerView.Folders && !IsSearching)
            Rebuild();
        return Task.CompletedTask;
    }

    private Task RebuildFoldersAsync()
    {
        m_Folders = null;
        return m_Session is null ? Task.CompletedTask : BuildFoldersAsync();
    }

    private async Task BuildFoldersAsync()
    {
        var s_Session = m_Session!;
        m_FoldersStale = false;

        var s_Index = await Task.Run(() => FolderIndex.Build(
            s_Session.Assets.Partitions.Select(p_P => p_P.Key),
            s_Session.Assets.Resources.Select(p_R => p_R.Key)));

        if (s_Session != m_Session)
            return;

        m_Folders = s_Index;
        if (View == ExplorerView.Folders && !IsSearching)
            Rebuild();
    }

    private List<ExplorerRow> FolderRoots()
    {
        var s_Rows = FolderChildren(m_Folders!.Root, 0, null);
        if (s_Rows.Count == 0)
            s_Rows.Add(Message("Nothing mounted yet: mount bundles to browse them by path"));
        return s_Rows;
    }

    /// <summary>
    /// Folder rows and items under <paramref name="p_Node"/>. In the bundle view <paramref name="p_Parent"/>
    /// is under a bundle's group: its rows carry that bundle and group, so a folder finds its index again.
    /// </summary>
    private List<ExplorerRow> FolderChildren(FolderNode p_Node, int p_Depth, ExplorerRow? p_Parent)
    {
        var s_Bundle = p_Parent?.Bundle;
        var s_Group = s_Bundle is null ? null : p_Parent!.Group;

        // A resource row under a type group knows its type (see OnExplorerOpenRequested).
        var s_Type = s_Group is not null && s_Group.StartsWith("resources:", StringComparison.Ordinal) ? s_Group["resources:".Length..] : null;

        var s_Rows = new List<ExplorerRow>();
        foreach (var s_Folder in p_Node.Folders.Values)
        {
            var s_Items = (ShowPartitions ? s_Folder.Partitions.Count : 0) + (ShowResources ? s_Folder.Resources.Count : 0);
            s_Rows.Add(new ExplorerRow(ExplorerRowKind.Folder, s_Folder.Path, s_Folder.Name, p_Depth, p_Parent, true)
            {
                Bundle = s_Bundle,
                Group = s_Group,
                Detail = s_Folder.Folders.Count > 0 ? $"{Count(s_Folder.Folders.Count)} folders" + (s_Items > 0 ? $" · {Count(s_Items)}" : "") : Count(s_Items),
            });
        }

        if (ShowPartitions)
        {
            foreach (var s_Name in p_Node.Partitions)
                s_Rows.Add(new ExplorerRow(ExplorerRowKind.Partition, s_Name, LastPart(s_Name), p_Depth, p_Parent, false) { Bundle = s_Bundle });
        }

        if (ShowResources)
        {
            foreach (var s_Name in p_Node.Resources)
                s_Rows.Add(new ExplorerRow(ExplorerRowKind.Resource, s_Name, LastPart(s_Name), p_Depth, p_Parent, false) { Bundle = s_Bundle, Group = s_Type });
        }

        return s_Rows;
    }

    /// <summary>The folders of a bundle view group row, built on first use.</summary>
    private FolderIndex GroupFolders(ExplorerRow p_Group, Func<FolderIndex> p_Build)
    {
        var s_Key = (p_Group.Bundle!, p_Group.Group!);
        if (!m_GroupFolders.TryGetValue(s_Key, out var s_Index))
            m_GroupFolders[s_Key] = s_Index = p_Build();
        return s_Index;
    }

    private static FolderNode? FindFolder(FolderIndex? p_Index, string p_Path)
    {
        var s_Node = p_Index?.Root;
        foreach (var s_Part in p_Path.Split('/'))
        {
            if (s_Node is null || !s_Node.Folders.TryGetValue(s_Part, out s_Node))
                return null;
        }

        return s_Node;
    }

    // ---- Search ----

    private async Task SearchAsync(string p_Text)
    {
        var s_Session = m_Session!;
        var s_Cancel = new CancellationTokenSource();
        m_Search = s_Cancel;

        try
        {
            await Task.Delay(200, s_Cancel.Token); // wait for typing to pause

            var (s_Bundles, s_Partitions, s_Resources, s_Chunks) = (ShowBundles, ShowPartitions, ShowResources, ShowChunks);
            var (s_Rows, s_More) = await Task.Run(() =>
            {
                var s_Found = new List<ExplorerRow>();
                var s_Extra = 0;

                void Add(ExplorerRowKind p_Kind, string p_Name)
                {
                    s_Cancel.Token.ThrowIfCancellationRequested();
                    if (!p_Name.Contains(p_Text, StringComparison.OrdinalIgnoreCase))
                        return;
                    if (s_Found.Count < c_MaxSearchResults)
                        s_Found.Add(new ExplorerRow(p_Kind, p_Name, p_Name, 0, null, false) { IsMounted = p_Kind is not (ExplorerRowKind.Superbundle or ExplorerRowKind.Bundle) || s_Session.IsMounted(p_Name, p_Kind == ExplorerRowKind.Superbundle ? MountKind.Superbundle : MountKind.Bundle) });
                    else
                        s_Extra++;
                }

                if (s_Bundles)
                {
                    foreach (var s_Superbundle in s_Session.Assets.Superbundles)
                    {
                        Add(ExplorerRowKind.Superbundle, s_Superbundle);
                        foreach (var s_Bundle in s_Session.Assets.BundlesIn(s_Superbundle))
                            Add(ExplorerRowKind.Bundle, s_Bundle);
                    }
                }

                if (s_Partitions)
                    foreach (var s_Pair in s_Session.Assets.Partitions)
                        Add(ExplorerRowKind.Partition, s_Pair.Key);
                if (s_Resources)
                    foreach (var s_Pair in s_Session.Assets.Resources)
                        Add(ExplorerRowKind.Resource, s_Pair.Key);
                if (s_Chunks)
                    foreach (var s_Pair in s_Session.Assets.Chunks)
                        Add(ExplorerRowKind.Chunk, s_Pair.Key.ToString());

                s_Found.Sort((p_A, p_B) => p_A.Kind != p_B.Kind ? p_A.Kind.CompareTo(p_B.Kind) : string.Compare(p_A.Name, p_B.Name, StringComparison.OrdinalIgnoreCase));
                return (s_Found, s_Extra);
            }, s_Cancel.Token);

            if (s_Cancel.IsCancellationRequested || s_Session != m_Session)
                return;

            if (s_Rows.Count == 0)
                s_Rows.Add(Message("No matches among mounted assets and bundle names"));
            if (s_More > 0)
                s_Rows.Add(Message($"{Count(s_More)} more matches: refine the search"));

            Rows.ReplaceAll(s_Rows);
        }
        catch (OperationCanceledException)
        {
        }
    }

    // ---- Mounting ----

    private async Task<bool> MountAsync(ExplorerRow p_Row, Func<Task> p_Mount)
    {
        p_Row.IsBusy = true;
        MountStatus = $"Mounting {p_Row.Name}…";
        try
        {
            await p_Mount();
            return true;
        }
        catch (Exception s_Ex) when (s_Ex is not OperationCanceledException)
        {
            MountStatus = $"Couldn't mount {p_Row.Name}: {s_Ex.Message}";
            return false;
        }
        finally
        {
            p_Row.IsBusy = false;
            if (!MountStatus!.StartsWith("Couldn't", StringComparison.Ordinal))
                UpdateMountStatus();
        }
    }

    /// <summary>
    /// Called on the mounting thread, maybe thousands of times during Mount All: queue it, and
    /// update the rows a little later on the UI thread, all at once.
    /// </summary>
    private void OnMounted(object? p_Sender, MountedEventArgs p_Args)
    {
        m_PendingMounts.Enqueue(p_Args);
        if (Interlocked.Exchange(ref m_FlushScheduled, 1) == 0)
            _ = Task.Delay(150).ContinueWith(_ => m_Ui.Post(_ => FlushMounts(), null), TaskScheduler.Default);
    }

    private void FlushMounts()
    {
        Interlocked.Exchange(ref m_FlushScheduled, 0);
        var s_Any = false;

        while (m_PendingMounts.TryDequeue(out var s_Mount))
        {
            s_Any = true;
            if (!m_ContainerRows.TryGetValue(s_Mount.Name, out var s_Row))
                continue;

            s_Row.IsMounted = true;
            if (s_Mount.Kind == MountKind.Superbundle && s_Row.IsExpanded)
            {
                // Its bundles' manifests are known now: show their counts.
                var s_Index = Rows.IndexOf(s_Row);
                for (var i = s_Index + 1; i < Rows.Count && Rows[i].Depth > s_Row.Depth; i++)
                {
                    if (Rows[i].Kind == ExplorerRowKind.Bundle)
                        Rows[i].Detail = BundleDetail(Rows[i].Name);
                }
            }
        }

        if (!s_Any)
            return;

        m_FoldersStale = true;
        UpdateMountStatus();
        if (View == ExplorerView.Folders && !IsSearching)
            _ = BuildFoldersAsync();
    }

    private void UpdateMountStatus()
    {
        if (m_Session is null)
        {
            MountStatus = null;
            return;
        }

        var s_Mounted = m_Session.Mounter.GetMountedBundles().Count();
        MountStatus = m_TotalBundles >= 0
            ? $"{Count(s_Mounted)} / {Count(m_TotalBundles)} bundles mounted · {Count(m_Session.Assets.Partitions.Count)} partitions"
            : $"{Count(s_Mounted)} bundles mounted · {Count(m_Session.Assets.Partitions.Count)} partitions";
    }

    private async Task CountBundlesAsync(GameSession p_Session)
    {
        var s_Total = await Task.Run(() => p_Session.Assets.Superbundles.Sum(p_Sb => p_Session.Assets.BundlesIn(p_Sb).Count()));
        if (p_Session != m_Session)
            return;

        m_TotalBundles = s_Total;
        UpdateMountStatus();
    }

    private async Task FillSuperbundleCountsAsync(IReadOnlyList<ExplorerRow> p_Rows)
    {
        var s_Session = m_Session!;
        var s_Details = await Task.Run(() => p_Rows.Select(p_R =>
        {
            var s_Counts = s_Session.Assets.CountsOfSuperbundle(p_R.Name);
            return $"{Count(s_Counts.Bundles)} bundles" + (s_Counts.Chunks > 0 ? $" · {Count(s_Counts.Chunks)} chunks" : "");
        }).ToArray());

        if (s_Session != m_Session)
            return;

        for (var i = 0; i < p_Rows.Count; i++)
            p_Rows[i].Detail = s_Details[i];
    }

    // ---- Status and helpers ----

    /// <summary>Counts are known once the bundle's superbundle has been mounted (its bundle manifests read).</summary>
    private string? BundleDetail(string p_Bundle)
    {
        var s_Superbundle = m_Session!.Assets.SuperbundleOf(p_Bundle);
        if (s_Superbundle is null || !m_Session.IsMounted(s_Superbundle, MountKind.Superbundle))
            return null;

        var s_Counts = m_Session.Assets.CountsOf(p_Bundle);
        return $"{Count(s_Counts.Partitions)} partitions · {Count(s_Counts.Resources)} resources · {Count(s_Counts.Chunks)} chunks";
    }

    private string? Describe(ExplorerRow? p_Row)
    {
        if (p_Row is null || m_Session is null)
            return null;

        var s_Mounter = m_Session.Mounter;
        return p_Row.Kind switch
        {
            ExplorerRowKind.Superbundle => $"Superbundle · {p_Row.Detail} · {(p_Row.IsMounted ? "mounted" : "not mounted")}",
            ExplorerRowKind.Bundle => $"Bundle · {p_Row.Detail ?? "contents known once its superbundle is mounted"} · {(p_Row.IsMounted ? "mounted" : "not mounted")}",
            ExplorerRowKind.Partition when s_Mounter.TryGetPartition(p_Row.Name, out var s_Partition) => $"Partition · {Variants(s_Partition.Variants)}",
            ExplorerRowKind.Resource when s_Mounter.TryGetResource(p_Row.Name, out var s_Resource) => $"{s_Resource.FirstVariant.GetResourceType()} resource · {Variants(s_Resource.Variants)}",
            ExplorerRowKind.Chunk when Guid.TryParse(p_Row.Name, out var s_Id) && s_Mounter.TryGetChunk(new RimeLib.Frostbite.Core.GUID(s_Id), out var s_Chunk) => $"Chunk · {Variants(s_Chunk.Variants)}",
            ExplorerRowKind.Partition or ExplorerRowKind.Resource or ExplorerRowKind.Chunk => $"{p_Row.Kind} · not mounted",
            ExplorerRowKind.Folder or ExplorerRowKind.Group => $"{p_Row.Label} · {p_Row.Detail}",
            _ => null,
        };
    }

    private static string Variants<T>(IEnumerable<T> p_Variants) where T : IObjectVariant
    {
        var s_Variants = p_Variants.ToArray();
        var s_Bundles = s_Variants.Select(p_V => p_V.GetContainedBundle() ?? p_V.GetContainedSuperbundle()).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        return $"{s_Variants.Length} variant{(s_Variants.Length == 1 ? "" : "s")} in {s_Bundles} bundle{(s_Bundles == 1 ? "" : "s")}";
    }

    private static (ExplorerRowKind, string, string?, string?) KeyOf(ExplorerRow p_Row) => (p_Row.Kind, p_Row.Name, p_Row.Bundle, p_Row.Group);

    private static ExplorerRow Message(string p_Text, int p_Depth = 0) => new(ExplorerRowKind.Message, p_Text, p_Text, p_Depth, null, false);

    private static string LastPart(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];

    private static string Count(int p_Count) => p_Count.ToString("N0", CultureInfo.CurrentCulture);
}
