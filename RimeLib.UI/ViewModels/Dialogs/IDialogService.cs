using System.Threading.Tasks;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>Dialogs and pickers, so view models can ask without touching windows.</summary>
public interface IDialogService
{
    Task<string?> PickFolderAsync(string p_Title);

    /// <summary>Picks a <c>.rimeproj</c> file.</summary>
    Task<string?> PickProjectFileAsync();

    /// <summary>Shows a dialog for <paramref name="p_ViewModel"/>; true when it was confirmed.</summary>
    Task<bool> ShowAsync(DialogViewModel p_ViewModel);

    Task<bool> ConfirmAsync(string p_Title, string p_Message);

    Task ShowErrorAsync(string p_Title, string p_Message);
}
