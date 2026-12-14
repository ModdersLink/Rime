using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Data.Converters;
using Avalonia.Input;
using RimeLib.UI.ViewModels.Assets;

namespace RimeLib.UI.Views.Assets;

public partial class AssetBrowserView : UserControl
{
    /// <summary>A thumbnail tile's width, margin included in <see cref="OnTilesSizeChanged"/>.</summary>
    public const double TileWidth = 96;

    private static readonly WidthConverter s_Width = new();

    private AssetBrowserViewModel? m_Columns;

    public AssetBrowserView()
    {
        InitializeComponent();
    }

    private AssetBrowserViewModel? ViewModel => DataContext as AssetBrowserViewModel;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (m_Columns is not null)
            m_Columns.ColumnsChanged -= OnColumnsChanged;
        m_Columns = ViewModel;
        if (m_Columns is not null)
            m_Columns.ColumnsChanged += OnColumnsChanged;

        BuildHeader();
    }

    private void OnColumnsChanged(object? p_Sender, EventArgs p_Args) => BuildHeader();

    /// <summary>
    /// The list's header, from the shown columns only: a splitter between two shown columns resizes those
    /// two, never a hidden one. The rows give a hidden column and the gap before it no width, so they line up.
    /// </summary>
    private void BuildHeader()
    {
        Header.ColumnDefinitions.Clear();
        Header.Children.Clear();
        if (ViewModel is not { } s_ViewModel)
            return;

        foreach (var s_Column in s_ViewModel.Columns)
        {
            if (!s_Column.IsShown && !s_Column.IsFill)
                continue;

            if (Header.ColumnDefinitions.Count > 0)
            {
                Header.ColumnDefinitions.Add(new ColumnDefinition(AssetColumn.GapWidth, GridUnitType.Pixel));
                var s_Splitter = new GridSplitter { ResizeDirection = GridResizeDirection.Columns, Background = Avalonia.Media.Brushes.Transparent };
                Grid.SetColumn(s_Splitter, Header.ColumnDefinitions.Count - 1);
                Header.Children.Add(s_Splitter);
            }

            // The last column fills what's left, shown or not, so the header and rows end together.
            var s_Definition = new ColumnDefinition { MinWidth = s_Column.MinWidth };
            if (s_Column.IsFill)
                s_Definition.Width = new GridLength(1, GridUnitType.Star);
            else
                s_Definition.Bind(ColumnDefinition.WidthProperty, new Binding(nameof(AssetColumn.Width))
                {
                    Source = s_Column,
                    Mode = BindingMode.TwoWay,
                    Converter = s_Width,
                });
            Header.ColumnDefinitions.Add(s_Definition);

            if (!s_Column.IsShown)
                continue;

            Control s_Cell = s_Column.Sort is { } s_Sort
                ? new Button
                {
                    Classes = { "header" },
                    [!ContentControl.ContentProperty] = new Binding(nameof(AssetColumn.Header)) { Source = s_Column },
                    Command = s_ViewModel.SortCommand,
                    CommandParameter = s_Sort,
                }
                : new TextBlock
                {
                    Text = s_Column.Title,
                    FontSize = 12,
                    FontWeight = Avalonia.Media.FontWeight.SemiBold,
                    Margin = new Avalonia.Thickness(4, 2),
                    VerticalAlignment = VerticalAlignment.Center,
                };
            if (s_Column.Sort is null)
                ToolTip.SetTip(s_Cell, "Read in the background for the rows shown; not sortable");
            Grid.SetColumn(s_Cell, Header.ColumnDefinitions.Count - 1);
            Header.Children.Add(s_Cell);
        }
    }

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
