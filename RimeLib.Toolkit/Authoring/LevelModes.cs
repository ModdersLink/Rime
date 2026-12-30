using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Where the objects of a game mode stand on a new map, on its flat ground. A place is [x, z, yaw in degrees], where yaw 0
/// faces along z, and a corner is [x, z]. A mode has the members it needs.
/// </summary>
public sealed class LevelModeSetup
{
    /// <summary>The corners of the combat area.</summary>
    public required double[][] Area { get; init; }

    /// <summary>The bases of the two teams.</summary>
    public LevelModeBase[] Bases { get; init; } = [];

    public LevelModeBase[] Flags { get; init; } = [];

    /// <summary>The parts of the map a deathmatch moves the teams between, at least one for each team.</summary>
    public LevelModeZone[] Zones { get; init; } = [];

    /// <summary>The steps of a rush, in the order they are played.</summary>
    public LevelModeStage[] Stages { get; init; } = [];

    /// <summary>The tickets of each team, the lives of the attackers of a rush, or the captures that win.</summary>
    public int Tickets { get; init; }

    const int c_Spawns = 8;

    /// <summary>Two bases at the ends of a map with flags between them. The map is longest along z, as for the other setups.</summary>
    public static LevelModeSetup WithFlags(double p_Width, double p_Length, int p_Flags, int p_Tickets)
    {
        var s_Reach = Reach(p_Length);
        var s_Apart = System.Math.Min(0.3 * s_Reach, 0.5 * p_Width - 20);
        var s_Flags = Enumerable.Range(0, p_Flags).Select(p_Index =>
        {
            var s_Side = System.Math.Sign(p_Flags - 1 - 2 * p_Index) * (p_Index % 2 == 0 ? -s_Apart : s_Apart);
            var (s_X, s_Z) = (s_Side, Step(s_Reach, p_Index + 1, p_Flags + 1));

            return new LevelModeBase { At = [s_X, s_Z, 0], Spawns = Around(s_X, s_Z, 14) };
        }).ToArray();

        // On a small map the circles end where they would touch, so that nobody stands in two of them.
        var s_Closest = s_Flags.Zip(s_Flags.Skip(1), (p_A, p_B) => double.Hypot(p_B.At[0] - p_A.At[0], p_B.At[1] - p_A.At[1]))
            .DefaultIfEmpty(double.PositiveInfinity).Min();
        foreach (var s_Flag in s_Flags)
            s_Flag.Radius = System.Math.Min(s_Flag.Radius, s_Closest / 2);

        return new LevelModeSetup
        {
            Area = Border(p_Width, p_Length),
            Bases =
            [
                new LevelModeBase { At = [0, -s_Reach, 0], Spawns = Rows(0, -s_Reach, 0) },
                new LevelModeBase { At = [0, s_Reach, 180], Spawns = Rows(0, s_Reach, 180) },
            ],
            Flags = s_Flags,
            Tickets = p_Tickets,
        };
    }

    /// <summary>Four zones around the middle of the map.</summary>
    public static LevelModeSetup WithZones(double p_Width, double p_Length)
    {
        var (s_Across, s_Along) = (System.Math.Min(Reach(p_Width), 80), System.Math.Min(Reach(p_Length), 80));
        var s_Zones = new[] { (-1, -1), (1, 1), (-1, 1), (1, -1) }.Select(p_Zone =>
        {
            var (s_X, s_Z) = (p_Zone.Item1 * s_Across, p_Zone.Item2 * s_Along);
            var s_ToMiddle = System.Math.Atan2(-s_X, -s_Z) * 180 / System.Math.PI;

            return new LevelModeZone
            {
                Corners = [[0, 0], [s_X, 0], [s_X, s_Z], [0, s_Z]],
                Spawns = Rows(s_X * 0.7, s_Z * 0.7, s_ToMiddle),
            };
        });

        return new LevelModeSetup { Area = Border(p_Width, p_Length), Zones = [..s_Zones] };
    }

    /// <summary>Pairs of stations from one end of the map to the other. Each team spawns one step away from them.</summary>
    public static LevelModeSetup WithStages(double p_Width, double p_Length, int p_Stages, int p_Lives)
    {
        var s_Reach = Reach(p_Length);
        var s_Apart = System.Math.Min(0.2 * s_Reach, 0.3 * p_Width);
        var s_Stages = Enumerable.Range(1, p_Stages).Select(p_Stage =>
        {
            var s_Z = Step(s_Reach, p_Stage, p_Stages + 1);

            return new LevelModeStage
            {
                Stations = [[-s_Apart, s_Z, 180], [s_Apart, s_Z, 180]],
                Attackers = Rows(0, Step(s_Reach, p_Stage - 1, p_Stages + 1), 0),
                Defenders = Rows(0, Step(s_Reach, p_Stage + 1, p_Stages + 1), 180),
            };
        });

        return new LevelModeSetup { Area = Border(p_Width, p_Length), Stages = [..s_Stages], Tickets = p_Lives };
    }

    /// <summary>Turns the setup by 90 degrees, for a map that is longest along x.</summary>
    public void Turn()
    {
        var s_Groups = new[] { Area }
            .Concat(Bases.Concat(Flags).SelectMany(p_Base => new[] { [p_Base.At], p_Base.Spawns }))
            .Concat(Zones.SelectMany(p_Zone => new[] { p_Zone.Corners, p_Zone.Spawns }))
            .Concat(Stages.SelectMany(p_Stage => new[] { p_Stage.Stations, p_Stage.Attackers, p_Stage.Defenders }));

        foreach (var s_Place in s_Groups.SelectMany(p_Group => p_Group))
        {
            (s_Place[0], s_Place[1]) = (s_Place[1], -s_Place[0]);
            if (s_Place.Length == 3)
                s_Place[2] += 90;
        }
    }

    static double Reach(double p_Side) => System.Math.Min(0.375 * p_Side, 250);

    static double Step(double p_Reach, int p_Step, int p_Steps) => -p_Reach + 2 * p_Reach * p_Step / p_Steps;

    public static double[][] Border(double p_Width, double p_Length)
    {
        var (s_X, s_Z) = (p_Width / 2, p_Length / 2);
        return [[-s_X, -s_Z], [s_X, -s_Z], [s_X, s_Z], [-s_X, s_Z]];
    }

    static double[][] Rows(double p_X, double p_Z, double p_Yaw)
    {
        var (s_Sin, s_Cos) = System.Math.SinCos(p_Yaw * System.Math.PI / 180);

        return
        [
            ..Enumerable.Range(0, c_Spawns).Select(p_Index =>
            {
                var (s_Right, s_Back) = (3 * (p_Index % 4) - 4.5, 3 * (p_Index / 4));
                return new[] { p_X + s_Right * s_Cos - s_Back * s_Sin, p_Z - s_Right * s_Sin - s_Back * s_Cos, p_Yaw };
            })
        ];
    }

    static double[][] Around(double p_X, double p_Z, double p_Radius) =>
    [
        ..Enumerable.Range(0, c_Spawns).Select(p_Index =>
        {
            var s_Yaw = 360.0 * p_Index / c_Spawns;
            var (s_Sin, s_Cos) = System.Math.SinCos(s_Yaw * System.Math.PI / 180);
            return new[] { p_X + p_Radius * s_Sin, p_Z + p_Radius * s_Cos, s_Yaw };
        })
    ];
}

public sealed class LevelModeBase
{
    public double[] At { get; set; } = [];
    public double[][] Spawns { get; set; } = [];

    /// <summary>The metres from the flag in which a team takes it.</summary>
    public double Radius { get; set; } = 10;
}

public sealed class LevelModeZone
{
    public double[][] Corners { get; set; } = [];
    public double[][] Spawns { get; set; } = [];
}

public sealed class LevelModeStage
{
    /// <summary>The two M-COM stations.</summary>
    public double[][] Stations { get; set; } = [];

    public double[][] Attackers { get; set; } = [];
    public double[][] Defenders { get; set; } = [];
}

/// <summary>A game mode of a new map.</summary>
/// <param name="World">The sub-world that links the mode's objects.</param>
/// <param name="Objects">The world part that holds them.</param>
/// <param name="Own">The prefabs that were made for it, e.g. one for a flag with its spawns.</param>
/// <param name="Prefabs">The game's own partitions that they need.</param>
public sealed record LevelMode(DatabasePartitionBase World, DatabasePartitionBase Objects, IReadOnlyList<DatabasePartitionBase> Own, IReadOnlyList<string> Prefabs);

/// <summary>Sets up the engine's game modes on a new map from the prefabs the game's own levels use.</summary>
public interface ILevelModes : IEngineInterface
{
    /// <param name="p_Map">The map's identifier, which those of the partitions and objects derive from.</param>
    /// <param name="p_World">The name of the sub-world, e.g. Levels/MyMap/ConquestLarge.</param>
    /// <param name="p_Width">Metres of the map along x.</param>
    /// <param name="p_Length">Metres of the map along z.</param>
    /// <param name="p_Ground">The height of the ground.</param>
    /// <param name="p_AreaPicture">What shows a combat area with these corners on the minimap.</param>
    /// <param name="p_Open">Reads a partition of the game.</param>
    /// <param name="p_ReadyObjects">The ready-made objects of the mode.</param>
    LevelMode Build(string p_Map, string p_World, string p_Mode, double p_Width, double p_Length, double p_Ground, Func<double[][], AssetReference> p_AreaPicture, Func<string, DatabasePartitionBase> p_Open,
        IReadOnlyList<ReadyObject>? p_ReadyObjects = null);

    /// <summary>
    /// What ready-made borders, score rules and stations change in the game's own data on a new level, as edits by game mode. The level
    /// refers to that data, and its modes share it.
    /// </summary>
    IReadOnlyDictionary<string, List<object>> NewRules(DatabasePartitionBase p_Level, IReadOnlyList<ReadyObject> p_Ready,
        Func<string, DatabasePartitionBase> p_Open);

    /// <summary>
    /// What ready-made objects change in a level of the game, as edits by game mode. Also gives the flags and bases of the
    /// request what <see cref="Prefab"/> has to know of the level.
    /// </summary>
    /// <param name="p_Picture">What shows a combat area with these corners on the minimap.</param>
    IReadOnlyDictionary<string, List<object>> Rules(LevelWorldRequest p_Request, IEngineMounter p_Mounter, IPartitionConverter p_Reader,
        Func<double[][], AssetReference> p_Picture);

    /// <summary>Prefabs with ready-made objects for a level of the game. The last one has all others in it.</summary>
    /// <param name="p_Bundle">The name of the bundle for them. Their own names begin with it.</param>
    /// <param name="p_Open">Reads a partition of the game.</param>
    IReadOnlyList<DatabasePartitionBase> Prefab(string p_Bundle, IReadOnlyList<ReadyObject> p_Objects, Func<string, DatabasePartitionBase> p_Open);
}
