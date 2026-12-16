using Avalonia.Controls;
using Avalonia.Input;
using RimeLib.UI.ViewModels.Explorer;

namespace RimeLib.UI.Views.Explorer;

public partial class GameExplorerView : UserControl
{
    public GameExplorerView()
    {
        InitializeComponent();
    }

    private GameExplorerViewModel? ViewModel => DataContext as GameExplorerViewModel;

    private void OnRowDoubleTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (ViewModel is { SelectedRow: { } s_Row } s_ViewModel)
            s_ViewModel.OpenCommand.Execute(s_Row);
    }

    /// <summary>Enter opens; Right expands; Left collapses, or moves to the parent.</summary>
    private void OnRowKeyDown(object? p_Sender, KeyEventArgs p_Args)
    {
        if (ViewModel is not { SelectedRow: { } s_Row } s_ViewModel)
            return;

        switch (p_Args.Key)
        {
            case Key.Enter:
                s_ViewModel.OpenCommand.Execute(s_Row);
                break;
            case Key.Right when s_Row.IsExpandable && !s_Row.IsExpanded:
                s_ViewModel.ToggleExpandCommand.Execute(s_Row);
                break;
            case Key.Left when s_Row.IsExpanded:
                s_ViewModel.ToggleExpandCommand.Execute(s_Row);
                break;
            case Key.Left when s_Row.Parent is not null:
                s_ViewModel.SelectedRow = s_Row.Parent;
                break;
            default:
                return;
        }

        p_Args.Handled = true;
    }
}
