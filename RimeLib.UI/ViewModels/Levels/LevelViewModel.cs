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

    /// <summary>The level panel it's listed in.</summary>
    public LevelViewModel Owner => m_Owner;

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
    private readonly Gizmo m_Gizmo;
    private LevelEditor? m_Editor;

    // The open level's textures, read when a viewport first shows them (Flat and Textured render modes).
    private MeshTextureLibrary? m_Textures;

    /// <summary>The largest texture size read for viewports, in texels; larger textures use a smaller mip level.</summary>
    private const int c_MaxTextureSize = 1024;
    private RimeLib.Editor.Sessions.GameSession? m_Session;

    // The open level's ground, once read; its tiles are in the scene as TerrainTile objects unless hidden.
    private LevelTerrain? m_Terrain;

    public LevelViewModel(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo)
    {
        Id = "Level";
        Title = "Level";
        CanClose = true;

        m_Scene = p_Scene;
        m_Selection = p_Selection;
        m_Ui = SynchronizationContext.Current ?? new SynchronizationContext();
        m_Selection.Changed += OnSelectionChanged;
        m_Gizmo = p_Gizmo;
        m_Gizmo.DragCompleted += OnDragCompleted;
    }

    /// <summary>The level was edited (a move): its game's history is the one Undo should act on.</summary>
    public event EventHandler<RimeLib.Editor.Sessions.GameSession>? Edited;

    // ---- Terrain ----

    /// <summary>How the level's ground is shown (View → Terrain). It can't be selected or moved.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsTerrainHidden), nameof(IsTerrainGrey), nameof(IsTerrainPainted))]
    public partial TerrainMode TerrainMode { get; set; } = TerrainMode.Painted;

    partial void OnTerrainModeChanged(TerrainMode value) => ShowTerrain();

    // One per View → Terrain item: a radio item sets its own to true and the others to false.
    public bool IsTerrainHidden
    {
        get => TerrainMode == TerrainMode.Hidden;
        set => SetTerrainMode(TerrainMode.Hidden, value);
    }

    public bool IsTerrainGrey
    {
        get => TerrainMode == TerrainMode.Grey;
        set => SetTerrainMode(TerrainMode.Grey, value);
    }

    public bool IsTerrainPainted
    {
        get => TerrainMode == TerrainMode.Painted;
        set => SetTerrainMode(TerrainMode.Painted, value);
    }

    private void SetTerrainMode(TerrainMode p_Mode, bool p_On)
    {
        if (p_On)
            TerrainMode = p_Mode;
    }

    /// <summary>Puts the terrain's tiles in the scene in the chosen look, or takes them out.</summary>
    private void ShowTerrain()
    {
        m_Scene.Batch(() =>
        {
            m_Scene.RemoveAll(p_O => p_O.Tag is TerrainTile);
            if (m_Terrain is null || TerrainMode == TerrainMode.Hidden)
                return;

            m_Scene.AddRange(m_Terrain.Tiles.Select(p_Tile =>
                new SceneObject($"Terrain {p_Tile.Name}", TerrainMode == TerrainMode.Painted ? p_Tile.Painted : p_Tile.Grey, Matrix4x4.Identity)
                {
                    Tag = p_Tile,
                    // Drawn, but not picked or counted in the scene's bounds.
                    IsHelper = true,
                }));
        });
    }

    /// <summary>Reads the level's terrain beside its meshes; a level without one has none to show.</summary>
    private async Task LoadTerrainAsync(RimeLib.Editor.Sessions.GameSession p_Session, string p_Partition, MeshMaterialResolver p_Resolver,
        MeshTextureLibrary p_Textures, Action<LevelTerrain> p_Loaded, CancellationToken p_Cancel)
    {
        LevelTerrain? s_Terrain;
        try
        {
            s_Terrain = await LevelTerrain.LoadAsync(p_Session, p_Partition, p_Resolver, p_Textures,
                new Progress<string>(p_S => System.Diagnostics.Debug.WriteLine($"[Terrain] {p_S}")), p_Cancel);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception s_Ex)
        {
            if (!p_Cancel.IsCancellationRequested)
            {
                Warnings.Add($"Terrain: {s_Ex.Message}");
                OnPropertyChanged(nameof(HasWarnings));
            }
            return;
        }

        if (p_Cancel.IsCancellationRequested || s_Terrain is null)
            return;

        p_Loaded(s_Terrain);
        m_Terrain = s_Terrain;
        foreach (var s_Warning in s_Terrain.Warnings)
            Warnings.Add($"Terrain: {s_Warning}");
        OnPropertyChanged(nameof(HasWarnings));
        ShowTerrain();
    }

    // ---- Moving (phase 3, step 8) ----

    /// <summary>
    /// Off: a move edits the reference that puts the object's prefab into the level, so the whole prefab
    /// instance is selected and moves together. On: it edits the object inside its prefab, which moves it in
    /// every instance of that prefab.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(InsidePrefabWarning))]
    public partial bool EditInsidePrefab { get; set; }

    partial void OnEditInsidePrefabChanged(bool value) => OnSelectionChanged(null, EventArgs.Empty);

    /// <summary>What a move of the selected object changes, e.g. "Moves this object in 12 places (every instance of its prefab)".</summary>
    public string InsidePrefabWarning
    {
        get
        {
            if (m_Editor is null || SelectedItem is not { } s_Item || s_Item.Placement.Links.Count == 0)
                return "";
            var s_Target = s_Item.Placement.Target(EditInsidePrefab);
            if (!s_Target.IsEditable)
                return "Comes from physics data: can't be moved yet.";
            var s_Count = m_Editor.GroupOf(s_Item.Placement, EditInsidePrefab).Count;
            if (!EditInsidePrefab)
                return s_Count > 1 ? $"Moves as part of its prefab instance ({s_Count:N0} objects)." : "";
            return s_Count > 1 ? $"Inside the prefab: moves this object in {s_Count:N0} places (every instance of its prefab)." : "";
        }
    }

    private void OnDragCompleted(object? p_Sender, IReadOnlyList<ObjectMove> p_Moves)
    {
        if (m_Editor is not { } s_Editor || m_Session is not { IsClosed: false } s_Session)
            return;

        var s_Moves = p_Moves.Where(p_M => p_M.Object.Tag is LevelObjectItem).ToList();
        if (s_Moves.Count == 0)
            return;

        // A prefab instance with a locked object in it doesn't move.
        var s_Refused = new List<string>();
        var s_Allowed = new List<(LevelPlacement, System.Numerics.Matrix4x4, System.Numerics.Matrix4x4)>();
        foreach (var s_Move in s_Moves)
        {
            var s_Item = (LevelObjectItem)s_Move.Object.Tag!;
            var s_Locked = s_Editor.GroupOf(s_Item.Placement, EditInsidePrefab).FirstOrDefault(p_P => m_Items[p_P.Index].IsLocked);
            if (s_Locked is not null)
                s_Refused.Add($"{s_Item.Name}: {m_Items[s_Locked.Index].Name} moves with it and is locked.");
            else
                s_Allowed.Add((s_Item.Placement, s_Move.Before, s_Move.After));
        }

        try
        {
            var s_Result = s_Editor.Move(s_Allowed, EditInsidePrefab);
            s_Refused.AddRange(s_Result.Refused);
            if (s_Result.Written > 0)
                Edited?.Invoke(this, s_Session);
        }
        catch (Exception s_Ex)
        {
            s_Refused.Add(s_Ex.Message);
        }

        // Everything dragged goes where the EBX now says: moved, or back where it was.
        m_Scene.Batch(() =>
        {
            foreach (var s_Move in s_Moves)
            {
                var s_Item = (LevelObjectItem)s_Move.Object.Tag!;
                s_Move.Object.Transform = s_Editor.WorldOf(s_Item.Placement);
            }
        });

        Status = s_Refused.Count == 0 ? Status : $"Not moved: {string.Join(" ", s_Refused.Take(3))}{(s_Refused.Count > 3 ? $" (+{s_Refused.Count - 3} more)" : "")}";
        OnPropertyChanged(nameof(SelectedPosition));
    }

    // An edit, undo or redo anywhere in the game: objects whose transforms go through it follow.
    private void OnObjectChanged(object? p_Sender, RimeLib.Editor.Edits.ObjectChange p_Change)
    {
        if (m_Editor is not { } s_Editor)
            return;

        var s_Affected = s_Editor.Affected(p_Change);
        if (s_Affected.Count == 0)
            return;

        m_Scene.Batch(() =>
        {
            foreach (var s_Placement in s_Affected)
            {
                if (m_Items[s_Placement.Index].Object is { } s_Object)
                    s_Object.Transform = s_Editor.WorldOf(s_Placement);
            }
        });
        OnPropertyChanged(nameof(SelectedPosition));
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
    [NotifyPropertyChangedFor(nameof(HasSelectedItem), nameof(SelectedSource), nameof(SelectedPosition), nameof(InsidePrefabWarning))]
    public partial LevelObjectItem? SelectedItem { get; set; }

    public bool HasSelectedItem => SelectedItem is not null;

    public string SelectedSource => SelectedItem?.Placement.Source switch
    {
        FieldPlacementSource s_Field => $"{s_Field.Partition}\n{s_Field.Instance} · {s_Field.Field}",
        StaticModelGroupSource s_Group => $"{s_Group.Partition}\n{s_Group.Instance} · member {s_Group.Member}, instance {s_Group.Index}"
                                          + (s_Group.FromPhysics ? " (from physics data)" : ""),
        _ => "",
    };

    public string SelectedPosition => SelectedItem is { } s_Item && WorldOf(s_Item.Placement).Translation is var s_Position
        ? $"Position {s_Position.X:0.##}, {s_Position.Y:0.##}, {s_Position.Z:0.##}"
        : "";

    private System.Numerics.Matrix4x4 WorldOf(LevelPlacement p_Placement) => m_Editor?.WorldOf(p_Placement) ?? p_Placement.World;

    /// <summary>"3 selected" in the viewports.</summary>
    [ObservableProperty]
    public partial string SelectionText { get; set; } = "Nothing selected";

    [ObservableProperty]
    public partial bool HasSelection { get; set; }

    /// <summary>The opacity the slider sets on the selected objects.</summary>
    [ObservableProperty]
    public partial double SelectionOpacity { get; set; } = 1;

    /// <summary>Reads a level and shows it in the scene, replacing the one shown.</summary>
    /// <summary>
    /// Throws, with a message for the user, unless <paramref name="p_Partition"/> is a level's LevelData partition.
    /// Changes nothing: the open level stays open. The parsed partition stays in the parse cache for the walk.
    /// </summary>
    public static async Task CheckLevelAsync(ProjectGameEntry p_Game, string p_Partition)
    {
        if (p_Game.Session is not { IsClosed: false } s_Session)
            throw new InvalidOperationException($"{p_Game.Game.Name} isn't open.");

        await Task.Run(() => LevelWalker.LevelPartition(new SessionLevelSource(s_Session), p_Partition));
    }

    public async Task OpenAsync(ProjectGameEntry p_Game, string p_Partition)
    {
        if (p_Game.Session is not { IsClosed: false } s_Session)
            throw new InvalidOperationException($"{p_Game.Game.Name} isn't open.");

        await CheckLevelAsync(p_Game, p_Partition);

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

        m_Session = s_Session;
        m_Editor = new LevelEditor(s_Layout, s_Session.History, s_Session.TryGetPartition, s_Session.EditPartition);
        s_Session.History.ObjectChanged += OnObjectChanged;
        Show(s_Layout);

        // Painted terrain textures are made by the terrain, the rest read from the game.
        LevelTerrain? s_Terrain = null;
        var s_Textures = m_Textures = new MeshTextureLibrary((p_Name, p_TextureCancel) =>
            p_Name.StartsWith(LevelTerrain.TexturePrefix, StringComparison.Ordinal)
                ? (s_Terrain ?? throw new InvalidOperationException("The terrain isn't read yet.")).Paint(p_Name, p_TextureCancel)
                : MeshMaterialResolver.ReadImage(s_Session, p_Name, c_MaxTextureSize, p_TextureCancel));
        var s_Resolver = new MeshMaterialResolver(s_Session);

        var s_TerrainLoad = LoadTerrainAsync(s_Session, p_Partition, s_Resolver, s_Textures, p_T => s_Terrain = p_T, s_Cancel.Token);
        await LoadMeshesAsync(s_Session, s_Textures, s_Resolver, s_Cancel.Token);
        await s_TerrainLoad;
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
    private async Task LoadMeshesAsync(RimeLib.Editor.Sessions.GameSession p_Session, MeshTextureLibrary p_Textures,
        MeshMaterialResolver p_Resolver, CancellationToken p_Cancel)
    {
        var s_ByMesh = m_Items.GroupBy(p_I => p_I.Placement.Mesh).ToList();

        p_Textures.Loaded += (_, _) => m_Scene.Invalidate();
        p_Textures.Failed += (_, p_Texture) =>
        {
            // The renderer can still fail a closed level's texture.
            if (m_Textures == p_Textures)
                ReportTexture($"Texture {p_Texture.Name}: {p_Texture.Error}");
        };
        var s_Materials = new System.Collections.Concurrent.ConcurrentDictionary<(string?, string?), MeshMaterial>();
        var s_Done = 0;
        var s_Failed = new List<string>();
        var s_Untextured = new System.Collections.Concurrent.ConcurrentBag<string>();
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
                    if (s_Lod is null)
                        return null;

                    // The materials' texture names; textures themselves are read only when drawn.
                    IReadOnlyList<MaterialTextureNames> s_Names;
                    try
                    {
                        s_Names = p_Resolver.Resolve(p_Group.Key);
                    }
                    catch (Exception s_Ex)
                    {
                        s_Names = [];
                        s_Untextured.Add($"{p_Group.Key}: its materials couldn't be looked up: {s_Ex.Message}");
                    }

                    // Called once per drawn subset with texture coordinates.
                    MeshMaterial? MaterialOf(int p_Index)
                    {
                        if (p_Index < 0 || p_Index >= s_Names.Count)
                        {
                            if (s_Names.Count > 0)
                                s_Untextured.Add($"{p_Group.Key}: material {p_Index} isn't one of its {s_Names.Count} materials");
                            return null;
                        }

                        var s_Pair = (s_Names[p_Index].Diffuse, s_Names[p_Index].Normal);
                        if (s_Pair is (null, null))
                        {
                            s_Untextured.Add($"{p_Group.Key}: material {p_Index} names no diffuse or normal texture " +
                                             "(not in the MeshVariationDatabase or its shader, none named like it in its folder)");
                            return null;
                        }
                        return s_Materials.GetOrAdd(s_Pair, p_Key => new MeshMaterial(p_Key.Item1 ?? p_Key.Item2!,
                            p_Key.Item1 is null ? null : p_Textures.Get(p_Key.Item1),
                            p_Key.Item2 is null ? null : p_Textures.Get(p_Key.Item2)));
                    }

                    return MeshPreview.Combined(s_Lod, s_Grey, MaterialOf);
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

        foreach (var s_Problem in p_Resolver.Problems)
        {
            System.Diagnostics.Debug.WriteLine($"[Textures] {s_Problem}");
            Warnings.Add(s_Problem);
        }

        // One line per mesh material without textures; the debug output gets every one.
        var s_UntexturedList = s_Untextured.Distinct().Order(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (var s_Problem in s_UntexturedList)
            System.Diagnostics.Debug.WriteLine($"[Textures] {s_Problem}");
        if (s_UntexturedList.Count > 0)
            Warnings.Add($"{s_UntexturedList.Count:N0} mesh materials have no textures and draw grey in Flat and Textured " +
                         "(each is listed in the debug output).");
        OnPropertyChanged(nameof(HasWarnings));
    }

    // Texture warnings shown at most; the debug output gets them all.
    private const int c_MaxTextureWarnings = 200;
    private int m_TextureWarnings;

    /// <summary>Reports a texture that couldn't be used: in the debug output, and in the warnings while there are few.</summary>
    private void ReportTexture(string p_Problem)
    {
        System.Diagnostics.Debug.WriteLine($"[Textures] {p_Problem}");
        if (++m_TextureWarnings <= c_MaxTextureWarnings)
            Warnings.Add(p_Problem);
        else if (m_TextureWarnings == c_MaxTextureWarnings + 1)
            Warnings.Add("… more textures failed (see the debug output).");
        OnPropertyChanged(nameof(HasWarnings));
    }

    /// <summary>Adds a mesh's instances to the scene (on the UI thread; the awaits above come back to it).</summary>
    private void Place(Editor.Engine.Mesh p_Mesh, IReadOnlyList<LevelObjectItem> p_Items)
    {
        var s_Objects = new List<SceneObject>(p_Items.Count);
        foreach (var s_Item in p_Items)
        {
            s_Item.Object = new SceneObject(s_Item.Name, p_Mesh, WorldOf(s_Item.Placement)) { Tag = s_Item };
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
        // Moves edit whole prefab instances (unless editing inside the prefab): select all of each one.
        if (!m_Syncing && m_Editor is { } s_Editor)
        {
            var s_Wanted = new List<SceneObject>();
            var s_Seen = new HashSet<SceneObject>();
            foreach (var s_Object in m_Selection.Objects)
            {
                if (s_Object.Tag is not LevelObjectItem s_Item)
                {
                    if (s_Seen.Add(s_Object))
                        s_Wanted.Add(s_Object);
                    continue;
                }

                var s_Group = EditInsidePrefab ? [s_Item.Placement] : s_Editor.GroupOf(s_Item.Placement, false);
                foreach (var s_Placement in s_Group)
                {
                    if (m_Items[s_Placement.Index].Object is { IsVisible: true } s_Member && s_Seen.Add(s_Member))
                        s_Wanted.Add(s_Member);
                }
            }

            if (s_Wanted.Count != m_Selection.Objects.Count)
            {
                m_Syncing = true;
                m_Selection.Set(s_Wanted);
                m_Syncing = false;
            }
        }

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
        OnPropertyChanged(nameof(InsidePrefabWarning));
    }

    partial void OnSelectedItemChanged(LevelObjectItem? value)
    {
        if (m_Syncing || value?.Object is not { IsVisible: true } s_Object)
            return;
        m_Selection.Set([s_Object]);
    }

    /// <summary>The level objects among the viewports' selection.</summary>
    public IReadOnlyList<LevelObjectItem> SelectedItems() => m_Selection.Objects.Select(p_O => p_O.Tag).OfType<LevelObjectItem>().ToList();

    /// <summary>Sets every selected object's opacity, even when the slider already shows that value.</summary>
    public void SetSelectedOpacity(double p_Opacity)
    {
        m_Scene.Batch(() =>
        {
            foreach (var s_Item in SelectedItems())
                s_Item.Opacity = p_Opacity;
        });

        m_Syncing = true;
        SelectionOpacity = p_Opacity;
        m_Syncing = false;
    }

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
        // The transform a move would edit.
        if (Game is { } s_Game && SelectedItem is { } s_Item)
        {
            var s_Source = s_Item.Placement.Links.Count > 0 ? s_Item.Placement.Target(EditInsidePrefab).Source : s_Item.Placement.Source;
            OpenSourceRequested?.Invoke(this, (s_Game, s_Source.Partition, s_Source.Instance));
        }
    }

    /// <summary>
    /// Where an object's own transform is (the reference or static model group instance that places its
    /// mesh), for a viewport's "View in Property Grid".
    /// </summary>
    public static PlacementSource OwnSourceOf(LevelObjectItem p_Item) =>
        p_Item.Placement.Links.Count > 0 ? p_Item.Placement.Links[^1].Source : p_Item.Placement.Source;

    /// <summary>
    /// The references that place an object's prefab, nearest first: the prefab it's in, the prefab that one
    /// is in, and so on up to the one placed in the level (what a move edits). Empty when it's placed directly.
    /// </summary>
    public static IReadOnlyList<PlacementSource> ParentSourcesOf(LevelObjectItem p_Item)
    {
        var s_Links = p_Item.Placement.Links;
        var s_Parents = new List<PlacementSource>();
        for (var i = s_Links.Count - 2; i >= 0; i--)
            s_Parents.Add(s_Links[i].Source);
        return s_Parents;
    }

    /// <summary>Opens a partition in the property grid at a placement's instance.</summary>
    public void OpenSourceOf(PlacementSource p_Source)
    {
        if (Game is { } s_Game)
            OpenSourceRequested?.Invoke(this, (s_Game, p_Source.Partition, p_Source.Instance));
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
        m_Textures?.Cancel();
        m_Textures = null;
        m_Loading = null;
        if (m_Session is not null)
            m_Session.History.ObjectChanged -= OnObjectChanged;
        m_Session = null;
        m_Editor = null;

        m_Terrain = null;
        m_Selection.Set(m_Selection.Objects.Where(p_O => p_O.Tag is not LevelObjectItem).ToList());
        m_Scene.RemoveAll(p_O => p_O.Tag is LevelObjectItem or TerrainTile);

        m_Items.Clear();
        Objects.ReplaceAll([]);
        SubWorlds.Clear();
        Criteria.Clear();
        Warnings.Clear();
        m_TextureWarnings = 0;
        OnPropertyChanged(nameof(HasWarnings));
        SelectedItem = null;
        Layout = null;
        Game = null;
        LevelName = "";
        IsBusy = false;
        Status = "Open a level from a game explorer: right-click its LevelData partition → Open Level in Viewports.";
    }
}
