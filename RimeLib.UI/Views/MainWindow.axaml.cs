using System;
using Avalonia.Controls;
using RimeLib.UI.ViewModels;
using RimeLib.UI.Views.Dialogs;

namespace RimeLib.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs p_Args)
    {
        base.OnDataContextChanged(p_Args);
        if (DataContext is MainViewModel s_ViewModel)
            s_ViewModel.Dialogs = new DialogService(this);
    }

    protected override void OnClosed(EventArgs p_Args)
    {
        (DataContext as MainViewModel)?.Shutdown();
        base.OnClosed(p_Args);
    }
}
