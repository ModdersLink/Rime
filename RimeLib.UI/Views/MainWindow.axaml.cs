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

    private bool m_Closing;

    // Unsaved changes: ask (save or discard) before the window goes, then close for real.
    protected override async void OnClosing(WindowClosingEventArgs p_Args)
    {
        base.OnClosing(p_Args);
        if (m_Closing || DataContext is not MainViewModel { HasUnsavedChanges: true } s_ViewModel)
            return;

        p_Args.Cancel = true;
        m_Closing = true;
        await s_ViewModel.OfferToSaveAsync();
        Close();
    }

    protected override void OnClosed(EventArgs p_Args)
    {
        (DataContext as MainViewModel)?.Shutdown();
        base.OnClosed(p_Args);
    }
}
