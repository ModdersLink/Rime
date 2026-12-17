using RimeLib.Frostbite;
using RimeLib.Serialization.Types;

namespace RimeLib.Serialization;

/// <summary>
/// One game's types: its classes by name, its engine and the factory that makes its objects.
/// Implemented by <c>RimeLib.Serialization.Types.GameTypes</c>, for code here that can't reference it.
/// </summary>
public interface IGameTypes : IContainerTypeResolver
{
    /// <summary>The game's internal name (Venice, Warsaw, Havana).</summary>
    string Game { get; }

    /// <summary>The engine whose layouts the game's types follow.</summary>
    EngineType Engine { get; }

    /// <summary>Makes the game's objects by interface.</summary>
    ITypeFactory Factory { get; }
}
