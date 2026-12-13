using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RimeLib.UI.Views.Textures;

public partial class TextureViewerView : UserControl
{
    public TextureViewerView()
    {
        InitializeComponent();
    }

    private void OnFit(object? p_Sender, RoutedEventArgs p_Args) => Canvas.Fit();

    private void OnActualSize(object? p_Sender, RoutedEventArgs p_Args) => Canvas.ActualSize();
}
