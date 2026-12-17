using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Projects;
using RimeLib.Frostbite;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>Add Game: the install folder, its engine, its internal name (which names its types) and a display name.</summary>
public sealed partial class AddGameDialogViewModel : DialogViewModel
{
    public AddGameDialogViewModel(IDialogService p_Dialogs, IReadOnlyList<RecentGame> p_RecentGames) : base(p_Dialogs)
    {
        RecentGames = p_RecentGames;
        Validate();
    }

    public override string Title => "Add Game";

    public override string ConfirmText => "Add";

    /// <summary>The engines with mounters. Picked by hand for now: automatic detection comes later.</summary>
    public IReadOnlyList<EngineType> Engines { get; } = [EngineType.Frostbite2_0, EngineType.Frostbite2013_2, EngineType.Frostbite2014_4];

    public IReadOnlyList<RecentGame> RecentGames { get; }

    public bool HasRecentGames => RecentGames.Count > 0;

    /// <summary>Picking a recent game fills in the rest.</summary>
    [ObservableProperty]
    public partial RecentGame? SelectedRecentGame { get; set; }

    [ObservableProperty]
    public partial string GamePath { get; set; } = "";

    [ObservableProperty]
    public partial EngineType Engine { get; set; } = EngineType.Frostbite2_0;

    [ObservableProperty]
    public partial string GameName { get; set; } = "";

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    partial void OnSelectedRecentGameChanged(RecentGame? value)
    {
        if (value is null)
            return;

        GamePath = value.Path;
        Engine = value.Engine;
        GameName = value.GameName ?? "";
        Name = value.Name;
    }

    partial void OnGamePathChanged(string value)
    {
        // Suggest the folder's name until a name is typed.
        if (string.IsNullOrWhiteSpace(Name) || Name == m_SuggestedName)
            Name = m_SuggestedName = Path.GetFileName(Path.TrimEndingDirectorySeparator(value.Trim()));
        Validate();
    }

    partial void OnGameNameChanged(string value) => Validate();

    partial void OnNameChanged(string value) => Validate();

    private string? m_SuggestedName;

    [RelayCommand]
    private async Task Browse()
    {
        if (await PickFolderAsync("The game's install folder") is { } s_Folder)
            GamePath = s_Folder;
    }

    private void Validate()
    {
        Problem = string.IsNullOrWhiteSpace(GamePath) ? "Choose the game's folder."
            : !Directory.Exists(GamePath.Trim()) ? "That folder doesn't exist."
            : string.IsNullOrWhiteSpace(GameName) ? "Enter the game's internal name: Venice (BF3), Warsaw (BF4) or Havana (Hardline)."
            : string.IsNullOrWhiteSpace(Name) ? "Enter a name."
            : null;
    }
}
