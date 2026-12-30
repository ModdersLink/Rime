using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Projects;
using RimeLib.Frostbite;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>A game to pick: its label, engine and bindings, if it has any.</summary>
public sealed record GameChoice(string Label, EngineType Engine, string? Bindings);

/// <summary>Add Game: the install folder, which game it is and a display name.</summary>
public sealed partial class AddGameDialogViewModel : DialogViewModel
{
    public AddGameDialogViewModel(IDialogService p_Dialogs, IReadOnlyList<RecentGame> p_RecentGames) : base(p_Dialogs)
    {
        RecentGames = p_RecentGames;
        Validate();
    }

    public override string Title => "Add Game";

    public override string ConfirmText => "Add";

    /// <summary>The games Rime has the types of, then the engines it mounts without any.</summary>
    public IReadOnlyList<GameChoice> Games { get; } =
    [
        .. GameInfo.All.Where(p_Game => p_Game.HasTypes).Select(p_Game => new GameChoice(p_Game.ToString(), p_Game.Engine, p_Game.Name)),
        new GameChoice("Another Frostbite 2014.4 game", EngineType.Frostbite2014_4, null),
    ];

    public IReadOnlyList<RecentGame> RecentGames { get; }

    public bool HasRecentGames => RecentGames.Count > 0;

    /// <summary>Picking a recent game fills in the rest.</summary>
    [ObservableProperty]
    public partial RecentGame? SelectedRecentGame { get; set; }

    [ObservableProperty]
    public partial string GamePath { get; set; } = "";

    [ObservableProperty]
    public partial GameChoice? Game { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    partial void OnSelectedRecentGameChanged(RecentGame? value)
    {
        if (value is null)
            return;

        GamePath = value.Path;
        var s_Bindings = value.Bindings ?? (GameInfo.In(value.Path) is { } s_Installed && s_Installed.Engine == value.Engine ? s_Installed.Name : null);
        Game = Games.FirstOrDefault(p_G => p_G.Engine == value.Engine && p_G.Bindings == s_Bindings);
        Name = value.Name;
    }

    partial void OnGamePathChanged(string value)
    {
        // Suggest the folder's name until a name is typed.
        if (string.IsNullOrWhiteSpace(Name) || Name == m_SuggestedName)
            Name = m_SuggestedName = Path.GetFileName(Path.TrimEndingDirectorySeparator(value.Trim()));
        if (GameInfo.In(value.Trim()) is { } s_Installed)
            Game = Games.FirstOrDefault(p_G => p_G.Bindings == s_Installed.Name);
        Validate();
    }

    partial void OnGameChanged(GameChoice? value) => Validate();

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
            : Game is null && GameInfo.In(GamePath.Trim()) is { HasTypes: false } s_Installed ? s_Installed.MissingTypes
            : Game is null ? "Choose which game it is."
            : string.IsNullOrWhiteSpace(Name) ? "Enter a name."
            : null;
    }
}
