using System;
using Avalonia.Controls;
using RimeLib.UI.ViewModels.Dialogs;

namespace RimeLib.UI.Views.Dialogs;

/// <summary>Hosts a <see cref="DialogViewModel"/>; its content view comes from the app's data templates.</summary>
public partial class DialogWindow : Window
{
    public DialogWindow()
    {
        InitializeComponent();
    }

    public DialogWindow(DialogViewModel p_ViewModel) : this()
    {
        DataContext = p_ViewModel;
        p_ViewModel.CloseRequested += OnCloseRequested;
        Closed += (_, _) => p_ViewModel.CloseRequested -= OnCloseRequested;
    }

    private void OnCloseRequested(object? p_Sender, bool p_Result) => Close(p_Result);
}
