using System.Windows.Input;
using Dock.Model.Mvvm.Controls;

namespace RimeLib.UI.ViewModels.Tools;

/// <summary>
/// Shown in the left dock when there's no game explorer to show: no project, or a project without
/// games. Offers the next step.
/// </summary>
public sealed class StartViewModel : Tool
{
    public StartViewModel(MainViewModel p_Main)
    {
        Main = p_Main;
        Id = "start";
        Title = "Game Explorer";
        CanClose = false;
    }

    public MainViewModel Main { get; }
}
