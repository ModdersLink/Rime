using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using RimeLib.Editor.Projects;
using RimeLib.UI.ViewModels.Dialogs;

namespace RimeLib.UI.Views.Dialogs;

/// <summary>Shows dialogs and pickers over the main window.</summary>
public sealed class DialogService(Window p_Owner) : IDialogService
{
    public async Task<string?> PickFolderAsync(string p_Title)
    {
        var s_Folders = await p_Owner.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = p_Title, AllowMultiple = false });
        return s_Folders.FirstOrDefault()?.TryGetLocalPath();
    }

    public async Task<string?> PickProjectFileAsync()
    {
        var s_Files = await p_Owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Project",
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("Rime project") { Patterns = ["*" + Project.Extension] }],
        });
        return s_Files.FirstOrDefault()?.TryGetLocalPath();
    }

    public Task<bool> ShowAsync(DialogViewModel p_ViewModel) => new DialogWindow(p_ViewModel).ShowDialog<bool>(p_Owner);

    public Task<bool> ConfirmAsync(string p_Title, string p_Message) => MessageAsync(p_Title, p_Message, true);

    public Task ShowErrorAsync(string p_Title, string p_Message) => MessageAsync(p_Title, p_Message, false);

    private Task<bool> MessageAsync(string p_Title, string p_Message, bool p_Ask)
    {
        var s_Window = new Window
        {
            Title = p_Title,
            Width = 460,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };

        var s_Ok = new Button { Content = p_Ask ? "Yes" : "OK", IsDefault = true };
        var s_Cancel = new Button { Content = "No", IsCancel = true, IsVisible = p_Ask };
        s_Ok.Click += (_, _) => s_Window.Close(true);
        s_Cancel.Click += (_, _) => s_Window.Close(false);

        s_Window.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(16),
            Spacing = 16,
            Children =
            {
                new SelectableTextBlock { Text = p_Message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { s_Cancel, s_Ok } },
            },
        };

        return s_Window.ShowDialog<bool>(p_Owner);
    }
}
