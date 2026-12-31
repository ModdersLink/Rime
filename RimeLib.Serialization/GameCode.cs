using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Serialization;

/// <summary>
/// An engine's code that makes or reads something of one of its games, with that game's types, or the engine's default
/// game's where nobody says which it is.
/// </summary>
public abstract class GameCode : IGameInterface
{
    private IContainerTypeResolver? m_Types;

    protected IContainerTypeResolver Types => m_Types ?? GameTypes.Default(GetSupportedEngines()[0]);

    public abstract EngineType[] GetSupportedEngines();

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => Types.GetType("DataContainer").Assembly;
}
