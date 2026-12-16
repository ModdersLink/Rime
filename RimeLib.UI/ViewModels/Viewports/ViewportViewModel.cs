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
    public ViewportViewModel(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo, ViewportOptions p_Options, ViewportKind p_Kind)
    {
        Options = p_Options;
        Scene = p_Scene;
        Selection = p_Selection;
        Gizmo = p_Gizmo;
        Camera = new Camera(p_Kind);
        Camera.Frame(p_Scene.GetBounds());
        Id = $"Viewport.{p_Kind}";
        Title = p_Kind.ToString();
    }

    public static IReadOnlyList<ViewportKind> Kinds { get; } = Enum.GetValues<ViewportKind>();

    /// <summary>The render modes, for the viewport's second drop-down; Lit is listed but not available yet.</summary>
    public static IReadOnlyList<RenderModeChoice> RenderModes { get; } =
    [
        new(RenderMode.Unlit, "Unlit", true),
        new(RenderMode.Flat, "Flat", true),
        new(RenderMode.Textured, "Textured", true),
        new(RenderMode.Lit, "Lit (not yet)", false),
    ];

    private RenderModeChoice m_RenderModeChoice = RenderModes[0];

    /// <summary>How this viewport draws meshes.</summary>
    public RenderModeChoice RenderModeChoice
    {
        get => m_RenderModeChoice;
        set
        {
            if (value == m_RenderModeChoice || !value.IsAvailable)
                return;
            m_RenderModeChoice = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(RenderMode));
        }
    }

    public RenderMode RenderMode => m_RenderModeChoice.Mode;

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

    /// <summary>The overlays every viewport shows (View menu).</summary>
    public ViewportOptions Options { get; }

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

/// <summary>A render mode as the viewport's drop-down lists it; one not available yet is shown greyed out.</summary>
public sealed record RenderModeChoice(RenderMode Mode, string Label, bool IsAvailable)
{
    public override string ToString() => Label;
}
