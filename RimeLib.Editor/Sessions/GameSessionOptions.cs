using RimeLib.Frostbite;

namespace RimeLib.Editor.Sessions;

/// <summary>What to open: a game install and how to read it.</summary>
public sealed record GameSessionOptions(string GamePath, EngineType Engine)
{
    /// <summary>The name shown for the session; the game folder's name when not given.</summary>
    public string? Name { get; init; }

    /// <summary>
    /// The game's binding assembly, <c>RimeLib.Bindings.{Engine}.{Bindings}</c> (e.g. "Warsaw"), whose
    /// types this session uses on top of the engine's. None when the game has no bindings.
    /// </summary>
    public string? Bindings { get; init; }

    /// <summary>The parsed partitions kept per session before the least recently used are dropped.</summary>
    public int PartitionCacheCapacity { get; init; } = 512;
}
