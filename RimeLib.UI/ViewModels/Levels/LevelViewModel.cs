using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Editor.Levels;
using RimeLib.Editor.Projects;
using RimeLib.UI.ViewModels.Explorer;

namespace RimeLib.UI.ViewModels.Levels;

/// <summary>
/// A placed mesh in the level panel. Its scene object appears once its mesh has loaded; the visibility,
/// lock and opacity set here apply to it then.
/// </summary>
public sealed partial class LevelObjectItem : ObservableObject
{
    private readonly LevelViewModel m_Owner;

    public LevelObjectItem(LevelViewModel p_Owner, LevelPlacement p_Placement, string p_Where)
    {
        m_Owner = p_Owner;
        Placement = p_Placement;
        Name = p_Placement.Mesh[(p_Placement.Mesh.LastIndexOf('/') + 1)..];
        Where = p_Where;
    }

    public LevelPlacement Placement { get; }

    public string Name { get; }

    /// <summary>Sub-world › world part › blueprints.</summary>
    public string Where { get; }

    public SceneObject? Object { get; set; }

    [ObservableProperty]
    public partial bool IsVisible { get; set; } = true;

    [ObservableProperty]
    public partial bool IsLocked { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OpacityText))]
    public partial double Opacity { get; set; } = 1;

    /// <summary>"40%" when partly transparent, otherwise empty.</summary>
    public string OpacityText => Opacity < 1 ? Opacity.ToString("0%", CultureInfo.CurrentCulture) : "";

    partial void OnIsVisibleChanged(bool value) => m_Owner.Apply(this);

    partial void OnIsLockedChanged(bool value) => m_Owner.Apply(this);

    partial void OnOpacityChanged(double value) => m_Owner.Apply(this);
}

/// <summary>A sub-world in the filter list: ticked to show it, and whether the chosen game mode includes it.</summary>
public sealed partial class LevelSubWorldItem(LevelViewModel p_Owner, LevelSubWorld p_SubWorld, int p_Count) : ObservableObject
{
    public LevelSubWorld SubWorld { get; } = p_SubWorld;

    public string Name { get; } = p_SubWorld.IsRoot ? $"{p_SubWorld.Name} (level)" : p_SubWorld.Name;

    public string Count { get; } = $"{p_Count:N0}";

    /// <summary>The inclusion settings, e.g. "GameMode: ConquestLarge0, ConquestSmall0".</summary>
    public string Inclusion { get; } = p_SubWorld.Inclusion.Count == 0
        ? "Always included"
        : string.Join("\n", p_SubWorld.Inclusion.Select(p_I => $"{p_I.Key}: {string.Join(", ", p_I.Value)}"));

    [ObservableProperty]
    public partial bool IsChecked { get; set; } = true;

    /// <summary>Whether the chosen criteria options (game mode) load it; when not, its objects are hidden.</summary>
    [ObservableProperty]
    public partial bool IsIncluded { get; set; } = true;

    partial void OnIsCheckedChanged(bool value) => p_Owner.RefreshVisibility();
}

/// <summary>An inclusion criterion (e.g. GameMode) with its options; the first entry is "All".</summary>
public sealed partial class LevelCriterionItem(LevelViewModel p_Owner, string p_Name, IReadOnlyList<string> p_Options) : ObservableObject
{
    public const string c_All = "All";

    public string Name { get; } = p_Name;

    public IReadOnlyList<string> Options { get; } = [c_All, .. p_Options];

    [ObservableProperty]
    public partial string Selected { get; set; } = c_All;

    /// <summary>The chosen option, or null for all.</summary>
    public string? Option => Selected == c_All ? null : Selected;

    partial void OnSelectedChanged(string value) => p_Owner.RefreshVisibility();
}

/// <summary>
/// The level shown in the main viewports (Phase 2 step 12): reads it with <see cref="LevelWalker"/>, loads
/// each mesh once (its most detailed LOD, grey) and places every instance of it in the shared scene.
/// Filters by sub-world and inclusion criterion (game mode); objects can be hidden, locked and made
/// partly transparent. Moving objects isn't saved anywhere yet (phase 3).
/// </summary>
public sealed partial class LevelViewModel : Tool
{
    private static readonly Vector3 s_Grey = new(0.7f);

    private readonly Scene m_Scene;
    private readonly Selection m_Selection;
    private readonly SynchronizationContext m_Ui;
    private readonly List<LevelObjectItem> m_Items = [];
    private CancellationTokenSource? m_Loading;
    private bool m_Syncing;
    private int m_SearchVersion;

    public LevelViewModel(Scene p_Scene, Selection p_Selection)
    {
        Id = "Level";
        Title = "Level";
        CanClose = true;

        m_Scene = p_Scene;
        m_Selection = p_Selection;
        m_Ui = SynchronizationContext.Current ?? new SynchronizationContext();
        m_Selection.Changed += OnSelectionChanged;
    }

    /// <summary>Asks to open a partition at an instance (a placement's source).</summary>
    public event EventHandler<(ProjectGameEntry Game, string Partition, RimeLib.Serialization.DataContainerId Instance)>? OpenSourceRequested;

    /// <summary>Asks to open a mesh in the mesh viewer.</summary>
    public event EventHandler<(ProjectGameEntry Game, string Mesh)>? OpenMeshRequested;

    public ProjectGameEntry? Game { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLevel))]
    public partial LevelLayout? Layout { get; set; }

    public bool HasLevel => Layout is not null;

    [ObservableProperty]
    public partial string LevelName { get; set; } = "";

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string Status { get; set; } = "Open a level from a game explorer: right-click its LevelData partition → Open Level in Viewports.";

    public ObservableCollection<LevelCriterionItem> Criteria { get; } = new();

    public ObservableCollection<LevelSubWorldItem> SubWorlds { get; } = new();

    /// <summary>The objects of the shown sub-worlds that match the search.</summary>
    public BulkObservableCollection<LevelObjectItem> Objects { get; } = new();

    public ObservableCollection<string> Warnings { get; } = new();

    public bool HasWarnings => Warnings.Count > 0;

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedItem), nameof(SelectedSource), nameof(SelectedPosition))]
    public partial LevelObjectItem? SelectedItem { get; set; }

    public bool HasSelectedItem => SelectedItem is not null;

    public string SelectedSource => SelectedItem?.Placement.Source switch
    {
        FieldPlacementSource s_Field => $"{s_Field.Partition}\n{s_Field.Instance} · {s_Field.Field}",
        StaticModelGroupSource s_Group => $"{s_Group.Partition}\n{s_Group.Instance} · member {s_Group.Member}, instance {s_Group.Index}"
                                          + (s_Group.FromPhysics ? " (from physics data)" : ""),
        _ => "",
    };

    public string SelectedPosition => SelectedItem is { } s_Item
        ? $"Position {s_Item.Placement.World.Translation.X:0.##}, {s_Item.Placement.World.Translation.Y:0.##}, {s_Item.Placement.World.Translation.Z:0.##}"
        : "";

    /// <summary>"3 selected" in the viewports.</summary>
    [ObservableProperty]
    public partial string SelectionText { get; set; } = "Nothing selected";

    [ObservableProperty]
    public partial bool HasSelection { get; set; }

    /// <summary>The opacity the slider sets on the selected objects.</summary>
    [ObservableProperty]
    public partial double SelectionOpacity { get; set; } = 1;

    /// <summary>Reads a level and shows it in the scene, replacing the one shown.</summary>
    public async Task OpenAsync(ProjectGameEntry p_Game, string p_Partition)
    {
        if (p_Game.Session is not { IsClosed: false } s_Session)
            throw new InvalidOperationException($"{p_Game.Game.Name} isn't open.");

        Close();
        var s_Cancel = m_Loading = new CancellationTokenSource();
        Game = p_Game;
        LevelName = p_Partition;
        IsBusy = true;
        Status = $"Reading {p_Partition}…";

        LevelLayout s_Layout;
        try
        {
            var s_Progress = new Progress<string>(p_S => Status = p_S);
            s_Layout = await Task.Run(() => LevelWalker.Walk(new SessionLevelSource(s_Session), p_Partition, s_Progress, s_Cancel.Token), s_Cancel.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch
        {
            if (m_Loading == s_Cancel)
            {
                IsBusy = false;
                Game = null;
                LevelName = "";
                Status = "";
            }

            throw;
        }

        if (s_Cancel.IsCancellationRequested)
            return;

        Show(s_Layout);
        await LoadMeshesAsync(s_Session, s_Cancel.Token);
    }

    private void Show(LevelLayout p_Layout)
    {
        Layout = p_Layout;
        foreach (var s_Warning in p_Layout.Warnings)
            Warnings.Add(s_Warning);

        var s_Counts = p_Layout.Placements.GroupBy(p_P => p_P.SubWorld).ToDictionary(p_G => p_G.Key, p_G => p_G.Count());
        foreach (var s_SubWorld in p_Layout.SubWorlds)
            SubWorlds.Add(new LevelSubWorldItem(this, s_SubWorld, s_Counts.GetValueOrDefault(s_SubWorld.Index)));

        foreach (var (s_Name, s_Options) in p_Layout.Criteria.OrderBy(p_C => p_C.Key))
        {
            var s_Criterion = new LevelCriterionItem(this, s_Name, s_Options);
            // Sub-worlds of different game modes overlap, so start with one mode rather than all of them.
            if (s_Options.Count > 0)
                s_Criterion.Selected = s_Options[0];
            Criteria.Add(s_Criterion);
        }

        foreach (var s_Placement in p_Layout.Placements)
        {
            var s_SubWorld = p_Layout.SubWorlds[s_Placement.SubWorld];
            var s_Where = string.Join(" › ", new[] { s_SubWorld.IsRoot ? "" : Short(s_SubWorld.Name), s_Placement.WorldPart, s_Placement.Path }
                .Where(p_S => p_S.Length > 0));
            m_Items.Add(new LevelObjectItem(this, s_Placement, s_Where));
        }

        // The test cube goes; the grid stays.
        m_Scene.RemoveAll(p_O => !p_O.IsHelper && p_O.Tag is null);
        RefreshVisibility();
        OnPropertyChanged(nameof(HasWarnings));
    }

    private static string Short(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];

    /// <summary>Loads each distinct mesh once, in the background, and places its instances as it arrives.</summary>
    private async Task LoadMeshesAsync(RimeLib.Editor.Sessions.GameSession p_Session, CancellationToken p_Cancel)
    {
        var s_ByMesh = m_Items.GroupBy(p_I => p_I.Placement.Mesh).ToList();
        var s_Done = 0;
        var s_Failed = new List<string>();
        // Not disposed: loads still finishing after a cancel release it.
        var s_Gate = new SemaphoreSlim(4);

        var s_Tasks = s_ByMesh.Select(async p_Group =>
        {
            await s_Gate.WaitAsync(p_Cancel);
            try
            {
                var s_Mesh = await Task.Run(async () =>
                {
                    var s_Data = await p_Session.ReadAsync<MeshData>(p_Group.Key, p_Cancel);
                    var s_Lod = s_Data.Lods.FirstOrDefault(p_L => !p_L.IsMissing);
                    return s_Lod is null ? null : MeshPreview.Combined(s_Lod, s_Grey);
                }, p_Cancel);

                if (s_Mesh is null)
                    s_Failed.Add($"{p_Group.Key}: no geometry");
                else if (!p_Cancel.IsCancellationRequested)
                    Place(s_Mesh, p_Group.ToList());
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception s_Ex)
            {
                s_Failed.Add($"{p_Group.Key}: {s_Ex.Message}");
            }
            finally
            {
                s_Gate.Release();
                ++s_Done;
                if (!p_Cancel.IsCancellationRequested)
                    Status = $"{m_Items.Count:N0} objects · meshes {s_Done:N0} / {s_ByMesh.Count:N0}";
            }
        }).ToList();

        try
        {
            await Task.WhenAll(s_Tasks);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (p_Cancel.IsCancellationRequested)
            return;

        IsBusy = false;
        Status = $"{m_Items.Count:N0} objects · {s_ByMesh.Count - s_Failed.Count:N0} meshes"
                 + (s_Failed.Count > 0 ? $" · {s_Failed.Count:N0} couldn't be read" : "");
        foreach (var s_Problem in s_Failed.Take(200))
            Warnings.Add($"Mesh {s_Problem}");
        if (s_Failed.Count > 200)
            Warnings.Add($"… and {s_Failed.Count - 200:N0} more meshes.");
        OnPropertyChanged(nameof(HasWarnings));
    }

    /// <summary>Adds a mesh's instances to the scene (on the UI thread; the awaits above come back to it).</summary>
    private void Place(Editor.Engine.Mesh p_Mesh, IReadOnlyList<LevelObjectItem> p_Items)
    {
        var s_Objects = new List<SceneObject>(p_Items.Count);
        foreach (var s_Item in p_Items)
        {
            s_Item.Object = new SceneObject(s_Item.Name, p_Mesh, s_Item.Placement.World) { Tag = s_Item };
            ApplyTo(s_Item);
            s_Objects.Add(s_Item.Object);
        }

        m_Scene.AddRange(s_Objects);
    }

    /// <summary>Puts an item's settings on its scene object.</summary>
    internal void Apply(LevelObjectItem p_Item)
    {
        if (p_Item.Object is null)
            return;

        ApplyTo(p_Item);
        if (!p_Item.Object.IsVisible && m_Selection.Contains(p_Item.Object))
            m_Selection.Set(m_Selection.Objects.Where(p_O => p_O != p_Item.Object).ToList());
    }

    private void ApplyTo(LevelObjectItem p_Item)
    {
        var s_Object = p_Item.Object!;
        var s_SubWorld = SubWorlds.Count > p_Item.Placement.SubWorld ? SubWorlds[p_Item.Placement.SubWorld] : null;
        s_Object.IsVisible = p_Item.IsVisible && (s_SubWorld is null || (s_SubWorld.IsChecked && s_SubWorld.IsIncluded));
        s_Object.IsLocked = p_Item.IsLocked;
        s_Object.Opacity = (float)p_Item.Opacity;
    }

    /// <summary>After a filter change: which sub-worlds are included, every object's visibility, and the list.</summary>
    internal void RefreshVisibility()
    {
        if (Layout is not { } s_Layout)
            return;

        var s_Options = Criteria.ToDictionary(p_C => p_C.Name, p_C => p_C.Option, StringComparer.OrdinalIgnoreCase);
        foreach (var s_SubWorld in SubWorlds)
            s_SubWorld.IsIncluded = s_Layout.IsIncluded(s_SubWorld.SubWorld, s_Options);

        m_Scene.Batch(() =>
        {
            foreach (var s_Item in m_Items.Where(p_I => p_I.Object is not null))
                ApplyTo(s_Item);
        });

        var s_Hidden = m_Selection.Objects.Where(p_O => !p_O.IsVisible).ToList();
        if (s_Hidden.Count > 0)
            m_Selection.Set(m_Selection.Objects.Except(s_Hidden).ToList());

        _ = FilterAsync();
    }

    partial void OnSearchTextChanged(string value) => _ = FilterAsync();

    /// <summary>Fills the object list: shown sub-worlds only, matching the search (name or where, any word).</summary>
    private async Task FilterAsync()
    {
        var s_Version = ++m_SearchVersion;
        await Task.Delay(150);
        if (s_Version != m_SearchVersion)
            return;

        var s_Words = SearchText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var s_Shown = SubWorlds.Select(p_S => p_S.IsChecked && p_S.IsIncluded).ToArray();
        var s_Items = m_Items.ToList();
        var s_Matches = await Task.Run(() => s_Items.Where(p_I =>
            (p_I.Placement.SubWorld >= s_Shown.Length || s_Shown[p_I.Placement.SubWorld])
            && s_Words.All(p_W => p_I.Name.Contains(p_W, StringComparison.OrdinalIgnoreCase) || p_I.Where.Contains(p_W, StringComparison.OrdinalIgnoreCase)))
            .ToList());

        if (s_Version == m_SearchVersion)
            Objects.ReplaceAll(s_Matches);
    }

    // ---- Selection: the viewports' selection and the list's selected row follow each other. ----

    private void OnSelectionChanged(object? p_Sender, EventArgs p_Args)
    {
        var s_Count = m_Selection.Objects.Count;
        HasSelection = s_Count > 0;
        SelectionText = s_Count == 0 ? "Nothing selected" : $"{s_Count:N0} selected";
        if (m_Selection.Objects.FirstOrDefault(p_O => p_O.Tag is LevelObjectItem)?.Tag is LevelObjectItem s_First)
        {
            m_Syncing = true;
            SelectedItem = s_First;
            SelectionOpacity = s_First.Opacity;
            m_Syncing = false;
        }
    }

    partial void OnSelectedItemChanged(LevelObjectItem? value)
    {
        if (m_Syncing || value?.Object is not { IsVisible: true } s_Object)
            return;
        m_Selection.Set([s_Object]);
    }

    private IEnumerable<LevelObjectItem> SelectedItems() => m_Selection.Objects.Select(p_O => p_O.Tag).OfType<LevelObjectItem>().ToList();

    partial void OnSelectionOpacityChanged(double value)
    {
        if (m_Syncing)
            return;
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in SelectedItems())
                s_Item.Opacity = value;
        });
    }

    [RelayCommand]
    private void HideSelected()
    {
        var s_Items = SelectedItems().ToList();
        m_Selection.Clear();
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in s_Items)
                s_Item.IsVisible = false;
        });
    }

    /// <summary>Hides every object except the selected ones.</summary>
    [RelayCommand]
    private void IsolateSelected()
    {
        var s_Keep = SelectedItems().ToHashSet();
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in m_Items)
                s_Item.IsVisible = s_Keep.Contains(s_Item);
        });
    }

    [RelayCommand]
    private void ShowAll()
    {
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in m_Items)
                s_Item.IsVisible = true;
        });
    }

    [RelayCommand]
    private void LockSelected() => SetLocked(SelectedItems(), true);

    [RelayCommand]
    private void UnlockSelected() => SetLocked(SelectedItems(), false);

    [RelayCommand]
    private void LockAll() => SetLocked(m_Items, true);

    [RelayCommand]
    private void UnlockAll() => SetLocked(m_Items, false);

    private void SetLocked(IEnumerable<LevelObjectItem> p_Items, bool p_Locked)
    {
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in p_Items)
                s_Item.IsLocked = p_Locked;
        });
    }

    [RelayCommand]
    private void ResetOpacity()
    {
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in m_Items)
                s_Item.Opacity = 1;
        });
        SelectionOpacity = 1;
    }

    [RelayCommand]
    private void ShowAllSubWorlds()
    {
        foreach (var s_SubWorld in SubWorlds)
            s_SubWorld.IsChecked = true;
    }

    [RelayCommand]
    private void OpenSource()
    {
        if (Game is { } s_Game && SelectedItem is { } s_Item)
            OpenSourceRequested?.Invoke(this, (s_Game, s_Item.Placement.Source.Partition, s_Item.Placement.Source.Instance));
    }

    [RelayCommand]
    private void OpenMesh()
    {
        if (Game is { } s_Game && SelectedItem is { } s_Item)
            OpenMeshRequested?.Invoke(this, (s_Game, s_Item.Placement.Mesh));
    }

    /// <summary>Takes the level out of the scene and empties the panel; a load in progress stops.</summary>
    [RelayCommand]
    public void Close()
    {
        m_Loading?.Cancel();
        m_Loading = null;

        m_Selection.Set(m_Selection.Objects.Where(p_O => p_O.Tag is not LevelObjectItem).ToList());
        m_Scene.RemoveAll(p_O => p_O.Tag is LevelObjectItem);

        m_Items.Clear();
        Objects.ReplaceAll([]);
        SubWorlds.Clear();
        Criteria.Clear();
        Warnings.Clear();
        OnPropertyChanged(nameof(HasWarnings));
        SelectedItem = null;
        Layout = null;
        Game = null;
        LevelName = "";
        IsBusy = false;
        Status = "Open a level from a game explorer: right-click its LevelData partition → Open Level in Viewports.";
    }
}
