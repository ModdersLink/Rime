using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Sessions;

namespace RimeLib.UI.ViewModels.History;

/// <summary>A line of the history list: a done or undone step.</summary>
public sealed record HistoryItem(HistoryStep? Step, string Description, string Assets, bool IsUndone, bool IsCurrent);

/// <summary>
/// The undo history and unsaved assets of the game Undo acts on (Window → History). Clicking a step
/// undoes or redoes up to it.
/// </summary>
public sealed partial class HistoryViewModel : Tool
{
    private GameSession? m_Session;

    public HistoryViewModel()
    {
        Id = "History";
        Title = "History";
        CanClose = true;
    }

    public ObservableCollection<HistoryItem> Steps { get; } = new();

    public ObservableCollection<string> Unsaved { get; } = new();

    [ObservableProperty]
    public partial string GameName { get; set; } = "No game edited yet";

    [ObservableProperty]
    public partial string UnsavedText { get; set; } = "";

    /// <summary>Follows another game's history (or none).</summary>
    public void Show(GameSession? p_Session)
    {
        if (m_Session == p_Session)
            return;
        if (m_Session is not null)
        {
            m_Session.History.Changed -= OnChanged;
            m_Session.History.Tracker.Changed -= OnTrackerChanged;
        }

        m_Session = p_Session;
        if (p_Session is not null)
        {
            p_Session.History.Changed += OnChanged;
            p_Session.History.Tracker.Changed += OnTrackerChanged;
        }

        GameName = p_Session?.Name ?? "No game edited yet";
        Refresh();
    }

    private void OnChanged(object? p_Sender, EventArgs p_Args) => Refresh();

    private void OnTrackerChanged(object? p_Sender, AssetKey p_Asset) => RefreshUnsaved();

    private void Refresh()
    {
        Steps.Clear();
        if (m_Session is { } s_Session)
        {
            var s_History = s_Session.History;
            Steps.Add(new HistoryItem(null, "(opened)", "", false, s_History.Done.Count == 0));
            for (var i = 0; i < s_History.Done.Count; i++)
                Steps.Add(Item(s_History.Done[i], false, i == s_History.Done.Count - 1));
            foreach (var s_Step in s_History.Undone)
                Steps.Add(Item(s_Step, true, false));
        }

        RefreshUnsaved();
    }

    private static HistoryItem Item(HistoryStep p_Step, bool p_Undone, bool p_Current) =>
        new(p_Step, p_Step.Description, string.Join(", ", p_Step.Assets.Select(p_A => Short(p_A.Name))), p_Undone, p_Current);

    private void RefreshUnsaved()
    {
        Unsaved.Clear();
        if (m_Session is { } s_Session)
        {
            foreach (var s_Asset in s_Session.History.Tracker.UnsavedAssets)
                Unsaved.Add(s_Asset.Name);
        }

        UnsavedText = Unsaved.Count == 0 ? "No unsaved changes" : $"{Unsaved.Count:N0} asset{(Unsaved.Count == 1 ? "" : "s")} changed since last save";
    }

    private static string Short(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];

    /// <summary>Undoes or redoes until this step is the newest done one.</summary>
    [RelayCommand]
    private void GoTo(HistoryItem? p_Item)
    {
        if (p_Item is null || m_Session is not { IsClosed: false } s_Session)
            return;
        s_Session.History.GoTo(p_Item.Step);
    }
}
