using System.Collections.Generic;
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

    /// <summary>A message with an OK button.</summary>
    Task ShowMessageAsync(string p_Title, string p_Message);

    /// <summary>Asks to pick one of <paramref name="p_Choices"/> (buttons, the first the default); none when cancelled.</summary>
    Task<int?> ChooseAsync(string p_Title, string p_Message, IReadOnlyList<string> p_Choices);

    /// <summary>Picks where to save a file of one type (<paramref name="p_Extension"/> with its dot).</summary>
    Task<string?> PickSaveFileAsync(string p_Title, string p_SuggestedName, string p_Extension, string p_TypeName);

    /// <summary>Picks files of one type to open, several allowed; empty when cancelled.</summary>
    Task<IReadOnlyList<string>> PickOpenFilesAsync(string p_Title, string p_Extension, string p_TypeName);
}
