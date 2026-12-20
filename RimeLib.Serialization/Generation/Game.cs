using System.Collections.Generic;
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
    /// Classes
    /// </summary>
    public List<ClassType> Classes { get; set; } = [];
    
    /// <summary>
    /// Enums
    /// </summary>
    public List<EnumType> Enums { get; set; } = [];
}