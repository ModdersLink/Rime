using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>Place in Bundle: the bundle of the level an added partition goes into; none for the level's main bundle.</summary>
public sealed partial class PlaceInBundleDialogViewModel : DialogViewModel
{
    public const string MainBundle = "(the level's main bundle)";

    public PlaceInBundleDialogViewModel(IDialogService p_Dialogs, string p_Partition, IReadOnlyList<string> p_Bundles, string? p_Current) : base(p_Dialogs)
    {
        Partition = p_Partition;
        Bundles = p_Bundles.Prepend(MainBundle).ToList();
        Selected = p_Current ?? MainBundle;
    }

    public override string Title => "Place in Bundle";

    public override string ConfirmText => "Place";

    public string Partition { get; }

    /// <summary>The bundles of what is mounted, the main bundle first. Another name can be typed.</summary>
    public IReadOnlyList<string> Bundles { get; }

    [ObservableProperty]
    public partial string Selected { get; set; }

    partial void OnSelectedChanged(string value) =>
        Problem = string.IsNullOrWhiteSpace(value) ? "Choose a bundle." : null;

    /// <summary>The chosen bundle; none for the level's main bundle.</summary>
    public string? Bundle => Selected == MainBundle || string.IsNullOrWhiteSpace(Selected) ? null : Selected.Trim();
}
