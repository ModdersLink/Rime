using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using RimeLib.Editor.Levels;
using RimeLib.UI.ViewModels.Levels;

namespace RimeLib.UI.Views.Viewports;

public partial class ViewportView : UserControl
{
    public ViewportView()
    {
        InitializeComponent();
        Viewport.ContextRequested += OnContextRequested;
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
