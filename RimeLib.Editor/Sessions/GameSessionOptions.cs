using RimeLib.Frostbite;

namespace RimeLib.Editor.Sessions;

/// <summary>What to open: a game install and how to read it.</summary>
public sealed record GameSessionOptions(string GamePath, EngineType Engine)
{
    /// <summary>The name shown for the session; the game folder's name when not given.</summary>
    public string? Name { get; init; }

    /// <summary>
    /// The game's internal name (e.g. "Warsaw"), which names its types assembly,
    /// <c>RimeLib.Serialization.Warsaw</c> (PLAN_MULTIGAME.md). Sessions read with the game's types, so opening
    /// one needs it; it is nullable only because older project files may lack it.
    /// </summary>
    public string? GameName { get; init; }

    /// <summary>The parsed partitions kept per session before the least recently used are dropped.</summary>
    public int PartitionCacheCapacity { get; init; } = 512;
}
