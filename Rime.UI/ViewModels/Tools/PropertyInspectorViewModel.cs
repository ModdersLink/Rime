using CommunityToolkit.Mvvm.ComponentModel;
using Dock.Model.Mvvm.Controls;

namespace Rime.UI.ViewModels.Tools;

public class PropertyInspectorViewModel : Tool
{
    private object? m_SelectedObject;

    public object? SelectedObject
    {
        get => m_SelectedObject;
        set => SetProperty(ref m_SelectedObject, value);
    }
    
    public PropertyInspectorViewModel()
    {
        Id = "PropertyTool";
        Title = "Properties";
        CanClose = false;
    }
}