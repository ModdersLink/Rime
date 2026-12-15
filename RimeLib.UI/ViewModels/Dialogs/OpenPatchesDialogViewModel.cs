using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Projects;
using RimeLib.Modding;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>A patch picked to open, read already.</summary>
public sealed class PatchChoice
{
    public required string Path { get; init; }

    public required RimePatch Patch { get; init; }

    public string Title => $"{Patch.Manifest.Id}  v{Patch.Manifest.Version}";

    public string Detail
    {
        get
        {
            var s_Manifest = Patch.Manifest;
            var s_Parts = new List<string> { s_Manifest.Engine.ToString() };
            if (!string.IsNullOrEmpty(s_Manifest.Author))
                s_Parts.Add($"by {s_Manifest.Author}");
            s_Parts.Add($"{Patch.Changes.Count} changed, {Patch.Added.Count} added, {Patch.Removed.Count} removed");
            if (s_Manifest.Requires.Count > 0)
                s_Parts.Add("requires " + string.Join(", ", s_Manifest.Requires));
            return string.Join(" · ", s_Parts);
        }
    }
}

/// <summary>File → Open Patches: a game, and the patches to open into the project, in load order.</summary>
public sealed partial class OpenPatchesDialogViewModel : DialogViewModel
{
    public OpenPatchesDialogViewModel(IDialogService p_Dialogs, Project p_Project) : base(p_Dialogs)
    {
        Games = p_Project.Games.Where(p_G => p_G.Session is { IsClosed: false }).ToList();
        SelectedGame = Games.FirstOrDefault();
        Patches.CollectionChanged += (_, _) => Validate();
        Validate();
    }

    public override string Title => "Open Patches";

    public override string ConfirmText => "Open";

    public IReadOnlyList<ProjectGameEntry> Games { get; }

    public bool HasSeveralGames => Games.Count > 1;

    [ObservableProperty]
    public partial ProjectGameEntry? SelectedGame { get; set; }

    /// <summary>In load order: later patches win where they change the same thing.</summary>
    public ObservableCollection<PatchChoice> Patches { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand), nameof(MoveUpCommand), nameof(MoveDownCommand))]
    public partial PatchChoice? SelectedPatch { get; set; }

    partial void OnSelectedGameChanged(ProjectGameEntry? value) => Validate();

    [RelayCommand]
    private async Task Add()
    {
        var s_Failed = new List<string>();
        foreach (var s_Path in await Dialogs.PickOpenFilesAsync("Open Patches", RimePatch.Extension, "Rime patch"))
        {
            try
            {
                Patches.Add(new PatchChoice { Path = s_Path, Patch = RimePatch.Read(s_Path) });
            }
            catch (Exception s_Ex) when (s_Ex is System.IO.IOException or System.IO.InvalidDataException or UnauthorizedAccessException or FormatException or Newtonsoft.Json.JsonException)
            {
                s_Failed.Add($"{System.IO.Path.GetFileName(s_Path)}: {s_Ex.Message}");
            }
        }

        if (s_Failed.Count > 0)
            await Dialogs.ShowErrorAsync("Open Patches", "These couldn't be read:\n\n" + string.Join("\n", s_Failed));
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove() => Patches.Remove(SelectedPatch!);

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void MoveUp() => Move(-1);

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void MoveDown() => Move(1);

    private bool HasSelection() => SelectedPatch is not null;

    private void Move(int p_By)
    {
        var s_Selected = SelectedPatch!;
        var s_From = Patches.IndexOf(s_Selected);
        var s_To = System.Math.Clamp(s_From + p_By, 0, Patches.Count - 1);
        if (s_To == s_From)
            return;
        Patches.Move(s_From, s_To);
        SelectedPatch = s_Selected;
    }

    private void Validate()
    {
        Problem = SelectedGame is null ? "Open a game first."
            : Patches.Count == 0 ? "Add the patches to open."
            : Patches.FirstOrDefault(p_P => p_P.Patch.Manifest.Engine != SelectedGame.Game.Engine) is { } s_Other
                ? $"{s_Other.Patch.Manifest.Id} is for {s_Other.Patch.Manifest.Engine}, not {SelectedGame.Game.Engine}."
            : null;
    }
}
