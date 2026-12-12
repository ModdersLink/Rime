using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using RimeLib.UI.ViewModels.Assets;

namespace RimeLib.UI.Views.Assets;

public partial class AssetBrowserView : UserControl
{
    /// <summary>A thumbnail tile's width, margin included in <see cref="OnTilesSizeChanged"/>.</summary>
    public const double TileWidth = 96;

    public AssetBrowserView()
    {
        InitializeComponent();
    }

    private AssetBrowserViewModel? ViewModel => DataContext as AssetBrowserViewModel;

    private void OnListDoubleTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (ViewModel is { SelectedEntry: { } s_Entry } s_ViewModel)
            s_ViewModel.OpenCommand.Execute(s_Entry);
    }

    private void OnListKeyDown(object? p_Sender, KeyEventArgs p_Args)
    {
        if (p_Args.Key != Key.Enter || ViewModel is not { SelectedEntry: { } s_Entry } s_ViewModel)
            return;

        s_ViewModel.OpenCommand.Execute(s_Entry);
        p_Args.Handled = true;
    }

    private void OnTilePressed(object? p_Sender, PointerPressedEventArgs p_Args)
    {
        if (p_Sender is Control { DataContext: AssetEntry s_Entry })
            ViewModel?.SelectCommand.Execute(s_Entry);
    }

    private void OnTileDoubleTapped(object? p_Sender, TappedEventArgs p_Args)
    {
        if (p_Sender is Control { DataContext: AssetEntry s_Entry })
            ViewModel?.OpenCommand.Execute(s_Entry);
    }

    /// <summary>Fits as many tiles across as the width allows (tile + margins; room for the scroll bar).</summary>
    private void OnTilesSizeChanged(object? p_Sender, SizeChangedEventArgs p_Args)
    {
        if (ViewModel is { } s_ViewModel)
            s_ViewModel.GridColumns = System.Math.Max(1, (int)((p_Args.NewSize.Width - 20) / (TileWidth + 4)));
    }
}

/// <summary>Pixels (a view model's column width) ↔ a grid column's width.</summary>
public sealed class WidthConverter : IValueConverter
{
    public object? Convert(object? p_Value, Type p_TargetType, object? p_Parameter, CultureInfo p_Culture) =>
        p_Value is double s_Pixels ? new GridLength(s_Pixels) : GridLength.Auto;

    public object? ConvertBack(object? p_Value, Type p_TargetType, object? p_Parameter, CultureInfo p_Culture) =>
        p_Value is GridLength { IsAbsolute: true } s_Length ? s_Length.Value : Avalonia.Data.BindingOperations.DoNothing;
}
