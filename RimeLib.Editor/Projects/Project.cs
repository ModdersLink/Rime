using RimeLib.Modding;
using System.Text;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;

namespace RimeLib.Editor.Projects;

/// <summary>
/// An open project: its shared file, this machine's user file, and a session for each of its games
/// that is located on this machine. Games are opened only through a project.
/// </summary>
public sealed partial class Project
{
    public const string Extension = ".rimeproj";
    public const string UserExtension = ".rimeproj.user";

    private readonly List<ProjectGameEntry> m_Games = new();

    private Project(string p_FilePath, ProjectFile p_File, ProjectUserFile p_User)
    {
        FilePath = Path.GetFullPath(p_FilePath);
        File = p_File;
        User = p_User;

        foreach (var s_Game in p_File.Games)
            m_Games.Add(new ProjectGameEntry(s_Game, UserStateOf(s_Game.Alias)));
    }

    public string FilePath { get; }

    public string Folder => Path.GetDirectoryName(FilePath)!;

    /// <summary>The project's folder of rebuildable files, <c>.rime/cache/</c> (gitignored).</summary>
    public string CacheFolder => Path.Combine(Folder, ".rime", "cache");

    /// <summary>A game's disk cache, <c>.rime/cache/&lt;alias&gt;/</c>.</summary>
    public Caches.FolderCache DiskCacheOf(ProjectGameEntry p_Entry) => new(Path.Combine(CacheFolder, p_Entry.Game.Alias));

    public string UserFilePath => Path.ChangeExtension(FilePath, null) + UserExtension;

    public string Name => File.Name;

    public ProjectFile File { get; }

    public ProjectUserFile User { get; }

    /// <summary>The sessions of this project's games.</summary>
    public SessionManager Sessions { get; } = new();

    public IReadOnlyList<ProjectGameEntry> Games => m_Games;

    public event EventHandler<ProjectGameEntry>? GameAdded;
    public event EventHandler<ProjectGameEntry>? GameRemoved;

    /// <summary>A game's session opened or closed, or it was located.</summary>
    public event EventHandler<ProjectGameEntry>? GameChanged;

    /// <summary>
    /// Creates <c>&lt;parent&gt;/&lt;name&gt;/&lt;name&gt;.rimeproj</c> with its user file and a
    /// <c>.gitignore</c>. The folder must not exist yet, or be empty.
    /// </summary>
    public static Project Create(string p_ParentFolder, string p_Name)
    {
        var s_Name = p_Name.Trim();
        if (s_Name.Length == 0 || s_Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException($"'{p_Name}' can't be used as a project name.", nameof(p_Name));

        var s_Folder = Path.Combine(p_ParentFolder, s_Name);
        if (Directory.Exists(s_Folder) && Directory.EnumerateFileSystemEntries(s_Folder).Any())
            throw new IOException($"The folder '{s_Folder}' already exists and isn't empty.");

        Directory.CreateDirectory(s_Folder);
        System.IO.File.WriteAllText(Path.Combine(s_Folder, ".gitignore"), GitIgnore);
        System.IO.File.WriteAllText(Path.Combine(s_Folder, ".gitattributes"), GitAttributes);

        var s_Project = new Project(Path.Combine(s_Folder, s_Name + Extension), new ProjectFile { Name = s_Name }, new ProjectUserFile());
        s_Project.Save();
        return s_Project;
    }

    /// <summary>Reads a project and its user file (a missing user file is a project new to this machine).</summary>
    public static Project Open(string p_FilePath)
    {
        var s_File = ProjectJson.Read<ProjectFile>(p_FilePath);
        if (s_File.FormatVersion > ProjectFile.CurrentFormatVersion)
            throw new NotSupportedException($"The project was saved by a newer Rime (format {s_File.FormatVersion}; this Rime reads up to {ProjectFile.CurrentFormatVersion}).");

        var s_UserPath = Path.ChangeExtension(Path.GetFullPath(p_FilePath), null) + UserExtension;
        var s_User = System.IO.File.Exists(s_UserPath) ? ProjectJson.Read<ProjectUserFile>(s_UserPath) : new ProjectUserFile();
        if (s_File.Groups.Count == 0)
            s_File.Groups.Add(new ChangeGroup { Name = ChangeGroup.DefaultName });

        // Projects made before phase 5 have no .gitattributes; one written by hand is left alone.
        var s_Attributes = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(p_FilePath))!, ".gitattributes");
        if (!System.IO.File.Exists(s_Attributes))
            System.IO.File.WriteAllText(s_Attributes, GitAttributes);
        return new Project(p_FilePath, s_File, s_User);
    }

    private const string GitIgnore = "*.user\n.rime/\n";

    // Text files with "\n" line ends everywhere (they're written that way, so diffs stay clean on Windows too); binary
    // payloads of added assets (resources, chunks: phase 7) through Git LFS when it's installed.
    private const string GitAttributes =
        "*.json text eol=lf\n*.rimeproj text eol=lf\n" +
        "assets/**/*.res filter=lfs diff=lfs merge=lfs -text\nassets/**/*.chunk filter=lfs diff=lfs merge=lfs -text\n";

    /// <summary>Whether opening should mount again what was mounted last time: the project's choice, else the global one.</summary>
    public bool ShouldRemount(EditorSettings p_Settings) => User.RemountOnOpen ?? p_Settings.RemountOnOpen;

    /// <summary>
    /// Adds a game to the project and opens it. The game is recorded only once it opens, so a wrong
    /// path or engine leaves the project unchanged.
    /// </summary>
    public async Task<ProjectGameEntry> AddGameAsync(string p_GamePath, EngineType p_Engine, string? p_GameName, string p_Name,
        IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        var s_Name = string.IsNullOrWhiteSpace(p_Name) ? Path.GetFileName(Path.TrimEndingDirectorySeparator(p_GamePath)) : p_Name.Trim();
        var s_Game = new ProjectGame
        {
            Alias = UniqueAlias(s_Name),
            Name = s_Name,
            Engine = p_Engine,
            GameName = string.IsNullOrWhiteSpace(p_GameName) ? null : p_GameName.Trim(),
        };
        var s_User = new ProjectGameUser { Path = Path.GetFullPath(p_GamePath) };
        var s_Entry = new ProjectGameEntry(s_Game, s_User);

        await OpenSessionAsync(s_Entry, false, p_Progress, p_Cancel).ConfigureAwait(false);

        s_Game.Fingerprint = s_Entry.CurrentFingerprint;
        File.Games.Add(s_Game);
        User.Games[s_Game.Alias] = s_User;
        m_Games.Add(s_Entry);
        Save();

        GameAdded?.Invoke(this, s_Entry);
        return s_Entry;
    }

    /// <summary>Records where a game is on this machine and opens it.</summary>
    public async Task LocateGameAsync(ProjectGameEntry p_Entry, string p_GamePath, IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        CloseSession(p_Entry);
        p_Entry.UserState.Path = Path.GetFullPath(p_GamePath);
        SaveUser();
        await OpenGameAsync(p_Entry, false, p_Progress, p_Cancel).ConfigureAwait(false);
    }

    /// <summary>
    /// Opens a located game's session; with <paramref name="p_Remount"/>, then mounts what was mounted
    /// last time, in the background. A game that fails to open keeps the error in
    /// <see cref="ProjectGameEntry.Error"/>.
    /// </summary>
    public async Task OpenGameAsync(ProjectGameEntry p_Entry, bool p_Remount, IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        if (p_Entry.Session != null || p_Entry.UserState.Path == null)
            return;

        try
        {
            await OpenSessionAsync(p_Entry, p_Remount, p_Progress, p_Cancel).ConfigureAwait(false);
        }
        catch (Exception s_Ex) when (s_Ex is not OperationCanceledException)
        {
            p_Entry.Error = s_Ex.Message;
            GameChanged?.Invoke(this, p_Entry);
        }
    }

    /// <summary>Opens every located game, one after another; see <see cref="OpenGameAsync"/>.</summary>
    public async Task OpenGamesAsync(bool p_Remount, IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        foreach (var s_Entry in m_Games.ToArray())
            await OpenGameAsync(s_Entry, p_Remount, p_Progress, p_Cancel).ConfigureAwait(false);
    }

    /// <summary>Removes a game from the project and closes its session. Its user state goes too.</summary>
    public void RemoveGame(ProjectGameEntry p_Entry)
    {
        if (!m_Games.Remove(p_Entry))
            return;

        CloseSession(p_Entry);
        File.Games.Remove(p_Entry.Game);
        User.Games.Remove(p_Entry.Game.Alias);
        Save();
        GameRemoved?.Invoke(this, p_Entry);
    }

    // ---- Change groups ----

    /// <summary>The group new edits go into.</summary>
    public string ActiveGroup =>
        User.ActiveGroup is { } s_Name && File.Groups.Any(p_G => p_G.Name == s_Name) ? s_Name : File.Groups[0].Name;

    /// <summary>The active group changed, or groups were added.</summary>
    public event EventHandler? GroupsChanged;

    /// <summary>Adds a change group (saved in the project file at once).</summary>
    public ChangeGroup AddGroup(string p_Name)
    {
        var s_Name = p_Name.Trim();
        if (s_Name.Length == 0)
            throw new ArgumentException("A change group needs a name.", nameof(p_Name));
        if (File.Groups.Any(p_G => string.Equals(p_G.Name, s_Name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException($"There is already a change group named {s_Name}.", nameof(p_Name));

        var s_Group = new ChangeGroup { Name = s_Name };
        File.Groups.Add(s_Group);
        ProjectJson.Write(FilePath, File);
        GroupsChanged?.Invoke(this, EventArgs.Empty);
        return s_Group;
    }

    /// <summary>Sets the group new edits go into, in every game.</summary>
    public void SetActiveGroup(string p_Name)
    {
        if (File.Groups.All(p_G => p_G.Name != p_Name))
            throw new ArgumentException($"There is no change group named {p_Name}.", nameof(p_Name));
        User.ActiveGroup = p_Name;
        foreach (var s_Entry in m_Games)
        {
            if (s_Entry.Session is { } s_Session)
                s_Session.History.Log.ActiveGroup = p_Name;
        }

        SaveUser();
        GroupsChanged?.Invoke(this, EventArgs.Empty);
    }

    // ---- Saving ----

    /// <summary>Whether any open game has changes the project files don't have yet.</summary>
    public bool HasUnsavedChanges => m_Games.Any(p_E => p_E.Session is { IsClosed: false } s_S && s_S.History.Tracker.HasUnsaved);

    /// <summary>Writes the project file, every open game's changes and the user file.</summary>
    public void Save()
    {
        ProjectJson.Write(FilePath, File);
        foreach (var s_Entry in m_Games)
            SaveChanges(s_Entry);
        SaveUser();
    }

    /// <summary>
    /// Writes a game's changes: for every asset the session has loaded or edited, its change file, its removal mark
    /// or (for an added partition) the whole partition; an asset back to the game's own has its files deleted.
    /// Assets with saved changes that weren't opened this session aren't touched. Files whose text wouldn't change
    /// aren't written (see <see cref="ChangeStore"/>).
    /// </summary>
    public void SaveChanges(ProjectGameEntry p_Entry)
    {
        if (p_Entry.Session is not { IsClosed: false, Store: { } s_Store } s_Session)
            return;

        var s_Log = s_Session.History.Log;
        var s_Removed = s_Session.RemovedPartitions.ToDictionary(p_R => p_R.Name, p_R => p_R.PartitionGuid, StringComparer.OrdinalIgnoreCase);
        foreach (var s_Asset in s_Log.KnownAssets.Where(p_A => p_A.Kind == Assets.AssetKinds.Partition))
        {
            var s_Name = s_Asset.Name;
            switch (s_Log.StateOf(s_Asset))
            {
                case Edits.AssetChangeState.Added:
                    var s_Added = s_Session.TryGetPartition(s_Name) ?? throw new InvalidOperationException($"The added partition {s_Name} is missing.");
                    s_Store.WriteAddedPartition(s_Name, s_Added.ToJsonString(Newtonsoft.Json.Formatting.Indented), s_Added.PartitionGuid, s_Log.GroupOf(s_Asset),
                        s_Session.AddedBundleOf(s_Name));
                    s_Store.DeleteChanges(s_Name);
                    s_Store.DeleteRemoved(s_Name);
                    break;
                case Edits.AssetChangeState.Removed:
                    s_Store.WriteRemoved(s_Name, s_Removed[s_Name], s_Log.GroupOf(s_Asset));
                    s_Store.DeleteChanges(s_Name);
                    s_Store.DeleteAddedPartition(s_Name);
                    break;
                default:
                    var s_Entries = s_Log.EntriesOf(s_Asset);
                    if (s_Entries.Count > 0)
                    {
                        var s_Partition = s_Session.TryGetPartition(s_Name) ?? throw new InvalidOperationException($"The patched partition {s_Name} isn't mounted.");
                        s_Store.WriteChanges(new PartitionChanges { Name = s_Name, PartitionGuid = s_Partition.PartitionGuid, Entries = s_Entries.ToList() });
                    }
                    else
                    {
                        s_Store.DeleteChanges(s_Name);
                    }

                    s_Store.DeleteRemoved(s_Name);
                    s_Store.DeleteAddedPartition(s_Name);
                    break;
            }
        }

        s_Session.History.Tracker.MarkAllSaved();
    }

    /// <summary>Accepts the game's current build as the one the project's changes are for (after checking the conflicts).</summary>
    public void AcceptGameBuild(ProjectGameEntry p_Entry)
    {
        if (p_Entry.CurrentFingerprint is null)
            return;
        p_Entry.Game.Fingerprint = p_Entry.CurrentFingerprint;
        ProjectJson.Write(FilePath, File);
        GameChanged?.Invoke(this, p_Entry);
    }

    /// <summary>Writes the shared project file only (settings, groups).</summary>
    public void SaveProjectFile() => ProjectJson.Write(FilePath, File);

    /// <summary>Writes the user file, with what each open game has mounted.</summary>
    public void SaveUser()
    {
        foreach (var s_Entry in m_Games)
        {
            if (s_Entry.Session is not { IsClosed: false } s_Session)
                continue;

            var (s_Superbundles, s_Bundles) = s_Session.GetRequestedMounts();
            s_Entry.UserState.Mounted = new MountState { Superbundles = s_Superbundles.ToList(), Bundles = s_Bundles.ToList() };
        }

        ProjectJson.Write(UserFilePath, User);
    }

    /// <summary>Saves the user file and closes every session.</summary>
    public void Close()
    {
        SaveUser();
        foreach (var s_Entry in m_Games)
            CloseSession(s_Entry);
    }

    private async Task OpenSessionAsync(ProjectGameEntry p_Entry, bool p_Remount, IProgress<SessionProgress>? p_Progress, CancellationToken p_Cancel)
    {
        var s_Options = new GameSessionOptions(p_Entry.UserState.Path!, p_Entry.Game.Engine)
        {
            Name = p_Entry.Game.Name,
            GameName = p_Entry.Game.GameName,
        };

        p_Entry.Error = null;
        var s_Session = await Sessions.OpenAsync(s_Options, p_Progress, p_Cancel).ConfigureAwait(false);

        // The project's saved changes, before anything is parsed; then which build of the game this is.
        s_Session.AttachStore(new ChangeStore(Folder, p_Entry.Game.Alias));
        s_Session.History.Log.ActiveGroup = ActiveGroup;
        p_Entry.CurrentFingerprint = await Task.Run(() => GameFingerprint.Compute(s_Options.GamePath), p_Cancel).ConfigureAwait(false);
        if (p_Entry.Game.Fingerprint is null && p_Entry.CurrentFingerprint is not null && File.Games.Contains(p_Entry.Game))
        {
            p_Entry.Game.Fingerprint = p_Entry.CurrentFingerprint;
            ProjectJson.Write(FilePath, File);
        }

        p_Entry.Session = s_Session;
        GameChanged?.Invoke(this, p_Entry);

        if (p_Remount)
            p_Entry.Remount = RemountAsync(s_Session, p_Entry.UserState.Mounted, p_Progress);
    }

    /// <summary>
    /// Mounts what was mounted last time. Something that no longer exists, or fails to mount, is
    /// skipped; failures are reported through <paramref name="p_Progress"/> at the end.
    /// </summary>
    private static async Task RemountAsync(GameSession p_Session, MountState p_State, IProgress<SessionProgress>? p_Progress)
    {
        var s_Total = p_State.Superbundles.Count + p_State.Bundles.Count;
        var s_Done = 0;
        var s_Failed = new List<string>();

        async Task Mount(string p_Name, Func<Task> p_Mount)
        {
            p_Progress?.Report(new SessionProgress($"{p_Session.Name}: mounting {p_Name}", s_Done++, s_Total));
            try
            {
                await p_Mount().ConfigureAwait(false);
            }
            catch (Exception) when (!p_Session.IsClosed)
            {
                s_Failed.Add(p_Name);
            }
        }

        foreach (var s_Superbundle in p_State.Superbundles)
        {
            if (p_Session.IsClosed)
                return;
            if (p_Session.Assets.Superbundles.Contains(s_Superbundle, StringComparer.OrdinalIgnoreCase))
                await Mount(s_Superbundle, () => p_Session.MountSuperbundleWithBundlesAsync(s_Superbundle)).ConfigureAwait(false);
        }

        foreach (var s_Bundle in p_State.Bundles)
        {
            if (p_Session.IsClosed)
                return;
            if (p_Session.Assets.SuperbundleOf(s_Bundle) != null)
                await Mount(s_Bundle, () => p_Session.MountBundleAsync(s_Bundle)).ConfigureAwait(false);
        }

        p_Progress?.Report(new SessionProgress(s_Failed.Count == 0
            ? $"{p_Session.Name}: mounted"
            : $"{p_Session.Name}: couldn't mount {string.Join(", ", s_Failed)}", s_Total, s_Total));
    }

    private void CloseSession(ProjectGameEntry p_Entry)
    {
        if (p_Entry.Session == null)
            return;

        Sessions.Close(p_Entry.Session);
        p_Entry.Session = null;
        p_Entry.Remount = null;
        GameChanged?.Invoke(this, p_Entry);
    }

    private ProjectGameUser UserStateOf(string p_Alias)
    {
        if (!User.Games.TryGetValue(p_Alias, out var s_State))
            User.Games[p_Alias] = s_State = new ProjectGameUser();
        return s_State;
    }

    /// <summary>A lower-case id from the name ("Battlefield 3" → "battlefield_3"), made unique in the project.</summary>
    private string UniqueAlias(string p_Name)
    {
        var s_Builder = new StringBuilder();
        foreach (var s_Char in p_Name.ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(s_Char))
                s_Builder.Append(s_Char);
            else if (s_Builder.Length > 0 && s_Builder[^1] != '_')
                s_Builder.Append('_');
        }

        var s_Base = s_Builder.ToString().Trim('_');
        if (s_Base.Length == 0)
            s_Base = "game";

        var s_Alias = s_Base;
        for (var i = 2; File.Games.Any(p_G => p_G.Alias == s_Alias); i++)
            s_Alias = $"{s_Base}_{i}";
        return s_Alias;
    }
}

/// <summary>One of a project's games: its shared definition, this machine's state, and its session when open.</summary>
public sealed class ProjectGameEntry
{
    internal ProjectGameEntry(ProjectGame p_Game, ProjectGameUser p_UserState)
    {
        Game = p_Game;
        UserState = p_UserState;
    }

    public ProjectGame Game { get; }

    public ProjectGameUser UserState { get; }

    /// <summary>The open session; none when the game isn't located on this machine, failed to open, or is closed.</summary>
    public GameSession? Session { get; internal set; }

    /// <summary>Why the game failed to open, if it did.</summary>
    public string? Error { get; internal set; }

    /// <summary>The background remount started when the game opened, if any.</summary>
    public Task? Remount { get; internal set; }

    public bool IsLocated => UserState.Path != null;

    /// <summary>The build of the game found on this machine (<see cref="GameFingerprint"/>), once opened.</summary>
    public string? CurrentFingerprint { get; internal set; }

    /// <summary>
    /// The game on this machine isn't the build the project's changes were made on: they still apply, and every
    /// entry whose old value no longer matches is listed as a conflict. <see cref="Project.AcceptGameBuild"/> clears it.
    /// </summary>
    public bool IsDifferentBuild => Game.Fingerprint is not null && CurrentFingerprint is not null && Game.Fingerprint != CurrentFingerprint;
}
