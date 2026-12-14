using System.Text;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;

namespace RimeLib.Editor.Projects;

/// <summary>
/// An open project: its shared file, this machine's user file, and a session for each of its games
/// that is located on this machine. Games are opened only through a project.
/// </summary>
public sealed class Project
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
        System.IO.File.WriteAllText(Path.Combine(s_Folder, ".gitignore"), "*.user\n.rime/\n");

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
        return new Project(p_FilePath, s_File, s_User);
    }

    /// <summary>Whether opening should mount again what was mounted last time: the project's choice, else the global one.</summary>
    public bool ShouldRemount(EditorSettings p_Settings) => User.RemountOnOpen ?? p_Settings.RemountOnOpen;

    /// <summary>
    /// Adds a game to the project and opens it. The game is recorded only once it opens, so a wrong
    /// path or engine leaves the project unchanged.
    /// </summary>
    public async Task<ProjectGameEntry> AddGameAsync(string p_GamePath, EngineType p_Engine, string? p_Bindings, string p_Name,
        IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        var s_Name = string.IsNullOrWhiteSpace(p_Name) ? Path.GetFileName(Path.TrimEndingDirectorySeparator(p_GamePath)) : p_Name.Trim();
        var s_Game = new ProjectGame
        {
            Alias = UniqueAlias(s_Name),
            Name = s_Name,
            Engine = p_Engine,
            Bindings = string.IsNullOrWhiteSpace(p_Bindings) ? null : p_Bindings.Trim(),
        };
        var s_User = new ProjectGameUser { Path = Path.GetFullPath(p_GamePath) };
        var s_Entry = new ProjectGameEntry(s_Game, s_User);

        await OpenSessionAsync(s_Entry, false, p_Progress, p_Cancel).ConfigureAwait(false);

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

    /// <summary>Writes the project file and the user file.</summary>
    public void Save()
    {
        ProjectJson.Write(FilePath, File);
        SaveUser();
    }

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
            Bindings = p_Entry.Game.Bindings,
        };

        p_Entry.Error = null;
        var s_Session = await Sessions.OpenAsync(s_Options, p_Progress, p_Cancel).ConfigureAwait(false);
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
}
