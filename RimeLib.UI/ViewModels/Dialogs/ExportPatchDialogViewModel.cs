using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Projects;
using RimeLib.Modding;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>A change group to tick in a list.</summary>
public sealed partial class GroupChoice : ObservableObject
{
    public required string Name { get; init; }

    public required int Version { get; init; }

    public string Detail => Version == 0 ? "not exported yet" : $"exported as version {Version}";

    [ObservableProperty]
    public partial bool IsChecked { get; set; }
}

/// <summary>File → Export Patch: a game, the change groups to export, the patch's id and author, and where to write it.</summary>
public sealed partial class ExportPatchDialogViewModel : DialogViewModel
{
    private string? m_SuggestedId;

    public ExportPatchDialogViewModel(IDialogService p_Dialogs, Project p_Project) : base(p_Dialogs)
    {
        Games = p_Project.Games.Where(p_G => p_G.Session is { IsClosed: false }).ToList();
        SelectedGame = Games.FirstOrDefault();
        foreach (var s_Group in p_Project.File.Groups)
        {
            var s_Choice = new GroupChoice { Name = s_Group.Name, Version = s_Group.Version, IsChecked = s_Group.Name == p_Project.ActiveGroup };
            s_Choice.PropertyChanged += OnGroupChecked;
            Groups.Add(s_Choice);
        }

        Folder = Path.Combine(p_Project.Folder, "patches");
        SuggestId();
        Validate();
    }

    public override string Title => "Export Patch";

    public override string ConfirmText => "Export";

    public IReadOnlyList<ProjectGameEntry> Games { get; }

    public bool HasSeveralGames => Games.Count > 1;

    [ObservableProperty]
    public partial ProjectGameEntry? SelectedGame { get; set; }

    public ObservableCollection<GroupChoice> Groups { get; } = new();

    public IReadOnlySet<string> CheckedGroups => Groups.Where(p_G => p_G.IsChecked).Select(p_G => p_G.Name).ToHashSet();

    /// <summary>The patch's id: what other patches' <c>requires</c> name, and the file name.</summary>
    [ObservableProperty]
    public partial string Id { get; set; } = "";

    [ObservableProperty]
    public partial string Author { get; set; } = "";

    /// <summary>The folder the patch is written to, as <c>&lt;id&gt;.rimepatch</c>.</summary>
    [ObservableProperty]
    public partial string Folder { get; set; }

    public string FilePath => Path.Combine(Folder.Trim(), Id.Trim() + RimePatch.Extension);

    partial void OnSelectedGameChanged(ProjectGameEntry? value) => Validate();

    partial void OnIdChanged(string value) => Validate();

    partial void OnFolderChanged(string value) => Validate();

    private void OnGroupChecked(object? p_Sender, PropertyChangedEventArgs p_Args)
    {
        SuggestId();
        Validate();
    }

    /// <summary>The first ticked group's name, until an id is typed.</summary>
    private void SuggestId()
    {
        if (!string.IsNullOrWhiteSpace(Id) && Id != m_SuggestedId)
            return;
        Id = m_SuggestedId = Groups.FirstOrDefault(p_G => p_G.IsChecked)?.Name ?? "";
    }

    [RelayCommand]
    private async Task Browse()
    {
        if (await PickFolderAsync("Where to write the patch") is { } s_Folder)
            Folder = s_Folder;
    }

    private void Validate()
    {
        Problem = SelectedGame is null ? "Open a game first."
            : !Groups.Any(p_G => p_G.IsChecked) ? "Tick the change groups to export."
            : string.IsNullOrWhiteSpace(Id) ? "Enter the patch's id."
            : Id.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ? "The id can't be used as a file name."
            : string.IsNullOrWhiteSpace(Folder) ? "Choose where to write it."
            : null;
    }
}
