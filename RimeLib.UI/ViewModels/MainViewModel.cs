using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;

namespace RimeLib.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DockFactory m_Factory = new();

    [ObservableProperty]
    public partial IRootDock? Layout { get; set; }

    public MainViewModel()
    {
        ResetLayout();
    }

    [RelayCommand]
    private void ResetLayout()
    {
        if (Layout?.Close.CanExecute(null) == true)
            Layout.Close.Execute(null);

        var s_Layout = m_Factory.CreateLayout();
        m_Factory.InitLayout(s_Layout);
        Layout = s_Layout;
    }
}
