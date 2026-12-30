using System.Collections.Generic;
using System.Text.Json.Serialization;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Generation;

public class Game
{
    /// <summary>
    /// Codename of this game
    /// ex. Venice, Warsaw, Whiteshark, Havana
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Engine type of this game
    /// </summary>
    public EngineType EngineType { get; set; }

    /// <summary>
    /// The version of the game these types are from, ex. 1.8.2.48785, if known
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GameVersion { get; set; }

    /// <summary>
    /// The day the game's executable was linked, ex. 2026-12-04, if known
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BuildDate { get; set; }

    /// <summary>
    /// Classes
    /// </summary>
    public List<ClassType> Classes { get; set; } = [];
    
    /// <summary>
    /// Enums
    /// </summary>
    public List<EnumType> Enums { get; set; } = [];
}