using System.Text.Json.Serialization;
using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

public sealed class LevelWorldRequest
{
    /// <summary>The objects the project places, in its order.</summary>
    public List<LevelPlacement>? Placements { get; set; }

    /// <summary>Only for a level of the game.</summary>
    public LevelModeRequest? Mode { get; set; }
}

/// <summary>
/// What refers to content that only a game mode of the level has. It goes into the bundle <c>&lt;superbundle&gt;_mode</c>,
/// because a bundle finds what it refers to only in its own compartment and in that of the level.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class LevelModeRequest
{
    public List<LevelPlacement>? Placements { get; set; }

    /// <summary>The names of those in the file of partitions.</summary>
    public string[]? Partitions { get; set; }

    /// <summary>The indices of those in the list of finished superbundles, from 0.</summary>
    public int[]? Bundles { get; set; }
}

/// <summary>An object the project places, resolved by MapEditor.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class LevelPlacement
{
    /// <summary>The saved object's identifier. The placement's own identifier is derived from it.</summary>
    public string? Id { get; set; }

    public LevelBlueprint? Blueprint { get; set; }

    /// <summary>Left, up, forward and translation, three numbers each.</summary>
    public double[]? Transform { get; set; }

    public bool Excluded { get; set; }

    /// <summary>The hash of the object variation's name, 0 for none.</summary>
    public uint Variation { get; set; }
}

public sealed class LevelBlueprint
{
    public string? Partition { get; set; }
    public string? Instance { get; set; }

    /// <summary>The blueprint's type name.</summary>
    public string? Type { get; set; }
}

/// <summary>The identifiers of the built world that the level's runtime looks up.</summary>
/// <param name="Objects">Each placement's object, by the placement's identifier.</param>
public sealed record LevelWorldReport(Guid Partition, IReadOnlyList<Guid> Parts, IReadOnlyDictionary<string, Guid> Objects)
{
    /// <summary>For a build without placed objects.</summary>
    public static LevelWorldReport Empty => new(Guid.Empty, [], new Dictionary<string, Guid>());

    /// <summary>The world in the bundle of the game mode. Left out without one, because Lua does not read null as nil.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LevelWorldReport? Mode { get; init; }
}

/// <summary>The engine's world partition for the objects a project places.</summary>
public interface ILevelWorld : IEngineInterface
{
    /// <summary>
    /// The world partition of the bundle <paramref name="p_Bundle"/>, the name of the superbundle without its platform,
    /// with its identifiers. <paramref name="p_Variation"/> finds an object variation by the hash of its name.
    /// </summary>
    (DatabasePartitionBase Partition, LevelWorldReport Report) Build(string p_Bundle, IReadOnlyList<LevelPlacement> p_Placements, Func<uint, DatabasePartitionBase> p_Variation);

    /// <summary>
    /// A partition that places the blueprints with their object variations, as the root of a bundle that has them. The
    /// bundle's registry goes into it.
    /// </summary>
    DatabasePartitionBase ObjectRoot(string p_Name, IEnumerable<(DatabasePartitionBase Blueprint, DatabasePartitionBase? Variation)> p_Objects);
}
