using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.Modding;
using RimeLib.UI.ViewModels.Dialogs;

namespace RimeLib.UI.ViewModels.Changes;

public enum ChangeNodeKind
{
    Game,
    Group,
    Asset,
    Entry,
    /// <summary>A heading: added and removed assets, or saved changes not opened yet.</summary>
    Section,
}

/// <summary>A row of the Pending Changes tree.</summary>
public sealed partial class ChangeNode : ObservableObject
{
    public required ChangeNodeKind Kind { get; init; }

    /// <summary>Identifies the row across refreshes (to keep it expanded).</summary>
    public required string Key { get; init; }

    public required string Text { get; init; }

    public string Detail { get; init; } = "";

    public ProjectGameEntry? Game { get; init; }

    public string? Group { get; init; }

    public string? Asset { get; init; }

    public ChangeEntry? Entry { get; init; }

    /// <summary>Not in effect: it conflicted when the project was opened.</summary>
    public bool IsConflict { get; init; }

    public bool IsUnsaved { get; init; }

    /// <summary>A partition the project adds (it can be placed in a bundle of the level).</summary>
    public bool IsAddedAsset { get; init; }

    /// <summary>A warning to show on the row (a different game build).</summary>
    public string? Warning { get; init; }

    public ObservableCollection<ChangeNode> Children { get; } = new();

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    public bool CanRevert => Kind is ChangeNodeKind.Entry or ChangeNodeKind.Asset or ChangeNodeKind.Group;

    public bool CanMove => Kind is ChangeNodeKind.Entry or ChangeNodeKind.Asset or ChangeNodeKind.Group;

    public bool CanOpen => Asset is not null && Kind is ChangeNodeKind.Asset or ChangeNodeKind.Entry;

    public bool CanPlace => IsAddedAsset;
}

/// <summary>
/// Window → Pending Changes: everything the project changes, in every open game, by change group (phase 5). Assets
/// show their entries; unsaved ones are marked, and entries that conflicted on open (not in effect) are flagged.
/// Entries, assets and groups can be reverted, or moved to the active group; each is one undoable step.
/// </summary>
public sealed partial class PendingChangesViewModel : Tool
{
    private readonly SynchronizationContext m_Ui;
    private readonly HashSet<string> m_Expanded = new(StringComparer.Ordinal);
    private readonly List<GameSession> m_Watched = new();
    private Project? m_Project;
    private int m_RefreshQueued;

    public PendingChangesViewModel()
    {
        Id = "PendingChanges";
        Title = "Pending Changes";
        CanClose = true;
        m_Ui = SynchronizationContext.Current ?? new SynchronizationContext();
    }

    public IDialogService? Dialogs { get; set; }

    public ObservableCollection<ChangeNode> Nodes { get; } = new();

    public ObservableCollection<string> Groups { get; } = new();

    [ObservableProperty]
    public partial string? ActiveGroup { get; set; }

    [ObservableProperty]
    public partial string NewGroupName { get; set; } = "";

    [ObservableProperty]
    public partial ChangeNode? SelectedNode { get; set; }

    [ObservableProperty]
    public partial string Summary { get; set; } = "No project open";

    /// <summary>Asks to open a partition (to see a change in place).</summary>
    public event EventHandler<(ProjectGameEntry Game, string Partition)>? OpenRequested;

    /// <summary>An action edited a game: Undo should act on it.</summary>
    public event EventHandler<GameSession>? Edited;

    public void SetProject(Project? p_Project)
    {
        if (m_Project is not null)
        {
            m_Project.GameChanged -= OnProjectChanged;
            m_Project.GameAdded -= OnProjectChanged;
            m_Project.GameRemoved -= OnProjectChanged;
            m_Project.GroupsChanged -= OnGroupsChanged;
        }

        m_Project = p_Project;
        if (p_Project is not null)
        {
            p_Project.GameChanged += OnProjectChanged;
            p_Project.GameAdded += OnProjectChanged;
            p_Project.GameRemoved += OnProjectChanged;
            p_Project.GroupsChanged += OnGroupsChanged;
        }

        RefreshGroups();
        Refresh();
    }

    partial void OnActiveGroupChanged(string? value)
    {
        if (value is not null && m_Project is { } s_Project && s_Project.ActiveGroup != value)
            s_Project.SetActiveGroup(value);
    }

    private void OnGroupsChanged(object? p_Sender, EventArgs p_Args) => m_Ui.Post(_ =>
    {
        RefreshGroups();
        Refresh();
    }, null);

    private void OnProjectChanged(object? p_Sender, ProjectGameEntry p_Entry) => QueueRefresh();

    private void OnLogChanged(object? p_Sender, AssetKey p_Asset) => QueueRefresh();

    private void OnHistoryChanged(object? p_Sender, EventArgs p_Args) => QueueRefresh();

    // Changes come in bursts (a level load applies many partitions' entries, off the UI thread): refresh once per burst.
    private void QueueRefresh()
    {
        if (Interlocked.Exchange(ref m_RefreshQueued, 1) == 0)
            m_Ui.Post(_ =>
            {
                Interlocked.Exchange(ref m_RefreshQueued, 0);
                Refresh();
            }, null);
    }

    private void RefreshGroups()
    {
        Groups.Clear();
        if (m_Project is { } s_Project)
        {
            foreach (var s_Group in s_Project.File.Groups)
                Groups.Add(s_Group.Name);
        }

        ActiveGroup = m_Project?.ActiveGroup;
    }

    private void Watch()
    {
        var s_Sessions = m_Project?.Games.Select(p_G => p_G.Session).OfType<GameSession>().Where(p_S => !p_S.IsClosed).ToList() ?? [];
        foreach (var s_Old in m_Watched.Except(s_Sessions).ToList())
        {
            s_Old.History.Log.Changed -= OnLogChanged;
            s_Old.History.Changed -= OnHistoryChanged;
            m_Watched.Remove(s_Old);
        }

        foreach (var s_New in s_Sessions.Except(m_Watched).ToList())
        {
            s_New.History.Log.Changed += OnLogChanged;
            s_New.History.Changed += OnHistoryChanged;
            m_Watched.Add(s_New);
        }
    }

    /// <summary>Builds the tree again, keeping expanded rows expanded.</summary>
    public void Refresh()
    {
        foreach (var s_Node in Flatten(Nodes).Where(p_N => p_N.IsExpanded))
            m_Expanded.Add(s_Node.Key);
        foreach (var s_Node in Flatten(Nodes).Where(p_N => !p_N.IsExpanded))
            m_Expanded.Remove(s_Node.Key);

        Watch();
        Nodes.Clear();
        if (m_Project is not { } s_Project)
        {
            Summary = "No project open";
            return;
        }

        int s_Assets = 0, s_Unsaved = 0, s_Conflicts = 0;
        foreach (var s_Game in s_Project.Games)
        {
            if (s_Game.Session is not { IsClosed: false } s_Session)
                continue;

            var s_GameNode = GameNode(s_Game, s_Session, ref s_Assets, ref s_Unsaved, ref s_Conflicts);
            Nodes.Add(s_GameNode);
        }

        foreach (var s_Node in Flatten(Nodes))
            s_Node.IsExpanded = m_Expanded.Contains(s_Node.Key) || s_Node.Kind == ChangeNodeKind.Game;

        Summary = s_Assets == 0
            ? "No changes"
            : $"{s_Assets:N0} changed asset{(s_Assets == 1 ? "" : "s")}" +
              (s_Unsaved > 0 ? $", {s_Unsaved:N0} unsaved" : "") +
              (s_Conflicts > 0 ? $", {s_Conflicts:N0} conflict{(s_Conflicts == 1 ? "" : "s")}" : "");
    }

    private ChangeNode GameNode(ProjectGameEntry p_Game, GameSession p_Session, ref int p_Assets, ref int p_Unsaved, ref int p_Conflicts)
    {
        var s_Log = p_Session.History.Log;
        var s_Tracker = p_Session.History.Tracker;
        var s_Patched = s_Log.PatchedAssets.Where(p_A => p_A.Kind == RimeLib.Editor.Assets.AssetKinds.Partition).ToList();
        var s_Key = "g:" + p_Game.Game.Alias;

        var s_Node = new ChangeNode
        {
            Kind = ChangeNodeKind.Game,
            Key = s_Key,
            Text = p_Game.Game.Name,
            Game = p_Game,
            Detail = $"{s_Patched.Count:N0} changed",
            Warning = p_Game.IsDifferentBuild
                ? "This isn't the game build the changes were made on. They still apply; any that no longer match are listed as conflicts."
                : null,
        };

        // By group: the assets with entries in it, and the assets it adds or removes.
        var s_ByGroup = new SortedDictionary<string, List<(AssetKey Asset, List<ChangeEntry> Entries)>>(StringComparer.OrdinalIgnoreCase);
        var s_WholeByGroup = new Dictionary<string, List<(AssetKey Asset, AssetChangeState State, bool Unsaved)>>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Asset in s_Patched)
        {
            p_Assets++;
            var s_Unsaved = s_Tracker.IsUnsaved(s_Asset);
            if (s_Unsaved)
                p_Unsaved++;

            var s_State = s_Log.StateOf(s_Asset);
            if (s_State != AssetChangeState.Game)
            {
                var s_AssetGroup = s_Log.GroupOf(s_Asset) ?? "";
                if (!s_WholeByGroup.TryGetValue(s_AssetGroup, out var s_Whole))
                    s_WholeByGroup[s_AssetGroup] = s_Whole = new();
                s_Whole.Add((s_Asset, s_State, s_Unsaved));
                if (!s_ByGroup.ContainsKey(s_AssetGroup))
                    s_ByGroup[s_AssetGroup] = new();
                continue;
            }

            foreach (var s_Group in s_Log.EntriesOf(s_Asset).GroupBy(p_E => p_E.Group))
            {
                if (!s_ByGroup.TryGetValue(s_Group.Key, out var s_List))
                    s_ByGroup[s_Group.Key] = s_List = new();
                s_List.Add((s_Asset, s_Group.ToList()));
            }
        }

        foreach (var (s_Group, s_Assets) in s_ByGroup)
        {
            var s_GroupKey = $"{s_Key}/{s_Group}";
            var s_WholeAssets = s_WholeByGroup.GetValueOrDefault(s_Group) ?? [];
            var s_GroupNode = new ChangeNode
            {
                Kind = ChangeNodeKind.Group,
                Key = s_GroupKey,
                Text = s_Group + (s_Group == m_Project!.ActiveGroup ? "  (active)" : ""),
                Detail = $"{s_Assets.Sum(p_A => p_A.Entries.Count):N0} changes in {s_Assets.Count:N0} assets"
                         + (s_WholeAssets.Count > 0 ? $", {s_WholeAssets.Count:N0} added or removed" : ""),
                Game = p_Game,
                Group = s_Group,
            };

            foreach (var (s_Asset, s_State, s_Unsaved) in s_WholeAssets)
            {
                s_GroupNode.Children.Add(new ChangeNode
                {
                    Kind = ChangeNodeKind.Asset,
                    Key = $"{s_GroupKey}/w/{s_Asset.Name}",
                    Text = s_Asset.Name,
                    Detail = s_State == AssetChangeState.Added
                        ? "added, " + (p_Session.AddedBundleOf(s_Asset.Name) is { } s_Bundle ? $"in {s_Bundle}" : "in the level's main bundle")
                        : "removed",
                    Game = p_Game,
                    Group = s_Group,
                    Asset = s_Asset.Name,
                    IsUnsaved = s_Unsaved,
                    IsAddedAsset = s_State == AssetChangeState.Added,
                });
            }

            foreach (var (s_Asset, s_Entries) in s_Assets)
            {
                var s_Conflicts = s_Entries.Count(s_Log.IsFixed);
                p_Conflicts += s_Conflicts;
                var s_AssetNode = new ChangeNode
                {
                    Kind = ChangeNodeKind.Asset,
                    Key = $"{s_GroupKey}/{s_Asset.Name}",
                    Text = s_Asset.Name,
                    Detail = $"{s_Entries.Count:N0} change{(s_Entries.Count == 1 ? "" : "s")}" + (s_Conflicts > 0 ? $", {s_Conflicts} conflict{(s_Conflicts == 1 ? "" : "s")}" : ""),
                    Game = p_Game,
                    Group = s_Group,
                    Asset = s_Asset.Name,
                    IsUnsaved = s_Tracker.IsUnsaved(s_Asset),
                    IsConflict = s_Conflicts > 0,
                };
                var i = 0;
                foreach (var s_Entry in s_Entries)
                {
                    s_AssetNode.Children.Add(new ChangeNode
                    {
                        Kind = ChangeNodeKind.Entry,
                        Key = $"{s_AssetNode.Key}/{i++}",
                        Text = Describe(s_Entry),
                        Detail = Values(s_Entry),
                        Game = p_Game,
                        Group = s_Group,
                        Asset = s_Asset.Name,
                        Entry = s_Entry,
                        IsConflict = s_Log.IsFixed(s_Entry),
                    });
                }

                s_GroupNode.Children.Add(s_AssetNode);
            }

            s_Node.Children.Add(s_GroupNode);
        }

        // Saved changes of partitions not opened this session (they apply when the partition is first opened).
        if (p_Session.Store is { } s_Store)
        {
            var s_Known = s_Log.KnownAssets.Select(p_A => p_A.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Waiting = s_Store.ChangedPartitions.Where(p_N => !s_Known.Contains(p_N)).OrderBy(p_N => p_N, StringComparer.OrdinalIgnoreCase).ToList();
            if (s_Waiting.Count > 0)
            {
                var s_Section = new ChangeNode
                {
                    Kind = ChangeNodeKind.Section,
                    Key = $"{s_Key}/saved",
                    Text = "Saved, not opened yet",
                    Detail = $"{s_Waiting.Count:N0} (open one, or mount its bundle, to apply them)",
                    Game = p_Game,
                };
                foreach (var s_Name in s_Waiting)
                    s_Section.Children.Add(new ChangeNode { Kind = ChangeNodeKind.Section, Key = $"{s_Section.Key}/{s_Name}", Text = s_Name, Game = p_Game, Asset = s_Name });
                s_Node.Children.Add(s_Section);
            }
        }

        return s_Node;
    }

    private static string Describe(ChangeEntry p_Entry) => p_Entry.Operation switch
    {
        ChangeOperation.Set => $"{Instance(p_Entry)}.{p_Entry.Path}",
        ChangeOperation.Insert => $"{Instance(p_Entry)}.{p_Entry.Path}: insert at {p_Entry.Index}",
        ChangeOperation.Remove => $"{Instance(p_Entry)}.{p_Entry.Path}: remove [{p_Entry.Index}]",
        ChangeOperation.Move => $"{Instance(p_Entry)}.{p_Entry.Path}: move [{p_Entry.Index}] → [{p_Entry.To}]",
        ChangeOperation.AddInstance => $"add instance {p_Entry.Instance}",
        ChangeOperation.RemoveInstance => $"remove instance {p_Entry.Instance}",
        _ => p_Entry.ToString(),
    };

    private static string Instance(ChangeEntry p_Entry)
    {
        var s_Text = p_Entry.Instance.ToString();
        return s_Text.Length > 8 ? s_Text[..8] : s_Text;
    }

    private static string Values(ChangeEntry p_Entry) => p_Entry.Operation == ChangeOperation.Set
        ? $"{Short(p_Entry.Old)} → {Short(p_Entry.New)}"
        : "";

    private static string Short(Newtonsoft.Json.Linq.JToken? p_Value)
    {
        var s_Text = p_Value?.ToString(Newtonsoft.Json.Formatting.None) ?? "";
        return s_Text.Length > 48 ? s_Text[..47] + "…" : s_Text;
    }

    private static IEnumerable<ChangeNode> Flatten(IEnumerable<ChangeNode> p_Nodes) =>
        p_Nodes.SelectMany(p_N => Flatten(p_N.Children).Prepend(p_N));

    // ---- Actions ----

    [RelayCommand]
    private void AddGroup()
    {
        if (m_Project is null || string.IsNullOrWhiteSpace(NewGroupName))
            return;
        try
        {
            var s_Group = m_Project.AddGroup(NewGroupName);
            NewGroupName = "";
            m_Project.SetActiveGroup(s_Group.Name);
        }
        catch (ArgumentException s_Ex)
        {
            _ = Dialogs?.ShowErrorAsync("New Change Group", s_Ex.Message);
        }
    }

    [RelayCommand]
    private void Open(ChangeNode? p_Node)
    {
        if (p_Node is { Game: { } s_Game, Asset: { } s_Asset })
            OpenRequested?.Invoke(this, (s_Game, s_Asset));
    }

    /// <summary>Moves the selected entry, asset (its entries in that group) or group to the active group.</summary>
    [RelayCommand]
    private async Task MoveToActiveGroup(ChangeNode? p_Node)
    {
        if (p_Node is not { Game.Session: { IsClosed: false } s_Session } || m_Project is null)
            return;
        var s_Target = m_Project.ActiveGroup;
        var s_Log = s_Session.History.Log;

        try
        {
            using var s_Step = s_Session.History.BeginTransaction($"Move changes to {s_Target}");
            foreach (var s_Asset in AssetsOf(p_Node))
            {
                var s_Key = AssetKey.Partition(s_Asset);
                var s_Entries = s_Log.EntriesOf(s_Key);
                var s_State = s_Log.StateOf(s_Key);
                if (s_State != AssetChangeState.Game)
                {
                    // An added or removed asset moves as a whole.
                    if (s_Log.GroupOf(s_Key) != s_Target)
                        s_Session.History.Execute(new RegroupCommand(s_Key, s_State, s_Entries, new HashSet<ChangeEntry>(), s_Target, s_Target));
                    continue;
                }

                var s_Moving = new HashSet<ChangeEntry>(s_Entries.Where(p_E => Picks(p_Node, s_Asset, p_E) && p_E.Group != s_Target), ReferenceEqualityComparer.Instance);
                if (s_Moving.Count > 0)
                    s_Session.History.Execute(new RegroupCommand(s_Key, s_State, s_Entries, s_Moving, s_Target));
            }

            s_Step.Commit();
            Edited?.Invoke(this, s_Session);
        }
        catch (Exception s_Ex) when (Dialogs is not null)
        {
            await Dialogs.ShowErrorAsync("Move Changes", s_Ex.Message);
        }
    }

    /// <summary>
    /// Reverts the selected entry, asset or group: one undoable step. When other changes depend on what would be
    /// reverted, asks whether to revert them too.
    /// </summary>
    [RelayCommand]
    private async Task Revert(ChangeNode? p_Node)
    {
        if (p_Node is not { Game.Session: { IsClosed: false } s_Session } || Dialogs is null)
            return;

        var s_What = p_Node.Kind switch
        {
            ChangeNodeKind.Entry => "this change",
            ChangeNodeKind.Asset => $"the changes to {p_Node.Asset}",
            _ => $"the changes in group {p_Node.Group}",
        };

        try
        {
            using var s_Step = s_Session.History.BeginTransaction($"Revert {s_What}");
            foreach (var s_Asset in AssetsOf(p_Node))
            {
                var s_Key = AssetKey.Partition(s_Asset);
                switch (s_Session.History.Log.StateOf(s_Key))
                {
                    case AssetChangeState.Added:
                        s_Session.History.Execute(new RemovePartitionCommand(s_Session, s_Asset));
                        continue;
                    case AssetChangeState.Removed:
                        s_Session.History.Execute(new RestorePartitionCommand(s_Session, s_Asset));
                        continue;
                }

                var s_Picked = new HashSet<ChangeEntry>(s_Session.History.Log.EntriesOf(s_Key).Where(p_E => Picks(p_Node, s_Asset, p_E)), ReferenceEqualityComparer.Instance);
                ResetPartitionCommand s_Command;
                try
                {
                    s_Command = s_Session.CreateRevert(s_Asset, s_Picked.Contains, $"Revert {s_What}");
                }
                catch (RevertBlockedException s_Blocked)
                {
                    var s_List = string.Join("\n", s_Blocked.Dependents.Take(8).Select(p_C => "• " + Describe(p_C.Entry)));
                    if (!await Dialogs.ConfirmAsync("Revert", $"{s_Blocked.Message}\n\n{s_List}\n\nRevert them too?"))
                        return;
                    foreach (var s_Dependent in s_Blocked.Dependents)
                        s_Picked.Add(s_Dependent.Entry);
                    s_Command = s_Session.CreateRevert(s_Asset, s_Picked.Contains, $"Revert {s_What}");
                }

                s_Session.History.Execute(s_Command);
            }

            s_Step.Commit();
            Edited?.Invoke(this, s_Session);
        }
        catch (Exception s_Ex) when (s_Ex is not OperationCanceledException)
        {
            await Dialogs.ShowErrorAsync("Revert", s_Ex.Message);
        }
    }

    /// <summary>Chooses the bundle of the level an added partition goes into when the level is generated.</summary>
    [RelayCommand]
    private async Task PlaceInBundle(ChangeNode? p_Node)
    {
        if (p_Node is not { IsAddedAsset: true, Asset: { } s_Asset, Game.Session: { IsClosed: false } s_Session } || Dialogs is null)
            return;

        // The bundles of what is mounted whole (a level is mounted by its superbundle).
        var (s_Superbundles, _) = s_Session.GetRequestedMounts();
        var s_Bundles = s_Superbundles.SelectMany(s_Session.Assets.BundlesIn).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        var s_Dialog = new PlaceInBundleDialogViewModel(Dialogs, s_Asset, s_Bundles, s_Session.AddedBundleOf(s_Asset));
        if (!await Dialogs.ShowAsync(s_Dialog))
            return;

        try
        {
            s_Session.History.Execute(new PlaceInBundleCommand(s_Session, s_Asset, s_Dialog.Bundle));
            Edited?.Invoke(this, s_Session);
        }
        catch (InvalidOperationException s_Ex)
        {
            await Dialogs.ShowErrorAsync("Place in Bundle", s_Ex.Message);
        }
    }

    [RelayCommand]
    private void AcceptBuild(ChangeNode? p_Node)
    {
        if (p_Node?.Game is { } s_Game && m_Project is not null)
            m_Project.AcceptGameBuild(s_Game);
    }

    /// <summary>The assets a row covers: itself, or every asset of its group.</summary>
    private static IEnumerable<string> AssetsOf(ChangeNode p_Node) => p_Node.Kind switch
    {
        ChangeNodeKind.Entry or ChangeNodeKind.Asset => [p_Node.Asset!],
        _ => p_Node.Children.Where(p_C => p_C.Asset is not null).Select(p_C => p_C.Asset!).ToList(),
    };

    /// <summary>Whether a row covers this entry of this asset: the entry itself, or the asset's entries in the row's group.</summary>
    private static bool Picks(ChangeNode p_Node, string p_Asset, ChangeEntry p_Entry) => p_Node.Kind switch
    {
        ChangeNodeKind.Entry => ReferenceEquals(p_Entry, p_Node.Entry),
        _ => p_Node.Group is null || p_Entry.Group == p_Node.Group,
    };
}
