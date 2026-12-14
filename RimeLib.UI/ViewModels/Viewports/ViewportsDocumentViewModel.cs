using System;
using System.Collections.Generic;
using System.Linq;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Core.Events;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Engine;

namespace RimeLib.UI.ViewModels.Viewports;

/// <summary>
/// The centre's <b>Viewports</b> tab: one document holding the viewports in a 2x2 grid of their own, with a
/// layout (and <see cref="ViewportLayoutFactory"/>) separate from the editor's. Each viewport is still a tab
/// that can be moved, split or floated within it; it can't be closed itself.
/// </summary>
public sealed class ViewportsDocumentViewModel : Document
{
    public ViewportsDocumentViewModel(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo, ViewportOptions p_Options)
    {
        Id = "Viewports";
        Title = "Viewports";
        CanClose = false;
        CanFloat = false;
        CanPin = false;

        LayoutFactory = new ViewportLayoutFactory(p_Scene, p_Selection, p_Gizmo, p_Options);
        Layout = LayoutFactory.CreateLayout();
        LayoutFactory.InitLayout(Layout);
    }

    /// <summary>The nested layout's factory: the grid, new viewports and combining them back.</summary>
    public ViewportLayoutFactory LayoutFactory { get; }

    /// <summary>The nested layout, shown by the document's own <c>DockControl</c>.</summary>
    public IRootDock Layout { get; }

    /// <summary>Opens another perspective viewport next to the existing ones.</summary>
    public void AddViewport() => LayoutFactory.AddViewport();

    /// <summary>Gathers the viewports back into the 2x2 grid (see <see cref="ViewportLayoutFactory.CombineViewports"/>).</summary>
    public void CombineViewports() => LayoutFactory.CombineViewports();
}

/// <summary>
/// The layout inside the <see cref="ViewportsDocumentViewModel"/>: four viewports in a 2x2 grid, each in its
/// own document dock, so each can be dragged, split or floated; <see cref="CombineViewports"/> gathers them back.
/// </summary>
public sealed class ViewportLayoutFactory(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo, ViewportOptions p_Options) : Factory
{
    // Reading order of the grid: top-left, top-right, bottom-left, bottom-right.
    private static readonly ViewportKind[] s_GridKinds =
        [ViewportKind.Top, ViewportKind.Front, ViewportKind.Left, ViewportKind.Perspective];

    private IRootDock? m_Root;
    private ProportionalDock? m_Area;

    /// <summary>A viewport was made the active one (clicked, or brought to the front).</summary>
    public event EventHandler<ViewportViewModel>? ViewportActivated;

    public override IRootDock CreateLayout()
    {
        // Never collapses, so it stays in place for CombineViewports even when every viewport is moved out.
        m_Area = new ProportionalDock
        {
            Id = "ViewportArea",
            Orientation = Orientation.Vertical,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(CreateGrid(s_GridKinds.Select(NewViewport).ToArray())),
        };

        var s_Root = CreateRootDock();
        s_Root.Id = "ViewportRoot";
        s_Root.IsCollapsable = false;
        s_Root.ActiveDockable = m_Area;
        s_Root.DefaultDockable = m_Area;
        s_Root.VisibleDockables = CreateList<IDockable>(m_Area);
        m_Root = s_Root;
        return s_Root;
    }

    public override void InitLayout(IDockable p_Layout)
    {
        // Floating viewports are hosted in Dock's own HostWindow, as the editor's tools are.
        HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => new HostWindow(),
        };

        ActiveDockableChanged += (_, p_Args) => OnActivated(p_Args);
        FocusedDockableChanged += (_, p_Args) =>
        {
            if (p_Args.Dockable is ViewportViewModel s_Viewport)
                ViewportActivated?.Invoke(this, s_Viewport);
        };

        base.InitLayout(p_Layout);
    }

    private void OnActivated(ActiveDockableChangedEventArgs p_Args)
    {
        if (p_Args.Dockable is ViewportViewModel s_Viewport)
            ViewportActivated?.Invoke(this, s_Viewport);
    }

    /// <summary>Opens another perspective viewport next to the existing ones.</summary>
    public void AddViewport()
    {
        var s_Dock = m_Area is null ? null : Enumerate(m_Area).OfType<IDocumentDock>().FirstOrDefault();
        if (s_Dock is null)
        {
            CombineViewports();
            return;
        }

        var s_Viewport = NewViewport(ViewportKind.Perspective);
        AddDockable(s_Dock, s_Viewport);
        SetActiveDockable(s_Viewport);
    }

    /// <summary>
    /// Gathers the viewports, wherever they were moved (including floating windows), back into the 2x2
    /// grid. Each slot reuses an open viewport of its kind, keeping its camera; missing kinds are created
    /// and extra viewports are closed.
    /// </summary>
    public void CombineViewports()
    {
        if (m_Root is null || m_Area is null)
            return;

        var s_Open = Enumerate(m_Root).OfType<ViewportViewModel>().ToList();
        foreach (var s_Viewport in s_Open)
            RemoveDockable(s_Viewport, true);

        // Floating windows that held only viewports are now empty, as are the containers left in the area.
        foreach (var s_Window in m_Root.Windows?.ToList() ?? [])
            RemoveWindow(s_Window);
        foreach (var s_Child in m_Area.VisibleDockables?.ToList() ?? [])
            RemoveDockable(s_Child, false);

        var s_Grid = s_GridKinds.Select(p_Kind =>
        {
            var s_Reused = s_Open.FirstOrDefault(p_Viewport => p_Viewport.Kind == p_Kind);
            if (s_Reused is null)
                return NewViewport(p_Kind);

            s_Open.Remove(s_Reused);
            return s_Reused;
        }).ToArray();

        AddDockable(m_Area, CreateGrid(s_Grid));
        SetActiveDockable(s_Grid[^1]);
    }

    private ViewportViewModel NewViewport(ViewportKind p_Kind) => new(p_Scene, p_Selection, p_Gizmo, p_Options, p_Kind);

    /// <summary>Two rows of two viewports, each in its own document dock so it can be moved on its own.</summary>
    private ProportionalDock CreateGrid(IReadOnlyList<ViewportViewModel> p_Viewports)
    {
        ProportionalDock Row(ViewportViewModel p_Left, ViewportViewModel p_Right) => new()
        {
            Orientation = Orientation.Horizontal,
            VisibleDockables = CreateList<IDockable>(
                CreateViewportDock(p_Left),
                new ProportionalDockSplitter(),
                CreateViewportDock(p_Right)),
        };

        return new ProportionalDock
        {
            Orientation = Orientation.Vertical,
            VisibleDockables = CreateList<IDockable>(
                Row(p_Viewports[0], p_Viewports[1]),
                new ProportionalDockSplitter(),
                Row(p_Viewports[2], p_Viewports[3])),
        };
    }

    private DocumentDock CreateViewportDock(ViewportViewModel p_Viewport) => new()
    {
        ActiveDockable = p_Viewport,
        VisibleDockables = CreateList<IDockable>(p_Viewport),
        CanCreateDocument = false,
    };

    /// <summary>A dockable and everything below it, including hidden dockables and floating windows of a root.</summary>
    private static IEnumerable<IDockable> Enumerate(IDockable p_Dockable)
    {
        yield return p_Dockable;

        if (p_Dockable is IDock { VisibleDockables: { } s_Children })
        {
            foreach (var s_Child in s_Children.SelectMany(Enumerate))
                yield return s_Child;
        }

        if (p_Dockable is not IRootDock s_Root)
            yield break;

        foreach (var s_Hidden in s_Root.HiddenDockables ?? [])
            yield return s_Hidden;

        foreach (var s_Window in s_Root.Windows ?? [])
        {
            if (s_Window.Layout is not null)
            {
                foreach (var s_Child in Enumerate(s_Window.Layout))
                    yield return s_Child;
            }
        }
    }
}
