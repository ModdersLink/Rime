using RimeLib.Frostbite;
using RimeLib.Math;
using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Where the objects of a game mode stand on a new map. A place is [x, z, yaw in degrees], where yaw 0 faces along z, on the
/// flat ground of the map, or [x, z, yaw, height]. A corner is [x, z]. A mode has the members it needs.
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

    /// <summary>Where a soldier dies who stays, e.g. in deep water or in a minefield.</summary>
    public LevelModeDeathArea[] DeathAreas { get; set; } = [];

    /// <summary>The tickets of each team, or the lives of the attackers of a rush.</summary>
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
        var s_Closest = s_Flags.Zip(s_Flags.Skip(1), (p_A, p_B) => double.Hypot(p_B.At[0] - p_A.At[0], p_B.At[1] - p_A.At[1])).Min();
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
            var s_ToMiddle = StableMath.Atan2(-s_X, -s_Z) * 180 / System.Math.PI;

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
            .Concat(Bases.SelectMany(p_Base => p_Base.Areas))
            .Concat(DeathAreas.Select(p_Area => p_Area.Corners))
            .Concat(Zones.SelectMany(p_Zone => new[] { p_Zone.Corners, p_Zone.Spawns }))
            .Concat(Stages.SelectMany(p_Stage => new[] { p_Stage.Stations, p_Stage.Attackers, p_Stage.Defenders }.Concat(p_Stage.AttackerAreas).Concat(p_Stage.DefenderAreas)));

        foreach (var s_Place in s_Groups.SelectMany(p_Group => p_Group))
        {
            (s_Place[0], s_Place[1]) = (s_Place[1], -s_Place[0]);
            if (s_Place.Length >= 3)
                s_Place[2] += 90;
        }
    }

    /// <summary>
    /// Takes away the spawns outside the areas their team may be in, where it dies in a few seconds. When a team has no other
    /// spawns they stay. Returns a line for each place with such spawns.
    /// </summary>
    public IEnumerable<string> TakeAwaySpawnsOutside()
    {
        // A flag can belong to either team.
        double[][][][] s_Teams = Bases.Length == 0 ? [[Area]] : [..Bases.Select(p_Base => p_Base.Areas.Length == 0 ? [Area] : p_Base.Areas)];
        var s_Notes = new List<string>();
        double[][] Inside(string p_Name, double[][] p_Spawns, params double[][][][] p_Teams)
        {
            var s_Inside = p_Spawns.Where(p_S => p_Teams.All(p_Areas => p_Areas.Any(p_Area => IsInside(p_Area, p_S[0], p_S[1])))).ToArray();
            if (s_Inside.Length == p_Spawns.Length)
                return p_Spawns;

            if (s_Inside.Length > 0)
                s_Notes.Add($"Left out {p_Spawns.Length - s_Inside.Length} of {p_Spawns.Length} spawns of {p_Name}, which are outside the combat area.");
            else
                s_Notes.Add($"Warning: all {p_Spawns.Length} spawns of {p_Name} are outside the combat area.");
            return s_Inside.Length > 0 ? s_Inside : p_Spawns;
        }

        foreach (var (i, s_Base) in Bases.Index())
            s_Base.Spawns = Inside($"the base of team {i + 1}", s_Base.Spawns, s_Teams[i]);
        foreach (var (i, s_Flag) in Flags.Index())
            s_Flag.Spawns = Inside($"flag {i + 1}", s_Flag.Spawns, s_Teams);
        foreach (var (i, s_Zone) in Zones.Index())
            s_Zone.Spawns = Inside($"zone {i + 1}", s_Zone.Spawns, [Area]);
        foreach (var (i, s_Stage) in Stages.Index())
        {
            s_Stage.Attackers = Inside($"the attackers at base {i + 1}", s_Stage.Attackers, s_Stage.AttackerAreas.Length == 0 ? [Area] : s_Stage.AttackerAreas);
            s_Stage.Defenders = Inside($"the defenders at base {i + 1}", s_Stage.Defenders, s_Stage.DefenderAreas.Length == 0 ? [Area] : s_Stage.DefenderAreas);
        }

        return s_Notes;
    }

    /// <summary>
    /// Puts the spawns that hang in the air on what is below them. A game that opens the parachutes itself has some for a jump out
    /// of an aircraft, but here a soldier falls to his death who does not open his own in time. Returns a line for each team with such spawns.
    /// </summary>
    public IEnumerable<string> PutSpawnsDown(LevelSurfaces p_Surfaces)
    {
        var s_Groups = Bases.Select((p_B, i) => ($"the base of team {i + 1}", p_B.Spawns, p_B.Areas))
            .Concat(Flags.Select((p_F, i) => ($"flag {i + 1}", p_F.Spawns, Array.Empty<double[][]>())))
            .Concat(Zones.Select((p_Z, i) => ($"zone {i + 1}", p_Z.Spawns, Array.Empty<double[][]>())))
            .Concat(Stages.SelectMany((p_S, i) => new[] { ($"the attackers at base {i + 1}", p_S.Attackers, p_S.AttackerAreas), ($"the defenders at base {i + 1}", p_S.Defenders, p_S.DefenderAreas) }));
        foreach (var (s_Name, s_Spawns, s_Own) in s_Groups)
        {
            double[][][] s_Areas = s_Own.Length == 0 ? [Area] : s_Own;
            var (s_Count, s_Highest) = (0, 0.0);
            foreach (var s_Spawn in s_Spawns.Where(p_S => p_S.Length > 3))
            {
                if (p_Surfaces.Landing(s_Spawn[0], s_Spawn[3], s_Spawn[1], (x, z) => s_Areas.Any(p_Area => IsInside(p_Area, x, z))) is not { } s_Place)
                    continue;

                (s_Count, s_Highest) = (s_Count + 1, System.Math.Max(s_Highest, s_Spawn[3] - s_Place.Y));
                (s_Spawn[0], s_Spawn[1], s_Spawn[3]) = s_Place;
            }

            if (s_Count > 0)
                yield return FormattableString.Invariant($"Put {s_Count} of {s_Spawns.Length} spawns of {s_Name} down, from up to {s_Highest:0.#} m in the air.");
        }
    }

    /// <summary>Whether a place is in an area with these corners.</summary>
    public static bool IsInside(double[][] p_Corners, double p_X, double p_Z)
    {
        var s_Inside = false;
        for (var (i, j) = (0, p_Corners.Length - 1); i < p_Corners.Length; j = i++)
        {
            var (s_A, s_B) = (p_Corners[i], p_Corners[j]);
            if (s_A[1] > p_Z != s_B[1] > p_Z && p_X < (s_B[0] - s_A[0]) * (p_Z - s_A[1]) / (s_B[1] - s_A[1]) + s_A[0])
                s_Inside = !s_Inside;
        }

        return s_Inside;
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
        var (s_Sin, s_Cos) = StableMath.SinCos(p_Yaw * System.Math.PI / 180);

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
            var (s_Sin, s_Cos) = StableMath.SinCos(s_Yaw * System.Math.PI / 180);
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

    /// <summary>The corners of the parts of the map that the team of a base may be in. The team may be in all of the combat area when there are none.</summary>
    public double[][][] Areas { get; set; } = [];
}

public sealed class LevelModeZone
{
    public double[][] Corners { get; set; } = [];
    public double[][] Spawns { get; set; } = [];
}

/// <param name="Corners">Its corners from above, by x and z.</param>
/// <param name="Seconds">How long a soldier can be in it before he takes the damage. He takes it again after as long.</param>
public sealed record LevelModeDeathArea(double[][] Corners, double Bottom, double Top, double Seconds, double Damage)
{
    public bool Has(double p_X, double p_Height, double p_Z) => p_Height > Bottom && p_Height <= Top && LevelModeSetup.IsInside(Corners, p_X, p_Z);
}

public sealed class LevelModeStage
{
    /// <summary>The two M-COM stations, or one for a squad rush.</summary>
    public double[][] Stations { get; set; } = [];

    public double[][] Attackers { get; set; } = [];
    public double[][] Defenders { get; set; } = [];

    /// <summary>The corners of each part of the area that a team may not leave in this step. None for the combat area of the mode.</summary>
    public double[][][] AttackerAreas { get; set; } = [];

    public double[][][] DefenderAreas { get; set; } = [];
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
    /// <param name="p_AreaPicture">What shows the combat area on the minimap.</param>
    /// <param name="p_Open">Reads a partition of the game.</param>
    /// <param name="p_AreaPicture">The picture that shows the combat area on the minimap, for a mode without a setup.</param>
    /// <param name="p_Setup">Where the objects of the mode are, chosen by the size of the map when absent.</param>
    LevelMode Build(string p_Map, string p_World, string p_Mode, double p_Width, double p_Length, double p_Ground, AssetReference? p_AreaPicture, Func<string, DatabasePartitionBase> p_Open, LevelModeSetup? p_Setup = null);
}
