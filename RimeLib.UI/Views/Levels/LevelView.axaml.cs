using Avalonia.Controls;
using Avalonia.Input;
using RimeLib.UI.ViewModels.Levels;

namespace RimeLib.UI.Views.Levels;

public partial class LevelView : UserControl
{
    public LevelView()
    {
        InitializeComponent();
    }

    // Double-clicking an object opens where its transform comes from.
    private void OnObjectDoubleTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (DataContext is LevelViewModel { SelectedItem: not null } s_Level)
            s_Level.OpenSourceCommand.Execute(null);
    }
}
