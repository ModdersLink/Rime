using CommunityToolkit.Mvvm.ComponentModel;

namespace RimeLib.UI.ViewModels.Viewports;

/// <summary>What every viewport shows over its image, from the View menu.</summary>
public sealed partial class ViewportOptions : ObservableObject
{
    /// <summary>Frames drawn per second, in the top right corner.</summary>
    [ObservableProperty]
    public partial bool ShowFps { get; set; }

    /// <summary>The camera's position and its flying speed, in the top right corner.</summary>
    [ObservableProperty]
    public partial bool ShowPosition { get; set; }
}
