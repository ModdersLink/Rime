using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Threading;
using RimeLib.UI.ViewModels.Viewports;
using System.Linq;
using Avalonia.Controls;
using RimeLib.Editor.Levels;
using RimeLib.UI.ViewModels.Levels;

namespace RimeLib.UI.Views.Viewports;

public partial class ViewportView : UserControl
{
    private readonly DispatcherTimer m_StatsTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private ViewportOptions? m_Options;

    public ViewportView()
    {
        InitializeComponent();
        Viewport.ContextRequested += OnContextRequested;
        m_StatsTimer.Tick += (_, _) => UpdateStats();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (m_Options is not null)
            m_Options.PropertyChanged -= OnOptionsChanged;
        m_Options = (DataContext as ViewportViewModel)?.Options;
        if (m_Options is not null)
            m_Options.PropertyChanged += OnOptionsChanged;
        OnOptionsChanged(null, null);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        m_StatsTimer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        OnOptionsChanged(null, null);
    }

    /// <summary>Shows the stats box and runs its timer only while something in it is turned on.</summary>
    private void OnOptionsChanged(object? p_Sender, PropertyChangedEventArgs? p_Args)
    {
        var s_Shown = m_Options is { } s_Options && (s_Options.ShowFps || s_Options.ShowPosition);
        Stats.IsVisible = s_Shown;
        if (s_Shown && VisualRoot is not null)
        {
            UpdateStats();
            m_StatsTimer.Start();
        }
        else
        {
            m_StatsTimer.Stop();
        }
    }

    private void UpdateStats()
    {
        if (m_Options is not { } s_Options || DataContext is not ViewportViewModel s_ViewModel)
            return;

        FpsText.IsVisible = s_Options.ShowFps;
        if (s_Options.ShowFps)
        {
            var s_Fps = Viewport.FramesPerSecond;
            FpsText.Text = s_Fps == 0 ? "FPS  idle"
                : Viewport.FrameMilliseconds is { } s_Ms ? $"FPS  {s_Fps,3}  {s_Ms,5:0.0} ms" : $"FPS  {s_Fps,3}";
        }

        PositionText.IsVisible = s_Options.ShowPosition;
        if (s_Options.ShowPosition)
        {
            var s_Position = s_ViewModel.Camera.Position;
            PositionText.Text = string.Create(CultureInfo.InvariantCulture, $"X {s_Position.X,9:0.00}  Y {s_Position.Y,9:0.00}  Z {s_Position.Z,9:0.00}");

            // The flying speed (WASD while holding the right button); the wheel while flying changes it.
            var s_Fast = Viewport.IsFlyingFast;
            var s_Speed = Viewport.FlySpeed * (s_Fast ? SceneViewport.FastMultiplier : 1f);
            SpeedText.Text = string.Create(CultureInfo.InvariantCulture, $"Speed {s_Speed:0.##} m/s{(s_Fast ? " (Shift)" : "")}");
        }
        SpeedText.IsVisible = s_Options.ShowPosition;
    }

    /// <summary>A right click on a level object: offer its partition, and its parents', in the property grid.</summary>
    private void OnContextRequested(object? p_Sender, ViewportContextEventArgs p_Args)
    {
        if (p_Args.Hit?.Tag is not LevelObjectItem s_Item)
            return;

        var s_Level = s_Item.Owner;
        var s_Own = LevelViewModel.OwnSourceOf(s_Item);
        var s_Parents = LevelViewModel.ParentSourcesOf(s_Item);

        var s_Items = new List<object>
        {
            Entry("View in _Property Grid", s_Own, s_Level),
        };

        if (s_Parents.Count == 1)
        {
            s_Items.Add(Entry("View _Parent in Property Grid", s_Parents[0], s_Level));
        }
        else if (s_Parents.Count > 1)
        {
            // Nearest first; the last is the reference placed in the level, which a move edits.
            var s_Sub = new List<object>();
            for (var i = 0; i < s_Parents.Count; i++)
            {
                var s_Note = i == 0 ? " (nearest)" : i == s_Parents.Count - 1 ? " (placed in the level)" : "";
                s_Sub.Add(Entry(Escape(s_Parents[i].Partition) + s_Note, s_Parents[i], s_Level, false));
            }

            s_Items.Add(new MenuItem { Header = "View _Parent in Property Grid", ItemsSource = s_Sub });
        }

        // These act on the selection: the clicked object, with the rest of its prefab instance unless editing
        // inside the prefab. Each turns into its opposite when the whole selection already has it.
        var s_Selected = s_Level.SelectedItems();
        var s_Transparent = s_Selected.Count > 0 && s_Selected.All(p_I => p_I.Opacity < 1);
        var s_Locked = s_Selected.Count > 0 && s_Selected.All(p_I => p_I.IsLocked);
        s_Items.Add(new Separator());
        s_Items.Add(Action(s_Transparent ? "Set _Opaque" : "Set _Transparent", () => s_Level.SetSelectedOpacity(s_Transparent ? 1 : 0.5)));
        s_Items.Add(Action(s_Locked ? "_Unlock Object" : "_Lock Object",
            () => (s_Locked ? s_Level.UnlockSelectedCommand : s_Level.LockSelectedCommand).Execute(null)));

        new ContextMenu { ItemsSource = s_Items }.Open(Viewport);
    }

    private static MenuItem Action(string p_Header, System.Action p_Run)
    {
        var s_Item = new MenuItem { Header = p_Header };
        s_Item.Click += (_, _) => p_Run();
        return s_Item;
    }

    private static MenuItem Entry(string p_Header, PlacementSource p_Source, LevelViewModel p_Level, bool p_ShowPartition = true)
    {
        var s_Item = new MenuItem { Header = p_ShowPartition ? $"{p_Header}: {Escape(p_Source.Partition)}" : p_Header };
        s_Item.Click += (_, _) => p_Level.OpenSourceOf(p_Source);
        return s_Item;
    }

    /// <summary>Keeps a name's underscores (mp_001) from being read as access keys.</summary>
    private static string Escape(string p_Text) => p_Text.Replace("_", "__");
}
