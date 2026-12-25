using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>A reference to an object with a model, given by the partition that has it.</summary>
/// <param name="What">The name of what it places.</param>
public sealed record PlacedObject(GUID Partition, DataContainerId Reference, string What)
{
    /// <summary>Where the reference is a static model group: which of its members, which instance of it and the field that switches it.</summary>
    public (int Index, int Instance, int Field)? Member { get; init; }

    /// <summary>The reference to it in the target.</summary>
    public DataContainerId Target => Member is var (s_Index, s_Instance, _) ? new DataContainerId.Guid(PartitionConversion.MemberGuid(Partition, Reference, s_Index, s_Instance)) : Reference;
}

/// <summary>What a level has two or more states of, of which it starts in one.</summary>
/// <param name="Off">The references that are switched off as the level starts.</param>
/// <param name="Replaced">The ones on at the start that the same switches turn off as they turn those on.</param>
/// <param name="Fields">The fields of a reference that show it or not.</param>
public sealed record SwitchedObjects(IReadOnlyList<PlacedObject> Off, IReadOnlyList<PlacedObject> Replaced, IReadOnlySet<int> Fields);

/// <summary>
/// Finds what a source's levels place but keep switched off until something happens to them: the ruins of a building that
/// can fall, in the place of the building, and the copy of it that is seen falling.
/// </summary>
public interface ISwitchedOff : IEngineInterface
{
    /// <summary>The references to objects with a model that a level's logic has switched off as the level starts.</summary>
    /// <param name="p_Open">Opens a partition of the game by its GUID.</param>
    /// <param name="p_OpenName">Opens a partition of the game by its name.</param>
    SwitchedObjects Of(DatabasePartitionBase p_Level, Func<GUID, DatabasePartitionBase?> p_Open, Func<string, DatabasePartitionBase?> p_OpenName);
}
