using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Editor.Projects;
using RimeLib.Mesh.Sets;

namespace RimeLib.UI.ViewModels.Meshes;

/// <summary>A subset in the mesh viewer's info panel; unticking hides it.</summary>
public sealed partial class MeshSubsetItem(int p_Index, string p_Material, int p_Vertices, int p_Triangles, string p_Elements, Vector3 p_Color) : ObservableObject
{
    public int Index { get; } = p_Index;
    public string Material { get; } = p_Material;
    public string Counts { get; } = $"{p_Vertices.ToString("N0", CultureInfo.CurrentCulture)} verts · {p_Triangles.ToString("N0", CultureInfo.CurrentCulture)} tris";

    /// <summary>The vertex elements, usage and format.</summary>
    public string Elements { get; } = p_Elements;

    /// <summary>Its colour in the per-subset mode, as #rrggbb.</summary>
    public string Color { get; } = $"#{(int)(p_Color.X * 255):x2}{(int)(p_Color.Y * 255):x2}{(int)(p_Color.Z * 255):x2}";

    [ObservableProperty]
    public partial bool IsVisible { get; set; } = true;
}

/// <summary>
/// A MeshSet in its own perspective viewport with an orbit camera, and an info panel. Display modes:
/// grey or per-subset colours, wireframe, normals, bounds, grid. Read-only.
/// </summary>
public sealed partial class MeshViewerViewModel : Document
{
    private IReadOnlyList<SubsetPreview> m_Previews = [];
    private Editor.Engine.Mesh? m_Bounds;
    private Editor.Engine.Mesh m_Grid = Editor.Engine.Mesh.CreateGrid(10, 1f);
    private int m_BuildVersion;

    public MeshViewerViewModel(ProjectGameEntry p_Game, string p_Name)
    {
        Game = p_Game;
        Name = p_Name;
        Id = $"mesh:{p_Game.Game.Alias}:{p_Name}";
        Title = p_Name[(p_Name.LastIndexOf('/') + 1)..] + " (mesh)";
        CanClose = true;

        _ = LoadAsync();
    }

    public ProjectGameEntry Game { get; }

    public string Name { get; }

    public Scene Scene { get; } = new();

    public Camera Camera { get; } = new(ViewportKind.Perspective);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoaded))]
    public partial MeshData? Mesh { get; set; }

    public bool IsLoaded => Mesh is not null;

    [ObservableProperty]
    public partial bool IsLoading { get; set; } = true;

    [ObservableProperty]
    public partial string? Error { get; set; }

    /// <summary>"LOD 0 (name)" per LOD.</summary>
    public ObservableCollection<string> Lods { get; } = new();

    [ObservableProperty]
    public partial int SelectedLod { get; set; } = -1;

    public ObservableCollection<MeshSubsetItem> Subsets { get; } = new();

    /// <summary>The info panel's summary lines.</summary>
    public ObservableCollection<string> Summary { get; } = new();

    public ObservableCollection<string> Warnings { get; } = new();

    public bool HasWarnings => Warnings.Count > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPerSubsetColors))]
    public partial bool IsGrey { get; set; } = true;

    public bool IsPerSubsetColors
    {
        get => !IsGrey;
        set => IsGrey = !value;
    }

    [ObservableProperty]
    public partial bool ShowShaded { get; set; } = true;

    [ObservableProperty]
    public partial bool ShowWireframe { get; set; }

    [ObservableProperty]
    public partial bool ShowNormals { get; set; }

    [ObservableProperty]
    public partial bool ShowBounds { get; set; }

    [ObservableProperty]
    public partial bool ShowGrid { get; set; } = true;

    /// <summary>Moves the camera to show the whole mesh.</summary>
    [RelayCommand]
    private void Frame() => Camera.Frame(Scene.GetBounds());

    [RelayCommand]
    private void ShowAllSubsets()
    {
        foreach (var s_Subset in Subsets)
            s_Subset.IsVisible = true;
    }

    private async Task LoadAsync()
    {
        try
        {
            if (Game.Session is not { IsClosed: false } s_Session)
                throw new InvalidOperationException($"{Game.Game.Name} isn't open.");

            Mesh = await s_Session.ReadAsync<MeshData>(Name);
        }
        catch (Exception s_Ex)
        {
            Error = s_Ex.Message;
            IsLoading = false;
            return;
        }

        foreach (var s_Warning in Mesh.Warnings)
            Warnings.Add(s_Warning);
        OnPropertyChanged(nameof(HasWarnings));

        foreach (var s_Lod in Mesh.Lods)
            Lods.Add($"LOD {s_Lod.Index} ({s_Lod.ShortName}){(s_Lod.IsMissing ? " – no data" : "")}");

        // The first LOD with geometry.
        SelectedLod = Mesh.Lods.FirstOrDefault(p_L => !p_L.IsMissing)?.Index ?? 0;
    }

    partial void OnSelectedLodChanged(int value) => _ = BuildAsync(true);

    partial void OnIsGreyChanged(bool value) => _ = BuildAsync(false);

    partial void OnShowShadedChanged(bool value) => UpdateScene();

    partial void OnShowWireframeChanged(bool value) => UpdateScene();

    partial void OnShowNormalsChanged(bool value) => UpdateScene();

    partial void OnShowBoundsChanged(bool value) => UpdateScene();

    partial void OnShowGridChanged(bool value) => UpdateScene();

    /// <summary>Builds the selected LOD's meshes in the background, then shows them.</summary>
    private async Task BuildAsync(bool p_LodChanged)
    {
        if (Mesh is not { } s_Mesh || SelectedLod < 0 || SelectedLod >= s_Mesh.Lods.Count)
            return;

        var s_Version = ++m_BuildVersion;
        var s_Lod = s_Mesh.Lods[SelectedLod];
        var s_Colors = IsGrey ? MeshColorMode.Grey : MeshColorMode.PerSubset;
        IsLoading = true;

        var (s_Previews, s_Bounds) = await Task.Run(() =>
        {
            var s_Box = MeshPreview.Bounds(s_Lod) ?? (s_Mesh.BoundsMin, s_Mesh.BoundsMax);
            var s_Diagonal = Vector3.Distance(s_Box.Min, s_Box.Max);
            return (MeshPreview.Build(s_Lod, s_Colors, MathF.Max(s_Diagonal * 0.02f, 1e-3f)), s_Box);
        });

        if (s_Version != m_BuildVersion)
            return;

        m_Previews = s_Previews;
        m_Bounds = MeshPreview.Box(s_Bounds.Min, s_Bounds.Max);
        m_Grid = Grid(s_Bounds.Min, s_Bounds.Max);
        IsLoading = false;

        if (p_LodChanged)
        {
            FillInfo(s_Mesh, s_Lod, s_Previews, s_Bounds);
            UpdateScene();
            Frame();
        }
        else
        {
            UpdateScene();
        }
    }

    private void FillInfo(MeshData p_Mesh, MeshLodData p_Lod, IReadOnlyList<SubsetPreview> p_Previews, (Vector3 Min, Vector3 Max) p_Bounds)
    {
        foreach (var s_Old in Subsets)
            s_Old.PropertyChanged -= OnSubsetChanged;
        Subsets.Clear();

        var s_Source = p_Mesh.Source.Lods[p_Lod.Index];
        for (var i = 0; i < p_Lod.Subsets.Count; ++i)
        {
            var s_Subset = p_Lod.Subsets[i];
            var s_Elements = string.Join(", ", s_Source.Subsets[i].Elements.Select(p_E => $"{p_E.Usage} {p_E.Format}"));
            var s_Item = new MeshSubsetItem(i, s_Subset.MaterialName, s_Subset.VertexCount, (p_Previews[i].Shaded?.Indices.Length ?? 0) / 3, s_Elements, MeshPreview.SubsetColor(i));
            s_Item.PropertyChanged += OnSubsetChanged;
            Subsets.Add(s_Item);
        }

        var s_Vertices = p_Lod.Subsets.Sum(p_S => p_S.VertexCount);
        var s_Triangles = p_Previews.Sum(p_P => (p_P.Shaded?.Indices.Length ?? 0) / 3);
        var s_Size = p_Bounds.Max - p_Bounds.Min;

        Summary.Clear();
        Summary.Add($"{p_Mesh.Kind} mesh · {p_Mesh.Lods.Count} LODs · {p_Mesh.Engine}");
        Summary.Add($"LOD {p_Lod.Index}: {p_Lod.Subsets.Count} subsets · {s_Vertices:N0} vertices · {s_Triangles:N0} triangles");
        Summary.Add($"Size {s_Size.X:0.###} × {s_Size.Y:0.###} × {s_Size.Z:0.###}");
        if (p_Lod.Bones.Length > 0)
            Summary.Add($"{p_Lod.Bones.Length} bones");
        Summary.Add(p_Lod.Name);
    }

    private void OnSubsetChanged(object? p_Sender, System.ComponentModel.PropertyChangedEventArgs p_Args)
    {
        if (p_Args.PropertyName == nameof(MeshSubsetItem.IsVisible))
            UpdateScene();
    }

    /// <summary>Puts what the toggles ask for into the scene.</summary>
    private void UpdateScene()
    {
        foreach (var s_Object in Scene.Objects.ToList())
            Scene.Remove(s_Object);

        if (ShowGrid)
            Scene.Add(new SceneObject("Grid", m_Grid, Matrix4x4.Identity) { IsHelper = true });

        // Framing uses the shaded subsets, or the wireframe when shading is off; the other overlays are helpers.
        foreach (var s_Preview in m_Previews)
        {
            if (s_Preview.Index < Subsets.Count && !Subsets[s_Preview.Index].IsVisible)
                continue;

            if (ShowShaded && s_Preview.Shaded is { } s_Shaded)
                Scene.Add(new SceneObject($"Subset {s_Preview.Index}", s_Shaded, Matrix4x4.Identity));
            if (ShowWireframe && s_Preview.Wireframe is { } s_Wire)
                Scene.Add(new SceneObject($"Subset {s_Preview.Index} wireframe", s_Wire, Matrix4x4.Identity) { IsHelper = ShowShaded });
            if (ShowNormals && s_Preview.Normals is { } s_Normals)
                Scene.Add(new SceneObject($"Subset {s_Preview.Index} normals", s_Normals, Matrix4x4.Identity) { IsHelper = true });
        }

        if (ShowBounds && m_Bounds is not null)
            Scene.Add(new SceneObject("Bounds", m_Bounds, Matrix4x4.Identity) { IsHelper = true });
    }

    /// <summary>A grid on the XZ plane through the origin (where the game places the mesh), spaced to suit its size.</summary>
    private static Editor.Engine.Mesh Grid(Vector3 p_Min, Vector3 p_Max)
    {
        var s_Extent = MathF.Max(MathF.Max(p_Max.X - p_Min.X, p_Max.Z - p_Min.Z), 1e-3f);
        var s_Spacing = MathF.Pow(10, MathF.Floor(MathF.Log10(s_Extent / 2)));
        return Editor.Engine.Mesh.CreateGrid((int)MathF.Ceiling(s_Extent / s_Spacing), s_Spacing);
    }
}
