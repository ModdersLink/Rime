using System.Reflection;

namespace RimeLib;

/// <summary>An engine's code that depends on which of the engine's games it is for, such as how that game numbers an enum.</summary>
public interface IGameInterface : IEngineInterface
{
    /// <summary>Uses the types of a game, its <c>RimeLib.Serialization</c> assembly, in place of the engine's default game's.</summary>
    void UseGame(Assembly p_Types);

    /// <summary>The types it uses. What it makes is kept for them only.</summary>
    Assembly UsedTypes { get; }
}
