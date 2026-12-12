using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>A dialog: a title, OK/Cancel, and a check before OK closes it.</summary>
public abstract partial class DialogViewModel : ViewModelBase
{
    protected DialogViewModel(IDialogService p_Dialogs)
    {
        Dialogs = p_Dialogs;
    }

    protected IDialogService Dialogs { get; }

    public abstract string Title { get; }

    public virtual string ConfirmText => "OK";

    /// <summary>Why OK is unavailable, shown in the dialog; none when it can be confirmed.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmCommand))]
    public partial string? Problem { get; set; }

    /// <summary>Raised with the result when the dialog should close.</summary>
    public event EventHandler<bool>? CloseRequested;

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private void Confirm() => CloseRequested?.Invoke(this, true);

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, false);

    private bool CanConfirm() => Problem is null;

    protected Task<string?> PickFolderAsync(string p_Title) => Dialogs.PickFolderAsync(p_Title);
}
