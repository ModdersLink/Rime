using CommunityToolkit.Mvvm.ComponentModel;

namespace RimeLib.UI.ViewModels.Assets;

/// <summary>
/// One column of the asset browser's list: its width, whether it's shown, and its header text. A hidden
/// column keeps its width for when it's shown again; the list's rows use <see cref="RowWidth"/> and
/// <see cref="Gap"/>, which are 0 while it's hidden.
/// </summary>
public sealed partial class AssetColumn : ObservableObject
{
    public const double GapWidth = 4;

    public AssetColumn(string p_Key, string p_Title, AssetSortColumn? p_Sort, double p_Width, double p_MinWidth, bool p_CanHide = true, bool p_IsFill = false)
    {
        Key = p_Key;
        Title = p_Title;
        Sort = p_Sort;
        Width = p_Width;
        MinWidth = p_MinWidth;
        CanHide = p_CanHide;
        IsFill = p_IsFill;
        Header = p_Title;
    }

    /// <summary>The name saved in the settings.</summary>
    public string Key { get; }

    public string Title { get; }

    /// <summary>What clicking the header sorts by; null for a column that can't be sorted.</summary>
    public AssetSortColumn? Sort { get; }

    public double MinWidth { get; }

    /// <summary>False for the name, which is always shown.</summary>
    public bool CanHide { get; }

    /// <summary>The last column, which takes the width left over.</summary>
    public bool IsFill { get; }

    /// <summary>The title, with an arrow while the list is sorted by this column.</summary>
    [ObservableProperty]
    public partial string Header { get; set; }

    /// <summary>Pixels, set by the header's splitters.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RowWidth))]
    public partial double Width { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RowWidth), nameof(Gap))]
    public partial bool IsShown { get; set; } = true;

    public double RowWidth => IsShown ? Width : 0;

    /// <summary>The space before the column, where the header's splitter is.</summary>
    public double Gap => IsShown ? GapWidth : 0;
}
