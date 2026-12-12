using System;
using System.Collections.Generic;
using System.Linq;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Engine;
using RimeLib.UI.ViewModels.Tools;
using RimeLib.UI.ViewModels.Viewports;

namespace RimeLib.UI.ViewModels;

/// <summary>
/// Builds the editor layout: tool panes on both sides and, in the middle, four viewports in a 2x2 grid.
/// Each viewport is its own document, so it can be dragged, split, floated or closed;
/// <see cref="CombineViewports"/> gathers them back into the grid.
/// </summary>
public class DockFactory(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo) : Factory
{
    // Reading order of the grid: top-left, top-right, bottom-left, bottom-right.
    private static readonly ViewportKind[] s_GridKinds =
        [ViewportKind.Top, ViewportKind.Front, ViewportKind.Left, ViewportKind.Perspective];

    private IRootDock? m_Root;
    private ProportionalDock? m_ViewportArea;

    public override IRootDock CreateLayout()
    {
        var s_Tool1 = new ToolViewModel { Id = "Tool1", Title = "Tool1" };
        var s_Tool2 = new ToolViewModel { Id = "Tool2", Title = "Tool2" };
        var s_Tool3 = new ToolViewModel { Id = "Tool3", Title = "Tool3" };

        var s_LeftDock = new ToolDock
        {
            Id = "LeftDock",
            Proportion = 0.2,
            Alignment = Alignment.Left,
            ActiveDockable = s_Tool1,
            VisibleDockables = CreateList<IDockable>(s_Tool1, s_Tool2),
        };

        var s_RightDock = new ToolDock
        {
            Id = "RightDock",
            Proportion = 0.2,
            Alignment = Alignment.Right,
            ActiveDockable = s_Tool3,
            VisibleDockables = CreateList<IDockable>(s_Tool3),
        };

        // Never collapses, so it stays in place for CombineViewports even when every viewport is moved out.
        m_ViewportArea = new ProportionalDock
        {
            Id = "Viewports",
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(
                CreateViewportGrid(s_GridKinds.Select(p_Kind => new ViewportViewModel(p_Scene, p_Selection, p_Gizmo, p_Kind)).ToArray())),
        };

        var s_MainLayout = new ProportionalDock
        {
            Id = "MainLayout",
            Orientation = Orientation.Horizontal,
            VisibleDockables = CreateList<IDockable>(
                s_LeftDock,
                new ProportionalDockSplitter(),
                m_ViewportArea,
                new ProportionalDockSplitter(),
                s_RightDock),
        };

        var s_Root = CreateRootDock();
        s_Root.Id = "Root";
        s_Root.IsCollapsable = false;
        s_Root.ActiveDockable = s_MainLayout;
        s_Root.DefaultDockable = s_MainLayout;
        s_Root.VisibleDockables = CreateList<IDockable>(s_MainLayout);

        m_Root = s_Root;
        return s_Root;
    }

    public override void InitLayout(IDockable p_Layout)
    {
        // Floating (undocked) windows are hosted in Dock's own HostWindow.
        HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => new HostWindow(),
        };

        base.InitLayout(p_Layout);
    }

    /// <summary>
    /// Opens another perspective viewport next to the existing ones.
    /// </summary>
    public void AddViewport()
    {
        var s_Viewport = new ViewportViewModel(p_Scene, p_Selection, p_Gizmo, ViewportKind.Perspective);
        var s_Dock = m_ViewportArea is null
            ? null
            : EnumerateDockables(m_ViewportArea).OfType<IDocumentDock>().FirstOrDefault();

        if (s_Dock is null)
        {
            CombineViewports();
            return;
        }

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
        if (m_Root is null || m_ViewportArea is null)
            return;

        var s_Open = EnumerateDockables(m_Root).OfType<ViewportViewModel>().ToList();
        foreach (var s_Viewport in s_Open)
            RemoveDockable(s_Viewport, true);

        // Floating windows that held only viewports are now empty, as may be containers left in the area.
        foreach (var s_Window in m_Root.Windows?.ToList() ?? [])
        {
            if (s_Window.Layout is null || !EnumerateDockables(s_Window.Layout).Any(IsContent))
                RemoveWindow(s_Window);
        }

        foreach (var s_Child in m_ViewportArea.VisibleDockables?.ToList() ?? [])
        {
            if (!EnumerateDockables(s_Child).Any(IsContent))
                RemoveDockable(s_Child, false);
        }

        var s_Grid = s_GridKinds.Select(p_Kind =>
        {
            var s_Reused = s_Open.FirstOrDefault(p_Viewport => p_Viewport.Kind == p_Kind);
            if (s_Reused is null)
                return new ViewportViewModel(p_Scene, p_Selection, p_Gizmo, p_Kind);

            s_Open.Remove(s_Reused);
            return s_Reused;
        }).ToArray();

        AddDockable(m_ViewportArea, CreateViewportGrid(s_Grid));
        SetActiveDockable(s_Grid[^1]);
    }

    /// <summary>
    /// Two rows of two viewports, each in its own document dock so it can be moved on its own.
    /// </summary>
    private ProportionalDock CreateViewportGrid(IReadOnlyList<ViewportViewModel> p_Viewports)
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

    /// <summary>
    /// Whether a dockable is content (a document or tool) rather than layout (a dock or splitter).
    /// </summary>
    private static bool IsContent(IDockable p_Dockable) => p_Dockable is not (IDock or IProportionalDockSplitter);

    /// <summary>
    /// A dockable and everything below it, including hidden dockables and floating windows of a root.
    /// </summary>
    private static IEnumerable<IDockable> EnumerateDockables(IDockable p_Dockable)
    {
        yield return p_Dockable;

        if (p_Dockable is IDock { VisibleDockables: { } s_Children })
        {
            foreach (var s_Child in s_Children.SelectMany(EnumerateDockables))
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
                foreach (var s_Child in EnumerateDockables(s_Window.Layout))
                    yield return s_Child;
            }
        }
    }
}
