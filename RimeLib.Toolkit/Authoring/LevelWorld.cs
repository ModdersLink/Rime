using System.Text.Json;
using System.Text.Json.Serialization;
using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

/// <summary>How a base joins the Rush of a level of the game.</summary>
public sealed class RushSettings
{
    /// <summary>Whether a spawner uses the spawns of the base, one of the level or its own.</summary>
    public bool HasSpawner { get; set; }

    /// <summary>The prefab of the level's spawner, when the base needs a copy of it for its spawn protection.</summary>
    public string? Spawner { get; set; }

    /// <summary>The combat area of its team in a stage that the level does not have. Field is the link of the logic to it.</summary>
    public (int Field, double[][] Corners, AssetReference Picture)? Area { get; set; }

    /// <summary>For the attackers of such a stage, when the logic of the level has no icon for the place where they spawn.</summary>
    public bool NeedsIcon { get; set; }
}

/// <summary>A ready-made object of MapEditor, such as a spawn, a flag or a lamp. <see cref="ILevelModes"/> places it.</summary>
public sealed class ReadyObject
{
    public required string Id { get; init; }
    public required string Type { get; init; }
    public string? Name { get; init; }

    /// <summary>The name of the asset that it uses. Not every type has one.</summary>
    public string? Asset { get; init; }

    /// <summary>The flag or base that it belongs to.</summary>
    public string? Parent { get; init; }

    public required string[] Modes { get; init; }

    /// <summary>The connections from it to other objects.</summary>
    public ReadyLink[] Links { get; init; } = [];

    /// <summary>For a flag on a level of the game, how many flags the open mode has without the ready-made ones.</summary>
    [JsonIgnore]
    public int StockFlags { get; set; }

    /// <summary>For a base on a level of the game, the corners of the enemy's combat area at its stage.</summary>
    [JsonIgnore]
    public double[][]? OpponentArea { get; set; }

    /// <summary>For a base on a level of the game in Rush. <see cref="ILevelModes.Rules"/> fills it for <see cref="ILevelModes.Prefab"/>.</summary>
    [JsonIgnore]
    public RushSettings? Rush { get; set; }

    /// <summary>The settings of its type.</summary>
    public required JsonElement V { get; init; }

    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }

    /// <summary>Its direction in degrees. 0 looks along Z.</summary>
    public double Rot { get; init; }

    /// <summary>The corners of a border or of the area of a flag.</summary>
    public ReadyPoint[]? Points { get; init; }

    /// <summary>X, Z, the direction and Y, as <see cref="LevelModeSetup"/> has its places.</summary>
    [JsonIgnore]
    public double[] Place => [X, Z, Rot, Y];

    public string Text(string p_Key) => V.GetProperty(p_Key).GetString()!;

    public bool Is(string p_Key) => V.GetProperty(p_Key).GetBoolean();

    public double Number(string p_Key) => V.GetProperty(p_Key).GetDouble();

    public double[] Numbers(string p_Key) => [..V.GetProperty(p_Key).EnumerateArray().Select(p_Number => p_Number.GetDouble())];

    /// <summary>A number as a whole one. Lua writes 300 as 300.0.</summary>
    public int Whole(string p_Key) => (int)System.Math.Round(Number(p_Key));
}

/// <summary>A connection to another object, its id. The delay is in seconds.</summary>
public sealed record ReadyLink(string Output, string Target, string Action, double Delay);

/// <summary>A corner on the map.</summary>
public sealed record ReadyPoint(double X, double Z);

public sealed class LevelWorldRequest
{
    /// <summary>The objects the project places, in its order.</summary>
    public List<LevelPlacement>? Placements { get; set; }

    /// <summary>Only for a level of the game.</summary>
    public LevelModeRequest? Mode { get; set; }

    /// <summary>The level of the game that gets borders, score rules, or flags and bases. Those need its settings.</summary>
    public string? LevelName { get; init; }

    /// <summary>The game mode of <see cref="Mode"/>.</summary>
    public string? OpenMode { get; init; }

    /// <summary>The middle [x, z] of the level's minimap.</summary>
    public double[]? Center { get; init; }

    /// <summary>The sides of the minimap in meters.</summary>
    public double Size { get; init; }

    /// <summary>The borders, score rules and deployment cameras for a level of the game, of all its modes.</summary>
    public ReadyObject[]? Rules { get; init; }

    /// <summary>For a level of the game, those that are in all its modes. A new map gives each to its modes.</summary>
    public ReadyObject[]? ReadyObjects { get; set; }
}

/// <summary>
/// What refers to content that only a game mode of the level has. It goes into the bundle <c>&lt;superbundle&gt;_mode</c>,
/// because a bundle finds what it refers to only in its own compartment and in that of the level.
/// </summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class LevelModeRequest
{
    public List<LevelPlacement>? Placements { get; set; }

    public ReadyObject[]? ReadyObjects { get; set; }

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

    /// <summary>Edits of the referenced game data by game mode.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, List<object>>? Rules { get; init; }

    /// <summary>The prefabs made of the ready-made objects. Left out without them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<LevelBlueprint>? Prefabs { get; init; }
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
