using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;
using Dock.Model.Core;
using RimeLib.Editor.Assets;
using RimeLib.Editor.Engine;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.UI.ViewModels.Assets;
using RimeLib.UI.ViewModels.Dialogs;
using RimeLib.UI.ViewModels.Explorer;
using RimeLib.UI.ViewModels.Tools;

namespace RimeLib.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DockFactory m_Factory;
    // Each game's own explorer; closing it only hides it.
    private readonly Dictionary<ProjectGameEntry, GameExplorerViewModel> m_Explorers = new();

    // Extra explorer windows on a game's session (Window → New Explorer Window); closing one discards it.
    private readonly List<GameExplorerViewModel> m_ExtraExplorers = new();

    // Open partitions: each has a property grid (right dock) and a node graph (centre); closing a tab hides it.
    private readonly Dictionary<RimeLib.Editor.Documents.PartitionDocument, OpenPartition> m_Partitions = new();

    private sealed record OpenPartition(ProjectGameEntry Entry, ViewModels.Partitions.PropertyGridViewModel Grid, ViewModels.Partitions.NodeGraphViewModel Graph);
    private readonly StartViewModel m_Start;

    // Project events can come from worker threads (opening and adding games run off the UI thread).
    private readonly System.Threading.SynchronizationContext m_Ui;

    public MainViewModel()
    {
        m_Ui = System.Threading.SynchronizationContext.Current ?? new System.Threading.SynchronizationContext();
        m_Start = new StartViewModel(this);
        AssetBrowser.OpenRequested += (_, p_Entry) => _ = OpenAssetAsync(new AssetRef(p_Entry.Game, p_Entry.Kind, p_Entry.Name, p_Entry.Type));
        AssetBrowser.HiddenColumns = Settings.AssetBrowserHiddenColumns;
        AssetBrowser.ColumnsChanged += (_, _) =>
        {
            Settings.AssetBrowserHiddenColumns = AssetBrowser.HiddenColumns.ToList();
            Settings.Save();
        };
        RegisterViewers();
        Level = new ViewModels.Levels.LevelViewModel(Scene, Selection, Gizmo);
        Level.Edited += (_, p_Session) => UseHistoryOf(p_Session);
        PendingChanges.OpenRequested += (_, p_Open) => _ = OpenPartitionAsync(p_Open.Game, p_Open.Partition, null);
        PendingChanges.Edited += (_, p_Session) => UseHistoryOf(p_Session);
        Level.OpenSourceRequested += (_, p_Source) => _ = OpenPartitionAsync(p_Source.Game, p_Source.Partition, p_Source.Instance);
        Level.OpenMeshRequested += (_, p_Mesh) =>
            OpenViewer(new AssetRef(p_Mesh.Game, AssetKinds.Resource, p_Mesh.Mesh, "MeshSet"), "mesh",
                () => new ViewModels.Meshes.MeshViewerViewModel(p_Mesh.Game, p_Mesh.Mesh));
        Level.TerrainMode = Settings.TerrainMode;
        Level.PropertyChanged += (_, p_Args) =>
        {
            if (p_Args.PropertyName != nameof(Level.TerrainMode) || Settings.TerrainMode == Level.TerrainMode)
                return;
            Settings.TerrainMode = Level.TerrainMode;
            Settings.Save();
        };
        ViewportOptions.ShowFps = Settings.ShowViewportFps;
        ViewportOptions.ShowPosition = Settings.ShowViewportPosition;
        ViewportOptions.PropertyChanged += (_, _) =>
        {
            Settings.ShowViewportFps = ViewportOptions.ShowFps;
            Settings.ShowViewportPosition = ViewportOptions.ShowPosition;
            Settings.Save();
        };
        m_Factory = new DockFactory(Scene, Selection, Gizmo, ViewportOptions, LeftTools, () => [AssetBrowser]);
        m_Factory.ActiveDockableChanged += (_, p_Args) =>
        {
            // The asset browser searches the game whose explorer was last active.
            if (p_Args.Dockable is GameExplorerViewModel s_Explorer)
                AssetBrowser.CurrentGame = s_Explorer.Entry;
            FollowEditedGame(p_Args.Dockable);
        };
        // The viewports live in a layout of their own (the Viewports tab), whose activations the editor's doesn't see.
        m_Factory.Viewports.LayoutFactory.ViewportActivated += (_, p_Viewport) => FollowEditedGame(p_Viewport);
        m_Factory.DockableHidden += (_, _) => m_Ui.Post(_ => PruneExtraExplorers(), null);
        m_Factory.WindowClosed += (_, _) => m_Ui.Post(_ => PruneExtraExplorers(), null);
        m_Factory.DockableClosed += (_, p_Args) => OnDockableClosed(p_Args.Dockable);
        ResetLayout();
        RefreshRecentProjects();
    }

    /// <summary>
    /// The scene every viewport shows.
    /// </summary>
    public Scene Scene { get; } = Scene.CreateDefault();

    /// <summary>
    /// The selected objects of <see cref="Scene"/>.
    /// </summary>
    public Selection Selection { get; } = new();

    /// <summary>
    /// The move / rotate / scale gizmo of the selection.
    /// </summary>
    public Gizmo Gizmo { get; } = new();

    public EditorSettings Settings { get; } = EditorSettings.Load();

    // ---- Undo and redo: one history per game (R2); the Edit menu acts on the game of the active tab. ----

    private RimeLib.Editor.Sessions.GameSession? m_EditSession;

    /// <summary>The game whose history Undo and Redo act on: the game of the last active tab that edits one.</summary>
    public RimeLib.Editor.Sessions.GameSession? EditSession
    {
        get => m_EditSession is { IsClosed: false } ? m_EditSession : null;
        private set
        {
            if (m_EditSession == value)
                return;
            if (m_EditSession is not null)
                m_EditSession.History.Changed -= OnHistoryChanged;
            m_EditSession = value;
            if (value is not null)
                value.History.Changed += OnHistoryChanged;
            History.Show(value);
            OnHistoryChanged(null, EventArgs.Empty);
        }
    }

    public string UndoHeader => EditSession?.History.UndoDescription is { } s_Text ? $"_Undo {s_Text}" : "_Undo";

    public string RedoHeader => EditSession?.History.RedoDescription is { } s_Text ? $"_Redo {s_Text}" : "_Redo";

    private void FollowEditedGame(object? p_Dockable)
    {
        var s_Session = p_Dockable switch
        {
            ViewModels.Partitions.PropertyGridViewModel s_Grid => s_Grid.Document.Session,
            ViewModels.Partitions.NodeGraphViewModel s_Graph => s_Graph.Document.Session,
            GameExplorerViewModel s_Explorer => s_Explorer.Entry.Session,
            ViewModels.Levels.LevelViewModel s_Level => s_Level.Game?.Session,
            ViewModels.Viewports.ViewportViewModel or ViewModels.Viewports.ViewportsDocumentViewModel => Level.Game?.Session,
            _ => null,
        };
        if (s_Session is { IsClosed: false })
            EditSession = s_Session;
    }

    /// <summary>A level edit (or anything else made in the viewports) makes its game the one Undo acts on.</summary>
    internal void UseHistoryOf(RimeLib.Editor.Sessions.GameSession? p_Session)
    {
        if (p_Session is { IsClosed: false })
            EditSession = p_Session;
    }

    private void OnHistoryChanged(object? p_Sender, EventArgs p_Args)
    {
        OnPropertyChanged(nameof(UndoHeader));
        OnPropertyChanged(nameof(RedoHeader));
        UndoCommand.NotifyCanExecuteChanged();
        RedoCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo() => Run(p_H => p_H.Undo());

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo() => Run(p_H => p_H.Redo());

    private bool CanUndo() => EditSession?.History.CanUndo == true;

    private bool CanRedo() => EditSession?.History.CanRedo == true;

    private void Run(Action<RimeLib.Editor.Edits.UndoHistory> p_Action)
    {
        if (EditSession is not { } s_Session)
            return;
        try
        {
            p_Action(s_Session.History);
        }
        catch (Exception s_Ex)
        {
            // A command that can't undo (its objects changed under it) is a bug; say so rather than crash.
            Status = $"Undo/redo failed: {s_Ex.Message}";
        }
    }

    /// <summary>The background job in the status bar (cache clears and rebuilds).</summary>
    public BackgroundJob Job { get; } = new();

    [RelayCommand]
    private async Task Options()
    {
        if (Dialogs is null)
            return;

        var s_Dialog = new OptionsDialogViewModel(Dialogs, Settings, Project, Job);
        try
        {
            if (!await Dialogs.ShowAsync(s_Dialog))
                return;
        }
        finally
        {
            s_Dialog.Detach();
        }

        s_Dialog.Apply();
        Settings.Save();
        foreach (var s_Explorer in m_Explorers.Values.Concat(m_ExtraExplorers))
            s_Explorer.NestByPath = Settings.NestAssetsByPath;
        RefreshRecentProjects();
    }

    /// <summary>The history of the game Undo acts on (right dock, Window menu).</summary>
    public ViewModels.History.HistoryViewModel History { get; } = new();

    /// <summary>Window → Pending Changes: the project's changes by group, with revert and regroup (phase 5).</summary>
    public ViewModels.Changes.PendingChangesViewModel PendingChanges { get; } = new();

    [RelayCommand]
    private void ShowPendingChanges() => m_Factory.ShowRightTool(PendingChanges);

    /// <summary>File → Save: the project file, every open game's changes and the user file.</summary>
    [RelayCommand(CanExecute = nameof(HasProject))]
    private async Task SaveProject()
    {
        if (Project is not { } s_Project)
            return;
        try
        {
            s_Project.Save();
            Status = $"Saved {s_Project.Name}";
            PendingChanges.Refresh();
        }
        catch (Exception s_Ex)
        {
            if (Dialogs is not null)
                await Dialogs.ShowErrorAsync("Save", s_Ex.Message);
        }
    }

    // ---- Patches (phase 6) ----

    /// <summary>
    /// File → Export Patch: exports change groups as a <c>.rimepatch</c>. A selection that depends on other groups is
    /// refused with a choice: pull those changes in, or move them into a dependency mod (its own group and patch) that
    /// this one requires.
    /// </summary>
    [RelayCommand(CanExecute = nameof(HasProject))]
    private async Task ExportPatch()
    {
        if (Dialogs is null || Project is not { } s_Project)
            return;
        var s_Dialog = new ExportPatchDialogViewModel(Dialogs, s_Project);
        if (!await Dialogs.ShowAsync(s_Dialog) || s_Dialog.SelectedGame is not { } s_Game)
            return;

        var s_Request = new PatchExportRequest(s_Dialog.CheckedGroups, s_Dialog.Id.Trim()) { Author = s_Dialog.Author.Trim() };
        var s_Report = new List<string>();
        try
        {
            PatchExportResult s_Result;
            try
            {
                s_Result = s_Project.ExportPatch(s_Game, s_Request, s_Dialog.FilePath);
            }
            catch (PatchDependencyException s_Dependent)
            {
                var s_Plan = s_Dependent.Plan;
                var s_Message = $"{s_Dependent.Message}\n\n{List(s_Plan.Missing.Select(p_M => p_M.ToString()))}\n\n" +
                                "Pull them into this patch, or move them into a dependency mod (a group and patch of their own) that this patch requires?";
                var s_Choice = await Dialogs.ChooseAsync("Export Patch", s_Message, ["Pull them in", "Make a dependency mod"]);
                if (s_Choice is null)
                    return;
                if (s_Choice == 0)
                {
                    s_Result = s_Project.ExportPatch(s_Game, s_Request with { PullIn = true }, s_Dialog.FilePath);
                }
                else
                {
                    var s_Base = UniqueGroupName(s_Project, s_Request.Id + "-base");
                    s_Project.SplitOut(s_Game, s_Plan, s_Base);
                    var s_BasePath = Path.Combine(Path.GetDirectoryName(s_Dialog.FilePath)!, s_Base + RimeLib.Modding.RimePatch.Extension);
                    var s_BaseResult = s_Project.ExportPatch(s_Game, new PatchExportRequest(new HashSet<string> { s_Base }, s_Base) { Author = s_Request.Author }, s_BasePath);
                    s_Report.Add($"Moved {s_Plan.Missing.Count} change{(s_Plan.Missing.Count == 1 ? "" : "s")} into the new group {s_Base}, exported as {s_BasePath} (version {s_BaseResult.Patch.Manifest.Version}).");
                    s_Result = s_Project.ExportPatch(s_Game,
                        s_Request with { Requires = [new RimeLib.Modding.PatchRequirement(s_Base, s_BaseResult.Patch.Manifest.Version)] }, s_Dialog.FilePath);
                }
            }

            var s_Manifest = s_Result.Patch.Manifest;
            s_Report.Insert(0, $"Exported {s_Manifest.Id} version {s_Manifest.Version} to {s_Dialog.FilePath}.");
            if (s_Manifest.Requires.Count > 0)
                s_Report.Add("It requires " + string.Join(", ", s_Manifest.Requires) + ".");
            if (s_Result.NotChecked.Count > 0)
                s_Report.Add($"Not checked against the game (not mounted): {string.Join(", ", s_Result.NotChecked.Take(10))}{(s_Result.NotChecked.Count > 10 ? ", …" : "")}");
            Status = s_Report[0];
            PendingChanges.Refresh();
            await Dialogs.ShowMessageAsync("Export Patch", string.Join("\n\n", s_Report));
        }
        catch (PatchCheckException s_Check)
        {
            await Dialogs.ShowErrorAsync("Export Patch", $"{s_Check.Message} Nothing was written.\n\n" +
                                                         List(s_Check.Check.Problems.Where(p_P => p_P.Kind == RimeLib.Modding.PatchProblemKind.Conflict).Select(p_P => p_P.ToString())));
        }
        catch (Exception s_Ex) when (s_Ex is InvalidOperationException or ArgumentException or IOException or UnauthorizedAccessException)
        {
            await Dialogs.ShowErrorAsync("Export Patch", string.Join("\n\n", s_Report.Append(s_Ex.Message)));
        }
    }

    /// <summary>File → Open Patches: opens patches into the project, in load order, as one undoable step.</summary>
    [RelayCommand(CanExecute = nameof(HasProject))]
    private async Task OpenPatches()
    {
        if (Dialogs is null || Project is not { } s_Project)
            return;
        var s_Dialog = new OpenPatchesDialogViewModel(Dialogs, s_Project);
        if (!await Dialogs.ShowAsync(s_Dialog) || s_Dialog.SelectedGame is not { } s_Game)
            return;

        try
        {
            var s_Result = s_Project.OpenPatches(s_Game, s_Dialog.Patches.Select(p_P => p_P.Patch).ToList());
            PendingChanges.Refresh();
            var s_Opened = $"Opened {s_Result.Applied.Count} of {s_Dialog.Patches.Count} patch{(s_Dialog.Patches.Count == 1 ? "" : "es")} into {s_Game.Game.Name}.";
            Status = s_Opened;
            await Dialogs.ShowMessageAsync("Open Patches", s_Result.Problems.Count == 0
                ? s_Opened
                : $"{s_Opened}\n\n{List(s_Result.Problems.Select(p_P => p_P.ToString()))}");
        }
        catch (Exception s_Ex) when (s_Ex is InvalidOperationException or ArgumentException or KeyNotFoundException)
        {
            await Dialogs.ShowErrorAsync("Open Patches", s_Ex.Message);
        }
    }

    /// <summary>The output folder last generated to, while the editor runs.</summary>
    private string? m_GenerateOutput;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GenerateLevelCommand))]
    public partial bool IsGenerating { get; set; }

    private bool CanGenerate() => HasProject && !IsGenerating;

    /// <summary>
    /// Build → Generate Level…: the level generated whole, from the project's changes or from patches, as its own
    /// superbundle under an output folder; the game's files are only read (phase 8).
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanGenerate))]
    private async Task GenerateLevel()
    {
        if (Dialogs is null || Project is not { } s_Project)
            return;
        var s_Dialog = new GenerateLevelDialogViewModel(Dialogs, s_Project,
            m_GenerateOutput ?? Path.Combine(Path.GetDirectoryName(s_Project.FilePath) ?? "", "generated"));
        if (!await Dialogs.ShowAsync(s_Dialog) || s_Dialog.SelectedGame is not { } s_Game || s_Dialog.SelectedLevel is not { } s_Level)
            return;

        m_GenerateOutput = s_Dialog.OutputFolder;
        IsGenerating = true;
        try
        {
            IReadOnlyList<RimeLib.Modding.RimePatch> s_Patches = s_Dialog.FromProject
                ? [s_Project.PatchOfProject(s_Game)]
                : s_Dialog.Patches.Patches.Select(p_P => p_P.Patch).ToList();
            PendingChanges.Refresh();
            var s_Progress = new Progress<string>(p_Step => Status = $"Generating {s_Level}: {p_Step}…");
            var s_Cas = s_Dialog.Cas;
            var s_Output = s_Dialog.OutputFolder;
            var s_Result = await Task.Run(() => s_Project.GenerateLevelAsync(s_Game, s_Level, s_Output, s_Cas, s_Patches, s_Progress));

            var s_Problems = s_Result.Applied.Problems.Select(p_P => p_P.ToString())
                .Concat(s_Result.Problems.Select(p_P => "Error: " + p_P))
                .Concat(s_Result.Warnings.Select(p_W => "Warning: " + p_W)).ToList();
            var s_Summary = s_Result.HasErrors
                ? $"Generated {s_Level} with errors; check what was refused before using it.\n\n{s_Result.SuperbundlePath}"
                : $"Generated {s_Level} ({(s_Cas ? "CAS" : "non-CAS")}, {s_Result.Bundles} bundles, {s_Result.PartitionsWritten} partitions from the changes):\n\n{s_Result.SuperbundlePath}";
            Status = s_Result.HasErrors ? $"Generated {s_Level} with errors." : $"Generated {s_Level}.";
            var s_Message = s_Problems.Count == 0 ? s_Summary : $"{s_Summary}\n\n{List(s_Problems)}";
            if (s_Result.HasErrors)
                await Dialogs.ShowErrorAsync("Generate Level", s_Message);
            else
                await Dialogs.ShowMessageAsync("Generate Level", s_Message);
        }
        catch (Exception s_Ex) when (s_Ex is InvalidOperationException or ArgumentException or NotSupportedException or IOException or UnauthorizedAccessException)
        {
            Status = $"Generating {s_Level} failed.";
            await Dialogs.ShowErrorAsync("Generate Level", s_Ex.Message);
        }
        finally
        {
            IsGenerating = false;
        }
    }

    /// <summary>Lines as a bulleted list, at most 20 of them.</summary>
    private static string List(IEnumerable<string> p_Lines)
    {
        var s_Lines = p_Lines.ToList();
        return string.Join("\n", s_Lines.Take(20).Select(p_L => "• " + p_L)) + (s_Lines.Count > 20 ? $"\n… and {s_Lines.Count - 20} more" : "");
    }

    private static string UniqueGroupName(Project p_Project, string p_Name)
    {
        var s_Name = p_Name;
        for (var i = 2; p_Project.File.Groups.Any(p_G => string.Equals(p_G.Name, s_Name, StringComparison.OrdinalIgnoreCase)); i++)
            s_Name = $"{p_Name}-{i}";
        return s_Name;
    }

    /// <summary>Whether the open project has changes its files don't have yet.</summary>
    public bool HasUnsavedChanges => Project?.HasUnsavedChanges == true;

    /// <summary>
    /// Before the project closes (closing it, opening another, quitting): offers to save unsaved changes. "No"
    /// discards them; the undo history isn't saved either way (phase 5 step 7).
    /// </summary>
    public async Task OfferToSaveAsync()
    {
        if (Project is not { HasUnsavedChanges: true } s_Project || Dialogs is null)
            return;
        if (await Dialogs.ConfirmAsync("Unsaved Changes", $"Save the changes to {s_Project.Name} first?\n\nNo discards them."))
            await SaveProject();
    }

    [RelayCommand]
    private void ShowHistory() => m_Factory.ShowRightTool(History);

    /// <summary>The level shown in the main viewports, and its panel (right dock).</summary>
    public ViewModels.Levels.LevelViewModel Level { get; }

    /// <summary>The asset browser, in the bottom dock.</summary>
    public AssetBrowserViewModel AssetBrowser { get; } = new();

    /// <summary>What every viewport shows over its image (View menu).</summary>
    public Viewports.ViewportOptions ViewportOptions { get; } = new();

    /// <summary>Set by the main window.</summary>
    public IDialogService? Dialogs
    {
        get => m_Dialogs;
        set
        {
            m_Dialogs = value;
            PendingChanges.Dialogs = value;
        }
    }

    private IDialogService? m_Dialogs;

    [ObservableProperty]
    public partial IRootDock? Layout { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle), nameof(HasProject))]
    [NotifyCanExecuteChangedFor(nameof(AddGameCommand), nameof(CloseProjectCommand), nameof(SaveProjectCommand), nameof(ExportPatchCommand), nameof(OpenPatchesCommand), nameof(GenerateLevelCommand))]
    public partial Project? Project { get; set; }

    public bool HasProject => Project is not null;

    public string WindowTitle => Project is null ? "Rime" : $"{Project.Name} - Rime";

    /// <summary>The window's status bar: opening and remount progress, errors.</summary>
    [ObservableProperty]
    public partial string? Status { get; set; }

    public ObservableCollection<string> RecentProjects { get; } = new();

    /// <summary>Window → Game Explorers / tools: every tool tab, to show it again after it was closed.</summary>
    public ObservableCollection<MenuEntry> ToolMenu { get; } = new();

    /// <summary>Window → New Explorer Window: the games with an open session.</summary>
    public ObservableCollection<MenuEntry> NewExplorerMenu { get; } = new();

    public bool HasNewExplorerMenu => NewExplorerMenu.Count > 0;

    /// <summary>Window → Open Partitions: shows a partition's property grid and node graph again.</summary>
    public ObservableCollection<MenuEntry> PartitionMenu { get; } = new();

    public bool HasPartitionMenu => PartitionMenu.Count > 0;

    public bool HasRecentProjects => RecentProjects.Count > 0;

    /// <summary>Saves the user file and settings; called when the window closes.</summary>
    public void Shutdown()
    {
        CloseCurrentProject();
        Settings.Save();
    }

    [RelayCommand]
    private void ResetLayout()
    {
        if (Layout?.Close.CanExecute(null) == true)
            Layout.Close.Execute(null);

        // The new layout shows every game's own explorer; extra windows are dropped.
        foreach (var s_Extra in m_ExtraExplorers)
            s_Extra.Detach();
        m_ExtraExplorers.Clear();

        var s_Layout = m_Factory.CreateLayout();
        m_Factory.InitLayout(s_Layout);
        Layout = s_Layout;
        RefreshWindowMenu();
    }

    /// <summary>Shows the asset browser again (after it was closed): back where it was, or in the bottom dock.</summary>
    [RelayCommand]
    private void ShowAssetBrowser(Dock.Model.Core.IDockable p_Tool) => m_Factory.ShowBottomTool(p_Tool);

    /// <summary>Shows a tool tab again (after it was closed) and brings it to the front.</summary>
    [RelayCommand]
    private void ShowTool(Dock.Model.Core.IDockable p_Tool) => m_Factory.ShowTool(p_Tool);

    /// <summary>Opens another explorer on a game's open session, in its own floating window.</summary>
    [RelayCommand]
    private void NewExplorerWindow(ProjectGameEntry p_Entry)
    {
        if (Dialogs is null || Project is null || p_Entry.Session is null)
            return;

        var s_Instance = 2;
        while (m_ExtraExplorers.Any(p_E => p_E.Entry == p_Entry && p_E.Instance == s_Instance))
            s_Instance++;

        var s_Explorer = new GameExplorerViewModel(Project, p_Entry, Dialogs, s_Instance) { NestByPath = Settings.NestAssetsByPath };
        s_Explorer.OpenRequested += OnExplorerOpenRequested;
        s_Explorer.OpenLevelRequested += OnExplorerOpenLevelRequested;
        m_ExtraExplorers.Add(s_Explorer);
        m_Factory.FloatTool(s_Explorer);
    }

    [RelayCommand]
    private void CombineViewports() => m_Factory.CombineViewports();

    [RelayCommand]
    private void NewViewport() => m_Factory.AddViewport();

    [RelayCommand]
    private async Task NewProject()
    {
        if (Dialogs is null)
            return;

        var s_Location = Project is not null ? Path.GetDirectoryName(Project.Folder)! : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var s_Dialog = new NewProjectDialogViewModel(Dialogs, s_Location);
        if (!await Dialogs.ShowAsync(s_Dialog))
            return;

        try
        {
            var s_Project = RimeLib.Editor.Projects.Project.Create(s_Dialog.Location, s_Dialog.Name);
            await SwitchToAsync(s_Project);
        }
        catch (Exception s_Ex)
        {
            await Dialogs.ShowErrorAsync("New Project", s_Ex.Message);
        }
    }

    [RelayCommand]
    private async Task OpenProject()
    {
        if (Dialogs is not null && await Dialogs.PickProjectFileAsync() is { } s_Path)
            await OpenProjectFile(s_Path);
    }

    [RelayCommand]
    private async Task OpenProjectFile(string p_Path)
    {
        try
        {
            await SwitchToAsync(RimeLib.Editor.Projects.Project.Open(p_Path));
        }
        catch (Exception s_Ex)
        {
            if (!File.Exists(p_Path))
            {
                Settings.RecentProjects.Remove(p_Path);
                RefreshRecentProjects();
            }

            if (Dialogs is not null)
                await Dialogs.ShowErrorAsync("Open Project", $"{p_Path}\n\n{s_Ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(HasProject))]
    private async Task CloseProject()
    {
        await OfferToSaveAsync();
        CloseCurrentProject();
    }

    [RelayCommand(CanExecute = nameof(HasProject))]
    private async Task AddGame()
    {
        if (Dialogs is null || Project is not { } s_Project)
            return;

        var s_Dialog = new AddGameDialogViewModel(Dialogs, Settings.RecentGames);
        if (!await Dialogs.ShowAsync(s_Dialog))
            return;

        if (s_Dialog.Game is not { } s_Game)
            return;

        try
        {
            var s_Progress = new Progress<SessionProgress>(p_P => Status = $"{s_Dialog.Name}: {p_P.Stage}");
            var s_Entry = await s_Project.AddGameAsync(s_Dialog.GamePath.Trim(), s_Game.Engine, s_Game.Bindings, s_Dialog.Name, s_Progress);

            Settings.AddRecentGame(new RecentGame(s_Dialog.GamePath.Trim(), s_Game.Engine, s_Game.Bindings, s_Dialog.Name.Trim()));
            Settings.Save();
            Status = $"Added {s_Dialog.Name}";
            if (s_Entry.Session?.BuildWarning is { } s_Warning)
                await Dialogs.ShowMessageAsync("Add Game", s_Warning);
        }
        catch (Exception s_Ex)
        {
            Status = null;
            await Dialogs.ShowErrorAsync("Add Game", $"{s_Dialog.Name} couldn't be opened, so it wasn't added.\n\n{s_Ex.Message}");
        }
    }

    private async Task SwitchToAsync(Project p_Project)
    {
        await OfferToSaveAsync();
        CloseCurrentProject();

        Project = p_Project;
        p_Project.GameAdded += OnGameAdded;
        p_Project.GameRemoved += OnGameRemoved;
        p_Project.GameChanged += OnGameChanged;

        foreach (var s_Entry in p_Project.Games)
            AddExplorer(s_Entry);
        ShowExplorers();
        AssetBrowser.SetProject(p_Project);
        PendingChanges.SetProject(p_Project);

        Settings.AddRecentProject(p_Project.FilePath);
        Settings.Save();
        RefreshRecentProjects();

        var s_Progress = new Progress<SessionProgress>(p_P => Status = p_P.Total > 0 ? $"{p_P.Stage} ({p_P.Done}/{p_P.Total})" : p_P.Stage);
        await p_Project.OpenGamesAsync(p_Project.ShouldRemount(Settings), s_Progress);
        if (Project == p_Project)
            Status = p_Project.Games.Select(p_Entry => p_Entry.Session?.BuildWarning).FirstOrDefault(p_Warning => p_Warning != null);
    }

    private void CloseCurrentProject()
    {
        if (Project is not { } s_Project)
            return;

        s_Project.GameAdded -= OnGameAdded;
        s_Project.GameRemoved -= OnGameRemoved;
        ClosePartitionsOf(null);
        CloseViewersOf(null);
        Level.Close();
        s_Project.Close();

        foreach (var s_Explorer in m_Explorers.Values.Concat(m_ExtraExplorers))
        {
            s_Explorer.Detach();
            m_Factory.RemoveTool(s_Explorer);
        }
        m_Explorers.Clear();
        m_ExtraExplorers.Clear();

        s_Project.GameChanged -= OnGameChanged;
        AssetBrowser.SetProject(null);
        PendingChanges.SetProject(null);
        Project = null;
        Status = null;
        ShowExplorers();
    }

    private void OnGameAdded(object? p_Sender, ProjectGameEntry p_Entry) => m_Ui.Post(_ => ShowAddedGame(p_Entry), null);

    private void OnGameRemoved(object? p_Sender, ProjectGameEntry p_Entry) => m_Ui.Post(_ => HideRemovedGame(p_Entry), null);

    // A session opened or closed: New Explorer Window lists only games with an open session.
    // A closed session takes its level out of the viewports.
    private void OnGameChanged(object? p_Sender, ProjectGameEntry p_Entry) => m_Ui.Post(_ =>
    {
        if (Level.Game == p_Entry && p_Entry.Session is not { IsClosed: false })
            Level.Close();
        if (m_EditSession is { IsClosed: true })
            EditSession = null;
        RefreshWindowMenu();
    }, null);

    private void ShowAddedGame(ProjectGameEntry p_Entry)
    {
        if (Project is null || !Project.Games.Contains(p_Entry))
            return;

        AddExplorer(p_Entry);
        ShowExplorers();
        m_Factory.ShowTool(m_Explorers[p_Entry]);
    }

    private void HideRemovedGame(ProjectGameEntry p_Entry)
    {
        ClosePartitionsOf(p_Entry);
        CloseViewersOf(p_Entry);
        if (Level.Game == p_Entry)
            Level.Close();

        if (m_Explorers.Remove(p_Entry, out var s_Explorer))
        {
            s_Explorer.Detach();
            m_Factory.RemoveTool(s_Explorer);
        }

        foreach (var s_Extra in m_ExtraExplorers.Where(p_E => p_E.Entry == p_Entry).ToList())
        {
            s_Extra.Detach();
            m_Factory.RemoveTool(s_Extra);
            m_ExtraExplorers.Remove(s_Extra);
        }

        ShowExplorers();
    }

    /// <summary>Discards extra explorer windows that were closed (hidden, or their floating window closed).</summary>
    private void PruneExtraExplorers()
    {
        foreach (var s_Extra in m_ExtraExplorers.Where(p_E => !m_Factory.IsShown(p_E)).ToList())
        {
            s_Extra.Detach();
            m_Factory.RemoveTool(s_Extra);
            m_ExtraExplorers.Remove(s_Extra);
        }
    }

    private void AddExplorer(ProjectGameEntry p_Entry)
    {
        if (Dialogs is null || m_Explorers.ContainsKey(p_Entry))
            return;

        var s_Explorer = new GameExplorerViewModel(Project!, p_Entry, Dialogs) { NestByPath = Settings.NestAssetsByPath };
        s_Explorer.OpenRequested += OnExplorerOpenRequested;
        s_Explorer.OpenLevelRequested += OnExplorerOpenLevelRequested;
        m_Explorers[p_Entry] = s_Explorer;
    }

    private async void OnExplorerOpenLevelRequested(object? p_Sender, ExplorerRow p_Row)
    {
        if (p_Sender is not GameExplorerViewModel s_Explorer)
            return;

        try
        {
            // Refuse a partition that isn't a LevelData before the open level is closed or the panel shown.
            await Levels.LevelViewModel.CheckLevelAsync(s_Explorer.Entry, p_Row.Name);
            m_Factory.ShowRightTool(Level);
            await Level.OpenAsync(s_Explorer.Entry, p_Row.Name);
        }
        catch (Exception s_Ex)
        {
            if (Dialogs is not null)
                await Dialogs.ShowErrorAsync("Open Level", $"{p_Row.Name}\n\n{s_Ex.Message}");
        }
    }

    [RelayCommand]
    private void ShowLevel() => m_Factory.ShowRightTool(Level);

    private void OnExplorerOpenRequested(object? p_Sender, ExplorerRow p_Row)
    {
        if (p_Sender is not GameExplorerViewModel s_Explorer)
            return;

        var s_Kind = p_Row.Kind switch
        {
            ExplorerRowKind.Partition => AssetKinds.Partition,
            ExplorerRowKind.Resource => AssetKinds.Resource,
            _ => AssetKinds.Chunk,
        };

        // Resource rows under a type group know their type; the rest are looked up when opened.
        var s_Type = p_Row.Kind == ExplorerRowKind.Resource ? p_Row.Group : null;
        _ = OpenAssetAsync(new AssetRef(s_Explorer.Entry, s_Kind, p_Row.Name, s_Type));
    }

    /// <summary>Which viewer opens which asset (Phase 2 step 3). Each new viewer adds itself here.</summary>
    public AssetOpenerRegistry Viewers { get; } = new();

    private void RegisterViewers()
    {
        Viewers.Register("Property Grid and Node Graph", AssetKinds.Partition, null, p_Asset => OpenPartitionAsync(p_Asset.Game, p_Asset.Name, null));
        Viewers.Register("Mesh Viewer", AssetKinds.Resource, ["MeshSet"], p_Asset =>
        {
            OpenViewer(p_Asset, "mesh", () => new ViewModels.Meshes.MeshViewerViewModel(p_Asset.Game, p_Asset.Name));
            return Task.CompletedTask;
        });
        Viewers.Register("Texture Viewer", AssetKinds.Resource, ["DxTexture"], p_Asset =>
        {
            OpenViewer(p_Asset, "texture", () => new ViewModels.Textures.TextureViewerViewModel(p_Asset.Game, p_Asset.Name));
            return Task.CompletedTask;
        });
    }

    // Open asset viewers (meshes, textures, ...) by game, viewer kind and asset name; closing the tab closes the viewer.
    private readonly Dictionary<(ProjectGameEntry Game, string Kind, string Name), IDockable> m_AssetViewers = new();

    /// <summary>
    /// Shows a viewer document for an asset: the open one of this <paramref name="p_Kind"/> is brought
    /// to the front, otherwise <paramref name="p_Create"/> makes one.
    /// </summary>
    private void OpenViewer(AssetRef p_Asset, string p_Kind, Func<IDockable> p_Create)
    {
        var s_Key = (p_Asset.Game, p_Kind, p_Asset.Name.ToLowerInvariant());
        if (!m_AssetViewers.TryGetValue(s_Key, out var s_Viewer))
            m_AssetViewers[s_Key] = s_Viewer = p_Create();

        m_Factory.ShowDocument(s_Viewer);
    }

    private void OnDockableClosed(Dock.Model.Core.IDockable? p_Dockable)
    {
        foreach (var s_Key in m_AssetViewers.Where(p_V => p_V.Value == p_Dockable).Select(p_V => p_V.Key).ToList())
            m_AssetViewers.Remove(s_Key);
    }

    /// <summary>Closes the asset viewers of a game (or of every game).</summary>
    private void CloseViewersOf(ProjectGameEntry? p_Entry)
    {
        foreach (var (s_Key, s_Viewer) in m_AssetViewers.Where(p_V => p_Entry is null || p_V.Key.Game == p_Entry).ToList())
        {
            m_Factory.RemoveDocument(s_Viewer);
            m_AssetViewers.Remove(s_Key);
        }
    }

    /// <summary>
    /// Opens an asset from the explorer or the asset browser with its default viewer. A resource's
    /// type is looked up first when it isn't known, so type-specific viewers are found.
    /// </summary>
    private async Task OpenAssetAsync(AssetRef p_Asset)
    {
        if (p_Asset is { Kind: AssetKinds.Resource, Type: null } && p_Asset.Game.Session is { IsClosed: false } s_Session &&
            s_Session.Mounter.TryGetResource(p_Asset.Name, out var s_Resource))
            p_Asset = p_Asset with { Type = s_Resource.FirstVariant.GetResourceType().ToString() };

        if (Viewers.Find(p_Asset) is not { } s_Viewer)
        {
            var s_What = p_Asset.Type is null ? p_Asset.Kind.ToString().ToLowerInvariant() : $"{p_Asset.Type} {p_Asset.Kind.ToString().ToLowerInvariant()}";
            Status = $"No viewer for {s_What}s yet: {p_Asset.Name}";
            return;
        }

        try
        {
            await s_Viewer.Open(p_Asset);
        }
        catch (Exception s_Ex)
        {
            Status = null;
            if (Dialogs is not null)
                await Dialogs.ShowErrorAsync($"Open with {s_Viewer.Name}", $"{p_Asset.Name}\n\n{s_Ex.Message}");
        }
    }

    /// <summary>
    /// Opens a partition (or shows it again if it's open): its property grid in the right dock and
    /// its node graph in the centre, both on one shared document. Optionally selects an instance.
    /// </summary>
    private async System.Threading.Tasks.Task OpenPartitionAsync(ProjectGameEntry p_Entry, string p_Name, RimeLib.Serialization.DataContainerId? p_Select)
    {
        if (p_Entry.Session is not { IsClosed: false } s_Session)
            return;

        RimeLib.Editor.Documents.PartitionDocument s_Document;
        Status = $"Opening {p_Name}…";
        try
        {
            s_Document = await s_Session.OpenPartitionAsync(p_Name);
        }
        catch (Exception s_Ex)
        {
            Status = null;
            if (Dialogs is not null)
                await Dialogs.ShowErrorAsync("Open Partition", $"{p_Name}\n\n{s_Ex.Message}");
            return;
        }

        Status = null;
        if (!m_Partitions.TryGetValue(s_Document, out var s_Open))
        {
            var s_Grid = new ViewModels.Partitions.PropertyGridViewModel(s_Document, p_Entry.Game.Alias);
            var s_Graph = new ViewModels.Partitions.NodeGraphViewModel(s_Document, p_Entry.Game.Alias);
            s_Open = new OpenPartition(p_Entry, s_Grid, s_Graph);
            m_Partitions[s_Document] = s_Open;

            s_Grid.CloseRequested += (_, _) => ClosePartition(s_Document);
            s_Document.OpenRequested += (_, p_Target) => _ = OpenPartitionAsync(p_Entry, p_Target.Partition, p_Target.Instance);
            RefreshWindowMenu();
        }

        m_Factory.ShowDocument(s_Open.Graph);
        m_Factory.ShowRightTool(s_Open.Grid);

        if (p_Select is not null && s_Document.FindInstance(p_Select) is { } s_Instance)
            s_Document.SelectedInstance = s_Instance;
    }

    [RelayCommand]
    private void ShowPartition(RimeLib.Editor.Documents.PartitionDocument p_Document)
    {
        if (!m_Partitions.TryGetValue(p_Document, out var s_Open))
            return;

        m_Factory.ShowDocument(s_Open.Graph);
        m_Factory.ShowRightTool(s_Open.Grid);
    }

    /// <summary>Closes a partition: both its tabs, and the document is released from its session.</summary>
    private void ClosePartition(RimeLib.Editor.Documents.PartitionDocument p_Document)
    {
        if (!m_Partitions.Remove(p_Document, out var s_Open))
            return;

        s_Open.Grid.Detach();
        s_Open.Graph.Detach();
        m_Factory.RemoveTool(s_Open.Grid);
        m_Factory.RemoveDocument(s_Open.Graph);
        if (!p_Document.Session.IsClosed)
            p_Document.Session.ClosePartition(p_Document);
        RefreshWindowMenu();
    }

    private void ClosePartitionsOf(ProjectGameEntry? p_Entry)
    {
        foreach (var s_Document in m_Partitions.Where(p_P => p_Entry is null || p_P.Value.Entry == p_Entry).Select(p_P => p_P.Key).ToList())
            ClosePartition(s_Document);
    }

    /// <summary>The left dock's tools: one explorer per game, or the start panel when there are none.</summary>
    private IReadOnlyList<IDockable> LeftTools() =>
        m_Explorers.Count > 0 ? Project!.Games.Where(m_Explorers.ContainsKey).Select(p_E => (IDockable)m_Explorers[p_E]).ToList() : [m_Start];

    /// <summary>
    /// Brings the left dock in line with the project: each game's explorer is added the first time
    /// (later it keeps its place, or stays hidden if closed); the start panel shows only without games.
    /// </summary>
    private void ShowExplorers()
    {
        var s_Wanted = LeftTools();
        foreach (var s_Tool in m_Factory.Tools().Where(p_T => p_T is GameExplorerViewModel or StartViewModel).Except(s_Wanted).Except(m_ExtraExplorers).ToList())
            m_Factory.RemoveTool(s_Tool);

        var s_Known = m_Factory.Tools().ToHashSet();
        foreach (var s_Tool in s_Wanted.Where(p_T => !s_Known.Contains(p_T)))
            m_Factory.ShowTool(s_Tool, false);

        RefreshWindowMenu();
    }

    private void RefreshWindowMenu()
    {
        ToolMenu.Clear();
        if (Project is not null)
        {
            foreach (var s_Entry in Project.Games.Where(m_Explorers.ContainsKey))
                ToolMenu.Add(new MenuEntry(s_Entry.Game.Name, ShowToolCommand, m_Explorers[s_Entry]));
        }

        ToolMenu.Add(new MenuEntry(AssetBrowser.Title ?? "Asset Browser", ShowAssetBrowserCommand, AssetBrowser));
        ToolMenu.Add(new MenuEntry(Level.Title ?? "Level", ShowLevelCommand, Level));
        ToolMenu.Add(new MenuEntry(History.Title ?? "History", ShowHistoryCommand, History));
        ToolMenu.Add(new MenuEntry(PendingChanges.Title ?? "Pending Changes", ShowPendingChangesCommand, PendingChanges));

        if (m_Factory.Tool3 is { } s_Tool3)
            ToolMenu.Add(new MenuEntry(s_Tool3.Title ?? "Tool3", ShowToolCommand, s_Tool3));

        NewExplorerMenu.Clear();
        if (Project is not null)
        {
            foreach (var s_Entry in Project.Games.Where(p_E => p_E.Session is { IsClosed: false }))
                NewExplorerMenu.Add(new MenuEntry(s_Entry.Game.Name, NewExplorerWindowCommand, s_Entry));
        }

        OnPropertyChanged(nameof(HasNewExplorerMenu));

        PartitionMenu.Clear();
        foreach (var (s_Document, s_Open) in m_Partitions.OrderBy(p_P => p_P.Value.Entry.Game.Name).ThenBy(p_P => p_P.Key.Name))
            PartitionMenu.Add(new MenuEntry($"{s_Open.Entry.Game.Name}: {s_Document.Name}", ShowPartitionCommand, s_Document));
        OnPropertyChanged(nameof(HasPartitionMenu));
    }

    private void RefreshRecentProjects()
    {
        RecentProjects.Clear();
        foreach (var s_Path in Settings.RecentProjects)
            RecentProjects.Add(s_Path);
        OnPropertyChanged(nameof(HasRecentProjects));
    }
}
