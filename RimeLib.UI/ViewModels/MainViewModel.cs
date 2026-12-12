using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;
using RimeLib.Editor.Engine;

namespace RimeLib.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DockFactory m_Factory;

    public MainViewModel()
    {
        m_Factory = new DockFactory(Scene, Selection, Gizmo);
        ResetLayout();
    }

    /// <summary>
    /// The scene every viewport shows.
    /// </summary>
    public Scene Scene { get; } = Scene.CreateDefault();

    /// <summary>
    /// The selected objects of <see cref="Scene"/>.
    /// </summary>
    public Selection Selection { get; } = new();

    /// <summary>
    /// The move / rotate / scale gizmo of the selection.
    /// </summary>
    public Gizmo Gizmo { get; } = new();

    [ObservableProperty]
    public partial IRootDock? Layout { get; set; }

    [RelayCommand]
    private void ResetLayout()
    {
        if (Layout?.Close.CanExecute(null) == true)
            Layout.Close.Execute(null);

        var s_Layout = m_Factory.CreateLayout();
        m_Factory.InitLayout(s_Layout);
        Layout = s_Layout;
    }

    [RelayCommand]
    private void CombineViewports() => m_Factory.CombineViewports();

    [RelayCommand]
    private void NewViewport() => m_Factory.AddViewport();
}
