using System.Text.Json.Serialization;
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

    /// <summary>
    /// Named change groups, chosen while editing: every entry is tagged with one, and patches are exported per group
    /// (phase 6). There is always at least one.
    /// </summary>
    public List<ChangeGroup> Groups { get; set; } = [new ChangeGroup { Name = ChangeGroup.DefaultName }];

    /// <summary>How levels are generated (phase 8).</summary>
    public BuildSettings Build { get; set; } = new();
}

/// <summary>A change group: a name, and a version that goes up each time it's exported as a patch.</summary>
public sealed class ChangeGroup
{
    public const string DefaultName = "Default";

    public string Name { get; set; } = "";

    /// <summary>0 until the group is first exported.</summary>
    public int Version { get; set; }
}

/// <summary>
/// How a level is generated from the project's patches (phase 8, decided 2026-12-14). The output is always the whole
/// level, as its own superbundle; the game's own files are never touched. Shared, so everyone working on the
/// project generates the same.
/// </summary>
public sealed class BuildSettings
{
    /// <summary>
    /// A CAS superbundle (it refers to the game's CAS data, so any asset there can be used without copying it) rather
    /// than non-CAS (everything stored inline: the .sb/.toc stands alone, more portable). Off by default.
    /// </summary>
    public bool Cas { get; set; }

    /// <summary>
    /// A patch may change partitions the level's superbundle doesn't ship (a shared weapon, <c>win32/ui</c>): copied
    /// into the level's main bundle, so they load with the level. Off by default: such a change is refused and
    /// reported at generation. Written into each exported patch's manifest, so every machine generates the same.
    /// </summary>
    public bool CopyOutsideChanges { get; set; }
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

    /// <summary>
    /// The game's internal name (<c>Warsaw</c>), which names its types assembly
    /// (<c>RimeLib.Serialization.Warsaw</c>, PLAN_MULTIGAME.md). Opening the game needs it; older files may lack it.
    /// </summary>
    public string? GameName { get; set; }

    /// <summary>Read only: what project files before game types called <see cref="GameName"/>.</summary>
    [JsonPropertyName("bindings"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyBindings
    {
        get => null;
        set => GameName ??= value;
    }

    /// <summary>
    /// The game build the project's changes were made on (<see cref="RimeLib.Modding.GameFingerprint"/>); none until the
    /// game is first opened. A different build on open is a warning: entries still apply, with conflicts reported.
    /// </summary>
    public string? Fingerprint { get; set; }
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

    /// <summary>The change group new edits go into; none means the first group.</summary>
    public string? ActiveGroup { get; set; }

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
