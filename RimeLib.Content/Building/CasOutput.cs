using System.IO;

namespace RimeLib.Content.Building;

/// <summary>
/// Where the new data of a superbundle goes in games that keep everything in cas files. Nothing of the game is changed: what is
/// written has the same folders below the output path, to be laid over the game.
/// </summary>
/// <param name="GamePath">The game's folder, which says how its files are written.</param>
/// <param name="OutputPath">The folder to write cas files and the changed layout.toc to; not the game's.</param>
/// <param name="Package">The install package to add cas files to, by the folder of those it has, like <c>Win32/installation/initialexperience</c>.</param>
public sealed record CasOutput(string GamePath, string OutputPath, string Package)
{
    /// <summary>The folder in the game's and the output's that everything new belongs in: a patched game reads it from its patch.</summary>
    public string Root => File.Exists(Path.Join(GamePath, "Patch", "layout.toc")) ? "Patch" : "Data";
}
