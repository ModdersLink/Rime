using RimeLib.Frostbite;

namespace RimeLib.Editor.Projects;

/// <summary>
/// The shared project file, <c>&lt;name&gt;.rimeproj</c>: safe to commit, nothing machine-specific.
/// </summary>
public sealed class ProjectFile
{
    public const int CurrentFormatVersion = 1;

    public int FormatVersion { get; set; } = CurrentFormatVersion;

    public string Name { get; set; } = "";

    /// <summary>The project's games, in the order they were added.</summary>
    public List<ProjectGame> Games { get; set; } = new();
}

/// <summary>A game the project works on, as every machine sees it.</summary>
public sealed class ProjectGame
{
    /// <summary>
    /// A short, stable id (e.g. "bf3") that project data is filed under. Made from the display name
    /// when the game is added and never changed afterwards, so renaming the game moves nothing.
    /// </summary>
    public string Alias { get; set; } = "";

    /// <summary>The display name.</summary>
    public string Name { get; set; } = "";

    public EngineType Engine { get; set; }

    /// <summary>The binding assembly name (<c>RimeLib.Bindings.{Engine}.{Bindings}</c>), or none.</summary>
    public string? Bindings { get; set; }
}

/// <summary>
/// The per-user project file, <c>&lt;name&gt;.rimeproj.user</c>: this machine's install paths and
/// state. Gitignored.
/// </summary>
public sealed class ProjectUserFile
{
    /// <summary>
    /// Whether opening the project mounts again what was mounted when it was last closed. None means
    /// use the global setting (<see cref="EditorSettings.RemountOnOpen"/>).
    /// </summary>
    public bool? RemountOnOpen { get; set; }

    /// <summary>Per game, by <see cref="ProjectGame.Alias"/>.</summary>
    public SortedDictionary<string, ProjectGameUser> Games { get; set; } = new(StringComparer.Ordinal);
}

public sealed class ProjectGameUser
{
    /// <summary>The game's install folder on this machine; none when it hasn't been located here.</summary>
    public string? Path { get; set; }

    public MountState Mounted { get; set; } = new();
}

/// <summary>What was mounted, so it can be mounted again on open.</summary>
public sealed class MountState
{
    /// <summary>Superbundles mounted with all their bundles ("Mount All").</summary>
    public List<string> Superbundles { get; set; } = new();

    /// <summary>Bundles mounted one by one (expanded in the explorer), outside those superbundles.</summary>
    public List<string> Bundles { get; set; } = new();
}
