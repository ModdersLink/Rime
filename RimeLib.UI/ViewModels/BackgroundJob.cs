using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RimeLib.UI.ViewModels;

/// <summary>
/// One cancellable background job at a time (e.g. rebuilding caches), shown in the status bar with a
/// Cancel button. It keeps running when the dialog that started it closes.
/// </summary>
public sealed partial class BackgroundJob : ObservableObject
{
    private CancellationTokenSource? m_Cancel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    public partial bool IsRunning { get; private set; }

    public bool IsIdle => !IsRunning;

    /// <summary>What it's doing, or how the last one ended.</summary>
    [ObservableProperty]
    public partial string? Text { get; private set; }

    /// <summary>Raised on the UI thread when a job ends, however it ends.</summary>
    public event EventHandler? Finished;

    /// <summary>Runs <paramref name="p_Work"/> unless a job is running already; returns false then.</summary>
    public async Task<bool> RunAsync(string p_Title, Func<IProgress<string>, CancellationToken, Task> p_Work)
    {
        if (IsRunning)
            return false;

        var s_Cancel = m_Cancel = new CancellationTokenSource();
        IsRunning = true;
        Text = $"{p_Title}…";
        var s_Progress = new Progress<string>(p_S =>
        {
            if (m_Cancel == s_Cancel)
                Text = $"{p_Title}: {p_S}";
        });

        try
        {
            await p_Work(s_Progress, s_Cancel.Token);
            Text = $"{p_Title}: done";
        }
        catch (OperationCanceledException)
        {
            Text = $"{p_Title}: cancelled";
        }
        catch (Exception s_Ex)
        {
            Text = $"{p_Title}: failed ({s_Ex.Message})";
        }
        finally
        {
            m_Cancel = null;
            s_Cancel.Dispose();
            IsRunning = false;
            Finished?.Invoke(this, EventArgs.Empty);
        }

        return true;
    }

    [RelayCommand(CanExecute = nameof(IsRunning))]
    private void Cancel() => m_Cancel?.Cancel();

    /// <summary>Hides the last job's result.</summary>
    [RelayCommand]
    private void Dismiss()
    {
        if (!IsRunning)
            Text = null;
    }
}
