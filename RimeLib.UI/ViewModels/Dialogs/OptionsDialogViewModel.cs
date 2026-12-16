using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RimeLib.Editor.Caches;
using RimeLib.Editor.Projects;

namespace RimeLib.UI.ViewModels.Dialogs;

/// <summary>
/// Edit → Options. General settings apply on OK; cache actions happen at once, as a background job
/// (status bar, cancellable) that carries on when the dialog closes.
/// </summary>
public sealed partial class OptionsDialogViewModel : DialogViewModel
{
    private readonly EditorSettings m_Settings;
    private readonly Project? m_Project;

    public OptionsDialogViewModel(IDialogService p_Dialogs, EditorSettings p_Settings, Project? p_Project, BackgroundJob p_Job) : base(p_Dialogs)
    {
        m_Settings = p_Settings;
        m_Project = p_Project;
        Job = p_Job;
        RemountOnOpen = p_Settings.RemountOnOpen;
        NestAssetsByPath = p_Settings.NestAssetsByPath;
        RecentProjectCount = p_Settings.RecentProjects.Count;
        RecentGameCount = p_Settings.RecentGames.Count;
        Cas = p_Project?.File.Build.Cas ?? false;
        CopyOutsideChanges = p_Project?.File.Build.CopyOutsideChanges ?? false;

        if (p_Project is not null)
            foreach (var s_Entry in p_Project.Games)
                Games.Add(new OptionsGameItem(this, p_Project, s_Entry));

        Job.Finished += OnJobFinished;
    }

    public override string Title => "Options";

    public BackgroundJob Job { get; }

    // ---- General (applied on OK) ----

    [ObservableProperty]
    public partial bool RemountOnOpen { get; set; }

    [ObservableProperty]
    public partial bool NestAssetsByPath { get; set; }

    public int RecentProjectCount { get; }

    public int RecentGameCount { get; }

    [ObservableProperty]
    public partial bool ClearRecentProjects { get; set; }

    [ObservableProperty]
    public partial bool ClearRecentGames { get; set; }

    public string RecentProjectsText => $"Clear the recent projects list ({RecentProjectCount:N0})";

    public string RecentGamesText => $"Clear the recent games list ({RecentGameCount:N0}, offered by Add Game)";

    // ---- Project: generating levels (phase 8; saved in the project file, shared) ----

    [ObservableProperty]
    public partial bool Cas { get; set; }

    [ObservableProperty]
    public partial bool CopyOutsideChanges { get; set; }

    /// <summary>Puts the general settings into the editor's settings (the caller saves them), and the project's into its file.</summary>
    public void Apply()
    {
        if (m_Project is not null && (m_Project.File.Build.Cas != Cas || m_Project.File.Build.CopyOutsideChanges != CopyOutsideChanges))
        {
            m_Project.File.Build.Cas = Cas;
            m_Project.File.Build.CopyOutsideChanges = CopyOutsideChanges;
            m_Project.SaveProjectFile();
        }

        m_Settings.RemountOnOpen = RemountOnOpen;
        m_Settings.NestAssetsByPath = NestAssetsByPath;
        if (ClearRecentProjects)
            m_Settings.RecentProjects.Clear();
        if (ClearRecentGames)
            m_Settings.RecentGames.Clear();
    }

    // ---- Cache ----

    public bool HasProject => m_Project is not null;

    public string ProjectCacheText => m_Project is null ? "No project is open: caches belong to a project's games." : m_Project.CacheFolder;

    public ObservableCollection<OptionsGameItem> Games { get; } = new();

    [RelayCommand]
    private Task ClearAll() => Run("Clearing all caches", async (_, p_Cancel) =>
    {
        foreach (var s_Game in Games)
            await s_Game.ClearAsync(p_Cancel);
    });

    [RelayCommand]
    private Task RebuildAll() => Run("Rebuilding all caches", async (p_Progress, p_Cancel) =>
    {
        foreach (var s_Game in Games)
            await s_Game.RebuildAsync(p_Progress, p_Cancel);
    });

    internal Task Run(string p_Title, Func<IProgress<string>, CancellationToken, Task> p_Work) => Job.RunAsync(p_Title, p_Work);

    [RelayCommand]
    private void RefreshSizes()
    {
        foreach (var s_Game in Games)
            s_Game.Refresh();
    }

    private void OnJobFinished(object? p_Sender, EventArgs p_Args) => RefreshSizes();

    /// <summary>Stops following the job when the dialog closes.</summary>
    public void Detach() => Job.Finished -= OnJobFinished;
}

/// <summary>A game's caches: its disk cache, and its session's caches when the game is open.</summary>
public sealed partial class OptionsGameItem : ObservableObject
{
    private readonly OptionsDialogViewModel m_Owner;
    private readonly Project m_Project;
    private readonly ProjectGameEntry m_Entry;

    public OptionsGameItem(OptionsDialogViewModel p_Owner, Project p_Project, ProjectGameEntry p_Entry)
    {
        m_Owner = p_Owner;
        m_Project = p_Project;
        m_Entry = p_Entry;
        Refresh();
    }

    public string Name => m_Entry.Game.Name;

    public string State => m_Entry.Session is { IsClosed: false } ? "" : "Not open: only its disk cache is listed.";

    public ObservableCollection<OptionsCacheItem> Caches { get; } = new();

    [ObservableProperty]
    public partial string TotalText { get; private set; } = "";

    private IReadOnlyList<IGameCache> Current()
    {
        var s_Caches = new List<IGameCache> { m_Project.DiskCacheOf(m_Entry) };
        if (m_Entry.Session is { IsClosed: false } s_Session)
            s_Caches.AddRange(s_Session.Caches.Items);
        return s_Caches;
    }

    /// <summary>Lists the caches again and measures them.</summary>
    public void Refresh()
    {
        Caches.Clear();
        long s_Bytes = 0;
        foreach (var s_Cache in Current())
        {
            var s_Item = new OptionsCacheItem(m_Owner, s_Cache);
            s_Bytes += s_Item.Size.Bytes ?? 0;
            Caches.Add(s_Item);
        }

        TotalText = $"{CacheSize.FormatBytes(s_Bytes)} on disk";
        OnPropertyChanged(nameof(State));
    }

    public async Task ClearAsync(CancellationToken p_Cancel)
    {
        foreach (var s_Cache in Current())
        {
            p_Cancel.ThrowIfCancellationRequested();
            await s_Cache.ClearAsync(p_Cancel);
        }
    }

    public async Task RebuildAsync(IProgress<string> p_Progress, CancellationToken p_Cancel)
    {
        foreach (var s_Cache in Current())
        {
            p_Cancel.ThrowIfCancellationRequested();
            p_Progress.Report($"{Name}: {s_Cache.Name}");
            await s_Cache.RebuildAsync(new Progress<string>(p_S => p_Progress.Report($"{Name}: {s_Cache.Name}: {p_S}")), p_Cancel);
        }
    }

    [RelayCommand]
    private Task Clear() => m_Owner.Run($"Clearing {Name}'s caches", (_, p_Cancel) => ClearAsync(p_Cancel));

    [RelayCommand]
    private Task Rebuild() => m_Owner.Run($"Rebuilding {Name}'s caches", RebuildAsync);
}

/// <summary>One cache in the list.</summary>
public sealed partial class OptionsCacheItem(OptionsDialogViewModel p_Owner, IGameCache p_Cache) : ObservableObject
{
    public IGameCache Cache { get; } = p_Cache;

    public string Name => Cache.Name;

    public string Description => Cache.Description;

    public string Location => Cache.Location ?? "In memory";

    public bool CanRebuild => Cache.CanRebuild;

    public CacheSize Size { get; } = Measure(p_Cache);

    public string SizeText => Size.Text;

    private static CacheSize Measure(IGameCache p_Cache)
    {
        try
        {
            return p_Cache.MeasureSize();
        }
        catch (Exception s_Ex)
        {
            return new CacheSize(null, $"Couldn't measure ({s_Ex.Message})");
        }
    }

    [RelayCommand]
    private Task Clear() => p_Owner.Run($"Clearing {Name}", (_, p_Cancel) => Cache.ClearAsync(p_Cancel));

    [RelayCommand]
    private Task Rebuild() => p_Owner.Run($"Rebuilding {Name}", (p_Progress, p_Cancel) => Cache.RebuildAsync(p_Progress, p_Cancel));
}
