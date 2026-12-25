using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Building;

/// <summary>What <c>port_level</c> was given to make a level, which makes it again from the same games.</summary>
/// <param name="Game">The game the level is from: BC2 or BF4.</param>
/// <param name="Name">The mod's name.</param>
/// <param name="Target">The name of the level that is made, which those of its superbundles are, or begin with and go on with a '_'.</param>
/// <param name="LargestTexture">Null for the default.</param>
public sealed record PortRecipe(string Game, string Level, string Template, string Mode, string Setup, string Title, string Name, string Target, string? Raise = null, int? LargestTexture = null);

/// <summary>The names a level's loading bundles have its music and its picture by; null for what the stock level's description says.</summary>
public sealed record LoadingScreen(string? Music, string? Picture);

/// <summary>A Venice Unleashed mod that adds a level to the game's list.</summary>
/// <param name="Name">The mod's name and folder.</param>
/// <param name="Level">The level, e.g. Levels/MP_Prison/MP_Prison.</param>
/// <param name="Title">What the level is called in the game.</param>
/// <param name="Modes">Its game modes, as the map list names them.</param>
/// <param name="Superbundles">All its superbundles, which are in the mod's folder sb.</param>
/// <param name="Port">How a level of another game was made.</param>
/// <param name="Loading">What the loading screen has, where it is not that of the stock level whose description is copied.</param>
public sealed partial record LevelMod(string Name, string Level, string Title, IReadOnlyList<string> Modes, IReadOnlyList<string> Superbundles, PortRecipe? Port = null, LoadingScreen? Loading = null)
{
    private const string c_Platform = "Win32/";

    // The superbundles that the game mounts with its own levels.
    private static readonly string[] s_Common = ["globals", "Weapons", "UI", "MpChunks", "SpChunks", "Chunks0", "Chunks1", "Chunks2"];

    [GeneratedRegex("^[A-Za-z0-9_-]+$")]
    private static partial Regex ModName { get; }

    /// <summary>Writes the mod's description and script into its folder.</summary>
    public void Write(string p_Folder)
    {
        CheckName(Name);
        var s_Shared = Path.Join(p_Folder, "ext", "Shared");
        Directory.CreateDirectory(s_Shared);
        File.WriteAllText(Path.Join(p_Folder, "mod.json"), Description());
        File.WriteAllText(Path.Join(s_Shared, "__init__.lua"), Script());
    }

    /// <exception cref="BuildException">A mod cannot have the name.</exception>
    public static void CheckName(string p_Name)
    {
        if (!ModName.IsMatch(p_Name))
            throw new BuildException(BuildError.InvalidInput, $"'{p_Name}' is no name for a mod: it has letters, digits, '_' and '-'.");
    }

    /// <summary>mod.json. The game waits forever for a superbundle that is mounted but not in this list.</summary>
    private string Description() => JsonSerializer.Serialize(new
    {
        Name,
        Description = $"{Title}, converted to Battlefield 3.",
        Version = "0.1.0",
        Authors = new[] { "Rime" },
        HasVeniceEXT = true,
        HasWebUI = false,
        Dependencies = new { veniceext = "^1.0.0" },
        Superbundles,
        Ports = Port == null ? null : new[] { Port },
    }, new JsonSerializerOptions { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    /// <summary>The script. The game mounts the superbundle that has the level's name by itself.</summary>
    private string Script()
    {
        var s_Mounted = s_Common.Concat(Superbundles.Select(p_S => p_S.StartsWith(c_Platform, StringComparison.OrdinalIgnoreCase) ? p_S[c_Platform.Length..] : p_S)
            .Where(p_S => !p_S.Equals(Level, StringComparison.OrdinalIgnoreCase)));
        using var s_Template = new StreamReader(typeof(LevelMod).Assembly.GetManifestResourceStream("LevelMod.lua")!);
        return s_Template.ReadToEnd()
            .Replace("@MOD@", Text(Name)).Replace("@LEVEL@", Text(Level)).Replace("@TITLE@", Text(Title))
            .Replace("@MODES@", List(Modes)).Replace("@SUPERBUNDLES@", List(s_Mounted))
            .Replace("@LOADING@", Screen())
            .Replace("@ID@", Text(AssetIds.For(Level.ToLowerInvariant(), "level_description").ToString()));

        // The game takes both names from the list's description, not from the one in the level. The copy still has the stock level's component.
        string Screen()
        {
            var s_Names = new[] { ("loadingMusicPath", Loading?.Music), ("loadingImagePath", Loading?.Picture) }.Where(p_N => !string.IsNullOrEmpty(p_N.Item2)).ToList();
            return s_Names.Count == 0 ? "" : $$"""

                	for l_Index, l_Component in ipairs(s_Own.description.components) do
                		if l_Component:Is('UILevelDescriptionComponent') then
                			local s_Screen = UILevelDescriptionComponent(l_Component:Clone(Guid({{Text(AssetIds.For(Level.ToLowerInvariant(), "loading_screen").ToString())}})))
                {{string.Join("\n", s_Names.Select(p_N => $"\t\t\ts_Screen.{p_N.Item1} = {Text(p_N.Item2!)}"))}}
                			s_Own.description.components[l_Index] = s_Screen
                		end
                	end
                """.ReplaceLineEndings("\n");
        }
        static string List(IEnumerable<string> p_Items) => "{ " + string.Join(", ", p_Items.Select(Text)) + " }";
        static string Text(string p_Text) => "'" + p_Text.Replace("\\", "\\\\").Replace("'", "\\'") + "'";
    }
}
