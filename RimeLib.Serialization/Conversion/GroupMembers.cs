using System.Numerics;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// The object a connection of a source's static model group is from or to, where the group's members keep connections
/// of their own.
/// </summary>
/// <param name="Member">The member's place in the group's list.</param>
/// <param name="Instance">Which of the member's instances.</param>
/// <param name="Component">The component of the member's type, or none for the object itself.</param>
/// <param name="Event">The event a connection from it is of, as the id a connection of the object on its own has.</param>
/// <param name="Field">The field a property connection to it is of, by the same id, or none for one that is not known.</param>
public sealed record GroupMember(int Member, int Instance, int? Component, int Event, int? Field = null);

/// <summary>Reads the ids by which a source engine's static model groups connect their members.</summary>
public interface IGroupMembers : IEngineInterface
{
    /// <summary>What an event or field id on a group is of, or none for an id that is not of a member.</summary>
    GroupMember? Of(int p_Id);
}

/// <summary>Where a group's physics resource places the instance with a part, its axes of length 1 and its scale apart, the one furthest from 1.</summary>
public sealed record PartPlacement(Vector3 Right, Vector3 Up, Vector3 Forward, Vector3 Translation, float Scale);

/// <summary>Where a level places a mesh asset, given by its partition and instance: a matrix of row vectors.</summary>
public sealed record MeshPlacement(GUID Partition, DataContainerId Mesh, Matrix4x4 Transform);

/// <summary>Parts of a physics resource, by the first and how many.</summary>
public sealed record PartSpan(int First, int Count);
