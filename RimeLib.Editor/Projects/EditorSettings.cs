using RimeLib.Frostbite;

namespace RimeLib.Editor.Projects;

/// <summary>
/// Rime's per-user settings, in <c>settings.json</c> under the user's application data folder
/// (<c>~/.config/Rime</c> on Linux, <c>%APPDATA%\Rime</c> on Windows).
/// </summary>
public sealed class EditorSettings
{
    public const int MaxRecent = 10;

    /// <summary>
    /// Whether opening a project mounts again what was mounted when it was closed, unless the project
    /// says otherwise (<see cref="ProjectUserFile.RemountOnOpen"/>).
    /// </summary>
    public bool RemountOnOpen { get; set; } = true;

    /// <summary>
    /// Whether the game explorer's bundle view shows a bundle's partitions and resources in folders by
    /// their path ("a/b/c" under folders a and b), rather than as one list of full paths.
    /// </summary>
    public bool NestAssetsByPath { get; set; } = true;

    /// <summary>The asset browser's hidden list columns, by name (Kind, Type, Game, Bundles, Size, Path).</summary>
    public List<string> AssetBrowserHiddenColumns { get; set; } = new();

    /// <summary>Whether viewports show their frame rate (View → Show FPS).</summary>
    public bool ShowViewportFps { get; set; }

    /// <summary>Whether viewports show the camera's position (View → Show Camera Position).</summary>
    public bool ShowViewportPosition { get; set; }

    /// <summary>How the level editor shows a level's ground (View → Terrain).</summary>
    public Levels.TerrainMode TerrainMode { get; set; } = Levels.TerrainMode.Painted;

    /// <summary>Project files, most recent first.</summary>
    public List<string> RecentProjects { get; set; } = new();

    /// <summary>Games added to projects, most recent first, to fill in the Add Game dialog.</summary>
    public List<RecentGame> RecentGames { get; set; } = new();

    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Rime", "settings.json");

    /// <summary>The settings at <paramref name="p_Path"/>, or defaults when there are none or they can't be read.</summary>
    public static EditorSettings Load(string? p_Path = null)
    {
        var s_Path = p_Path ?? DefaultPath;
        try
        {
            return File.Exists(s_Path) ? ProjectJson.Read<EditorSettings>(s_Path) : new EditorSettings();
        }
        catch (Exception)
        {
            // Broken settings shouldn't stop the editor starting; they're rewritten on the next save.
            return new EditorSettings();
        }
    }

    public void Save(string? p_Path = null)
    {
        var s_Path = p_Path ?? DefaultPath;
        Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
        ProjectJson.Write(s_Path, this);
    }

    public void AddRecentProject(string p_ProjectFile)
    {
        var s_Full = Path.GetFullPath(p_ProjectFile);
        RecentProjects.RemoveAll(p_Path => PathsEqual(p_Path, s_Full));
        RecentProjects.Insert(0, s_Full);
        Trim(RecentProjects);
    }

    public void AddRecentGame(RecentGame p_Game)
    {
        RecentGames.RemoveAll(p_Other => PathsEqual(p_Other.Path, p_Game.Path));
        RecentGames.Insert(0, p_Game);
        Trim(RecentGames);
    }

    private static void Trim<T>(List<T> p_List)
    {
        if (p_List.Count > MaxRecent)
            p_List.RemoveRange(MaxRecent, p_List.Count - MaxRecent);
    }

    private static bool PathsEqual(string p_A, string p_B) =>
        string.Equals(Path.TrimEndingDirectorySeparator(p_A), Path.TrimEndingDirectorySeparator(p_B),
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
}

/// <summary>A game as last added, to offer again.</summary>
public sealed record RecentGame(string Path, EngineType Engine, string? Bindings, string Name);
