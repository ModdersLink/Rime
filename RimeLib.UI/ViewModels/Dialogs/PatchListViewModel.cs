using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Frostbite;
using RimeLib.Modding;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>Patches in load order, read as they're added: the list Open Patches and Generate Level share.</summary>
public sealed partial class PatchListViewModel : ViewModelBase
{
    private readonly IDialogService m_Dialogs;
    private readonly string m_Title;

    public PatchListViewModel(IDialogService p_Dialogs, string p_Title)
    {
        m_Dialogs = p_Dialogs;
        m_Title = p_Title;
    }

    /// <summary>In load order: later patches win where they change the same thing.</summary>
    public ObservableCollection<PatchChoice> Patches { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand), nameof(MoveUpCommand), nameof(MoveDownCommand))]
    public partial PatchChoice? SelectedPatch { get; set; }

    [RelayCommand]
    private async Task Add()
    {
        var s_Failed = new List<string>();
        foreach (var s_Path in await m_Dialogs.PickOpenFilesAsync(m_Title, RimePatch.Extension, "Rime patch"))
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
            await m_Dialogs.ShowErrorAsync(m_Title, "These couldn't be read:\n\n" + string.Join("\n", s_Failed));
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

    /// <summary>The first patch that isn't for <paramref name="p_Engine"/>, as a problem; none when all are.</summary>
    public string? WrongEngine(EngineType p_Engine)
    {
        foreach (var s_Choice in Patches)
        {
            if (s_Choice.Patch.Manifest.Engine != p_Engine)
                return $"{s_Choice.Patch.Manifest.Id} is for {s_Choice.Patch.Manifest.Engine}, not {p_Engine}.";
        }

        return null;
    }
}
