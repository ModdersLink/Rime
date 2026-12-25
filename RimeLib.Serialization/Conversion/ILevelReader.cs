using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>What a partition holds, as far as porting a level goes by it.</summary>
public enum LevelContent
{
    Other,
    Mesh,
    MeshVariations,
    Emitter,
    Prefab,
    SoundWave,
    Terrain,
}

/// <summary>What a level names; null for what it has none of or its engine keeps elsewhere.</summary>
/// <param name="Name">The level, cased as its assets are named.</param>
public sealed record LevelOutline(string Name)
{
    public CtrRefBase? SoundStates { get; init; }
    public CtrRefBase? VoiceOverSystem { get; init; }
    public CtrRefBase? AnimatedSkeletons { get; init; }
    public CtrRefBase? Animations { get; init; }

    /// <summary>The partition its loading screen plays.</summary>
    public string? LoadingMusic { get; init; }

    /// <summary>The pictures its loading screen shows, each with the game mode it is for; without one for any.</summary>
    public IReadOnlyList<(string? Mode, string Picture)> LoadingPictures { get; init; } = [];
}

/// <summary>A sub-world a level or another sub-world loads on Windows.</summary>
/// <param name="Bundle">Its bundle, as it is cased.</param>
/// <param name="Modes">The game modes it is loaded in, by identifier; empty for any.</param>
public sealed record LevelWorld(string Bundle, IReadOnlyList<string> Modes)
{
    /// <summary>Whether it is loaded in a mode only some are, given without the number identifiers end in.</summary>
    public bool IsFor(string p_Mode) => Modes.Any(p_M => p_M.TrimEnd('0').Equals(p_Mode, StringComparison.OrdinalIgnoreCase));
}

/// <summary>How a game mode's sub-world is set up.</summary>
/// <param name="Fields">By link field, how many setups (a flag, a base) link objects by it.</param>
/// <param name="Connections">How many connections it makes in all.</param>
public sealed record ModeSetups(IReadOnlyDictionary<int, int> Fields, int Connections);

/// <summary>Reads what a level is made of.</summary>
public interface ILevelReader : IEngineInterface
{
    /// <summary>What a level's partition names; null for a partition that is no level.</summary>
    LevelOutline? Outline(DatabasePartitionBase p_Level);

    /// <summary>The sub-worlds a level or sub-world loads by itself on Windows.</summary>
    IReadOnlyList<LevelWorld> SubWorlds(DatabasePartitionBase p_World);

    /// <summary>The name of the asset a partition is, as it is cased.</summary>
    string NameOf(DatabasePartitionBase p_Partition);

    /// <param name="p_Open">Opens a partition of the game.</param>
    ModeSetups Setups(DatabasePartitionBase p_Mode, Func<GUID, DatabasePartitionBase?> p_Open);

    LevelContent ContentOf(DatabasePartitionBase p_Partition);
}

/// <summary>What a sub-world has for one of the game modes in it.</summary>
/// <param name="Objects">The partitions of the layers that hold the mode's objects: the sub-world's, then the mode's own and those of the world around.</param>
/// <param name="WorldParts">All the world parts of the sub-world.</param>
public sealed record LevelMode(IReadOnlyList<GUID> Objects, IReadOnlyList<GUID> WorldParts);

/// <summary>An engine's levels, as a source to port one from.</summary>
public interface ILevelSource : ILevelReader
{
    /// <summary>The short name of the game, which the names of its converted levels begin with.</summary>
    string Game { get; }

    /// <summary>The mode whose sub-world has the bundle; null when the world links it to nothing.</summary>
    /// <param name="p_Mode">The mode's own sub-world.</param>
    /// <param name="p_Around">The world that loads <paramref name="p_World"/>.</param>
    LevelMode? Mode(DatabasePartitionBase p_World, string p_Bundle, DatabasePartitionBase? p_Mode, DatabasePartitionBase? p_Around);

    /// <summary>The picture of the whole map the partition shows; null for none, or one of a floor or an event.</summary>
    CtrRefBase? Minimap(DatabasePartitionBase p_Partition);

    /// <summary>
    /// Whether a partition is the game's rather than the level's, so that another game has its own: what runs sound,
    /// voices and animations, soldiers, weapons and vehicles, what is built anew for each game, and the light of another
    /// level, as the menu's for the map is, which would light this one.
    /// </summary>
    /// <param name="p_Folder">The level's folder, in lower case.</param>
    bool IsGames(DatabasePartitionBase p_Partition, string p_Folder);
}
