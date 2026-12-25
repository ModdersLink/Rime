using System.Text.Json;
using System.Text.RegularExpressions;

namespace RimeLib.Toolkit;

/// <summary>A mod that MapEditor built. Its script makes the changes of the project while the level loads.</summary>
public sealed partial class BuiltMod
{
    /// <summary>What the script gets.</summary>
    public JsonElement Data { get; }

    /// <summary>The superbundles of the mod with their files.</summary>
    public IReadOnlyList<(string Name, string File)> Superbundles { get; }

    /// <summary>The superbundles of other levels that the project uses objects from.</summary>
    public IReadOnlyList<string> OtherLevels { get; }

    /// <summary>The game mode that the mod works in, or null for all.</summary>
    public string? GameMode { get; }

    /// <exception cref="InvalidDataException">The folder is not such a mod, or its project is for another level.</exception>
    public BuiltMod(string p_Folder, string p_Level)
    {
        var s_Script = Path.Combine(p_Folder, "ext", "Shared", "__init__.lua");
        var s_Text = File.Exists(s_Script) ? ProjectData().Match(File.ReadAllText(s_Script)) : Match.Empty;
        if (!s_Text.Success)
            throw new InvalidDataException($"{p_Folder} is not a playable mod of MapEditor. Its ext/Shared/__init__.lua has no project.");

        Data = JsonDocument.Parse(s_Text.Groups["json"].Value).RootElement;

        var s_Map = Text("map");
        if (s_Map is not null && !s_Map.Equals(p_Level[(p_Level.LastIndexOf('/') + 1)..], StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"The project of {p_Folder} is for {s_Map}, not for {p_Level}.");

        GameMode = Text("mode");
        OtherLevels = Data.TryGetProperty("dependencies", out var s_Dependencies)
            ? [.. Items(s_Dependencies, "superBundles").Select(p_Name => "Win32/" + p_Name.GetString())] : [];

        using var s_Manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(p_Folder, "mod.json")));
        // The case of the folders depends on the computer that built the mod
        var s_Folder = Path.Combine(p_Folder, "sb");
        var s_Files = Directory.Exists(s_Folder)
            ? Directory.EnumerateFiles(s_Folder, "*.sb", SearchOption.AllDirectories)
                .ToDictionary(p_File => Path.ChangeExtension(Path.GetRelativePath(s_Folder, p_File), null).Replace('\\', '/'), StringComparer.OrdinalIgnoreCase)
            : [];
        Superbundles = [.. Items(s_Manifest.RootElement, "Superbundles").Select(p_Name => p_Name.GetString()!)
            .Select(p_Name => (p_Name, s_Files.GetValueOrDefault(p_Name) ?? throw new InvalidDataException($"{p_Folder} does not contain its superbundle {p_Name}.")))];
    }

    /// <summary>The elements of a list. An empty one is an empty object in JSON that Lua wrote.</summary>
    public static IEnumerable<JsonElement> Items(JsonElement p_Object, string p_Name) =>
        p_Object.TryGetProperty(p_Name, out var s_List) && s_List.ValueKind == JsonValueKind.Array ? s_List.EnumerateArray() : [];

    private string? Text(string p_Name) => Data.TryGetProperty(p_Name, out var s_Value) ? s_Value.GetString() : null;

    [GeneratedRegex(@"\.Start\(json\.decode\(\[(?<level>=*)\[(?<json>.*)\]\k<level>\]\)\)\s*$", RegexOptions.Singleline)]
    private static partial Regex ProjectData();
}
