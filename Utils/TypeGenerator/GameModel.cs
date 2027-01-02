using System.Text.Json;
using RimeLib.Frostbite;
using RimeLib.Serialization.Generation;

namespace TypeGenerator;

/// <summary>
/// A game json with its types indexed by name.
/// </summary>
internal sealed class GameModel
{
    public Game Game { get; }
    public string Name => Game.Name;
    public EngineType Engine => Game.EngineType;

    /// <summary>Whether the game only shares what fits the others, see <see cref="SharedModel"/>.</summary>
    public bool IsLater { get; init; }

    public Dictionary<string, ClassType> Classes { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, EnumType> Enums { get; } = new(StringComparer.Ordinal);

    /// <summary>Whether the game's types tell how many interfaces a class has, so that having none means something.</summary>
    public bool HasInterfaces { get; }

    public GameModel(Game p_Game)
    {
        Game = p_Game;
        HasInterfaces = p_Game.Classes.Any(p_Class => p_Class.Interfaces > 0);

        foreach (var s_Class in p_Game.Classes)
        {
            if (string.IsNullOrEmpty(s_Class.Name))
                Report.Add("Class", $"{Name} has a class without a name, skipping it.");
            else if (!Classes.TryAdd(s_Class.Name, s_Class))
                Report.Add("Class", $"{Name} declares class '{s_Class.Name}' more than once, keeping the first.");
        }

        foreach (var s_Enum in p_Game.Enums)
        {
            if (string.IsNullOrEmpty(s_Enum.Name))
                Report.Add("Enum", $"{Name} has an enum without a name, skipping it.");
            else if (Classes.ContainsKey(s_Enum.Name))
                Report.Add("Enum", $"{Name} declares '{s_Enum.Name}' as both a class and an enum, keeping the class.");
            else if (!Enums.TryAdd(s_Enum.Name, s_Enum))
                Report.Add("Enum", $"{Name} declares enum '{s_Enum.Name}' more than once, keeping the first.");
        }
    }

    public static bool IsValueType(ClassType p_Class) => p_Class.Flags is { Count: > 0 } s_Flags && s_Flags[0] == "ValueType";

    public ClassType? BaseOf(ClassType p_Class) => string.IsNullOrEmpty(p_Class.Base) ? null : Classes.GetValueOrDefault(p_Class.Base);

    /// <summary>A class followed by everything it inherits.</summary>
    public IEnumerable<ClassType> Chain(ClassType p_Class)
    {
        for (var s_Class = p_Class; s_Class != null; s_Class = BaseOf(s_Class))
            yield return s_Class;
    }

    /// <summary>
    /// Loads every json in a directory, sorted so the output (and "first seen" choices) are stable. Throws when one can't be read.
    /// </summary>
    public static async Task<List<GameModel>> LoadAll(string p_Directory, bool p_Quiet, IReadOnlySet<string> p_Later)
    {
        var s_Files = Directory.GetFiles(p_Directory, "*.json");
        Array.Sort(s_Files, StringComparer.Ordinal);
        var s_Games = new List<GameModel>();

        foreach (var s_File in s_Files)
        {
            await using var s_Stream = File.OpenRead(s_File);
            Game? s_Game;

            try
            {
                s_Game = await JsonSerializer.DeserializeAsync<Game>(s_Stream);
            }
            catch (JsonException s_Exception)
            {
                throw new InvalidDataException($"Could not load json '{s_File}': {s_Exception.Message}", s_Exception);
            }

            if (s_Game is null)
                throw new InvalidDataException($"Json '{s_File}' is empty.");

            if (string.IsNullOrEmpty(s_Game.Name))
                s_Game.Name = Path.GetFileNameWithoutExtension(s_File);

            if (s_Games.Any(p_Other => p_Other.Name == s_Game.Name))
            {
                Report.Add("Game", $"'{s_File}' is a second copy of game '{s_Game.Name}', skipping it.");
                continue;
            }

            if (!p_Quiet)
                Console.WriteLine($"Loaded {s_Game.Name} ({s_Game.Classes.Count} classes, {s_Game.Enums.Count} enums) from {s_File}.");

            s_Games.Add(new GameModel(s_Game) { IsLater = p_Later.Contains(s_Game.Name) });
        }

        return s_Games;
    }
}
