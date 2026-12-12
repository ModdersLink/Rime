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
/// <see cref="CombineViewports"/> gathers them back into the grid. The left dock holds the game
/// explorers (<paramref name="p_LeftTools"/>); the bottom dock, below the centre, holds the asset
/// browser (<paramref name="p_BottomTools"/>).
/// </summary>
public class DockFactory(Scene p_Scene, Selection p_Selection, Gizmo p_Gizmo, Func<IReadOnlyList<IDockable>> p_LeftTools, Func<IReadOnlyList<IDockable>> p_BottomTools) : Factory
{
    // Reading order of the grid: top-left, top-right, bottom-left, bottom-right.
    private static readonly ViewportKind[] s_GridKinds =
        [ViewportKind.Top, ViewportKind.Front, ViewportKind.Left, ViewportKind.Perspective];

    private IRootDock? m_Root;
    private ProportionalDock? m_ViewportArea;
    private ToolDock? m_LeftDock;
    private ToolDock? m_RightDock;
    private ToolDock? m_BottomDock;
    private DocumentDock? m_DocumentDock;

    /// <summary>The right dock's placeholder tool (to become the property grid).</summary>
    public ToolViewModel? Tool3 { get; private set; }

    public override IRootDock CreateLayout()
    {
        var s_Tool3 = new ToolViewModel { Id = "Tool3", Title = "Tool3" };
        Tool3 = s_Tool3;
        var s_LeftTools = p_LeftTools();

        // Never collapses, so explorers always have a home even after every tab is moved out.
        var s_LeftDock = new ToolDock
        {
            Id = "LeftDock",
            Proportion = 0.2,
            Alignment = Alignment.Left,
            IsCollapsable = false,
            ActiveDockable = s_LeftTools.FirstOrDefault(),
            VisibleDockables = CreateList(s_LeftTools.ToArray()),
        };
        m_LeftDock = s_LeftDock;

        var s_RightDock = new ToolDock
        {
            Id = "RightDock",
            Proportion = 0.2,
            Alignment = Alignment.Right,
            IsCollapsable = false,
            ActiveDockable = s_Tool3,
            VisibleDockables = CreateList<IDockable>(s_Tool3),
        };

        m_RightDock = s_RightDock;
        m_DocumentDock = null;

        // Never collapses, so it stays in place for CombineViewports even when every viewport is moved out.
        m_ViewportArea = new ProportionalDock
        {
            Id = "Viewports",
            Orientation = Orientation.Vertical,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(
                CreateViewportGrid(s_GridKinds.Select(p_Kind => new ViewportViewModel(p_Scene, p_Selection, p_Gizmo, p_Kind)).ToArray())),
        };

        var s_BottomTools = p_BottomTools();
        var s_BottomDock = new ToolDock
        {
            Id = "BottomDock",
            Proportion = 0.3,
            Alignment = Alignment.Bottom,
            IsCollapsable = false,
            ActiveDockable = s_BottomTools.FirstOrDefault(),
            VisibleDockables = CreateList(s_BottomTools.ToArray()),
        };
        m_BottomDock = s_BottomDock;

        // The viewports (and documents) above, the asset browser below.
        var s_Centre = new ProportionalDock
        {
            Id = "Centre",
            Orientation = Orientation.Vertical,
            VisibleDockables = CreateList<IDockable>(
                m_ViewportArea,
                new ProportionalDockSplitter(),
                s_BottomDock),
        };

        var s_MainLayout = new ProportionalDock
        {
            Id = "MainLayout",
            Orientation = Orientation.Horizontal,
            VisibleDockables = CreateList<IDockable>(
                s_LeftDock,
                new ProportionalDockSplitter(),
                s_Centre,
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
        // Closing a tool tab only hides it (into the root's hidden list), so it can be shown again
        // from the Window menu; its view model, and a game's session, stay alive.
        HideToolsOnClose = true;

        // Floating (undocked) windows are hosted in Dock's own HostWindow.
        HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => new HostWindow(),
        };

        base.InitLayout(p_Layout);
    }

    /// <summary>
    /// Shows a tool and brings its tab to the front: a hidden (closed) tool goes back where it was,
    /// or to the left dock when that place is gone (e.g. its floating window was closed); a tool
    /// that was never shown is added to the left dock.
    /// </summary>
    public void ShowTool(IDockable p_Tool, bool p_Activate = true) => ShowIn(m_LeftDock, p_Tool, p_Activate);

    /// <summary>As <see cref="ShowTool"/>, with the bottom dock as the default place (the asset browser).</summary>
    public void ShowBottomTool(IDockable p_Tool, bool p_Activate = true) => ShowIn(m_BottomDock, p_Tool, p_Activate);

    /// <summary>As <see cref="ShowTool"/>, with the right dock as the default place (property grids).</summary>
    public void ShowRightTool(IDockable p_Tool, bool p_Activate = true) => ShowIn(m_RightDock, p_Tool, p_Activate);

    /// <summary>
    /// Shows a document in the centre area, below the viewport grid. The documents dock is made the
    /// first time; a closed document is added back.
    /// </summary>
    public void ShowDocument(IDockable p_Document, bool p_Activate = true)
    {
        if (m_Root is null || m_ViewportArea is null)
            return;

        if (m_DocumentDock is null || !IsShown(m_DocumentDock))
        {
            // A documents dock that collapsed (its last document closed) may leave its splitter behind.
            CleanupOrphanedSplitters(m_ViewportArea);
            m_DocumentDock = new DocumentDock { Id = "Documents", CanCreateDocument = false, Proportion = 0.4 };
            AddDockable(m_ViewportArea, new ProportionalDockSplitter());
            AddDockable(m_ViewportArea, m_DocumentDock);
        }

        ShowIn(m_DocumentDock, p_Document, p_Activate);
    }

    private void ShowIn(IDock? p_Dock, IDockable p_Dockable, bool p_Activate)
    {
        if (m_Root is null || p_Dock is null)
            return;

        if (m_Root.HiddenDockables?.Contains(p_Dockable) == true)
            RestoreDockable(p_Dockable);

        if (!IsShown(p_Dockable))
        {
            m_Root.HiddenDockables?.Remove(p_Dockable);
            AddDockable(p_Dock, p_Dockable);
        }

        if (p_Activate || p_Dock.ActiveDockable is null)
            SetActiveDockable(p_Dockable);
    }

    /// <summary>Shows a tool in a floating window of its own.</summary>
    public void FloatTool(IDockable p_Tool)
    {
        ShowTool(p_Tool);
        FloatDockable(p_Tool);
    }

    /// <summary>Takes a tool out of the layout for good, whether shown or hidden.</summary>
    public void RemoveTool(IDockable p_Tool)
    {
        if (m_Root is null)
            return;

        if (m_Root.HiddenDockables?.Remove(p_Tool) == true)
            return;

        if (IsShown(p_Tool))
            RemoveDockable(p_Tool, false);
    }

    /// <summary>Whether a tool is in the layout and not hidden (docked or floating).</summary>
    public bool IsShown(IDockable p_Tool) => m_Root is not null && EnumerateShown(m_Root).Contains(p_Tool);

    /// <summary>Takes a document out of the layout for good.</summary>
    public void RemoveDocument(IDockable p_Document) => RemoveTool(p_Document);

    /// <summary>The tools in the layout, shown or hidden.</summary>
    public IEnumerable<IDockable> Tools() => m_Root is null ? [] : EnumerateDockables(m_Root).Where(p_D => p_D is Tool);

    /// <summary>A dockable and everything shown below it: docks and floating windows, not hidden dockables.</summary>
    private static IEnumerable<IDockable> EnumerateShown(IDockable p_Dockable)
    {
        yield return p_Dockable;

        if (p_Dockable is IDock { VisibleDockables: { } s_Children })
        {
            foreach (var s_Child in s_Children.SelectMany(EnumerateShown))
                yield return s_Child;
        }

        if (p_Dockable is IRootDock { Windows: { } s_Windows })
        {
            foreach (var s_Window in s_Windows)
            {
                if (s_Window.Layout is not null)
                {
                    foreach (var s_Child in EnumerateShown(s_Window.Layout))
                        yield return s_Child;
                }
            }
        }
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
            if (s_Child != m_DocumentDock && !EnumerateDockables(s_Child).Any(IsContent))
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

        // The grid goes above the documents dock (and its splitter), if there is one.
        InsertDockable(m_ViewportArea, CreateViewportGrid(s_Grid), 0);
        if (m_DocumentDock is not null && m_ViewportArea.VisibleDockables?.Count == 2)
            InsertDockable(m_ViewportArea, new ProportionalDockSplitter(), 1);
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
