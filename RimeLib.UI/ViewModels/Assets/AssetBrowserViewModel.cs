using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Content.Mounting;
using RimeLib.Editor.Assets;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.UI.ViewModels.Explorer;

namespace RimeLib.UI.ViewModels.Assets;

public enum AssetSortColumn
{
    Name,
    Kind,
    Type,
    Game,
    Path,
    Bundles,
}

/// <summary>
/// The asset browser: a flat, searchable list (or thumbnail grid) of the mounted partitions,
/// resources and chunks of the current game, or of every game in the project. Searches with
/// <see cref="AssetQuery"/>; the kind toggles write their filter into the search text.
/// </summary>
public sealed partial class AssetBrowserViewModel : Tool
{
    private const int c_MaxResults = 100_000;

    private readonly SynchronizationContext m_Ui;
    private readonly HashSet<GameSession> m_Sessions = new();

    private Project? m_Project;
    private CancellationTokenSource? m_Search;
    private int m_RefreshScheduled;
    private bool m_SyncingKinds;
    private List<AssetEntry> m_All = new();
    private AssetEntry? m_Highlighted;

    public AssetBrowserViewModel()
    {
        m_Ui = SynchronizationContext.Current ?? new SynchronizationContext();
        Id = "AssetBrowser";
        Title = "Asset Browser";
        CanClose = true; // hides it (see DockFactory)

        Columns = [NameColumn, KindColumn, TypeColumn, GameColumn, BundlesColumn, SizeColumn, PathColumn];
        foreach (var s_Column in Columns)
            s_Column.PropertyChanged += (_, p_Args) =>
            {
                if (p_Args.PropertyName == nameof(AssetColumn.IsShown))
                    ColumnsChanged?.Invoke(this, EventArgs.Empty);
            };
        UpdateHeaders();
    }

    public BulkObservableCollection<AssetEntry> Results { get; } = new();

    /// <summary>The thumbnail grid: <see cref="Results"/> in lines of <see cref="GridColumns"/>.</summary>
    public BulkObservableCollection<AssetGridRow> GridRows { get; } = new();

    /// <summary>The game searched when <see cref="AllGames"/> is off: the one whose explorer is active.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScopeText))]
    public partial ProjectGameEntry? CurrentGame { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScopeText))]
    public partial bool AllGames { get; set; }

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial bool ShowPartitions { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowResources { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowChunks { get; set; } = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsListView))]
    public partial bool IsGridView { get; set; }

    public bool IsListView
    {
        get => !IsGridView;
        set => IsGridView = !value;
    }

    /// <summary>Tiles across the grid; set by the view from its width.</summary>
    [ObservableProperty]
    public partial int GridColumns { get; set; } = 1;

    [ObservableProperty]
    public partial AssetEntry? SelectedEntry { get; set; }

    [ObservableProperty]
    public partial AssetSortColumn SortColumn { get; set; }

    [ObservableProperty]
    public partial bool SortDescending { get; set; }

    // The list's columns, in order. Widths are shared by the header (resized with its splitters) and every row.
    public AssetColumn NameColumn { get; } = new("Name", "Name", AssetSortColumn.Name, 260, 60, p_CanHide: false);
    public AssetColumn KindColumn { get; } = new("Kind", "Kind", AssetSortColumn.Kind, 70, 40);
    public AssetColumn TypeColumn { get; } = new("Type", "Type", AssetSortColumn.Type, 120, 40);
    public AssetColumn GameColumn { get; } = new("Game", "Game", AssetSortColumn.Game, 110, 40);
    public AssetColumn BundlesColumn { get; } = new("Bundles", "Bundles", AssetSortColumn.Bundles, 60, 40);
    public AssetColumn SizeColumn { get; } = new("Size", "Size", null, 70, 40);
    public AssetColumn PathColumn { get; } = new("Path", "Path", AssetSortColumn.Path, 0, 60, p_IsFill: true);

    public IReadOnlyList<AssetColumn> Columns { get; }

    /// <summary>A column was shown or hidden.</summary>
    public event EventHandler? ColumnsChanged;

    /// <summary>The keys of the hidden columns, for the settings.</summary>
    public IReadOnlyList<string> HiddenColumns
    {
        get => Columns.Where(p_C => !p_C.IsShown).Select(p_C => p_C.Key).ToList();
        set
        {
            foreach (var s_Column in Columns)
                s_Column.IsShown = !s_Column.CanHide || !value.Contains(s_Column.Key, StringComparer.OrdinalIgnoreCase);
        }
    }

    [RelayCommand]
    private void ShowAllColumns()
    {
        foreach (var s_Column in Columns)
            s_Column.IsShown = true;
    }

    partial void OnSortColumnChanged(AssetSortColumn value) => UpdateHeaders();

    partial void OnSortDescendingChanged(bool value) => UpdateHeaders();

    /// <summary>Puts an arrow on the sorted column's header.</summary>
    private void UpdateHeaders()
    {
        foreach (var s_Column in Columns)
            s_Column.Header = s_Column.Sort == SortColumn ? $"{s_Column.Title} {(SortDescending ? "▼" : "▲")}" : s_Column.Title;
    }

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>The bottom bar's left side: the selected asset, or the query's problems.</summary>
    [ObservableProperty]
    public partial string? SelectionStatus { get; set; }

    /// <summary>The bottom bar's right side: how many results, from where.</summary>
    [ObservableProperty]
    public partial string? ResultStatus { get; set; }

    /// <summary>Shown over the list when it's empty.</summary>
    [ObservableProperty]
    public partial string? EmptyText { get; set; } = "Open a project and add a game to browse its assets";

    public string ScopeText => AllGames ? "All games" : CurrentGame?.Game.Name ?? "No game";

    /// <summary>An asset was opened (double-click / Enter).</summary>
    public event EventHandler<AssetEntry>? OpenRequested;

    /// <summary>Follows a project's games and their mounts; none to clear.</summary>
    public void SetProject(Project? p_Project)
    {
        if (m_Project is not null)
        {
            m_Project.GameAdded -= OnGamesChanged;
            m_Project.GameRemoved -= OnGamesChanged;
            m_Project.GameChanged -= OnGamesChanged;
        }

        m_Project = p_Project;
        CurrentGame = p_Project?.Games.FirstOrDefault();

        if (p_Project is not null)
        {
            p_Project.GameAdded += OnGamesChanged;
            p_Project.GameRemoved += OnGamesChanged;
            p_Project.GameChanged += OnGamesChanged;
        }

        UpdateSessions();
        Search();
    }

    [RelayCommand]
    private void Open(AssetEntry? p_Entry)
    {
        if (p_Entry is not null)
            OpenRequested?.Invoke(this, p_Entry);
    }

    [RelayCommand]
    private void Select(AssetEntry? p_Entry) => SelectedEntry = p_Entry;

    [RelayCommand]
    private void ClearSearch() => SearchText = "";

    /// <summary>A column header was clicked: sort by it, or reverse the sort if it already is.</summary>
    [RelayCommand]
    private void Sort(AssetSortColumn p_Column)
    {
        if (SortColumn == p_Column)
            SortDescending = !SortDescending;
        else
            (SortColumn, SortDescending) = (p_Column, false);

        _ = SortAsync();
    }

    partial void OnCurrentGameChanged(ProjectGameEntry? value)
    {
        if (!AllGames)
            Search();
    }

    partial void OnAllGamesChanged(bool value) => Search();

    partial void OnSearchTextChanged(string value)
    {
        // Keep the toggles in step with the kind: filters typed in the box.
        var s_Kinds = AssetQuery.Parse(value).Kinds;
        m_SyncingKinds = true;
        ShowPartitions = s_Kinds.HasFlag(AssetKinds.Partition);
        ShowResources = s_Kinds.HasFlag(AssetKinds.Resource);
        ShowChunks = s_Kinds.HasFlag(AssetKinds.Chunk);
        m_SyncingKinds = false;

        Search();
    }

    partial void OnShowPartitionsChanged(bool value) => WriteKinds();

    partial void OnShowResourcesChanged(bool value) => WriteKinds();

    partial void OnShowChunksChanged(bool value) => WriteKinds();

    partial void OnIsGridViewChanged(bool value) => RebuildGrid();

    partial void OnGridColumnsChanged(int value) => RebuildGrid();

    partial void OnSelectedEntryChanged(AssetEntry? value)
    {
        if (m_Highlighted is not null)
            m_Highlighted.IsSelected = false;
        m_Highlighted = value;
        if (value is not null)
            value.IsSelected = true;
        SelectionStatus = Describe(value);
    }

    /// <summary>A kind toggle changed: write the kinds into the search text, which searches again.</summary>
    private void WriteKinds()
    {
        if (m_SyncingKinds)
            return;

        var s_Kinds = (ShowPartitions ? AssetKinds.Partition : 0) | (ShowResources ? AssetKinds.Resource : 0) | (ShowChunks ? AssetKinds.Chunk : 0);
        SearchText = AssetQuery.WithKinds(SearchText, s_Kinds);
    }

    private void OnGamesChanged(object? p_Sender, ProjectGameEntry p_Entry) => m_Ui.Post(_ =>
    {
        if (m_Project is null)
            return;

        if (CurrentGame is null || !m_Project.Games.Contains(CurrentGame))
            CurrentGame = m_Project.Games.FirstOrDefault();

        UpdateSessions();
        Search();
    }, null);

    /// <summary>Listens to the mounts of every open session in the project.</summary>
    private void UpdateSessions()
    {
        var s_Open = m_Project?.Games.Select(p_E => p_E.Session).OfType<GameSession>().Where(p_S => !p_S.IsClosed).ToHashSet() ?? [];

        foreach (var s_Gone in m_Sessions.Except(s_Open).ToList())
        {
            s_Gone.Mounted -= OnMounted;
            m_Sessions.Remove(s_Gone);
        }

        foreach (var s_New in s_Open.Except(m_Sessions).ToList())
        {
            s_New.Mounted += OnMounted;
            m_Sessions.Add(s_New);
        }
    }

    /// <summary>On the mounting thread, maybe thousands of times: search again once things settle.</summary>
    private void OnMounted(object? p_Sender, MountedEventArgs p_Args)
    {
        if (Interlocked.Exchange(ref m_RefreshScheduled, 1) == 0)
            _ = Task.Delay(1000).ContinueWith(_ => m_Ui.Post(_ =>
            {
                Interlocked.Exchange(ref m_RefreshScheduled, 0);
                Search(false);
            }, null), TaskScheduler.Default);
    }

    // ---- Searching ----

    private void Search(bool p_Debounce = true)
    {
        m_Search?.Cancel();
        var s_Cancel = m_Search = new CancellationTokenSource();
        _ = SearchAsync(s_Cancel, p_Debounce);
    }

    private async Task SearchAsync(CancellationTokenSource p_Cancel, bool p_Debounce)
    {
        var s_Query = AssetQuery.Parse(SearchText);
        var s_Games = GamesToSearch(s_Query);
        if (s_Games.Count == 0)
        {
            IsBusy = false;
            Show([], 0, s_Query, s_Games);
            return;
        }

        try
        {
            IsBusy = true;
            if (p_Debounce)
                await Task.Delay(200, p_Cancel.Token); // wait for typing to pause

            var (s_Column, s_Descending) = (SortColumn, SortDescending);
            var (s_Found, s_More) = await Task.Run(() =>
            {
                var s_List = new List<AssetEntry>();
                var s_Extra = 0;
                foreach (var s_Game in s_Games)
                    Collect(s_Game, s_Query, s_List, ref s_Extra, p_Cancel.Token);

                s_List.Sort(Comparer(s_Column, s_Descending));
                return (s_List, s_Extra);
            }, p_Cancel.Token);

            if (p_Cancel == m_Search)
                Show(s_Found, s_More, s_Query, s_Games);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (p_Cancel == m_Search)
                IsBusy = false;
        }
    }

    /// <summary>The games a query covers: those its <c>game:</c> filters name, or the current game, or all.</summary>
    private List<ProjectGameEntry> GamesToSearch(AssetQuery p_Query)
    {
        if (m_Project is null)
            return [];

        IEnumerable<ProjectGameEntry> s_Games = p_Query.HasGameFilter || AllGames
            ? m_Project.Games.Where(p_E => p_Query.MatchesGame(p_E.Game.Name, p_E.Game.Alias))
            : CurrentGame is null ? [] : [CurrentGame];

        return s_Games.Where(p_E => p_E.Session is { IsClosed: false }).ToList();
    }

    private void Collect(ProjectGameEntry p_Game, AssetQuery p_Query, List<AssetEntry> p_Into, ref int p_Extra, CancellationToken p_Cancel)
    {
        var s_Assets = p_Game.Session!.Assets;

        if (p_Query.Kinds.HasFlag(AssetKinds.Partition))
        {
            foreach (var (s_Name, s_Object) in s_Assets.Partitions)
            {
                p_Cancel.ThrowIfCancellationRequested();
                if (p_Query.Matches(AssetKinds.Partition, s_Name, null))
                    Add(p_Game, p_Query, AssetKinds.Partition, s_Name, null, s_Object.Variants, s_Object.FirstVariant, p_Into, ref p_Extra);
            }
        }

        if (p_Query.Kinds.HasFlag(AssetKinds.Resource))
        {
            foreach (var (s_Name, s_Object) in s_Assets.Resources)
            {
                p_Cancel.ThrowIfCancellationRequested();
                var s_Type = s_Object.FirstVariant.GetResourceType().ToString();
                if (p_Query.Matches(AssetKinds.Resource, s_Name, s_Type))
                    Add(p_Game, p_Query, AssetKinds.Resource, s_Name, s_Type, s_Object.Variants, s_Object.FirstVariant, p_Into, ref p_Extra);
            }
        }

        if (p_Query.Kinds.HasFlag(AssetKinds.Chunk))
        {
            foreach (var (s_Id, s_Object) in s_Assets.Chunks)
            {
                p_Cancel.ThrowIfCancellationRequested();
                var s_Name = s_Id.ToString();
                if (p_Query.Matches(AssetKinds.Chunk, s_Name, null))
                    Add(p_Game, p_Query, AssetKinds.Chunk, s_Name, null, s_Object.Variants, s_Object.FirstVariant, p_Into, ref p_Extra);
            }
        }
    }

    private void Add<T>(ProjectGameEntry p_Game, AssetQuery p_Query, AssetKinds p_Kind, string p_Name, string? p_Type,
        IEnumerable<T> p_Variants, T p_First, List<AssetEntry> p_Into, ref int p_Extra) where T : IObjectVariant
    {
        var s_Bundles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Variant in p_Variants)
            s_Bundles.Add(s_Variant.GetContainedBundle() ?? s_Variant.GetContainedSuperbundle());

        if (!p_Query.MatchesBundles(s_Bundles))
            return;

        if (p_Into.Count < c_MaxResults)
            p_Into.Add(new AssetEntry(p_Game, p_Kind, p_Name, p_Type, p_First, s_Bundles.Count, m_Ui));
        else
            p_Extra++;
    }

    private void Show(List<AssetEntry> p_Found, int p_More, AssetQuery p_Query, List<ProjectGameEntry> p_Games)
    {
        var s_Selected = SelectedEntry;
        m_All = p_Found;
        Results.ReplaceAll(p_Found);
        RebuildGrid();
        SelectedEntry = s_Selected is null ? null : p_Found.FirstOrDefault(p_E => p_E.Game == s_Selected.Game && p_E.Kind == s_Selected.Kind && p_E.Name == s_Selected.Name);

        var s_Where = p_Games.Count == 1 ? p_Games[0].Game.Name : $"{p_Games.Count} games";
        ResultStatus = p_Games.Count == 0 ? null : $"{Count(p_Found.Count)}{(p_More > 0 ? $" of {Count(p_Found.Count + p_More)}" : "")} assets · {s_Where}";

        EmptyText = p_Found.Count > 0 ? null
            : m_Project is null ? "Open a project and add a game to browse its assets"
            : p_Games.Count == 0 ? (p_Query.HasGameFilter ? "No open game matches the game: filter" : "No open game to browse")
            : p_Query.IsEmpty ? "Nothing mounted yet: mount bundles from the Game Explorer"
            : "No mounted assets match";

        if (SelectedEntry is null)
            SelectionStatus = p_Query.Problems.Count > 0
                ? "Ignored: " + string.Join("; ", p_Query.Problems)
                : p_More > 0 ? $"Showing the first {Count(c_MaxResults)}: refine the search to see the rest" : null;
    }

    private async Task SortAsync()
    {
        var s_List = m_All.ToList();
        var s_Comparer = Comparer(SortColumn, SortDescending);
        await Task.Run(() => s_List.Sort(s_Comparer));

        m_All = s_List;
        Results.ReplaceAll(s_List);
        RebuildGrid();
    }

    private static Comparison<AssetEntry> Comparer(AssetSortColumn p_Column, bool p_Descending)
    {
        static int Text(string? p_A, string? p_B) => string.Compare(p_A, p_B, StringComparison.OrdinalIgnoreCase);

        Comparison<AssetEntry> s_By = p_Column switch
        {
            AssetSortColumn.Kind => (p_A, p_B) => p_A.Kind.CompareTo(p_B.Kind),
            AssetSortColumn.Type => (p_A, p_B) => Text(p_A.Type, p_B.Type),
            AssetSortColumn.Game => (p_A, p_B) => Text(p_A.GameName, p_B.GameName),
            AssetSortColumn.Path => (p_A, p_B) => Text(p_A.Folder, p_B.Folder),
            AssetSortColumn.Bundles => (p_A, p_B) => p_A.Bundles.CompareTo(p_B.Bundles),
            _ => (p_A, p_B) => Text(p_A.Label, p_B.Label),
        };

        return (p_A, p_B) =>
        {
            var s_Order = s_By(p_A, p_B);
            if (s_Order == 0)
                s_Order = Text(p_A.Name, p_B.Name);
            return p_Descending ? -s_Order : s_Order;
        };
    }

    private void RebuildGrid()
    {
        if (!IsGridView)
        {
            GridRows.ReplaceAll([]);
            return;
        }

        var s_Columns = System.Math.Max(1, GridColumns);
        var s_Rows = new List<AssetGridRow>((m_All.Count + s_Columns - 1) / s_Columns);
        for (var i = 0; i < m_All.Count; i += s_Columns)
            s_Rows.Add(new AssetGridRow(m_All.GetRange(i, System.Math.Min(s_Columns, m_All.Count - i)).ToArray()));
        GridRows.ReplaceAll(s_Rows);
    }

    private static string? Describe(AssetEntry? p_Entry) => p_Entry is null
        ? null
        : $"{p_Entry.KindName}{(p_Entry.Type is null ? "" : $" · {p_Entry.Type}")} · {p_Entry.GameName} · in {p_Entry.Bundles} bundle{(p_Entry.Bundles == 1 ? "" : "s")} · {p_Entry.Name}";

    private static string Count(int p_Count) => p_Count.ToString("N0", CultureInfo.CurrentCulture);
}
