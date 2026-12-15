using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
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
        List = new PatchListViewModel(p_Dialogs, "Open Patches");
        List.Patches.CollectionChanged += (_, _) => Validate();
        Validate();
    }

    public override string Title => "Open Patches";

    public override string ConfirmText => "Open";

    public IReadOnlyList<ProjectGameEntry> Games { get; }

    public bool HasSeveralGames => Games.Count > 1;

    [ObservableProperty]
    public partial ProjectGameEntry? SelectedGame { get; set; }

    /// <summary>In load order: later patches win where they change the same thing.</summary>
    public PatchListViewModel List { get; }

    public IList<PatchChoice> Patches => List.Patches;

    partial void OnSelectedGameChanged(ProjectGameEntry? value) => Validate();

    private void Validate()
    {
        Problem = SelectedGame is null ? "Open a game first."
            : Patches.Count == 0 ? "Add the patches to open."
            : List.WrongEngine(SelectedGame.Game.Engine);
    }
}
