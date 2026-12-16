using System.Numerics;
using RimeLib.Serialization;

namespace RimeLib.Editor.Levels;

/// <summary>Where a placement's transform is stored, so a later edit can write it back (T1).</summary>
public abstract record PlacementSource(string Partition, DataContainerId Instance);

/// <summary>
/// An EBX transform field, e.g. <c>ReferenceObjectData.BlueprintTransform</c>: the placement's world
/// transform is that field (local) times its parent's world transform.
/// </summary>
public sealed record FieldPlacementSource(string Partition, DataContainerId Instance, string Field)
    : PlacementSource(Partition, Instance);

/// <summary>
/// An instance of a <c>StaticModelGroupEntityData</c> member: from its <c>InstanceTransforms</c>, or, when
/// <paramref name="FromPhysics"/>, from the level's Havok physics data (a binary resource, not EBX).
/// </summary>
public sealed record StaticModelGroupSource(string Partition, DataContainerId Instance, int Member, int Index, bool FromPhysics)
    : PlacementSource(Partition, Instance);

/// <summary>
/// One transform on the way from a world part (or sub-world) down to a placed mesh: a reference's
/// <c>BlueprintTransform</c>, or a static model group instance. <paramref name="Local"/> is its value when
/// the level was read. Not <paramref name="IsEditable"/> when it comes from Havok physics data (R18).
/// </summary>
public sealed record PlacementLink(PlacementSource Source, Matrix4x4 Local, bool IsEditable = true);

/// <summary>One mesh placed in a level.</summary>
/// <param name="Mesh">The MeshSet resource's name (lowercase).</param>
/// <param name="World">Its world transform (System.Numerics, row vectors).</param>
/// <param name="Parent">The world transform its own transform is relative to.</param>
/// <param name="SubWorld">The index of its <see cref="LevelSubWorld"/>.</param>
/// <param name="WorldPart">The world part it's in, or "" when it's directly in a (sub-)world.</param>
/// <param name="Path">The blueprints from the world part down to it, for display ("Prefab › Object").</param>
/// <param name="Links">
/// Its transforms below the world part, outermost first: <c>World = Links[^1].Local × … × Links[0].Local × Root</c>.
/// <c>Links[0]</c> is what a move edits (the reference that puts its prefab into the level); the last one is
/// its own, edited only inside the prefab.
/// </param>
/// <param name="Root">The world transform the outermost link is relative to (its world part's).</param>
public sealed record LevelPlacement(
    int Index,
    string Mesh,
    Matrix4x4 World,
    Matrix4x4 Parent,
    PlacementSource Source,
    int SubWorld,
    string WorldPart,
    string Path,
    IReadOnlyList<PlacementLink> Links,
    Matrix4x4 Root)
{
    /// <summary>The link a move edits: the outermost, or with <paramref name="p_InsidePrefab"/> its own.</summary>
    public PlacementLink Target(bool p_InsidePrefab) => p_InsidePrefab ? Links[^1] : Links[0];
}

/// <summary>
/// The level itself (<see cref="IsRoot"/>) or a sub-world it includes, e.g. a game mode's layer.
/// <see cref="Inclusion"/> holds, per criterion (e.g. "GameMode"), the options it's loaded for; a
/// criterion it doesn't mention doesn't exclude it.
/// </summary>
public sealed record LevelSubWorld(
    int Index,
    string Name,
    bool IsRoot,
    bool AutoLoad,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Inclusion,
    int Parent = -1);

/// <summary>What <see cref="LevelWalker"/> found in a level: its sub-worlds and every mesh placement.</summary>
public sealed class LevelLayout
{
    public required string Name { get; init; }

    public required IReadOnlyList<LevelSubWorld> SubWorlds { get; init; }

    public required IReadOnlyList<LevelPlacement> Placements { get; init; }

    /// <summary>Every inclusion criterion seen (e.g. "GameMode"), with all its options.</summary>
    public required IReadOnlyDictionary<string, IReadOnlyList<string>> Criteria { get; init; }

    /// <summary>What was skipped or couldn't be read, summarised (e.g. "12 × VehicleBlueprint not shown").</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>
    /// Whether a sub-world loads for the chosen options (criterion → option; a missing or null option means
    /// any). A sub-world also needs its parent to be included.
    /// </summary>
    public bool IsIncluded(LevelSubWorld p_SubWorld, IReadOnlyDictionary<string, string?> p_Options)
    {
        for (var s_World = p_SubWorld; ; s_World = SubWorlds[s_World.Parent])
        {
            foreach (var (s_Criterion, s_Enabled) in s_World.Inclusion)
            {
                if (p_Options.TryGetValue(s_Criterion, out var s_Option) && s_Option is not null
                    && !s_Enabled.Contains(s_Option, StringComparer.OrdinalIgnoreCase))
                    return false;
            }

            if (s_World.Parent < 0)
                return true;
        }
    }
}
