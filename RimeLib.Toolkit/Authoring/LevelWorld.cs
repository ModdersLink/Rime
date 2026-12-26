using System.Text.Json.Serialization;
using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

public sealed class LevelWorldRequest
{
    /// <summary>The objects the project places, in its order.</summary>
    public List<LevelPlacement>? Placements { get; set; }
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

    /// <summary>The seconds until a lost vehicle is back. Without it, that of the game's levels.</summary>
    public float? RespawnTime { get; set; }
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
public sealed record LevelWorldReport(Guid Partition, IReadOnlyList<Guid> Parts, IReadOnlyDictionary<string, Guid> Objects);

/// <summary>The engine's world partition for the objects a project places.</summary>
public interface ILevelWorld : IEngineInterface
{
    /// <summary>
    /// The world partition of the bundle <paramref name="p_Bundle"/>, the name of the superbundle without its platform,
    /// with its identifiers. <paramref name="p_Variation"/> finds an object variation by the hash of its name.
    /// </summary>
    (DatabasePartitionBase Partition, LevelWorldReport Report) Build(string p_Bundle, IReadOnlyList<LevelPlacement> p_Placements, Func<uint, DatabasePartitionBase> p_Variation);

    /// <summary>A partition that places the blueprints, as the root of a bundle that has them. The bundle's registry goes into it.</summary>
    DatabasePartitionBase ObjectRoot(string p_Name, IReadOnlyList<DatabasePartitionBase> p_Blueprints);
}
