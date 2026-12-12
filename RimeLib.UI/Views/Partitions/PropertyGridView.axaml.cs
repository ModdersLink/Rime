using Avalonia.Controls;
using Avalonia.Input;
using RimeLib.UI.ViewModels.Partitions;

namespace RimeLib.UI.Views.Partitions;

public partial class PropertyGridView : UserControl
{
    public PropertyGridView()
    {
        InitializeComponent();
    }

    private PropertyGridViewModel? ViewModel => DataContext as PropertyGridViewModel;

    private void OnLinkTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (p_Sender is Control { DataContext: PropertyRow s_Row })
        {
            ViewModel?.FollowCommand.Execute(s_Row);
            p_Args.Handled = true;
        }
    }

    /// <summary>Double-click follows a reference, or expands and collapses a struct or array.</summary>
    private void OnRowDoubleTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (ViewModel is not { SelectedRow: { } s_Row } s_ViewModel)
            return;

        if (s_Row.IsReference)
            s_ViewModel.FollowCommand.Execute(s_Row);
        else
            s_ViewModel.ToggleExpandCommand.Execute(s_Row);
    }

    /// <summary>Enter follows a reference; Right expands; Left collapses.</summary>
    private void OnRowKeyDown(object? p_Sender, KeyEventArgs p_Args)
    {
        if (ViewModel is not { SelectedRow: { } s_Row } s_ViewModel)
            return;

        switch (p_Args.Key)
        {
            case Key.Enter when s_Row.IsReference:
                s_ViewModel.FollowCommand.Execute(s_Row);
                break;
            case Key.Right when s_Row.IsExpandable && !s_Row.IsExpanded:
            case Key.Left when s_Row.IsExpanded:
                s_ViewModel.ToggleExpandCommand.Execute(s_Row);
                break;
            default:
                return;
        }

        p_Args.Handled = true;
    }
}
