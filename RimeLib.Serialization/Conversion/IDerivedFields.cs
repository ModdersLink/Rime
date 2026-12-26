using System.Numerics;
using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// Fields an engine's build sets from the rest of the partition, which a partition converted to
/// the engine has to have set again.
/// </summary>
public interface IDerivedFields : IEngineInterface
{
    /// <summary>The fields <see cref="Derive"/> sets, by type and field.</summary>
    IReadOnlySet<string> Fields { get; }

    /// <summary>Sets the fields on each instance of the partition, counting in the report what it cannot derive.</summary>
    void Derive(DatabasePartitionBase p_Partition, ConversionReport p_Report);

    /// <summary>
    /// Has the objects of a converted partition go with a breaking part near them, for an engine that tells its
    /// clients only of parts with a state to go to. Nothing else takes them away.
    /// </summary>
    void LetGo(DatabasePartitionBase p_Partition, ConversionReport p_Report);

    /// <summary>The converted partitions whose object hangs on a wall that breaks wherever it is placed: what <see cref="LetGo"/> is for.</summary>
    IReadOnlyList<DatabasePartitionBase> Hanging(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements, Func<string, (Vector3 Min, Vector3 Max)?> p_Bounds);

    /// <summary>Where the worlds among the converted partitions place the meshes that a lightmap can light.</summary>
    IReadOnlyList<MeshPlacement> LitPlacements(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements);

    /// <summary>The collision and the soldiers' spawn points the worlds and the layers among the converted partitions place.</summary>
    LevelCollision Collision(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier);

    /// <summary>
    /// Sets the fields that depend on other partitions, such as those of a level's layers, on
    /// partitions converted together.
    /// </summary>
    /// <param name="p_Earlier">A partition converted before, which the partitions may refer to, by GUID.</param>
    /// <param name="p_PartScales">The scale the source's physics resource of a converted asset's name places instances in, by their first part; null where there is none.</param>
    void DeriveAcross(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, float>?> p_PartScales, ConversionReport p_Report);

    /// <summary>
    /// Takes the hinges between an object and the world out of the partitions, for an engine whose
    /// level data only places the object and whose physics resource of it holds the hinge.
    /// </summary>
    IReadOnlyList<WorldHinge> TakeHinges(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        ConversionReport p_Report);

    /// <summary>
    /// Gives each converted static model that is placed at another scale than its own a physics asset for that scale, for an
    /// engine that scales no collision but takes the asset nearest in scale. After <see cref="TakeHinges"/>, so a hinge is
    /// taken for the asset the others are made from.
    /// </summary>
    /// <param name="p_CanScale">Whether the resource of a converted physics asset's name can be made at another scale.</param>
    /// <returns>The assets added, whose resources have to be made.</returns>
    IReadOnlyList<ScaledPhysics> ScaleAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, bool> p_CanScale, ConversionReport p_Report);

    /// <summary>
    /// Places the members of the converted static model groups that switch something outside their group, or are switched
    /// on and off one by one, as objects of their own, with their connections, for an engine whose groups connect nothing.
    /// They leave the group whole, so the parts of the ones after them move up; a group that loses all of them goes.
    /// </summary>
    /// <param name="p_Members">What an id of a connection to a source's group is of.</param>
    /// <param name="p_Placements">Where the source's physics resource of a converted asset's name places instances, by their first part; null where there is none.</param>
    /// <param name="p_Log">Gets a line for each member placed, and for what is left as it is.</param>
    /// <returns>The parts each group's physics resource has to lose, as the source numbers them, by the name of its converted asset.</returns>
    IReadOnlyDictionary<string, IReadOnlyList<PartSpan>> PlaceMembers(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<int, GroupMember?> p_Members, Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements, Action<string> p_Log);

    /// <summary>
    /// Makes an object that is only its physics, under the name and GUID given, and places it in the
    /// world part or other prefab: what stands in for collision boxes the engine has no entity for. Nothing of it is drawn.
    /// </summary>
    /// <param name="p_Partitions">What the level has by then: the object needs a mesh, drawn or not.</param>
    /// <returns>The object, and the name the physics resource with the boxes has to have; null if there is no mesh to give it, or the partition is no prefab.</returns>
    (DatabasePartitionBase Object, string Physics)? PlaceCollision(DatabasePartitionBase p_Prefab, IEnumerable<DatabasePartitionBase> p_Partitions, string p_Name, GUID p_Guid);

    /// <summary>
    /// Places water in the world part or other prefab that is only its physics: what soldiers swim and boats float in.
    /// It is drawn with the terrain.
    /// </summary>
    /// <param name="p_Physics">The name the water's physics resource has.</param>
    /// <returns>Whether it is placed; not in a partition that is no prefab.</returns>
    bool PlaceWater(DatabasePartitionBase p_Prefab, string p_Physics);

    /// <summary>
    /// Has an emitter entity of a converted effect be a light: gives it an emitter that is only a
    /// light, with this one's color, radius and course.
    /// </summary>
    void Light(DatabasePartitionBase p_Effect, EffectLight p_Light);

    /// <summary>
    /// The names of the physics assets the target takes parts out of by their place in a list, a debris
    /// cluster's: their resources need a list with each part at its index.
    /// </summary>
    IReadOnlySet<string> PartListAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier);

    /// <summary>
    /// The names of the physics assets of what a soldier climbs. The target's engine holds a soldier off a ladder by how
    /// deep all of its collision is, so theirs is only the plain shape they climb, without a detail mesh and its brackets.
    /// </summary>
    IReadOnlySet<string> LadderAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier);
}

/// <summary>A physics asset that is another at a scale.</summary>
public sealed record ScaledPhysics(string Asset, string Name, float Scale);
