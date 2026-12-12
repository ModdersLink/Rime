using System;
using System.Collections.Generic;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Engine;

namespace RimeLib.UI.ViewModels.Viewports;

/// <summary>
/// One viewport: a camera onto the shared scene. Each viewport is its own dock document, so it can be
/// moved, split, floated or closed independently.
/// </summary>
public sealed class ViewportViewModel : Document
{
    public ViewportViewModel(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo, ViewportKind p_Kind)
    {
        Scene = p_Scene;
        Selection = p_Selection;
        Gizmo = p_Gizmo;
        Camera = new Camera(p_Kind);
        Camera.Frame(p_Scene.GetBounds());
        Id = $"Viewport.{p_Kind}";
        Title = p_Kind.ToString();
    }

    public static IReadOnlyList<ViewportKind> Kinds { get; } = Enum.GetValues<ViewportKind>();

    public Scene Scene { get; }

    /// <summary>
    /// The scene's selection, shared with every other viewport onto it.
    /// </summary>
    public Selection Selection { get; }

    /// <summary>
    /// The transform gizmo, shared with every other viewport so they use the same mode.
    /// </summary>
    public Gizmo Gizmo { get; }

    public Camera Camera { get; }

    public ViewportKind Kind
    {
        get => Camera.Kind;
        set
        {
            if (Camera.Kind == value)
                return;

            Camera.SetKind(value);
            Camera.Frame(Scene.GetBounds());
            Title = value.ToString();
            OnPropertyChanged();
        }
    }
}
