using System.Collections.Generic;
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

    public Task ShowMessageAsync(string p_Title, string p_Message) => MessageAsync(p_Title, p_Message, false);

    public async Task<string?> PickSaveFileAsync(string p_Title, string p_SuggestedName, string p_Extension, string p_TypeName)
    {
        var s_File = await p_Owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = p_Title,
            SuggestedFileName = p_SuggestedName + p_Extension,
            DefaultExtension = p_Extension.TrimStart('.'),
            FileTypeChoices = [new FilePickerFileType(p_TypeName) { Patterns = ["*" + p_Extension] }],
        });
        return s_File?.TryGetLocalPath();
    }

    public async Task<IReadOnlyList<string>> PickOpenFilesAsync(string p_Title, string p_Extension, string p_TypeName)
    {
        var s_Files = await p_Owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = p_Title,
            AllowMultiple = true,
            FileTypeFilter = [new FilePickerFileType(p_TypeName) { Patterns = ["*" + p_Extension] }],
        });
        return s_Files.Select(p_F => p_F.TryGetLocalPath()).OfType<string>().ToList();
    }

    public async Task<int?> ChooseAsync(string p_Title, string p_Message, IReadOnlyList<string> p_Choices)
    {
        var s_Window = NewMessageWindow(p_Title);
        var s_Buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        var s_Cancel = new Button { Content = "Cancel", IsCancel = true };
        s_Cancel.Click += (_, _) => s_Window.Close(-1);
        s_Buttons.Children.Add(s_Cancel);
        for (var i = 0; i < p_Choices.Count; i++)
        {
            var s_Index = i;
            var s_Button = new Button { Content = p_Choices[i], IsDefault = i == 0 };
            s_Button.Click += (_, _) => s_Window.Close(s_Index);
            s_Buttons.Children.Add(s_Button);
        }

        s_Window.Content = MessageContent(p_Message, s_Buttons);
        var s_Choice = await s_Window.ShowDialog<int?>(p_Owner);
        return s_Choice is null or < 0 ? null : s_Choice;
    }

    private static Window NewMessageWindow(string p_Title) => new()
    {
        Title = p_Title,
        Width = 520,
        SizeToContent = SizeToContent.Height,
        CanResize = false,
        ShowInTaskbar = false,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
    };

    private static StackPanel MessageContent(string p_Message, Control p_Buttons) => new()
    {
        Margin = new Avalonia.Thickness(16),
        Spacing = 16,
        Children =
        {
            new ScrollViewer
            {
                MaxHeight = 480,
                Content = new SelectableTextBlock { Text = p_Message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
            },
            p_Buttons,
        },
    };

    private Task<bool> MessageAsync(string p_Title, string p_Message, bool p_Ask)
    {
        var s_Window = NewMessageWindow(p_Title);
        var s_Ok = new Button { Content = p_Ask ? "Yes" : "OK", IsDefault = true };
        var s_Cancel = new Button { Content = "No", IsCancel = true, IsVisible = p_Ask };
        s_Ok.Click += (_, _) => s_Window.Close(true);
        s_Cancel.Click += (_, _) => s_Window.Close(false);

        s_Window.Content = MessageContent(p_Message,
            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { s_Cancel, s_Ok } });
        return s_Window.ShowDialog<bool>(p_Owner);
    }
}
