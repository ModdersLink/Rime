using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>New Project: a name and the folder to create it in.</summary>
public sealed partial class NewProjectDialogViewModel : DialogViewModel
{
    public NewProjectDialogViewModel(IDialogService p_Dialogs, string p_Location) : base(p_Dialogs)
    {
        Location = p_Location;
        Validate();
    }

    public override string Title => "New Project";

    public override string ConfirmText => "Create";

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    /// <summary>The folder the project's own folder is created in.</summary>
    [ObservableProperty]
    public partial string Location { get; set; }

    /// <summary>Where the project file will be, for the dialog to show.</summary>
    public string? ProjectFile => string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Location)
        ? null
        : Path.Combine(Location, Name.Trim(), Name.Trim() + RimeLib.Editor.Projects.Project.Extension);

    partial void OnNameChanged(string value) => Validate();

    partial void OnLocationChanged(string value) => Validate();

    [RelayCommand]
    private async Task Browse()
    {
        if (await PickFolderAsync("Create the project in") is { } s_Folder)
            Location = s_Folder;
    }

    private void Validate()
    {
        OnPropertyChanged(nameof(ProjectFile));
        var s_Name = Name.Trim();
        Problem = s_Name.Length == 0 ? "Enter a name."
            : s_Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ? "The name can't contain characters a file name can't."
            : string.IsNullOrWhiteSpace(Location) ? "Choose a location."
            : !Directory.Exists(Location) ? "The location doesn't exist."
            : Directory.Exists(Path.Combine(Location, s_Name)) && Directory.EnumerateFileSystemEntries(Path.Combine(Location, s_Name)).Any()
                ? "A folder of that name already exists there and isn't empty."
            : null;
    }
}
