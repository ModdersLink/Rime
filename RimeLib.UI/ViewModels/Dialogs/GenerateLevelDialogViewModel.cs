using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Projects;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>
/// Build → Generate Level…: a game, one of its levels, what to generate it from (the project's changes, or patches in
/// load order), CAS or non-CAS, and the output folder. The level is written whole, as its own superbundle, under the
/// output folder; the game's own files are never written.
/// </summary>
public sealed partial class GenerateLevelDialogViewModel : DialogViewModel
{
    public GenerateLevelDialogViewModel(IDialogService p_Dialogs, Project p_Project, string? p_OutputFolder) : base(p_Dialogs)
    {
        Games = p_Project.Games.Where(p_G => p_G.Session is { IsClosed: false }).ToList();
        Cas = p_Project.File.Build.Cas;
        OutputFolder = p_OutputFolder ?? "";
        Patches = new PatchListViewModel(p_Dialogs, "Generate Level");
        Patches.Patches.CollectionChanged += (_, _) => Validate();
        SelectedGame = Games.FirstOrDefault();
        Validate();
    }

    public override string Title => "Generate Level";

    public override string ConfirmText => "Generate";

    public IReadOnlyList<ProjectGameEntry> Games { get; }

    public bool HasSeveralGames => Games.Count > 1;

    [ObservableProperty]
    public partial ProjectGameEntry? SelectedGame { get; set; }

    /// <summary>The selected game's level superbundles.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<string> Levels { get; set; } = [];

    [ObservableProperty]
    public partial string? SelectedLevel { get; set; }

    /// <summary>From the project's own changes (every group, as saved); otherwise from <see cref="Patches"/>.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FromPatches))]
    public partial bool FromProject { get; set; } = true;

    public bool FromPatches
    {
        get => !FromProject;
        set => FromProject = !value;
    }

    public PatchListViewModel Patches { get; }

    /// <summary>A CAS superbundle (refers to the game's CAS data) rather than non-CAS (everything inline).</summary>
    [ObservableProperty]
    public partial bool Cas { get; set; }

    [ObservableProperty]
    public partial string OutputFolder { get; set; }

    partial void OnSelectedGameChanged(ProjectGameEntry? value)
    {
        var s_Mounter = value?.Session?.Mounter;
        Levels = s_Mounter is null ? [] : s_Mounter.GetAvailableSuperbundles()
            .Where(p_S => p_S.Contains("/levels/", StringComparison.OrdinalIgnoreCase))
            .Order(StringComparer.OrdinalIgnoreCase).ToList();

        // The level mounted now, if one is: most likely the one being edited.
        var s_Mounted = s_Mounter?.GetMountedSuperbundles().ToHashSet(StringComparer.OrdinalIgnoreCase);
        SelectedLevel = Levels.FirstOrDefault(p_L => s_Mounted?.Contains(p_L) == true) ?? Levels.FirstOrDefault();
        Validate();
    }

    partial void OnSelectedLevelChanged(string? value) => Validate();

    partial void OnFromProjectChanged(bool value) => Validate();

    partial void OnOutputFolderChanged(string value) => Validate();

    [RelayCommand]
    private async Task Browse()
    {
        if (await PickFolderAsync("Output Folder") is { } s_Folder)
            OutputFolder = s_Folder;
    }

    private void Validate()
    {
        Problem = SelectedGame is null ? "Open a game first."
            : SelectedGame.UserState.Path is null ? $"{SelectedGame.Game.Name} isn't located on this machine."
            : SelectedLevel is null ? "Pick a level."
            : string.IsNullOrWhiteSpace(OutputFolder) ? "Pick an output folder."
            : IsInside(OutputFolder, SelectedGame.UserState.Path) ? "The output folder is inside the game's folder; the game's files are never written."
            : FromPatches && Patches.Patches.Count == 0 ? "Add the patches to generate from."
            : FromPatches ? Patches.WrongEngine(SelectedGame.Game.Engine)
            : null;
    }

    private static bool IsInside(string p_Folder, string p_Parent)
    {
        try
        {
            var s_Folder = System.IO.Path.GetFullPath(p_Folder).TrimEnd(System.IO.Path.DirectorySeparatorChar) + System.IO.Path.DirectorySeparatorChar;
            var s_Parent = System.IO.Path.GetFullPath(p_Parent).TrimEnd(System.IO.Path.DirectorySeparatorChar) + System.IO.Path.DirectorySeparatorChar;
            return s_Folder.StartsWith(s_Parent, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception s_Ex) when (s_Ex is ArgumentException or NotSupportedException or System.IO.PathTooLongException)
        {
            return false;
        }
    }
}
