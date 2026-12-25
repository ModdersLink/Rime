using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>A sub-world one of the game's levels loads.</summary>
/// <param name="Level">The level's partition.</param>
/// <param name="Same">Whether it is loaded in the mode to compose, not only one like it.</param>
public sealed record ModeWorld(string Level, DatabasePartitionBase World, bool Same);

/// <summary>What a mode is composed of.</summary>
/// <param name="Blueprint">The mode's own blueprint.</param>
/// <param name="Like">A world of the mode, to be loaded like.</param>
/// <param name="Content">The game's partitions it places: its setups and vehicles.</param>
/// <param name="VehicleWorlds">The worlds that have the vehicles, whose levels hold what draws them.</param>
public sealed record ComposedMode(string Blueprint, ModeWorld Like, IReadOnlyList<string> Content, IReadOnlyList<ModeWorld> VehicleWorlds);

/// <summary>An event one of a level's objects sends into a sub-world.</summary>
/// <param name="Source">The object, by its guid in the level's partition.</param>
/// <param name="Event">The event as the object sends it.</param>
/// <param name="Into">The event as the sub-world's interface gets it.</param>
public sealed record LevelEvent(GUID Source, int Event, int Into);

/// <summary>
/// Puts a converted level's parts together the way a level of this engine has them: its
/// sub-worlds and their game modes, modelled on a template level of the engine.
/// </summary>
public interface ILevelComposer : IEngineInterface
{
    /// <summary>
    /// The level partition with a reference to the sub-world bundle <paramref name="p_Bundle"/>,
    /// included (in which game modes it loads, whether it autoloads) as the template level includes
    /// its sub-world <paramref name="p_TemplateBundle"/>. <paramref name="p_Summary"/> names the
    /// inclusion options. Throws <see cref="InvalidDataException"/> when the level or the template's
    /// sub-world reference is not there.
    /// </summary>
    /// <param name="p_Events">The events it gets from the level's objects, of <see cref="EventsInto"/>.</param>
    DatabasePartitionBase AddSubWorld(DatabasePartitionBase p_Level, DatabasePartitionBase p_Template, string p_TemplateBundle, string p_Bundle, IReadOnlyList<LevelEvent> p_Events, out string p_Summary);

    /// <summary>The events a level's own objects send into a sub-world, straight or through the interfaces of the sub-worlds around it.</summary>
    IReadOnlyList<LevelEvent> EventsInto(IEngineMounter p_Game, DatabasePartitionBase p_Level, string p_Bundle);

    /// <summary>
    /// A game mode's sub-world named <paramref name="p_Name"/>: the template sub-world's setups
    /// linked to the objects <paramref name="p_Parts"/> hold that the source sub-world links its
    /// reference to the mode's bundle <paramref name="p_Mode"/> to, and its interface fed the
    /// source mode's values. <paramref name="p_Fields"/> maps a template field id to the source's
    /// where they differ. <paramref name="p_Text"/> has the source game's texts by their ids, which this
    /// game does not have; an id without one is spelled out. Throws <see cref="InvalidDataException"/> when the template is not a
    /// sub-world or the source references no such mode.
    /// </summary>
    DatabasePartitionBase BuildGameMode(string p_Name, IEngineMounter p_TemplateGame, DatabasePartitionBase p_Template,
        IEngineMounter p_SourceGame, DatabasePartitionBase p_Source, string p_Mode, IReadOnlyList<DatabasePartitionBase> p_Parts,
        IReadOnlyDictionary<int, int> p_Fields, Func<string, string?> p_Text, TextWriter p_Log);

    /// <summary>
    /// What <see cref="ComposeGameMode"/> would make a mode of flags and bases of; null when the source's is none, or no
    /// world of the game has as many.
    /// </summary>
    /// <param name="p_Worlds">The sub-worlds of the game's levels, which show how the mode is wired and which vehicles there are.</param>
    ComposedMode? PlanGameMode(IEngineMounter p_Game, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source, string p_Mode, TextWriter p_Log);

    /// <summary>
    /// A game mode's sub-world made from the mode's own blueprint instead of a level's: wired to flags, bases and the rest as
    /// most of the game's levels do, on the source's places, with the game's vehicles for the source's.
    /// Throws <see cref="InvalidDataException"/> when there is no plan for it.
    /// </summary>
    /// <param name="p_Lowest">The height of a mesh's lowest point, from its origin, by the mesh's name.</param>
    /// <param name="p_Raise">How far to raise a flag, by its letter: the source's bare pole may start under a roof, this engine's stands on a base.</param>
    /// <param name="p_Text">The source game's texts by their ids, which this game does not have; an id without one is spelled out.</param>
    DatabasePartitionBase ComposeGameMode(string p_Name, IEngineMounter p_Game, string p_Blueprint, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source,
        string p_Mode, IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, float?> p_Lowest, IReadOnlyDictionary<string, float> p_Raise, Func<string, string?> p_Text, TextWriter p_Log);
}
