using System.Text.Json;
using System.Text.Json.Serialization;

namespace RimeLib.CodeGen.Schema;

/// <summary>
/// <c>schemas/overrides.json</c>, hand-written: what the schemas can't decide for the shared interfaces and
/// enums, by game. A name in it that no longer exists fails generation (see <see cref="Shared.SharedModel"/>).
/// </summary>
public sealed class SchemaOverrides
{
    public const string FileName = "overrides.json";

    private static readonly JsonSerializerOptions s_Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>By game internal name.</summary>
    public Dictionary<string, GameOverrides> Games { get; set; } = new(StringComparer.Ordinal);

    public GameOverrides For(string p_Game) => Games.GetValueOrDefault(p_Game) ?? new GameOverrides();

    /// <summary>The overrides in <paramref name="p_Path"/>, or none when the file doesn't exist.</summary>
    public static SchemaOverrides Load(string p_Path)
    {
        if (!File.Exists(p_Path))
            return new SchemaOverrides();

        var s_Games = JsonSerializer.Deserialize<Dictionary<string, GameOverrides>>(File.ReadAllText(p_Path), s_Options)
            ?? throw new InvalidDataException($"{p_Path} is empty.");
        return new SchemaOverrides { Games = new Dictionary<string, GameOverrides>(s_Games, StringComparer.Ordinal) };
    }
}

public sealed class GameOverrides
{
    /// <summary>
    /// <c>"Enum.Member": "SharedMember"</c>: the game's member is the shared enum's member of that name (one
    /// another game has), not one of its own. For a member renamed between games.
    /// </summary>
    public Dictionary<string, string> EnumAliases { get; set; } = new(StringComparer.Ordinal);

    /// <summary>
    /// <c>"Type.Field": "InterfaceName"</c>: the game's field appears in the interface under another name.
    /// For a field whose type differs between games: each gets its own interface member.
    /// </summary>
    public Dictionary<string, string> FieldRenames { get; set; } = new(StringComparer.Ordinal);

    [JsonIgnore]
    public bool IsEmpty => EnumAliases.Count == 0 && FieldRenames.Count == 0;
}
